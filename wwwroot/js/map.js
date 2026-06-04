// Interop del mapa de presencia (Leaflet), como script CLÁSICO (global).
// Se carga con <script src> en App.razor, no como módulo ES: así el navegador
// lo ejecuta aunque el static-asset comprimido llegue sin Content-Type
// (la verificación estricta de MIME solo aplica a módulos).
// 'L' es el global de Leaflet (CDN). Mantiene un registro de instancias por
// elementId para reconciliar pines y evitar doble inicialización.
window.chatMap = (function () {
    const instances = new Map(); // elementId -> { map, markers: Map<userId, L.Marker> }

    function init(elementId) {
        if (instances.has(elementId)) {
            return; // ya inicializado
        }

        const el = document.getElementById(elementId);
        if (!el || typeof L === "undefined") {
            return; // el div aún no está, o Leaflet no cargó
        }

        const map = L.map(elementId, { worldCopyJump: true }).setView([20, 0], 2);
        L.tileLayer("https://tile.openstreetmap.org/{z}/{x}/{y}.png", {
            maxZoom: 19,
            attribution: "© OpenStreetMap contributors",
        }).addTo(map);

        instances.set(elementId, { map, markers: new Map() });

        // El contenedor puede haberse redimensionado tras el layout.
        setTimeout(() => map.invalidateSize(), 0);
    }

    // pins: Array<{ id, nombre, lat, lng }> — snapshot completo en cada llamada.
    function updatePins(elementId, pins) {
        const inst = instances.get(elementId);
        if (!inst) {
            return;
        }

        const { map, markers } = inst;
        const seen = new Set();

        for (const p of pins) {
            if (p == null || p.lat == null || p.lng == null) {
                continue; // defensa: ignora usuarios sin coordenadas
            }

            seen.add(p.id);
            const existing = markers.get(p.id);
            if (existing) {
                existing.setLatLng([p.lat, p.lng]);
                const tooltip = existing.getTooltip();
                if (tooltip) {
                    tooltip.setContent(p.nombre);
                }
            } else {
                const marker = L.marker([p.lat, p.lng]).addTo(map).bindTooltip(p.nombre);
                markers.set(p.id, marker);
            }
        }

        // Elimina los pines de usuarios que ya no están conectados.
        for (const [id, marker] of markers) {
            if (!seen.has(id)) {
                map.removeLayer(marker);
                markers.delete(id);
            }
        }
    }

    // Pide la geolocalización del navegador y la devuelve al servidor vía el
    // DotNetObjectReference (método [JSInvokable] UpdateLocation). Si el usuario
    // niega el permiso o no está disponible, no hace nada (queda el pin previo).
    function requestLocation(dotNetRef) {
        if (!("geolocation" in navigator)) {
            return;
        }

        navigator.geolocation.getCurrentPosition(
            (pos) => {
                dotNetRef.invokeMethodAsync("UpdateLocation", pos.coords.latitude, pos.coords.longitude);
            },
            () => { /* permiso denegado o error: se mantiene la ubicación actual */ },
            { enableHighAccuracy: false, timeout: 10000, maximumAge: 60000 }
        );
    }

    function dispose(elementId) {
        const inst = instances.get(elementId);
        if (!inst) {
            return;
        }

        inst.map.remove(); // desmonta el DOM y los handlers de Leaflet
        instances.delete(elementId);
    }

    return { init, updatePins, dispose, requestLocation };
})();
