# Blazor App

Aplicación Blazor Server para consultar documentos desde una API REST con autenticación Bearer Token.

## Descripción del proyecto

Esta aplicación consume una API REST para mostrar una lista de documentos en una tabla, permite buscar por código o descripción en tiempo real y ofrece una experiencia visual más limpia y profesional.

## Tecnologías usadas

- .NET 8
- ASP.NET Core Blazor Server
- Bootstrap
- HttpClient
- IConfiguration
- ILogger

## Estructura del proyecto

- Components: páginas Razor y componentes de UI.
- Services: lógica de acceso a la API.
- Models: modelos de datos.
- Program.cs: configuración del host y servicios.

## Cómo ejecutar el proyecto

1. Clona el repositorio.
2. Abre la carpeta del proyecto.
3. Ejecuta:

```bash
dotnet run
```

4. Abre la URL indicada por la consola.

## Configuración de la API

La configuración se encuentra en `appsettings.json`.

```json
{
  "ApiSettings": {
    "BaseUrl": "https://<su-api>/",
    "Endpoint": "DocumentosFillsCombos",
    "Token": "<su-token-de-API>"
  }
}
```

> Nota de seguridad: para producción, se recomienda no guardar el token directamente en `appsettings.json`. Use variables de entorno o `dotnet user-secrets` para proteger credenciales y secretos.

> Nota: en este repositorio `appsettings.json` no fue ocultado y por tanto puede contener el token de API. No realicé el cambio automático para no alterar tu entorno. Si prefieres, lo oculto en `.gitignore` y creo una versión de ejemplo (`appsettings.example.json`); dime y lo hago.

## Mejoras realizadas

- Mejoras visuales en la interfaz.
- Indicadores de total, activos e inactivos.
- Buscador en tiempo real por código y descripción.
- Botón de recarga.
- Manejo más robusto de errores HTTP, timeouts y respuestas vacías.
- Logging con ILogger.
- Mejor organización y preparación para entregar en GitHub.
