using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using DansDevTools.Configuration.Internal;
using DansDevTools.Helpers;
using DansDevTools.Utils;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Servers.Ws;

namespace DansDevTools.Server.Ws;

[Injectable(InjectionType.Singleton)]
public class WebSocketHandler : IWebSocketConnectionHandler
{
    private readonly string HookUrl = SharedRouterHelpers.GetRoutePath("config-updates");
    public string GetHookUrl() => HookUrl;

    private readonly string SocketId = $"{ModInfo.MODNAME} config updates";
    public string GetSocketId() => SocketId;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    private static readonly byte[] UpdateMessage = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new ConfigUpdateNotification(), JsonOptions));

    private readonly ConcurrentDictionary<WebSocket, byte> _connections = new();
    private readonly SemaphoreSlim _broadcastLock = new(1, 1);

    private LoggingUtil _logger;

    public WebSocketHandler(LoggingUtil logger)
    {
        _logger = logger;
    }

    public Task OnConnectionAsync(WebSocket ws, HttpContext context, string sessionIdContext)
    {
        _connections.TryAdd(ws, 0);
        return Task.CompletedTask;
    }

    public Task OnMessageAsync(byte[] rawData, WebSocketMessageType messageType, WebSocket ws, HttpContext context)
    {
        return Task.CompletedTask;
    }

    public Task OnCloseAsync(WebSocket ws, HttpContext context, string sessionIdContext)
    {
        _connections.TryRemove(ws, out _);
        return Task.CompletedTask;
    }

    public async Task BroadcastConfigUpdateAsync()
    {
        await _broadcastLock.WaitAsync();
        try
        {
            foreach (WebSocket socket in _connections.Keys)
            {
                await BroadcastConfigUpdateAsync(socket);
            }
        }
        finally
        {
            _broadcastLock.Release();
        }
    }

    private async Task BroadcastConfigUpdateAsync(WebSocket socket)
    {
        if (socket.State != WebSocketState.Open)
        {
            _connections.TryRemove(socket, out _);
            return;
        }

        try
        {
            await socket.SendAsync(new ArraySegment<byte>(UpdateMessage), WebSocketMessageType.Text, true, CancellationToken.None);
        }
        catch (WebSocketException exception)
        {
            _connections.TryRemove(socket, out _);
            _logger.Warning($"Failed to send config update notification: {exception.Message}");
        }
    }
}
