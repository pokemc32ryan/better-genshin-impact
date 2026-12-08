using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using BetterGenshinImpact.Core.Config;
using BetterGenshinImpact.GameTask;
using BetterGenshinImpact.GameTask.Runtime;
using BetterGenshinImpact.Mac.Platform;
using BetterGenshinImpact.Service.Interface;
using Microsoft.Extensions.Logging;
using OpenCvSharp;
using Vanara.PInvoke;

namespace BetterGenshinImpact.Mac.Services;

/// <summary>
/// Central macOS engine coordinator connecting BetterGI's GameRuntimeService,
/// TaskTriggerDispatcher, TaskRunner, and MacHotkeyService to the Avalonia UI.
/// </summary>
public sealed class MacEngineService : IDisposable
{
    private readonly IConfigService _configService;
    private readonly GameRuntimeService _runtimeService;
    private readonly MacHotkeyService _hotkeyService;
    private readonly ILogger<MacEngineService> _logger;
    private CancellationTokenSource? _activeTaskCts;

    public MacEngineService(
        IConfigService configService,
        GameRuntimeService runtimeService,
        MacHotkeyService hotkeyService,
        ILogger<MacEngineService> logger)
    {
        _configService = configService;
        _runtimeService = runtimeService;
        _hotkeyService = hotkeyService;
        _logger = logger;
    }

    public AllConfig Config => _configService.Get();

    public bool IsAttached => _runtimeService.Current is not null;

    public GameRuntime? CurrentRuntime => _runtimeService.Current;

    public bool HasScreenCapturePermission => MacNative.bgi_mac_has_screen_capture_permission() != 0;

    public bool HasAccessibilityPermission => MacNative.bgi_mac_has_accessibility_permission() != 0;

    public bool IsHotkeyTapRunning => _hotkeyService.IsRunning;

    public event Action? StateChanged;

    public void RequestScreenCapturePermission()
    {
        MacNative.bgi_mac_request_screen_capture_permission();
        _logger.LogInformation("已请求 macOS 录屏权限，请在「系统设置 → 隐私与安全性 → 录屏与系统录音」中勾选本应用并重启。");
        StateChanged?.Invoke();
    }

    public void RequestAccessibilityPermission()
    {
        MacNative.bgi_mac_request_accessibility_permission();
        _logger.LogInformation("已请求 macOS 辅助功能权限，请在「系统设置 → 隐私与安全性 → 辅助功能」中勾选本应用。");
        StateChanged?.Invoke();
    }

    public List<BgiMacWindowInfo> ListAvailableWindows()
    {
        var buf = new BgiMacWindowInfo[64];
        int count = MacNative.bgi_mac_list_windows(buf, buf.Length);
        var result = new List<BgiMacWindowInfo>(count);
        for (int i = 0; i < count; i++)
        {
            result.Add(buf[i]);
        }
        return result;
    }

    public bool TryDetectPlayCoverGenshin(out BgiMacWindowInfo info)
    {
        return MacNative.bgi_mac_find_genshin_window(null, out info) != 0;
    }

    public List<string> DetectInstalledPlayCoverApps()
    {
        var list = new List<string>();
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string[] candidates =
        [
            Path.Combine(home, "Library/Containers/io.playcover.PlayCover/Applications/com.miHoYo.GenshinImpact.app"),
            Path.Combine(home, "Library/Containers/io.playcover.PlayCover/Applications/com.miHoYo.Yuanshen.app"),
        ];
        foreach (var c in candidates)
        {
            if (Directory.Exists(c)) list.Add(c);
        }
        return list;
    }

    public async Task<bool> StartOrAttachAsync(nint? specificWindowId = null, CancellationToken ct = default)
    {
        try
        {
            if (IsAttached)
            {
                _logger.LogInformation("当前已附着到游戏窗口。");
                return true;
            }

            if (specificWindowId is > 0 && App.GetService<IGameRuntimeProvider>() is MacRuntimeProvider macProvider)
            {
                var rt = macProvider.AttachTo(specificWindowId.Value);
                if (!_runtimeService.Start(rt))
                {
                    StateChanged?.Invoke();
                    return false;
                }
            }
            else
            {
                var rt = await _runtimeService.StartAsync(ct);
                if (rt is null)
                {
                    StateChanged?.Invoke();
                    return false;
                }
            }

            // Start global hotkey tap (F11 to stop running tasks)
            if (!_hotkeyService.IsRunning && HasAccessibilityPermission)
            {
                if (_hotkeyService.Start())
                {
                    _hotkeyService.Register(User32.VK.VK_F11, 0, StopCurrentTask);
                    _logger.LogInformation("macOS 全局热键已启用（按 F11 可随时停止当前任务）。");
                }
            }

            _logger.LogInformation("BetterGI 截屏与实时触发器已启动！");
            StateChanged?.Invoke();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "启动/附着 PlayCover 原神失败");
            StateChanged?.Invoke();
            return false;
        }
    }

    public async void StopAndDetach()
    {
        try
        {
            StopCurrentTask();
            await _runtimeService.StopAsync();
            _logger.LogInformation("已停止截屏并断开 PlayCover 原神连接。");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "停止截屏时发生错误");
        }
        finally
        {
            StateChanged?.Invoke();
        }
    }

    public Bitmap? CapturePreviewBitmap()
    {
        var rt = _runtimeService.Current;
        if (rt is null) return null;

        using var frame = rt.Capture.Capture();
        if (frame is null || frame.Frame.Empty()) return null;

        using var bgr = frame.Frame.Channels() == 4
            ? frame.Frame.CvtColor(ColorConversionCodes.BGRA2BGR)
            : frame.Frame.Clone();

        Cv2.ImEncode(".png", bgr, out var pngBytes);
        using var ms = new MemoryStream(pngBytes);
        return new Bitmap(ms);
    }

    public void RunSoloTaskAsync(string taskName, Func<GameRuntime, CancellationToken, Task> taskBody)
    {
        if (!IsAttached)
        {
            _logger.LogWarning("请先点击「启动」连接到 PlayCover 原神窗口，再运行任务：{Task}", taskName);
            return;
        }

        StopCurrentTask();
        _activeTaskCts = new CancellationTokenSource();
        var ct = _activeTaskCts.Token;

        _logger.LogInformation("开始执行独立任务：{Task}", taskName);
        _ = Task.Run(async () =>
        {
            try
            {
                await new TaskRunner().RunCurrentAsync(taskBody, waitForMainUi: false, requestToken: ct, taskName: taskName);
                _logger.LogInformation("任务执行完成：{Task}", taskName);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("任务已取消：{Task}", taskName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "任务执行失败：{Task}", taskName);
            }
            finally
            {
                StateChanged?.Invoke();
            }
        }, ct);

        StateChanged?.Invoke();
    }

    public void StopCurrentTask()
    {
        if (_activeTaskCts != null && !_activeTaskCts.IsCancellationRequested)
        {
            _activeTaskCts.Cancel();
            _logger.LogInformation("已发送停止信号给当前运行的任务。");
        }
        App.GetService<BetterGenshinImpact.Service.TaskStopService>()?.StopAll(default);
    }

    public void SaveConfig()
    {
        _configService.Save();
    }

    public void Dispose()
    {
        StopAndDetach();
        _hotkeyService.Dispose();
    }
}
