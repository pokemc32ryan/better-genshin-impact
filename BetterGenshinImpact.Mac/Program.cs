using System;
using System.IO;
using Avalonia;
using BetterGenshinImpact.Core.Config;
using BetterGenshinImpact.Core.Mask;
using BetterGenshinImpact.GameTask.Runtime;
using BetterGenshinImpact.Mac.Platform;
using BetterGenshinImpact.Mac.Services;
using BetterGenshinImpact.Service;
using BetterGenshinImpact.Service.Interface;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;

namespace BetterGenshinImpact.Mac;

public static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // Ensure working directory is the app bundle/output directory so BetterGI relative Asset/User paths resolve.
        Directory.SetCurrentDirectory(AppContext.BaseDirectory);

        var logDir = Path.Combine(AppContext.BaseDirectory, "log");
        Directory.CreateDirectory(logDir);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console()
            .WriteTo.File(Path.Combine(logDir, "better-genshin-impact-.log"), rollingInterval: RollingInterval.Day)
            .WriteTo.Sink(UiLogSink.Instance)
            .CreateLogger();

        try
        {
            var services = new ServiceCollection();
            services.AddLogging(b =>
            {
                b.ClearProviders();
                b.AddSerilog(Log.Logger, dispose: false);
            });

            // Core services required by BetterGI engine & GameRuntimeService
            var configService = new ConfigService();
            var allConfig = configService.Get();
            allConfig.HardwareAccelerationConfig ??= new();
            // macOS uses Apple Silicon ONNX Runtime (CPU / CoreML); disable Windows DirectML
            allConfig.HardwareAccelerationConfig.InferenceDevice =
                BetterGenshinImpact.Core.Recognition.ONNX.InferenceDeviceType.Cpu;
            allConfig.PluginConfig ??= new();

            services.AddSingleton<IConfigService>(configService);
            services.AddSingleton(configService);
            services.AddSingleton(allConfig);
            services.AddSingleton(BetterGenshinImpact.Service.Instance.InstanceBootstrap.Current);
            services.AddSingleton(BetterGenshinImpact.Service.OverlayMetricsService.Instance);
            services.AddSingleton(BetterGenshinImpact.Service.WindowsNotificationSuppressionService.Instance);
            services.AddSingleton(BetterGenshinImpact.GameTask.I18n.GameTextService.Instance);
            services.AddSingleton<BetterGenshinImpact.Service.TaskStopService>();
            services.AddSingleton<BetterGenshinImpact.GameTask.TaskTriggerDispatcher>();

            // ONNX Runtime & Pluggable OCR (PP-OCRv6) + Teleport Factory
            var inferenceStartupStatus = BetterGenshinImpact.Core.Recognition.ONNX.InferenceRuntimeService.PrepareStartup(
                allConfig.HardwareAccelerationConfig, isMainInstance: true);
            services.AddSingleton(inferenceStartupStatus);
            var onnxRuntimeLoader = new BetterGenshinImpact.Core.Recognition.ONNX.OnnxRuntimeLoader(
                allConfig.HardwareAccelerationConfig, AppContext.BaseDirectory);
            services.AddSingleton(onnxRuntimeLoader);
            services.AddSingleton<BetterGenshinImpact.Core.Recognition.ONNX.IOnnxRuntimeSelection>(onnxRuntimeLoader);
            services.AddSingleton<BetterGenshinImpact.Core.Recognition.ONNX.IInferenceDeviceDiscovery, BetterGenshinImpact.Core.Recognition.ONNX.InferenceDeviceDiscovery>();
            services.AddSingleton<BetterGenshinImpact.Core.Recognition.ONNX.IInferenceBenchmarkLeaseProvider>(sp =>
                new BetterGenshinImpact.Core.Recognition.ONNX.InferenceBenchmarkCoordinator(
                    BetterGenshinImpact.GameTask.Common.TaskControl.TaskSemaphore,
                    () => sp.GetRequiredService<BetterGenshinImpact.GameTask.TaskTriggerDispatcher>().PauseForInference()));
            services.AddSingleton<BetterGenshinImpact.Core.Recognition.ONNX.InferenceModelDiagnostics>();
            services.AddSingleton<BetterGenshinImpact.Core.Recognition.ONNX.IInferenceModelDiagnostics>(
                sp => sp.GetRequiredService<BetterGenshinImpact.Core.Recognition.ONNX.InferenceModelDiagnostics>());
            services.AddSingleton<BetterGenshinImpact.Core.Recognition.ONNX.InferenceRuntimeService>();
            services.AddSingleton<BetterGenshinImpact.Core.Recognition.ONNX.BgiOnnxFactory>();
            services.AddTransient(sp => sp.GetRequiredService<BetterGenshinImpact.Core.Recognition.ONNX.BgiOnnxFactory>().ForCurrentRuntime());

            var pluggables = new BetterGenshinImpact.Core.Plugins.Pluggables.PluggableRegistry(
                [typeof(App).Assembly], allConfig.PluginConfig);
            services.AddSingleton(pluggables);
            pluggables.RegisterProxies(services);
            services.AddSingleton<BetterGenshinImpact.Core.Recognition.OCR.OcrFactory>();

            services.AddSingleton<IMaskWindowDrawingBoard, NoOpMaskWindowDrawingBoard>();
            services.AddSingleton<IMaskWindowMapState, NoOpMaskWindowMapState>();
            services.AddSingleton<IMaskWindowHost, NoOpMaskWindowHost>();
            services.AddSingleton<IGameRuntimeProvider, MacRuntimeProvider>();
            services.AddSingleton<GameRuntimeService>();
            services.AddSingleton<MacHotkeyService>();
            services.AddSingleton<MacEngineService>();

            App.ServiceProvider = services.BuildServiceProvider();

            var logger = App.GetLogger<MacEngineService>();
            logger.LogInformation("BetterGI for macOS (PlayCover Edition) 启动中...");

            // Initialize ONNX Runtime (CPU) before any triggers or OCR run
            var inferenceRuntime = App.ServiceProvider.GetRequiredService<BetterGenshinImpact.Core.Recognition.ONNX.InferenceRuntimeService>();
            inferenceRuntime.InitializeAsync().GetAwaiter().GetResult();
            _ = BetterGenshinImpact.Core.Recognition.OCR.OcrFactory.Paddle;
            logger.LogInformation("ONNX 推理运行时与 PP-OCRv6 初始化完成（Apple Silicon CPU）。");

            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "BetterGI macOS 发生未处理异常");
            throw;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
