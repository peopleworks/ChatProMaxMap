# ChatProMax · Live Map

Chat en tiempo real con **mapa de presencia**: cada usuario conectado aparece como
un pin en un mapa mundial, en vivo. Cuando alguien se conecta o se desconecta, su
pin aparece o desaparece para todos.

## Stack
- .NET 9, **Blazor Server** (render mode `InteractiveServer`)
- **SignalR** (presencia vía los circuitos de Blazor Server — gratis)
- **Leaflet.js** para el mapa, vía JS interop
- Estado **en memoria** (sin base de datos en esta demo)

## Arquitectura
- `Components/Pages/Chat.razor` — UI de chat + mapa
- `Components/Pages/Mapa.razor` — componente del mapa (Leaflet)
- `Services/PresenceService.cs` — **singleton**: rastrea usuarios conectados
  (`Id`, `Nombre`, `Lat`, `Lng`) y expone un evento `OnChange`
- `wwwroot/js/map.js` — init de Leaflet + `addPin` / `removePin` / `updatePins`
- El broadcast de mensajes y presencia se hace por el evento de `PresenceService`

## Convenciones
- C# `nullable` habilitado; **nunca** usar `#pragma warning disable`
- UI y textos visibles **en español**; identificadores y código **en inglés**
- Servicios siempre por inyección de dependencias (`@inject`), nunca `new`
- Estado compartido SIEMPRE vía `PresenceService` (singleton), nunca estático
- Sin secretos en el repo → User Secrets

## Cómo correr
- `dotnet run` y abrir `https://localhost:xxxx`
- Abrir 2+ pestañas para ver varios pines en el mapa

## Lo que Claude NO debe hacer
- No agregar base de datos ni autenticación en esta demo
- No instalar paquetes nuevos sin proponerlo primero en **Plan Mode**
- No tocar más de un archivo sin enseñarme el plan antes
