using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Jobs;

namespace Struct_Vs_Class.Infrastructure.Benchmarking;

public sealed class DebugConfig : ManualConfig
{
	public DebugConfig()
	{
		Options |= ConfigOptions.DisableOptimizationsValidator;
		AddLogger(ConsoleLogger.Default);
		AddExporter(MarkdownExporter.GitHub);
		AddExporter(HtmlExporter.Default);
		AddColumnProvider(DefaultColumnProviders.Instance);
		SummaryStyle = SummaryStyle.Default;
		AddJob(Job.Default.WithId("Default"));
	}
}
