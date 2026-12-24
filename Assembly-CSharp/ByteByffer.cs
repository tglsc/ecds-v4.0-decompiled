using System;

public class ByteByffer
{
	private byte[] buffer;

	public int pointer;

	public ByteByffer(byte[] buf)
	{
		buffer = buf;
	}

	public int readInt()
	{
		int result = BitConverter.ToInt32(buffer, pointer);
		pointer += 4;
		return result;
	}

	public float readFloat()
	{
		float result = BitConverter.ToSingle(buffer, pointer);
		pointer += 4;
		return result;
	}
}
