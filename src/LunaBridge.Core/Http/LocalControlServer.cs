using System.Net;
using System.Net.Sockets;

namespace LunaBridge.Core.Http;

/// <summary>
/// The local HTTP endpoint: a few <c>POST</c>s and one <c>GET</c> on 127.0.0.1, so a Stream Deck,
/// Companion, a foot switch or a plain curl can drive the studio.
/// </summary>
/// <remarks>
/// Bound to the loopback address only, never to <c>+</c> or <c>*</c>. That is not a detail: a
/// wildcard prefix on Windows needs an admin-granted URL reservation and would let anything on the
/// network start recordings. Loopback needs no reservation and cannot be reached from outside.
/// The remote address is checked again per request, so a future prefix change cannot silently open
/// the endpoint.
///
/// The server itself knows nothing about cameras — it parses the path, asks the handler, writes the
/// answer. Everything else (which preset, which camera, what the status says) lives with the caller.
/// </remarks>
public sealed class LocalControlServer : IDisposable
{
    /// <summary>
    /// Port used when the operator switches the endpoint on. High and unusual on purpose: it sits
    /// above the range other tools grab, and 17823 is not a port any common service expects.
    /// </summary>
    public const int DefaultPort = 17823;

    private readonly Func<LocalControlRequest, Task<LocalControlReply>> _handler;
    private readonly Action<string>? _log;

    private HttpListener? _listener;
    private CancellationTokenSource? _cts;
    private Task? _loop;

    /// <param name="port">TCP port on the loopback address.</param>
    /// <param name="handler">Answers one parsed request; may be called from any thread, several at once.</param>
    /// <param name="log">Optional one-line sink for the UI log (never throws into the loop).</param>
    public LocalControlServer(int port, Func<LocalControlRequest, Task<LocalControlReply>> handler,
                              Action<string>? log = null)
    {
        if (port is < 1 or > 65535) throw new ArgumentOutOfRangeException(nameof(port), port, "port must be 1..65535");
        _handler = handler ?? throw new ArgumentNullException(nameof(handler));
        _log = log;
        Port = port;
    }

    /// <summary>Port this server listens on.</summary>
    public int Port { get; }

    /// <summary>True between a successful <see cref="TryStart"/> and <see cref="Stop"/>.</summary>
    public bool Running => _loop is not null;

    /// <summary>
    /// Starts listening. Never throws: a taken port or a missing URL reservation is a normal
    /// outcome of switching the endpoint on, and the caller shows <paramref name="reason"/> in the
    /// settings dialog instead of crashing the app.
    /// </summary>
    public bool TryStart(out string reason)
    {
        if (Running)
        {
            reason = string.Empty;
            return true;
        }

        var prefix = $"http://127.0.0.1:{Port}/";

        // Erst pruefen, ob uns jemand zuvorgekommen ist. Zwei HttpListener auf demselben Prefix sind
        // unter Windows erlaubt - http.sys verteilt die Anfragen dann abwechselnd auf beide. Genau
        // das will hier niemand: der Stream Deck wuerde mal diese, mal jene Instanz treffen. Ein
        // exklusiver Bind auf denselben Port verraet den Besitzer.
        if (!IsPortFree(Port, out var taken))
        {
            reason = $"Der lokale Steuer-Endpoint kann nicht starten: Port {Port} ist belegt ({taken}). " +
                     "Entweder laeuft die Anwendung schon (dann dort den Endpoint nutzen) oder ein anderes " +
                     "Programm haelt den Port - in dem Fall in den Einstellungen eine andere Portnummer waehlen.";
            return false;
        }

        // Ein frischer Listener je Start: ein gescheiterter Startversuch laesst den alten in einem
        // Zustand zurueck, in dem der naechste Versuch nur noch "disposed object" meldet.
        var listener = new HttpListener();
        try
        {
            listener.Prefixes.Add(prefix);
            listener.Start();
        }
        catch (Exception ex) when (ex is HttpListenerException or SocketException or InvalidOperationException or ObjectDisposedException)
        {
            reason = $"Der lokale Steuer-Endpoint konnte nicht starten ({prefix}): {ex.Message}";
            try { listener.Close(); } catch { /* war nie offen */ }
            return false;
        }

        _listener = listener;
        _cts = new CancellationTokenSource();
        _loop = Task.Run(() => AcceptLoopAsync(listener, _cts.Token));
        reason = string.Empty;
        _log?.Invoke($"Steuer-Endpoint laeuft auf {prefix}");
        return true;
    }

    /// <summary>
    /// True when nothing else holds the loopback port. Retries briefly, because right after a stop
    /// the kernel may still be holding the port for a moment.
    /// </summary>
    private static bool IsPortFree(int port, out string reason)
    {
        var deadline = DateTime.UtcNow.AddSeconds(1);
        while (true)
        {
            try
            {
                var probe = new TcpListener(IPAddress.Loopback, port);
                probe.Start();
                probe.Stop();
                reason = string.Empty;
                return true;
            }
            catch (SocketException ex)
            {
                if (DateTime.UtcNow >= deadline)
                {
                    reason = ex.Message;
                    return false;
                }
                Thread.Sleep(50);
            }
        }
    }

    /// <summary>Stops listening. Safe to call when it never started.</summary>
    public void Stop()
    {
        var cts = _cts;
        var listener = _listener;
        _cts = null;
        _listener = null;
        _loop = null;

        try { cts?.Cancel(); } catch { /* already gone */ }

        try
        {
            if (listener?.IsListening == true) listener.Stop();
            listener?.Close();
        }
        catch (ObjectDisposedException) { /* shutdown race, nothing to do */ }
        finally
        {
            cts?.Dispose();
        }
    }

    private async Task AcceptLoopAsync(HttpListener listener, CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            HttpListenerContext context;
            try
            {
                context = await listener.GetContextAsync().ConfigureAwait(false);
            }
            catch (Exception) when (token.IsCancellationRequested || !listener.IsListening)
            {
                return;   // Stop() aborted the pending accept - the normal way out
            }
            catch (Exception ex)
            {
                _log?.Invoke($"Steuer-Endpoint: {ex.Message}");
                continue;
            }

            // One request per task: a slow handler must not block the next Stream Deck press.
            _ = Task.Run(() => HandleAsync(context), CancellationToken.None);
        }
    }

    private async Task HandleAsync(HttpListenerContext context)
    {
        LocalControlReply reply;
        try
        {
            var request = context.Request;

            if (!IsLoopback(request.RemoteEndPoint))
            {
                reply = LocalControlReply.Error(403, "only loopback clients are allowed");
            }
            else
            {
                var parsed = LocalControlRoutes.Parse(request.HttpMethod, request.Url?.AbsolutePath);
                reply = parsed.Action switch
                {
                    LocalControlAction.NotFound => LocalControlReply.Error(404, $"unknown endpoint {request.Url?.AbsolutePath}"),
                    LocalControlAction.MethodNotAllowed => LocalControlReply.Error(405, $"{request.HttpMethod} is not allowed here"),
                    LocalControlAction.BadSlot => LocalControlReply.Error(400, "preset slot must be 1..6"),
                    _ => await _handler(parsed).ConfigureAwait(false),
                };
            }
        }
        catch (Exception ex)
        {
            reply = LocalControlReply.Error(500, ex.Message);
        }

        try
        {
            var body = System.Text.Encoding.UTF8.GetBytes(reply.Body);
            var response = context.Response;
            response.StatusCode = reply.StatusCode;
            response.ContentType = LocalControlReply.JsonContentType;
            response.ContentLength64 = body.Length;
            response.Headers["Cache-Control"] = "no-store";
            await response.OutputStream.WriteAsync(body).ConfigureAwait(false);
            response.Close();
        }
        catch (Exception ex)
        {
            _log?.Invoke($"Steuer-Endpoint: Antwort nicht zugestellt ({ex.Message})");
        }
    }

    private static bool IsLoopback(IPEndPoint? endpoint)
        => endpoint is not null && IPAddress.IsLoopback(endpoint.Address);

    public void Dispose() => Stop();
}
