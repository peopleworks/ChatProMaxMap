using System.Collections.Concurrent;

namespace ChatProMaxMap.Services;

/// <summary>
/// Un usuario conectado al chat. Lat/Lng quedan preparados para el mapa de
/// presencia (Parte II), aunque todavía no se usan.
/// </summary>
public sealed record ConnectedUser(string Id, string Nombre, double? Lat = null, double? Lng = null);

/// <summary>Un mensaje del chat.</summary>
public sealed record ChatMessage(string Id, string Nombre, string Texto, DateTimeOffset Timestamp);

/// <summary>
/// Estado compartido del chat, en memoria. Registrado como singleton: rastrea
/// los usuarios conectados y el historial reciente de mensajes, y notifica a la
/// UI mediante el evento <see cref="OnChange"/> en cada cambio.
/// </summary>
public sealed class PresenceService
{
    private const int MaxMensajes = 100;

    private readonly ConcurrentDictionary<string, ConnectedUser> _users = new();
    private readonly List<ChatMessage> _messages = new();
    private readonly Lock _messagesLock = new();

    /// <summary>Se dispara en cada cambio de presencia o mensaje nuevo.</summary>
    public event Action? OnChange;

    /// <summary>
    /// Registra un usuario con una ubicación aleatoria (su pin en el mapa) y
    /// devuelve su Id. Notifica el cambio.
    /// </summary>
    public ConnectedUser Join(string nombre)
    {
        // Coordenadas aleatorias dispersas por el mundo: lat -60..70, lng -170..170.
        var lat = Math.Round(Random.Shared.NextDouble() * 130 - 60, 4);
        var lng = Math.Round(Random.Shared.NextDouble() * 340 - 170, 4);

        var user = new ConnectedUser(
            Id: Guid.NewGuid().ToString("N"),
            Nombre: nombre,
            Lat: lat,
            Lng: lng);

        _users[user.Id] = user;
        NotifyChange();
        return user;
    }

    /// <summary>
    /// Actualiza la ubicación (pin) de un usuario, p. ej. con la geolocalización
    /// real del navegador. Notifica el cambio si el usuario existe.
    /// </summary>
    public void UpdateLocation(string id, double lat, double lng)
    {
        if (_users.TryGetValue(id, out var user))
        {
            _users[id] = user with { Lat = lat, Lng = lng };
            NotifyChange();
        }
    }

    /// <summary>Elimina un usuario por Id. Notifica el cambio si existía.</summary>
    public void Leave(string id)
    {
        if (_users.TryRemove(id, out _))
        {
            NotifyChange();
        }
    }

    /// <summary>Agrega un mensaje del usuario indicado. Notifica el cambio.</summary>
    public void SendMessage(string id, string texto)
    {
        if (string.IsNullOrWhiteSpace(texto) || !_users.TryGetValue(id, out var user))
        {
            return;
        }

        var message = new ChatMessage(
            Id: Guid.NewGuid().ToString("N"),
            Nombre: user.Nombre,
            Texto: texto.Trim(),
            Timestamp: DateTimeOffset.Now);

        lock (_messagesLock)
        {
            _messages.Add(message);
            if (_messages.Count > MaxMensajes)
            {
                _messages.RemoveAt(0);
            }
        }

        NotifyChange();
    }

    /// <summary>Copia inmutable de los usuarios conectados.</summary>
    public IReadOnlyList<ConnectedUser> Users => _users.Values.ToList();

    /// <summary>Copia inmutable del historial reciente de mensajes.</summary>
    public IReadOnlyList<ChatMessage> Messages
    {
        get
        {
            lock (_messagesLock)
            {
                return _messages.ToList();
            }
        }
    }

    private void NotifyChange() => OnChange?.Invoke();
}
