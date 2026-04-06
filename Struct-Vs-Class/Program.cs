// See https://aka.ms/new-console-template for more information
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Reports;

BenchmarkRunner.Run<GpsTelemetryBenchmarks>(new DebugConfig()); // VS любит DEBUG, BDN — нет; мирим их через конфиг / VS loves DEBUG, BDN doesn't; we reconcile them via config / VS ama DEBUG, BDN no; los reconciliamos con una config

public sealed class DebugConfig : ManualConfig
{
	public DebugConfig()
	{
		// Разрешаем запуск в Debug — да, результаты для блога так себе, но хотя бы не падает / Allow Debug runs—blog results will be meh, but at least it runs / Permitimos Debug—para el blog es flojo, pero al menos corre
		Options |= ConfigOptions.DisableOptimizationsValidator;
		AddLogger(ConsoleLogger.Default); // Без логгера прогресса не видно: тишина — лучший друг зависания / Without a logger you see no progress: silence is the best friend of a hang / Sin logger no ves progreso: el silencio es amigo del cuelgue
		AddExporter(MarkdownExporter.GitHub); // Табличка в Markdown — чтобы блог не страдал / Markdown table so the blog doesn't suffer / Tabla Markdown para que el blog no sufra
		AddExporter(HtmlExporter.Default); // HTML отчёт — для тех, кто любит всё "красивенько" / HTML report for those who like it pretty / Reporte HTML para los que lo quieren bonito
		AddColumnProvider(DefaultColumnProviders.Instance); // Колонки нужны, иначе таблица — как диплом без печати / Need columns, otherwise the table is a diploma without a stamp / Sin columnas, la tabla es como un diploma sin sello
		SummaryStyle = SummaryStyle.Default; // Стиль дефолтный — не выделываемся / Default style—no showing off / Estilo por defecto—sin presumir
		AddJob(Job.Default.WithId("Default")); // Job дефолтный, а вот валидатор — в отпуск / Default job, but the validator is on vacation / Job por defecto, pero el validador está de vacaciones
	}
}

[MemoryDiagnoser] // Меряем аллокации — чтобы сказки про "у меня не аллоцирует" закончились / Measure allocations to stop "it doesn't allocate" fairy tales / Medimos asignaciones para terminar con los cuentos de "no asigna"
public class GpsTelemetryBenchmarks
{
	private const int N = 1_000_000; // Миллион точек — хватит, чтобы GC начал писать резюме / A million points—enough to make the GC update its CV / Un millón de puntos—suficiente para que el GC actualice su CV

	private GpsPointClass[] _classPoints = Array.Empty<GpsPointClass>();
	private GpsPointStruct[]? _structPoints;

	[GlobalSetup]
	public void Setup()
	{
		// Создаём массив ссылочных объектов — тут куча уже ставит чайник / Creating reference objects—heap is already boiling the kettle / Creamos objetos por referencia—el heap ya pone la tetera
		_classPoints = new GpsPointClass[N];
		for (var i = 0; i < N; i++) // Заполняем данные, потому что "пустота" бенчмарку не нравится / Fill the data; benchmarks hate emptiness / Rellenamos datos; los benchmarks odian el vacío
		{
			_classPoints[i] = new GpsPointClass(55.0 + i * 0.000001, 37.0 + i * 0.000001, (decimal)(100.0 + (i % 50))); // Прыгаем по ссылкам в куче, теряя такты CPU / Pointer chasing in heap, wasting CPU cycles / Saltando por referencias en el heap, perdiendo ciclos de CPU
		}

		// Создаём массив значимых типов — GC нервно курит в сторонке / Creating value-type array—GC nervously smokes aside / Creamos un array de tipos valor—el GC fuma nervioso al lado
		_structPoints = new GpsPointStruct[N];
		for (var i = 0; i < N; i++) // Пишем плотно и подряд, чтобы кэш был доволен / Write tightly and sequentially for cache friendliness / Escribimos compacto y seguido para que la caché sea feliz
		{
			_structPoints[i] = new GpsPointStruct(55.0 + i * 0.000001, 37.0 + i * 0.000001, (decimal)(100.0 + (i % 50))); // Данные рядом — CPU мурлычет / Data is adjacent—CPU purrs / Datos juntos—la CPU ronronea
		}
	}

	[Benchmark(Baseline = true)]
	public (double lat, double lon, decimal alt) Sum_Class_Read() // Читаем с объектов — куча любит драму / Reading from objects—heap loves drama / Leyendo de objetos—al heap le encanta el drama
	{
		double lat = 0;
		double lon = 0;
		decimal alt = 0;

		var points = _classPoints; // Локальная ссылка — чтобы JIT не устраивал балет / Local copy so JIT doesn't do ballet / Copia local para que el JIT no haga ballet
		for (var i = 0; i < points.Length; i++) // Линейный проход — единственное, что делает CPU без нытья / Linear scan—the only thing CPU does without whining / Recorrido lineal—lo único que la CPU hace sin llorar
		{
			var p = points[i]; // Достаём ссылку — и привет, разыменование / Grab reference—hello dereference / Cogemos referencia—hola desreferenciación
			lat += p.Lat;
			lon += p.Lon;
			alt += p.Altitude; // decimal: точность есть, скорость — как повезёт / decimal: accuracy yes, speed depends / decimal: precisión sí, velocidad… ya veremos
		}

		return (lat, lon, alt); // Возвращаем сумму — чтобы оптимизатор не «съел» смысл жизни / Return result so optimizer doesn't eat the meaning of life / Devolvemos el resultado para que el optimizador no se coma el sentido de la vida
	}

	[Benchmark]
	public (double lat, double lon, decimal alt) Sum_ReadonlyStruct_Read() // Читаем из массива struct — меньше драмы, больше кэша / Read from struct array—less drama, more cache / Leemos del array de struct—menos drama, más caché
	{
		double lat = 0;
		double lon = 0;
		decimal alt = 0;

		var points = _structPoints!; // Держим ссылку на массив — и идём ровно / Hold array ref and go straight / Mantenemos la referencia al array y vamos recto
		for (var i = 0; i < points.Length; i++) // Всё подряд — предсказуемо, как зарплата у джуна / Sequential access—predictable like a junior's salary / Acceso secuencial—predecible como el sueldo de un junior
		{
			ref readonly var p = ref points[i]; // ref readonly: не копируем struct — экономим на переноске мешков / ref readonly: avoid copying struct—save the hauling / ref readonly: evitamos copias—ahorramos cargar sacos
			lat += p.Lat;
			lon += p.Lon;
			alt += p.Altitude;
		}

		return (lat, lon, alt); // Итог без аллокаций — красота, хоть на обои / Result without allocations—wallpaper-worthy / Resultado sin asignaciones—para fondo de pantalla
	}
}

public sealed class GpsPointClass
{
	public double Lat { get; }
	public double Lon { get; }
	public decimal Altitude { get; }

	public GpsPointClass(double lat, double lon, decimal altitude) // Конструктор — билет в кучу и в очередь к GC / Constructor—ticket to heap and GC queue / Constructor—billete al heap y a la cola del GC
	{
		Lat = lat;
		Lon = lon;
		Altitude = altitude;
	}
}

public readonly struct GpsPointStruct
{
	public double Lat { get; }
	public double Lon { get; }
	public decimal Altitude { get; }

	public GpsPointStruct(double lat, double lon, decimal altitude) // readonly struct — меньше мутаций, меньше боли / readonly struct—less mutation, less pain / readonly struct—menos mutación, menos dolor
	{
		Lat = lat;
		Lon = lon;
		Altitude = altitude;
	}
}
