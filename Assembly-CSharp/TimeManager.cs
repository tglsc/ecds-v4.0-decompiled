using System;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
	private const float TIME_FOR_TRY_AGAIN = 3f;

	private string[] servers = new string[4] { "pool.ntp.org", "time.windows.com", "ntp-nist.ldsbc.edu", "nist.netservicesgroup.com" };

	private float timeWhenTimeUpdated = -1f;

	private DateTime? timeFromInternet;

	private void OnEnable()
	{
		InvokeRepeating("UpdateTimeFromInternet", 0f, 3f);
	}

	private void OnDisable()
	{
		timeFromInternet = null;
		timeWhenTimeUpdated = -1f;
		CancelInvoke("UpdateTimeFromInternet");
	}

	public bool HasTimeFromInternet()
	{
		DateTime? dateTime = timeFromInternet;
		return dateTime.HasValue;
	}

	public DateTime GetTimeFromInternet()
	{
		DateTime result = DateTime.MinValue;
		DateTime? dateTime = timeFromInternet;
		if (dateTime.HasValue)
		{
			DateTime? dateTime2 = timeFromInternet;
			result = dateTime2.Value.AddSeconds(Time.realtimeSinceStartup - timeWhenTimeUpdated);
		}
		else
		{
			Debug.LogError("Se esta intentando usar la hora de internet cuando no se ha podido obtener. Usar HasTimeFromInternet antes de llamar a este metodo");
		}
		return result;
	}

	public DateTime GetTimeFromInternetPlusLocalTimenZone()
	{
		return GetTimeFromInternet().AddHours(DateTime.Now.Subtract(DateTime.UtcNow).Hours);
	}

	private void UpdateTimeFromInternet()
	{
		for (int i = 0; i != servers.Length; i++)
		{
			timeFromInternet = GetNetworkTime(servers[i]);
			DateTime? dateTime = timeFromInternet;
			if (dateTime.HasValue)
			{
				CancelInvoke("UpdateTimeFromInternet");
				timeWhenTimeUpdated = Time.realtimeSinceStartup;
				if (Debug.isDebugBuild)
				{
					MonoBehaviour.print(string.Concat("Son las ", GetTimeFromInternet(), " UTC desde ", servers[i]));
				}
				break;
			}
		}
	}

	private static DateTime? GetNetworkTime(string ntpServer)
	{
		try
		{
			byte[] array = new byte[48];
			array[0] = 27;
			IPAddress[] addressList = Dns.GetHostEntry(ntpServer).AddressList;
			IPEndPoint remoteEP = new IPEndPoint(addressList[0], 123);
			Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
			socket.Connect(remoteEP);
			socket.Send(array);
			socket.Receive(array);
			socket.Close();
			ulong num = ((ulong)array[40] << 24) | ((ulong)array[41] << 16) | ((ulong)array[42] << 8) | array[43];
			ulong num2 = ((ulong)array[44] << 24) | ((ulong)array[45] << 16) | ((ulong)array[46] << 8) | array[47];
			ulong num3 = num * 1000 + num2 * 1000 / 4294967296L;
			return new DateTime(1900, 1, 1).AddMilliseconds((long)num3);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
			return null;
		}
	}

	private void TestServers()
	{
		for (int i = 0; i != servers.Length; i++)
		{
			string text = servers[i];
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			MonoBehaviour.print(GetNetworkTime(text).ToString());
			MonoBehaviour.print(text + ": " + (Time.realtimeSinceStartup - realtimeSinceStartup));
		}
	}
}
