[English](README.md) · [Deutsch](README.de.md) · **Español** · [Français](README.fr.md)

# HS-HEIC2AVIF

Convierta en Windows fotos HEIC/HEIF (p. ej. de un iPhone) e imágenes JPG y PNG a **AVIF**: arrastrando y soltando, en local y sin subir nada. Todos los navegadores principales muestran AVIF, por lo que es el formato adecuado para sitios web: archivos bastante más pequeños que en JPG con la misma calidad. Si lo desea, el programa además reduce las imágenes y elimina los datos de GPS y de la cámara. Incluye un ImageMagick portátil; no hay que instalar nada más.

<p>
  <img src="docs/screenshot-es-hell.png" alt="HS-HEIC2AVIF con apariencia clara" width="49%">
  <img src="docs/screenshot-es-dunkel.png" alt="HS-HEIC2AVIF con apariencia oscura" width="49%">
</p>

## Funciones

- Arrastre a la ventana archivos HEIC, HEIF, JPG y PNG o carpetas enteras (con subcarpetas) y conviértalos
- Calidad AVIF en cuatro niveles sencillos; «Muy alta» equivale aproximadamente a un JPG de calidad 92 con archivos un 40–60 % menores
- Tamaño máximo de imagen para la web (lado largo de 3840, 2560, 1920 o 1280 píxeles): solo se reduce
- Eliminación opcional de metadatos (GPS, cámara, fecha de captura); se conserva el perfil de color para que los colores sean correctos en el navegador
- Sin esa opción se conservan los datos EXIF, XMP y de color; las fotos verticales se giran correctamente
- La lista y la línea de estado muestran cuánto se han reducido los archivos
- El AVIF mantiene las fechas de creación y modificación del original; salida junto al original o en la carpeta que elija
- Los AVIF existentes se omiten; se puede cancelar en cualquier momento sin dejar archivos a medias
- Apariencia clara y oscura (por defecto sigue a Windows), temas de contraste de Windows
- Accesible: contraste mínimo WCAG 2.1 AA, la letra sigue el tamaño de texto de Windows, manejo completo por teclado, mensajes de estado para lectores de pantalla
- Interfaz e instalador en alemán, inglés, español y francés: sigue el idioma de Windows y se puede cambiar en cualquier momento
- Script de línea de comandos `HEIC2AVIF_loc.ps1` para convertir carpetas enteras sin interfaz

## Descarga e instalación

Requisito: Windows 10 u 11 (64 bits). El .NET Framework 4.8 necesario viene con Windows.

En [**Releases**](https://github.com/Kassi65/HS-HEIC2AVIF/releases/latest):

| Archivo | Descripción |
|---|---|
| `HS-HEIC2AVIF_Setup.exe` | Instalador (recomendado). Instala sin derechos de administrador para el usuario actual o, opcionalmente (como administrador), para todos; entrada en el menú Inicio, desinstalación en *Configuración › Aplicaciones*. |
| `HS-HEIC2AVIF.zip` | Versión portátil: descomprimir y ejecutar `HS-HEIC2AVIF.exe`. La carpeta `ImageMagick` debe permanecer junto a él. |

> **Nota sobre SmartScreen:** el programa y el instalador no están firmados digitalmente. Windows puede mostrar «Windows protegió su PC» la primera vez. Elija *Más información › Ejecutar de todas formas*.

## Uso

1. Arrastre fotos o carpetas a la ventana (o haga clic en el área de soltar).
2. Elija dónde guardar; por defecto, la carpeta del original.
3. Opcionalmente ajuste la calidad AVIF, el tamaño máximo, «sobrescribir AVIF existentes» y «Eliminar metadatos».
4. Haga clic en **Convertir a AVIF**.

| Nivel | Tamaño* | Uso |
|---|---|---|
| Baja | aprox. 2/5 | archivos mínimos, pérdidas visibles al fijarse |
| Media | aprox. 3/5 | sitios web y correo |
| Alta | aprox. 4/5 | diferencia apenas visible |
| Muy alta | 100 % | sin diferencia visible con el original (predeterminada) |

\* respecto a «Muy alta», medido con una foto de iPhone de 18 MP

De las fotos HEIC salen AVIF de tamaño parecido (la ventaja es la compatibilidad con navegadores); de JPG y PNG salen archivos bastante más pequeños. Con «Tamaño máximo», las fotos del móvil para la web suelen reducirse más de un 90 %.

Línea de comandos (una carpeta, con registro):

```powershell
.\HEIC2AVIF_loc.ps1 -Source 'D:\Web\imagenes' -Recurse -MaxEdge 1920 -StripMetadata
```

Más indicaciones en [ReadMe.es.txt](ReadMe.es.txt), que también acompaña al programa.

## Compilar usted mismo

Se necesita un [.NET SDK](https://dotnet.microsoft.com/download) actual (probado con .NET 10) y, para el instalador, [Inno Setup 6](https://jrsoftware.org/isinfo.php) (`winget install JRSoftware.InnoSetup --scope user`).

```powershell
.\build.ps1             # programa, ZIP e instalador → dist\
.\build.ps1 -OhneSetup  # sin Inno Setup
```

## Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

- Committers and reviewers: [Kassi65](https://github.com/Kassi65)
- Approvers: [Kassi65](https://github.com/Kassi65)

Los archivos del programa y la instalación se compilan desde este repositorio con GitHub Actions ([release.yml](.github/workflows/release.yml)) y se firman a través de SignPath; cada firma se aprueba manualmente.

Privacidad: el programa no transmite ninguna información a otros sistemas de la red, salvo que lo solicite expresamente el usuario o la persona que lo instala o maneja. (Original: «This program will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it.»)

## Licencia

HS-HEIC2AVIF se publica bajo la [licencia MIT](LICENSE.txt) – © 2026 [HubeSoft](https://hubesoft.de).

Los paquetes incluyen sin modificar [ImageMagick](https://imagemagick.org) 7.1.2-36 portátil ([licencia de ImageMagick](https://imagemagick.org/license/)). `magick.exe` contiene bibliotecas con sus propias licencias, entre ellas libheif y libde265 (LGPL), aom (BSD) y cairo (MPL); la lista completa está en `ImageMagick\NOTICE.txt`. HS-HEIC2AVIF solo ejecuta `magick.exe` como programa aparte.

Página del programa: [hubesoft.de/projekte/hs-heic2avif](https://hubesoft.de/projekte/hs-heic2avif/)
