Resumen de entrega
==================

Breve descripción:

- Proyecto: Aplicación Blazor Server que consume una API REST para listar documentos.
- Qué funciona: listado de documentos, búsqueda por código/descripcion en tiempo real, recarga, manejo de errores HTTP y logging.
- Cambios realizados en esta entrega:
  - Se corrigió el problema de binding en `Documentos.razor` (restaurado `@bind` con `oninput` para búsqueda en tiempo real).
  - Se cambió el script de arranque a `blazor.server.js` en `App.razor` para habilitar eventos del servidor.
  - Se eliminaron los archivos temporales/ejemplo añadidos anteriormente (`appsettings.example.json`) y se restauró `.gitignore` a su estado previo.
  - Se actualizó `README.md` con una nota que indica que `appsettings.json` no fue ocultado automáticamente.
  - Se resolvieron errores de compilación bloqueados por procesos en ejecución (detención de procesos `blazorapp` antes de compilar).

Cómo probarlo localmente:

1. Ejecutar en la carpeta del proyecto:

```powershell
dotnet run
```

2. Abrir la URL indicada por la consola (ej. http://localhost:5001) y navegar a la página Documentos.
3. Usar el buscador para filtrar por código o descripción; la tabla se actualiza al teclear.

Notas importantes:

- `appsettings.json` puede contener el token de API; no lo oculté automáticamente para no cambiar tu entorno. Si quieres, lo oculto en `.gitignore` y creo `appsettings.example.json` con placeholders.
- Este repositorio fue inicializado y los cambios fueron commitados localmente. Si quieres, añado un remoto y hago push.
