public class NetwrokManager
{
	public static void send(BasePackage pack)
	{
		GameCenterMultiplayer.instance.SendDataToAll(pack.getBytes(), 0);
	}
}
