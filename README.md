# Adivina el número

Juego de adivinar un número con dos versiones: una interfaz web independiente y una aplicación de consola en C#.

## Versiones

- **HTML:** incluye siete dificultades, temas, música, seis idiomas y un leaderboard local de hasta cinco resultados por dificultad. Las preferencias y puntuaciones se guardan en el navegador; no se comparten entre dispositivos.
- **C#:** versión de consola con las siete dificultades. La dificultad Especial acepta decimales usando coma.

## Cómo jugar

### HTML

Abre `Untitled-1.html` en un navegador moderno.

### C#

Requiere el SDK de .NET 10. Desde la carpeta del proyecto, ejecuta:

```powershell
dotnet new console --name AdivinaElNumero
Copy-Item ".\6. Adivina el número .cs" ".\AdivinaElNumero\Program.cs"
Set-Location ".\AdivinaElNumero"
dotnet run
```

## Derechos de autor

Copyright (c) 2026 Juanito0406007. Todos los derechos reservados. Consulta [LICENSE](./LICENSE).
