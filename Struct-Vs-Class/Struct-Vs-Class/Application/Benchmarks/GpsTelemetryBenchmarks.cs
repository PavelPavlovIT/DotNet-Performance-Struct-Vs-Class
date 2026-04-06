using BenchmarkDotNet.Attributes;
using Struct_Vs_Class.Domain;

namespace Struct_Vs_Class.Application.Benchmarks;

[MemoryDiagnoser]
public class GpsTelemetryBenchmarks
{
	private const int N = 1_000_000;

	private GpsPointClass[] _classPoints = Array.Empty<GpsPointClass>();
	private GpsPointStruct[]? _structPoints;

	[GlobalSetup]
	public void Setup()
	{
		_classPoints = new GpsPointClass[N];
		for (var i = 0; i < N; i++)
		{
			_classPoints[i] = new GpsPointClass(55.0 + i * 0.000001, 37.0 + i * 0.000001, (decimal)(100.0 + (i % 50)));
		}

		_structPoints = new GpsPointStruct[N];
		for (var i = 0; i < N; i++)
		{
			_structPoints[i] = new GpsPointStruct(55.0 + i * 0.000001, 37.0 + i * 0.000001, (decimal)(100.0 + (i % 50)));
		}
	}

	[Benchmark(Baseline = true)]
	public (double lat, double lon, decimal alt) Sum_Class_Read()
	{
		double lat = 0;
		double lon = 0;
		decimal alt = 0;

		var points = _classPoints;
		for (var i = 0; i < points.Length; i++)
		{
			var p = points[i];
			lat += p.Lat;
			lon += p.Lon;
			alt += p.Altitude;
		}

		return (lat, lon, alt);
	}

	[Benchmark]
	public (double lat, double lon, decimal alt) Sum_ReadonlyStruct_Read()
	{
		double lat = 0;
		double lon = 0;
		decimal alt = 0;

		var points = _structPoints!;
		for (var i = 0; i < points.Length; i++)
		{
			ref readonly var p = ref points[i];
			lat += p.Lat;
			lon += p.Lon;
			alt += p.Altitude;
		}

		return (lat, lon, alt);
	}
}
