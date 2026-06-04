<div align="center">

# 🗺️ ChatProMax · Live Map

### Chat en tiempo real con **mapa de presencia** en vivo

Cada persona conectada aparece como un **pin** en un mapa mundial.
Cuando alguien entra o sale, su pin aparece o desaparece **al instante para todos**.

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Blazor](https://img.shields.io/badge/Blazor-Server-5C2D91?logo=blazor&logoColor=white)](https://learn.microsoft.com/aspnet/core/blazor/)
[![Leaflet](https://img.shields.io/badge/Leaflet-1.9-199900?logo=leaflet&logoColor=white)](https://leafletjs.com/)
[![SignalR](https://img.shields.io/badge/SignalR-circuitos-0078D7)](https://learn.microsoft.com/aspnet/core/signalr/)
[![Licencia](https://img.shields.io/badge/licencia-MIT-blue)](#-licencia)

<img src="docs/preview.png" alt="ChatProMax Live Map en acción: chat en vivo y mapa con pines de presencia" width="820">

</div>

---

## ✨ Características

- 💬 **Chat en tiempo real** — mensajes que llegan al instante a todas las pestañas.
- 🌍 **Mapa de presencia en vivo** — cada usuario conectado es un pin en el mapa.
- 📍 **Ubicación real** — geolocalización del navegador (con permiso); si se niega, pin de respaldo.
- 🔄 **Aparece / desaparece solo** — al entrar o salir un usuario, su pin se actualiza para todos.
- 🪶 **Sin base de datos** — todo el estado vive en memoria (ideal para demos).
- 🧪 **Tests incluidos** — pruebas xUnit de la lógica de presencia.

## 🧱 Stack

| Pieza | Tecnología |
|-------|------------|
| Framework | **.NET 9** · **Blazor Server** (render `InteractiveServer`) |
| Tiempo real | **SignalR** — gratis, vía los circuitos de Blazor Server |
| Mapa | **Leaflet.js** + tiles de OpenStreetMap, vía **JS interop** |
| Estado | **En memoria** (singleton `PresenceService`), sin base de datos |

## 🚀 Cómo correr

> Requisitos: [SDK de .NET 9](https://dotnet.microsoft.com/download/dotnet/9.0) (el repo fija la versión con `global.json`).

```bash
git clone https://github.com/peopleworks/ChatProMaxMap.git
cd ChatProMaxMap
dotnet run
```

Abre la URL que muestra la consola (p. ej. `https://localhost:7xxx`) y entra con tu nombre.

> 💡 **Abre 2 o más pestañas** con nombres distintos para ver varios pines a la vez,
> apareciendo y desapareciendo en vivo. Acepta el permiso de ubicación para que tu
> pin caiga en tu zona real.

## 🧭 Cómo funciona (el flujo de un mensaje / un pin)

```
Usuario entra ─▶ PresenceService.Join() ─▶ dispara OnChange
                                                  │
        ┌─────────────────────────────────────────┴───────────────┐
        ▼                                                          ▼
  Chat.razor (cada circuito)                            Mapa.razor (cada circuito)
  InvokeAsync(StateHasChanged)                          chatMap.updatePins(snapshot)
        │                                                          │
        ▼                                                          ▼
  Lista de conectados y                                  Leaflet reconcilia pines
  mensajes se re-renderizan                              (agrega / mueve / elimina)
```

`PresenceService` (singleton, en memoria) es la **única fuente de verdad** y expone
un evento `OnChange` que actúa como **bus de difusión**: no hay un Hub de SignalR
propio, se reutilizan los circuitos de Blazor Server. Cuando alguien entra, sale o
escribe, todos los componentes suscritos se actualizan solos.

## 🗂️ Estructura

```
ChatProMaxMap/
├── Components/
│   ├── App.razor                 # Host: carga Leaflet (CDN) y map.js
│   └── Pages/
│       ├── Chat.razor            # UI de chat + mapa embebido + geolocalización
│       └── Mapa.razor            # Componente del mapa (Leaflet vía JS interop)
├── Services/
│   └── PresenceService.cs        # Singleton: usuarios, mensajes y evento OnChange
├── wwwroot/js/
│   └── map.js                    # init / updatePins / dispose / requestLocation
└── ChatProMaxMap.Tests/          # Pruebas xUnit de presencia
```

## 🧪 Tests

```bash
dotnet test
```

Cubren que al entrar un usuario **aparece su pin** (con coordenadas válidas) y al
salir **desaparece**, notificando el cambio.

## 📝 Notas y limitaciones

- 🔒 La geolocalización del navegador funciona en `http://localhost` (contexto seguro).
  Si se sirve por **IP de LAN**, el navegador exige **HTTPS** para dar ubicación.
- 🧠 El estado es **en memoria**: se reinicia con la app (sin persistencia, por diseño).
- 🎯 Precisión: en escritorio la ubicación suele venir por WiFi/IP (ciudad/zona), no GPS.
- 🚢 Esta demo está pensada para `dotnet run`. Para producción conviene revisar la
  configuración de compresión de *static assets*.

## 🗺️ Roadmap

- [ ] Persistencia opcional (historial de mensajes).
- [ ] Avatares / colores por usuario en los pines.
- [ ] Salas / canales.
- [ ] Despliegue con HTTPS para ubicación fuera de `localhost`.

## 📄 Licencia

MIT — usa, modifica y comparte libremente.

---

<div align="center">
Hecho con ❤️ y .NET · <strong>PeopleWorks</strong>
</div>
