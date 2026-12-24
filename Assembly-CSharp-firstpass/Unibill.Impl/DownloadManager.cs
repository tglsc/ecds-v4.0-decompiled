using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using ICSharpCode.SharpZipLib.Zip;
using Uniject;
using UnityEngine;

namespace Unibill.Impl;

public class DownloadManager
{
	private const string DOWNLOAD_TOKEN_URL = "http://cdn.unibiller.com/download_token";

	private const string SCHEDULED_DOWNLOADS_KEY = "com.outlinegames.unibill.scheduled_downloads";

	private const int DEFAULT_BUFFER_SIZE = 2000000;

	private IUtil util;

	private IStorage storage;

	private IURLFetcher fetcher;

	private ILogger logger;

	private volatile string persistentDataPath;

	private List<string> scheduledDownloads = new List<string>();

	private int bufferSize = 2000000;

	private byte[] BUFFER = new byte[2200000];

	private AutoResetEvent DATA_READY = new AutoResetEvent(initialState: false);

	private volatile bool UNPACK_FINISHED;

	private volatile bool DATA_FLUSHED;

	private volatile FileStream fileStream;

	private volatile int bytesReceived;

	private BillingPlatform platform;

	private string appSecret;

	private string appId;

	private WaitForFixedUpdate waiter = new WaitForFixedUpdate();

	private System.Random rand = new System.Random();

	public event Action<string, string> onDownloadCompletedEvent;

	public event Action<string, string> onDownloadFailedEvent;

	public event Action<string, int> onDownloadProgressedEvent;

	public DownloadManager(IUtil util, IStorage storage, IURLFetcher fetcher, ILogger logger, BillingPlatform platform, string appSecret, string appId)
	{
		this.util = util;
		this.storage = storage;
		this.fetcher = fetcher;
		this.logger = logger;
		this.platform = platform;
		this.appSecret = appSecret;
		this.appId = appId;
		scheduledDownloads = deserialiseDownloads();
		persistentDataPath = util.persistentDataPath;
		Thread thread = new Thread(DownloadFlusher);
		thread.IsBackground = true;
		thread.Start();
	}

	public void setBufferSize(int size)
	{
		bufferSize = size;
	}

	public void downloadContentFor(string fileBundleId, string receipt)
	{
		if (isDownloaded(fileBundleId))
		{
			this.onDownloadCompletedEvent(fileBundleId, getContentPath(fileBundleId));
		}
		else if (!scheduledDownloads.Contains(fileBundleId))
		{
			createDataPathIfNecessary(fileBundleId);
			saveReceipt(fileBundleId, receipt);
			scheduledDownloads.Add(fileBundleId);
			serialiseDownloads();
		}
	}

	public bool isDownloadScheduled(string bundleId)
	{
		return scheduledDownloads.Contains(bundleId);
	}

	public IEnumerator checkDownloads()
	{
		for (int t = 0; t < scheduledDownloads.Count; t++)
		{
			string scheduledDownload = scheduledDownloads[t];
			yield return util.InitiateCoroutine(download(scheduledDownload.ToString()));
		}
	}

	public IEnumerator monitorDownloads()
	{
		while (true)
		{
			if (scheduledDownloads.Count > 0)
			{
				yield return util.InitiateCoroutine(download(scheduledDownloads[0]));
			}
			else
			{
				yield return waiter;
			}
		}
	}

	public int getQueueSize()
	{
		return scheduledDownloads.Count;
	}

	private List<string> deserialiseDownloads()
	{
		List<object> list = storage.GetString("com.outlinegames.unibill.scheduled_downloads", "[]").arrayListFromJson();
		List<string> list2 = new List<string>();
		if (list != null)
		{
			foreach (object item in list)
			{
				list2.Add(item.ToString());
			}
		}
		return list2;
	}

	private void serialiseDownloads()
	{
		List<object> list = new List<object>();
		foreach (string scheduledDownload in scheduledDownloads)
		{
			list.Add(scheduledDownload);
		}
		storage.SetString("com.outlinegames.unibill.scheduled_downloads", MiniJSON.jsonEncode(list));
	}

	private IEnumerator download(string bundleId)
	{
		createDataPathIfNecessary(bundleId);
		if (!File.Exists(getZipPath(bundleId)))
		{
			logger.Log(bundleId);
			string downloadToken = string.Empty;
			Dictionary<string, string> parameters = new Dictionary<string, string>();
			try
			{
				parameters.Add("receipt", getReceipt(bundleId));
			}
			catch (IOException)
			{
				onDownloadFailedPermanently(bundleId, $"Bundle {bundleId} no longer defined in inventory!");
				yield break;
			}
			parameters.Add("appId", appId);
			parameters.Add("bundleName", bundleId);
			parameters.Add("platform", platform.ToString());
			parameters.Add("appSecret", appSecret);
			parameters.Add("version", getVersionToDownload(bundleId));
			parameters.Add("unibillVersion", "1.9.0");
			yield return fetcher.doPost("http://cdn.unibiller.com/download_token", parameters);
			IHTTPRequest response = fetcher.getResponse();
			if (!string.IsNullOrEmpty(response.error))
			{
				logger.Log("Error downloading content: {0}. Unibill will retry later.", response.error);
				yield return getRandomSleep();
				yield break;
			}
			Dictionary<string, object> downloadTokenHash = (Dictionary<string, object>)MiniJSON.jsonDecode(response.contentString);
			if (downloadTokenHash == null)
			{
				logger.Log("Error fetching download token. Unibill will retry later.");
				yield return getRandomSleep();
				yield break;
			}
			if (!bool.Parse(downloadTokenHash["success"].ToString()))
			{
				logger.LogError("Error downloading bundle {0}. Download abandoned.", bundleId);
				string errorString = string.Empty;
				if (downloadTokenHash.ContainsKey("error"))
				{
					errorString = downloadTokenHash["error"].ToString();
					logger.LogError(errorString);
				}
				onDownloadFailedPermanently(bundleId, errorString);
				yield break;
			}
			if (!downloadTokenHash.ContainsKey("url"))
			{
				logger.LogError("Error fetching download token. Missing URL. Will retry");
				yield return getRandomSleep();
				yield break;
			}
			downloadToken = downloadTokenHash["url"].ToString();
			if (!downloadTokenHash.ContainsKey("version"))
			{
				logger.LogError("Error fetching download token. Missing version. Will retry");
				yield return getRandomSleep();
				yield break;
			}
			string version = downloadTokenHash["version"].ToString();
			saveVersion(bundleId, version);
			Dictionary<string, string> headers = new Dictionary<string, string>
			{
				["If-Modified-Since"] = "Tue, 1 Jan 1980 00:00:00 GMT",
				["If-None-Match"] = "notanetag",
				["Range"] = "bytes=0-1"
			};
			yield return fetcher.doGet(downloadToken, headers);
			IHTTPRequest response3 = fetcher.getResponse();
			if (isContentNotFound(response3))
			{
				string error = $"404 - Downloadable Content missing for bundle {bundleId}!";
				logger.LogError(error);
				onDownloadFailedPermanently(bundleId, error);
				yield break;
			}
			if (!response3.responseHeaders.ContainsKey("CONTENT-RANGE"))
			{
				logger.LogError("Malformed server response. Missing content-range");
				logger.LogError(response3.error);
				yield return getRandomSleep();
				yield break;
			}
			string contentRange = response3.responseHeaders["CONTENT-RANGE"].ToString();
			long contentLength = long.Parse(contentRange.Split(new char[1] { '/' }, 2)[1]);
			using (this.fileStream = openDownload(bundleId))
			{
				long rangeStart = this.fileStream.Length;
				if (rangeStart > 0)
				{
					this.fileStream.Seek(0L, SeekOrigin.End);
				}
				long rangeEnd2 = Math.Min(rangeStart + bufferSize, contentLength);
				int lastProgress = -1;
				while (rangeStart < rangeEnd2)
				{
					string header = $"bytes={rangeStart}-{rangeEnd2}";
					headers["Range"] = header;
					yield return fetcher.doGet(downloadToken, headers);
					IHTTPRequest response2 = fetcher.getResponse();
					if (!string.IsNullOrEmpty(response2.error))
					{
						logger.LogError("Error downloading content. Will retry.");
						logger.LogError(response2.error);
						yield return getRandomSleep();
						yield break;
					}
					int progress2 = (int)((float)rangeEnd2 / (float)contentLength * 100f);
					progress2 = Math.Min(99, progress2);
					if (this.onDownloadProgressedEvent != null && lastProgress != progress2)
					{
						this.onDownloadProgressedEvent(bundleId, progress2);
						lastProgress = progress2;
					}
					if (response2.bytes.Length > BUFFER.Length)
					{
						logger.LogError("Malformed content. Unexpected length. Will retry.");
						yield return getRandomSleep();
						yield break;
					}
					Buffer.BlockCopy(response2.bytes, 0, BUFFER, 0, response2.bytes.Length);
					bytesReceived = response2.bytes.Length;
					DATA_FLUSHED = false;
					DATA_READY.Set();
					while (!DATA_FLUSHED)
					{
						yield return waiter;
					}
					rangeStart = rangeEnd2 + 1;
					rangeEnd2 = rangeStart + bufferSize;
					rangeEnd2 = Math.Min(rangeEnd2, contentLength);
				}
			}
			File.Move(getPartialPath(bundleId), getZipPath(bundleId));
			File.Delete(getVersionPath(bundleId));
		}
		UNPACK_FINISHED = false;
		string bundleId2 = default(string);
		util.RunOnThreadPool(delegate
		{
			Unpack(bundleId2);
		});
		while (!UNPACK_FINISHED)
		{
			yield return waiter;
		}
		removeDownloadFromQueues(bundleId);
		if (this.onDownloadCompletedEvent != null)
		{
			this.onDownloadCompletedEvent(bundleId, getContentPath(bundleId));
		}
	}

	private bool isContentNotFound(IHTTPRequest request)
	{
		foreach (KeyValuePair<string, string> responseHeader in request.responseHeaders)
		{
			if (responseHeader.Value.ToUpper().Contains("404 NOT FOUND"))
			{
				return true;
			}
		}
		if (request.error != null)
		{
			return request.error.Contains("404");
		}
		return false;
	}

	private void Unpack(string bundleId)
	{
		try
		{
			string zipPath = getZipPath(bundleId);
			if (!File.Exists(zipPath))
			{
				logger.LogError("No download found: " + zipPath);
				return;
			}
			logger.Log("Verifying download...");
			if (!verifyDownload(zipPath))
			{
				logger.LogError("Download failed integrity check. Deleting...");
				Directory.Delete(getDataPath(bundleId), recursive: true);
				return;
			}
			logger.Log("Download verified.");
			logger.Log("Unpacking");
			DeleteIfExists(getUnpackPath(bundleId));
			Directory.CreateDirectory(getUnpackPath(bundleId));
			using (FileStream stream = new FileStream(getZipPath(bundleId), FileMode.Open))
			{
				ZipUtils.decompress(stream, getUnpackPath(bundleId));
			}
			logger.Log("Unpack complete");
			DeleteIfExists(getContentPath(bundleId));
			Directory.Move(getUnpackPath(bundleId), getContentPath(bundleId));
			File.Delete(getZipPath(bundleId));
		}
		catch (IOException ex)
		{
			logger.LogError(ex.Message);
			onDownloadFailedPermanently(bundleId, ex.Message);
		}
		catch (Exception ex2)
		{
			logger.LogError(ex2.Message);
			logger.LogError(ex2.StackTrace);
			onDownloadFailedPermanently(bundleId, ex2.Message);
		}
		finally
		{
			UNPACK_FINISHED = true;
		}
	}

	private void DeleteIfExists(string folder)
	{
		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, recursive: true);
		}
	}

	private void onDownloadFailedPermanently(string bundleId, string error)
	{
		util.RunOnMainThread(delegate
		{
			removeDownloadFromQueues(bundleId);
			deleteContent(bundleId);
			if (this.onDownloadFailedEvent != null)
			{
				try
				{
					this.onDownloadFailedEvent(bundleId, error);
				}
				catch (ArgumentException)
				{
					this.onDownloadFailedEvent(null, error);
				}
			}
		});
	}

	private void removeDownloadFromQueues(string bundleId)
	{
		scheduledDownloads.Remove(bundleId);
		serialiseDownloads();
	}

	private bool verifyDownload(string filepath)
	{
		try
		{
			using ZipFile zipFile = new ZipFile(filepath);
			return zipFile.TestArchive(testData: true);
		}
		catch (Exception)
		{
			return false;
		}
	}

	private void DownloadFlusher()
	{
		while (true)
		{
			DATA_READY.WaitOne();
			fileStream.Write(BUFFER, 0, bytesReceived);
			DATA_FLUSHED = true;
		}
	}

	private byte[] decodeBase64String(string s)
	{
		return Convert.FromBase64String(s);
	}

	private FileStream openDownload(string bundleId)
	{
		return new FileStream(getPartialPath(bundleId), FileMode.OpenOrCreate);
	}

	public string getContentPath(string bundleId)
	{
		return Path.Combine(getDataPath(bundleId), "content");
	}

	private string getUnpackPath(string bundleId)
	{
		return Path.Combine(getDataPath(bundleId), "unpack");
	}

	private string getZipPath(string bundleId)
	{
		return Path.Combine(getDataPath(bundleId), "download.zip");
	}

	private string getPartialPath(string bundleId)
	{
		return Path.Combine(getDataPath(bundleId), "download.partial");
	}

	private void saveVersion(string bundleId, string version)
	{
		Util.WriteAllText(getVersionPath(bundleId), version);
	}

	private string getVersionToDownload(string bundleId)
	{
		string versionPath = getVersionPath(bundleId);
		if (File.Exists(versionPath))
		{
			string text = Util.ReadAllText(versionPath);
			if (long.TryParse(text, out var _))
			{
				return text;
			}
		}
		return "*";
	}

	private void saveReceipt(string bundleId, string receipt)
	{
		File.WriteAllText(getReceiptPath(bundleId), receipt);
	}

	private string getReceipt(string bundleId)
	{
		return File.ReadAllText(getReceiptPath(bundleId));
	}

	private string getReceiptPath(string bundleId)
	{
		return Path.Combine(getDataPath(bundleId), "receipt");
	}

	private string getVersionPath(string bundleId)
	{
		return Path.Combine(getDataPath(bundleId), "download.version");
	}

	private string getRootContentPath()
	{
		return Path.Combine(persistentDataPath, "unibill-content");
	}

	public string getDataPath(string bundleId)
	{
		return Path.Combine(getRootContentPath(), bundleId);
	}

	public bool isDownloaded(string bundleId)
	{
		return Directory.Exists(getContentPath(bundleId));
	}

	private void createDataPathIfNecessary(string bundleId)
	{
		Directory.CreateDirectory(getDataPath(bundleId));
	}

	public void deleteContent(string bundleId)
	{
		if (isDownloadScheduled(bundleId))
		{
			logger.LogError("Bundle id {0} is still downloading", bundleId);
		}
		else if (!Directory.Exists(getDataPath(bundleId)))
		{
			logger.LogError("Bundle id {0} is not downloaded", bundleId);
		}
		else
		{
			Directory.Delete(getDataPath(bundleId), recursive: true);
		}
	}

	private object getRandomSleep()
	{
		int num = 30 + rand.Next(30);
		logger.Log("Backing off for {0} seconds", num);
		return util.getWaitForSeconds(num);
	}
}
