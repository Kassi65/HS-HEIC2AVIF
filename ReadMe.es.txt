HS-HEIC2AVIF 1.1.1
==================
HubeSoft – Licencia MIT – https://hubesoft.de

Convierte fotos HEIC/HEIF (p. ej. de un iPhone) e imágenes JPG y PNG a
AVIF. Todos los navegadores principales muestran AVIF, por lo que es ideal
para sitios web: archivos bastante más pequeños que en JPG con la misma
calidad de imagen. La conversión se hace en su propio PC, no se sube nada.

Instalación
-----------
Requisito: Windows 10 u 11 (64 bits).

Con el programa de instalación (recomendado):
  Ejecute HS-HEIC2AVIF_Setup.exe y siga el asistente. No se necesitan
  derechos de administrador. Después, HS-HEIC2AVIF aparece en el menú
  Inicio; se desinstala en Configuración de Windows > Aplicaciones.

Nota sobre Windows SmartScreen:
  El programa y el instalador no están firmados digitalmente, por lo que
  Windows puede mostrar "Windows protegió su PC" o "Editor desconocido" la
  primera vez. Elija "Más información" > "Ejecutar de todas formas".

Sin instalación (portátil):
  Descomprima el archivo ZIP y haga doble clic en HS-HEIC2AVIF.exe. No
  borre ni mueva la carpeta "ImageMagick": debe estar junto al programa.

Uso
---
1. Arrastre archivos HEIC, HEIF, JPG o PNG o carpetas enteras a la ventana
   (las carpetas se recorren con sus subcarpetas). También puede usar
   "Añadir fotos …" o soltar archivos sobre HS-HEIC2AVIF.exe.
2. Elija dónde guardar: por defecto en la carpeta del original, o en otra
   carpeta.
3. Ajustes opcionales:
   Calidad AVIF
     Baja      archivos mínimos (aprox. 2/5), pérdidas visibles al fijarse
     Media     buena para la web y el correo (aprox. 3/5 del tamaño)
     Alta      diferencia apenas visible (aprox. 4/5 del tamaño)
     Muy alta  sin diferencia visible con el original (predeterminada)
     Los tamaños se refieren a "Muy alta". "Muy alta" equivale
     aproximadamente a un JPG de calidad 92 con archivos un 40-60 % menores.
   Tamaño máximo
     Tamaño original (predeterminado) o lado largo de 3840, 2560, 1920 o
     1280 píxeles como máximo. Solo se reduce, nunca se amplía.
   Opciones
     "sobrescribir AVIF existentes": si no, se omiten.
     "Eliminar metadatos": elimina los datos EXIF y XMP (lugar/GPS, cámara,
     fecha de captura). Recomendado para imágenes que vaya a publicar. El
     perfil de color se conserva para que los colores sean correctos.
   Los ajustes se guardan.
4. Haga clic en "Convertir a AVIF". La lista y la línea de estado muestran
   cuánto se han reducido los archivos.

Notas
-----
- Sin "Eliminar metadatos" se conservan los datos EXIF, XMP y de perfil de
  color (fecha, cámara, objetivo, GPS, etc.).
- Las fotos verticales se giran correctamente.
- El archivo AVIF recibe las fechas de creación y modificación del original.
- De las fotos HEIC salen AVIF de tamaño parecido (ambos formatos comprimen
  de forma similar); la ventaja es que los navegadores pueden mostrar AVIF.
  De JPG y PNG salen archivos bastante más pequeños.
- Según el tamaño de la imagen y el PC, cada foto tarda unos segundos (AVIF
  es costoso de calcular). Con "Tamaño máximo" va mucho más rápido.
- Doble clic en una fila muestra el archivo en el Explorador; Supr quita de
  la lista las entradas seleccionadas.
- La conversión se puede cancelar en cualquier momento; no quedan archivos a
  medio escribir.
- Menú "Idioma": "Como Windows" (predeterminado) sigue el idioma de Windows
  (alemán, inglés, español o francés; en otro caso, inglés). El cambio es
  inmediato y se guarda. El parámetro /lang:de, /lang:en, /lang:es o
  /lang:fr solo vale para ese inicio.
- Menú "Apariencia": "Sistema" (predeterminado) sigue el modo claro u oscuro
  de Windows; también se puede fijar "Claro" u "Oscuro".
  Las opciones se guardan en
  %APPDATA%\HubeSoft\HS-HEIC2AVIF\einstellungen.ini
- Teclado: Alt muestra las teclas de acceso (p. ej. Alt+N para convertir,
  Alt+R para el menú Apariencia); Tab pasa de un campo a otro.
- Accesibilidad: la letra sigue el "Tamaño del texto" de Windows (mínimo
  10 pt), todos los textos cumplen el contraste mínimo WCAG 2.1 AA y los
  mensajes de estado se anuncian a los lectores de pantalla. Se respetan los
  temas de contraste de Windows.

Línea de comandos
-----------------
Para usuarios avanzados se incluye HEIC2AVIF_loc.ps1. Convierte una carpeta
entera sin interfaz y escribe en ella un archivo de registro:
  .\HEIC2AVIF_loc.ps1 -Source 'D:\Fotos\iPhone' -Recurse
  .\HEIC2AVIF_loc.ps1 -Source 'D:\Web\imagenes' -MaxEdge 1920 -StripMetadata
Más parámetros: -Quality 1-100 (predeterminado 80), -Overwrite,
-Language de|en|es|fr (predeterminado: como Windows).
Usa el mismo ImageMagick incluido y por eso también debe estar junto a la
carpeta "ImageMagick".

Licencia
--------
HS-HEIC2AVIF: licencia MIT, Copyright (c) 2026 HubeSoft (véase LICENSE.txt).
Incluye ImageMagick 7 (licencia de ImageMagick, véase ImageMagick\LICENSE.txt).

Componentes de terceros
-----------------------
Se incluye sin modificar el ImageMagick 7.1.2-36 Q16 x64 portátil
(ImageMagick\magick.exe) de https://imagemagick.org, obtenido de
  https://github.com/ImageMagick/ImageMagick/releases/tag/7.1.2-36
magick.exe contiene bibliotecas enlazadas estáticamente con sus propias
licencias, entre ellas libheif y libde265 (decodificación HEIC), glib,
fribidi, libraw y liblzma bajo GNU LGPL, cairo bajo Mozilla Public License y
aom (codificación AV1, licencia BSD de la Alliance for Open Media).
Lista completa, versiones y textos de las licencias: ImageMagick\NOTICE.txt.
El código fuente de estas bibliotecas está disponible en los repositorios
indicados allí, en https://github.com/ImageMagick (revisiones exactas en
NOTICE.txt). HS-HEIC2AVIF solo ejecuta magick.exe como programa aparte; la
licencia MIT de HS-HEIC2AVIF no se aplica a ImageMagick.

Sitio web: https://hubesoft.de

Versiones
---------
1.1.1  Script de línea de comandos: los parámetros tienen ahora nombres ingleses
       (los alemanes siguen valiendo); sin error con otros idiomas de Windows.
1.1.0  Interfaz, instalador y documentación en alemán, inglés, español y
       francés.
1.0.0  Primera versión.
