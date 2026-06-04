---
name: componente-blazor
description: Crea un componente Blazor nuevo siguiendo las convenciones de ChatProMax Live Map. Úsalo cuando pidan "crea un componente", "nueva página" o "nuevo componente Razor".
---

# Crear componente Blazor

Cuando crees un componente Razor para este proyecto:

1. Páginas en `Components/Pages/` con `@page`; componentes reutilizables en `Components/`.
2. Usa `@rendermode InteractiveServer` si el componente necesita interactividad.
3. UI y textos visibles **en español**; nombres de clases, métodos y variables **en inglés**.
4. Inyecta servicios con `@inject`; **nunca** instancies con `new`.
5. Si maneja estado compartido, úsalo vía `PresenceService` (singleton), no estado estático.
6. Si el componente se suscribe a un evento (`PresenceService.OnChange`), **desuscríbete**
   en `Dispose` e implementa `IDisposable`. (Evita fugas y pines fantasma.)
7. Pon un comentario `@* ... *@` arriba explicando el propósito del componente.
8. Si la tarea toca más de un archivo, **propón el plan antes de escribir** código.
