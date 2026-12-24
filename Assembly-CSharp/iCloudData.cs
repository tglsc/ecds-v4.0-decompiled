using System;
using System.Collections.Generic;
using UnityEngine;

public class iCloudData
{
	private string _key;

	private string _val;

	private bool _IsEmpty;

	public string key => _key;

	public string stringValue
	{
		get
		{
			if (_IsEmpty)
			{
				return null;
			}
			return _val;
		}
	}

	public float floatValue
	{
		get
		{
			if (_IsEmpty)
			{
				return 0f;
			}
			return Convert.ToSingle(_val);
		}
	}

	public byte[] bytesValue
	{
		get
		{
			if (_IsEmpty)
			{
				return null;
			}
			string[] array = _val.Split(","[0]);
			List<byte> list = new List<byte>();
			string[] array2 = array;
			foreach (string value in array2)
			{
				list.Add(Convert.ToByte(value));
			}
			return list.ToArray();
		}
	}

	public bool IsEmpty => _IsEmpty;

	public iCloudData(string k, string v)
	{
		_key = k;
		_val = v;
		if (_val.Equals("null"))
		{
			Debug.Log("empty set");
			_IsEmpty = true;
		}
	}
}
