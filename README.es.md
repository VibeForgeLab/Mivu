<h1 align="center"><img src="src/Assets/mivu-logo.png" width="56" alt=""><br>Mivu</h1>
<p align="center"><b>Pausas breves. Recuerdos duraderos.</b></p>
<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe"><img alt="Descargar para Windows · Windows 10 / 11 x64" src="https://img.shields.io/badge/Windows-10%20%2F%2011%20x64-3574d4?style=for-the-badge" title="Descargar para Windows"></a></p>
<p align="center"><a href="https://boosty.to/vibeforgelab/single-payment/donation/852294/target?share=target_link"><strong>💜 Apoya a Mivu en Boosty</strong></a></p>

[English](./README.md) · [Русский](./README.ru.md) · [Español](./README.es.md) · [简体中文](./README.zh.md) · [日本語](./README.ja.md) · **[Versiones](https://github.com/VibeForgeLab/Mivu/releases)** · **[♡ Patrocinadores](./SPONSORS.es.md)**

https://github.com/user-attachments/assets/2e4b3b6c-5e4a-4cc9-b20c-1b456282e37d

<p align="center"><a href="https://github.com/VibeForgeLab/Mivu/releases/download/v1.5.0/Mivu.mp4">Descargar vídeo · MP4</a></p>

¿Pasas mucho tiempo frente al ordenador y te cuesta encontrar tiempo para estudiar? Mivu te ayuda a repasar con preguntas breves durante el día. Elige tus temas, ajusta la frecuencia y crea una rutina que encaje con tu trabajo o tus estudios.

## Novedades de Mivu 1.8.0

- Elige la carpeta de instalación. En Ajustes → Acerca de Mivu verás la versión, VibeForgeLab y el enlace a GitHub. Si ya tienes la versión 1.8.0, ejecuta el nuevo instalador manualmente.
- Mivu recorre todas las preguntas activas sin repetir y guarda el progreso al cerrar. Los errores y las omisiones vuelven antes. Los aciertos seguidos espacian el repaso.
- Compara o suma temas en gráficos de hoy, 7 y 30 días con tarjetas mostradas, respuestas, precisión y errores. Omitir no cuenta como error.
- Inicio opcional con Windows, horario local incluso de noche y práctica manual a cualquier hora. Elige el idioma de las pistas visuales y encuentra categorías por color.

![Mivu 1.8.0](docs/images/Mivu18.png)

<details>
<summary>Versiones anteriores</summary>

## Novedades de Mivu 1.7

- Los temas están en la barra lateral y las respuestas aparecen juntas. Para eliminar un tema, pulsa **⋯** junto al nombre y confirma sin desplazarte hasta el final.
- Los seis temas visuales también se aplican a las preguntas emergentes. Ajustes reúne idioma, sonido, cierre automático, tamaño y actualizaciones.
- Cada conjunto del catálogo sin conexión incluye una descripción o ejemplo en los ocho idiomas. Renovamos iconos, menús, interruptores y barras de desplazamiento. El acceso directo tiene un icono propio.

**Lavender · Midnight · Mint · Orchid · Terracotta · Forest**

![Mivu 1.7](docs/images/Mivu17.png)


### Novedades de Mivu 1.6

**100 temas · 260 conjuntos · 32 112 ejercicios por idioma de interfaz.** Busca y filtra por nivel sin conexión. Hay banderas, capitales, física, química, Python, C#, comandos de Linux, música y arte.

Ocho idiomas con 711 tarjetas ilustradas por idioma y traducción después de responder. Niveles A1–C2 orientativos, solo vocabulario. Combina niveles, practica Bash y copia la plantilla TXT desde la ayuda. El aviso de la bandeja aparece una sola vez por perfil.

[Todos los conjuntos](catalog/inventory.tsv) · [1.6.0](https://github.com/VibeForgeLab/Mivu/releases/tag/v1.6.0) · [©](src/Assets/catalog-notices.txt)

</details>

## Descargar y ejecutar

**1. [Descargar para Windows · MivuSetup.exe](https://github.com/VibeForgeLab/Mivu/releases/latest/download/MivuSetup.exe)**

Ejecuta **MivuSetup.exe**. Incluye .NET y se instala para tu cuenta. Windows puede mostrar un aviso de SmartScreen porque el instalador no tiene certificado de editor.

Probado en Windows 11. Diseñado también para Windows 10 a partir de 1809, aún sin probar.

<details>
<summary>2. Otra opción · ZIP</summary>

Descarga y extrae [Mivu 1.8 ZIP](https://github.com/VibeForgeLab/Mivu/releases/latest/download/Mivu-1.8.zip) y ejecuta `Mivu.exe` dentro de la carpeta. Conserva los archivos juntos. Se requiere Windows 10/11 x64 y .NET Desktop Runtime 10 de [Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0).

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

## Patrocinadores

Agradecemos tu apoyo para seguir desarrollando Mivu.

[💜 Apoya a Mivu en Boosty](./SPONSORS.es.md)

## Licencia

[English](LICENSE) · [Русский](LICENSE.ru.md) · [Español](LICENSE.es.md) · [简体中文](LICENSE.zh.md) · [日本語](LICENSE.ja.md)
