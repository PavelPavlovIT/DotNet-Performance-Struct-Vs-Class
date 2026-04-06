// See https://aka.ms/new-console-template for more information
using BenchmarkDotNet.Running;
using Struct_Vs_Class.Application.Benchmarks;
using Struct_Vs_Class.Infrastructure.Benchmarking;

BenchmarkRunner.Run<GpsTelemetryBenchmarks>(new DebugConfig());
