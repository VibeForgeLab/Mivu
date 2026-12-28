<h1 align="center"><img src="src/Assets/mivu-logo.png" width="56" alt=""><br>Mivu</h1>
<p align="center"><b>Pausas breves. Recuerdos duraderos.</b></p>
<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases"><img alt="Versiones" src="https://img.shields.io/github/v/release/VibeForgeLab/Mivu?color=8652ef"></a> <img alt="Windows x64" src="https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-3574d4"> <a href="https://github.com/VibeForgeLab/Mivu/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/VibeForgeLab/Mivu/total?color=47856d"></a></p>

[English](./README.md) · [Русский](./README.ru.md) · [Español](./README.es.md) · [简体中文](./README.zh.md) · [日本語](./README.ja.md) · **[Versiones](https://github.com/VibeForgeLab/Mivu/releases)**

[![Ver el vídeo · 30 s](docs/images/Watch.png)](https://github.com/VibeForgeLab/Mivu/releases/download/v1.5.0/Mivu.mp4)

<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe"><b>↓ Descargar para Windows</b></a>　·　<a href="https://github.com/VibeForgeLab/Mivu/releases/download/v1.5.0/Mivu.mp4">▶ Ver el vídeo · MP4</a>　·　<a href="https://github.com/VibeForgeLab/Mivu/releases">Versiones</a></p>

¿Pasas mucho tiempo frente al ordenador y te cuesta encontrar tiempo para estudiar? Mivu te ayuda a repasar con preguntas breves durante el día. Elige tus temas, ajusta la frecuencia y crea una rutina que encaje con tu trabajo o tus estudios.

## Descargar y ejecutar

**1. [Descargar para Windows · MivuSetup.exe](https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe)**

Ejecuta **MivuSetup.exe**. Incluye .NET y se instala para tu cuenta. Windows puede mostrar un aviso de SmartScreen porque el instalador no tiene certificado de editor.

Probado en Windows 11. Diseñado también para Windows 10 a partir de 1809, aún sin probar.

<details>
<summary>2. Otra opción · ZIP</summary>

Descarga y extrae [Mivu 1.5 ZIP](https://github.com/VibeForgeLab/Mivu/releases/download/v1.5.0/Mivu-1.5.zip) y ejecuta `Mivu.exe` dentro de la carpeta. Conserva los archivos juntos. Se requiere Windows 10/11 x64 y .NET Desktop Runtime 10 de [Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0).

</details>

## Tus temas, a tu ritmo

Importa tus propias listas TXT para aprender vocabulario, preparar exámenes, estudiar teoría de conducción o cualquier otro tema. Elige un estilo claro, oscuro, neón, bosque o cálido, ajusta el tamaño de la tarjeta y comprueba tus respuestas al instante junto a la barra de tareas.

![Mivu · Windows 11](docs/images/Desktop.png)

### Actualizaciones

Mivu consulta GitHub una vez al día. Pulsa **Sí** para descargar, verificar y reiniciar. Desactiva **Comprobar a diario** para hacerlo manualmente. Al actualizar la versión ZIP, Mivu se instala en tu perfil.

<details>
<summary>Mivu 1.5 · Actualizaciones</summary>

![Mivu](docs/images/Dark.png)

</details>

**En preparación** — un catálogo de temas dentro de la aplicación para descubrir y añadir preguntas.

## Importar preguntas

Pulsa **Importar TXT** y selecciona archivos UTF-8. Cada archivo se convierte en un tema. Consulta [example.txt](example.txt).

```text
1. ¿Qué planeta está más cerca del Sol?
A. Venus
B. Mercurio
C. Marte
Answer: B
```

Numera las preguntas desde 1, con 2–5 opciones A–E. Indica la respuesta correcta con `Answer: B`. El idioma de la interfaz no traduce las preguntas.

Al cerrar la ventana principal, Mivu sigue en la bandeja. Usa su menú para salir.

## Compilar

Instala el SDK de .NET 10 en Windows. Desde la raíz ejecuta `dotnet build src/RecallBell.csproj -c Release`. El ejecutable estará en `src/bin/Release/net10.0-windows/`.

## Licencia

[English](LICENSE) · [Русский](LICENSE.ru.md) · [Español](LICENSE.es.md) · [简体中文](LICENSE.zh.md) · [日本語](LICENSE.ja.md)
