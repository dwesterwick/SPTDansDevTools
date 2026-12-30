using Comfort.Common;
using DansDevTools.Configuration.Internal;
using DansDevTools.Helpers;
using SPTushonka.Common.Http;
using System;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Threading.Tasks;
using WebSocketSharp;

namespace DansDevTools.Utils;

internal class ConfigWebSocketUtil : IDisposable
{
    private const int RECONNECT_DELAY_MS = 10_000;

    private readonly string HookUrl = SharedRouterHelpers.GetRoutePath("config-updates");
    private WebSocket _webSocket = null!;

    private bool _closing = false;
    private bool _reconnecting = false;

    public ConfigWebSocketUtil()
    {
        Init();
    }

    private void Init()
    {
        var host = new Uri(RequestHandler.Host);
        var socketUri = new UriBuilder(host)
        {
            Scheme = host.Scheme == Uri.UriSchemeHttps ? "wss" : "ws",
            Port = host.IsDefaultPort ? -1 : host.Port,
            Path = HookUrl,
            Query = string.Empty,
            Fragment = string.Empty
        };

        _webSocket = new WebSocket(socketUri.Uri.ToString())
        {
            EmitOnPing = true
        };

        _webSocket.OnMessage += HandleMessage;
        _webSocket.OnError += OnError;
        _webSocket.OnOpen += OnOpen;
        _webSocket.OnClose += OnClose;
    }

    private void UpdateClientConfig()
    {
        Singleton<LoggingUtil>.Instance.LogInfo("Received config update notification");
        Singleton<ConfigUtil>.Instance.ReloadConfig();
    }

    private void OnOpen(Il2CppSystem.Object source, Il2CppSystem.EventArgs args)
    {
        Singleton<LoggingUtil>.Instance.LogInfo("Config update websocket connected.");
    }

    private void OnClose(Il2CppSystem.Object source, Il2CppSystem.EventArgs args)
    {
        if (!_closing && !_reconnecting)
        {
            _ = ReconnectAsync();
        }
    }

    private void OnError(Il2CppSystem.Object source, WebSocketSharp.ErrorEventArgs args)
    {
        Singleton<LoggingUtil>.Instance.LogWarning($"Config update websocket error: {args.Message}");
    }

    public void Connect()
    {
        try
        {
            _webSocket.ConnectAsync();
        }
        catch (Exception exception)
        {
            Singleton<LoggingUtil>.Instance.LogWarning($"Could not connect config update websocket: {exception.Message}");
            _ = ReconnectAsync();
        }
    }

    public void Dispose()
    {
        _closing = true;

        try
        {
            _webSocket.Close();
        }
        catch (Exception exception)
        {
            Singleton<LoggingUtil>.Instance.LogDebug($"Error closing config update websocket: {exception.Message}");
        }
    }

    private void HandleMessage(object? sender, MessageEventArgs args)
    {
        if (args.IsPing || string.IsNullOrWhiteSpace(args.Data))
        {
            return;
        }

        try
        {
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(ConfigUpdateNotification));
            using (MemoryStream stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(args.Data)))
            {
                if (!(serializer.ReadObject(stream) is ConfigUpdateNotification notification))
                {
                    return;
                }

                if (notification.ShouldUpdateClientConfig)
                {
                    UpdateClientConfig();
                }
            }
        }
        catch (Exception exception)
        {
            Singleton<LoggingUtil>.Instance.LogWarning($"Could not read config update websocket message: {exception.Message}");
        }
    }

    private async Task ReconnectAsync()
    {
        if (_closing || _reconnecting)
        {
            return;
        }

        _reconnecting = true;

        try
        {
            while (!_closing && _webSocket.ReadyState != WebSocketState.Open)
            {
                TryReconnect();
                await Task.Delay(RECONNECT_DELAY_MS);
            }
        }
        finally
        {
            _reconnecting = false;
        }
    }

    private void TryReconnect()
    {
        if (_closing)
        {
            return;
        }

        if (_webSocket.ReadyState == WebSocketState.Connecting)
        {
            return;
        }

        try
        {
            _webSocket.Connect();
        }
        catch (Exception exception)
        {
            Singleton<LoggingUtil>.Instance.LogDebug($"Config update websocket reconnect failed: {exception.Message}");
        }
    }
}
