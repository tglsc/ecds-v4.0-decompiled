public class DistanceFormatter : ProgressFormatter
{
	public override string Format(float progress, float target)
	{
		string text = Converter.MetersToCurrentUnits(progress, includeUnits: false);
		string text2 = Converter.MetersToCurrentUnits(target, includeUnits: false);
		return text + " / " + text2 + " " + Converter.GetDistanceUnit();
	}
}
