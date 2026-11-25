using OpenHarbor;
using OpenHarbor.Options;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();

var fileLogPath = builder.Configuration["Logging:File:Path"];
var fileLoggerConfiguration = new LoggerConfiguration().MinimumLevel.Information();

if (!string.IsNullOrWhiteSpace(fileLogPath))
{
	var fileLogDirectory = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, fileLogPath));
	var fileLogName = Path.Combine(fileLogDirectory, "openharbor-.log");
	var retainedFileCountLimit = builder.Configuration.GetValue<int?>("Logging:File:RetainedFileCountLimit") ?? 10;
	var fileSizeLimitBytes = builder.Configuration.GetValue<long?>("Logging:File:FileSizeLimitBytes") ?? 10 * 1024 * 1024;

	fileLoggerConfiguration.WriteTo.File(
		fileLogName,
		restrictedToMinimumLevel: LogEventLevel.Information,
		rollingInterval: RollingInterval.Day,
		retainedFileCountLimit: retainedFileCountLimit,
		fileSizeLimitBytes: fileSizeLimitBytes,
		rollOnFileSizeLimit: true);
}

builder.Logging.AddSerilog(fileLoggerConfiguration.CreateLogger(), dispose: true);

var pluginOptions = builder.Configuration.GetSection(PluginServerOptions.SectionName).Get<PluginServerOptions>()
	?? new PluginServerOptions();
var maxRequestBodyBytes = pluginOptions.MaxUploadBytes + 1024 * 1024;

builder.WebHost.ConfigureKestrel(options =>
	options.Limits.MaxRequestBodySize = maxRequestBodyBytes);

var startup = new Startup(builder.Configuration, pluginOptions);

startup.ConfigureServices(builder.Services);

var app = builder.Build();

startup.Configure(app);

app.Run();
