# maui-app-testing-net9.0

Aplicación .NET MAUI con configuración de pruebas unitarias usando xUnit para .NET 9.0.

## Descripción

Este proyecto es una aplicación .NET MAUI configurada para soportar pruebas unitarias. El proyecto principal incluye el framework `net9.0` además de las plataformas específicas (Android, iOS, MacCatalyst) para permitir la ejecución de pruebas unitarias.

## Estructura del Proyecto

- `maui.app/` - Proyecto principal de la aplicación MAUI
- `maui.app.test/` - Proyecto de pruebas unitarias con xUnit

## Configuración de Pruebas Unitarias

El proyecto está configurado según la [documentación oficial de Microsoft](https://learn.microsoft.com/en-us/dotnet/maui/deployment/unit-testing?view=net-maui-9.0) para pruebas unitarias en .NET MAUI:

- El proyecto MAUI incluye `net9.0` en `TargetFrameworks`
- El `OutputType` está condicionado para no generar ejecutable cuando el target framework es `net9.0`
- El proyecto de pruebas referencia al proyecto principal

## Ejecutar Pruebas

Para ejecutar las pruebas unitarias, usa el siguiente comando:

```bash
dotnet test
```

O desde Visual Studio/Rider usando el Test Explorer.

## Requisitos

- .NET 9.0 SDK
- .NET MAUI workload instalado

## Tecnologías

- .NET MAUI 9.0
- xUnit 2.9.2
- Microsoft.NET.Test.Sdk 17.12.0
