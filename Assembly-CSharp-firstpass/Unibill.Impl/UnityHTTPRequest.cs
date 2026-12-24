using System.Collections.Generic;
using Uniject;
using UnityEngine;

namespace Unibill.Impl;

public class UnityHTTPRequest : IHTTPRequest
{
	private WWW w;

	public Dictionary<string, string> responseHeaders => w.responseHeaders;

	public byte[] bytes => w.bytes;

	public string contentString => w.text;

	public string error => w.error;

	public UnityHTTPRequest(WWW w)
	{
		this.w = w;
	}
}
