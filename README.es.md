# Mivu

[English](./README.md) · [Русский](./README.ru.md) · [Español](./README.es.md) · [简体中文](./README.zh.md) · [日本語](./README.ja.md)

Mivu es una aplicación para Windows que ayuda a estudiar mediante preguntas periódicas de opción múltiple. Funciona en la bandeja del sistema y muestra una tarjeta interactiva junto a la barra de tareas.

## ¿Para qué sirve Mivu?

Es fácil posponer una sesión larga de estudio. Mivu muestra preguntas breves durante el día con el intervalo que elijas. Puedes responder en la tarjeta y ver la respuesta correcta de inmediato.

## Ventajas

- **Tu material** — convierte archivos TXT en temas para vocabulario, exámenes o cultura general.
- **Tu ritmo** — elige temas, intervalo y tamaño de tarjeta.
- **Resultados rápidos** — los colores indican aciertos y errores. El cierre automático es opcional.
- **Bandeja del sistema** — sonidos suaves opcionales y cinco temas visuales.
- **Datos locales** — preguntas y preferencias se guardan en tu equipo. Para practicar no necesitas cuenta ni internet.

## Funciones

- Importar temas desde TXT, seleccionar varios y renombrarlos.
- Ajustar el intervalo y el tamaño de la ventana.
- Recibir resultados inmediatos, sonidos suaves y cierre automático opcional a los tres segundos.
- Elegir entre cinco temas visuales y cinco idiomas de interfaz.

## Descargar y ejecutar

Descarga y extrae [Mivu 1.3](https://github.com/VibeForgeLab/Mivu/releases/download/v1.3.0/Mivu-1.3.zip) y ejecuta `Mivu.exe` dentro de la carpeta. Conserva los archivos juntos. Se requiere Windows 10/11 x64 y .NET Desktop Runtime 10 de [Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0).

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
