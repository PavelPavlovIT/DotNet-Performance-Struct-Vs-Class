namespace Struct_Vs_Class.Domain;

public sealed class GpsPointClass
{
	public double Lat { get; }
	public double Lon { get; }
	public decimal Altitude { get; }

	public GpsPointClass(double lat, double lon, decimal altitude)
	{
		Lat = lat;
		Lon = lon;
		Altitude = altitude;
	}
}
