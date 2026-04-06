namespace Struct_Vs_Class.Domain;

public readonly struct GpsPointStruct
{
	public double Lat { get; }
	public double Lon { get; }
	public decimal Altitude { get; }

	public GpsPointStruct(double lat, double lon, decimal altitude)
	{
		Lat = lat;
		Lon = lon;
		Altitude = altitude;
	}
}
