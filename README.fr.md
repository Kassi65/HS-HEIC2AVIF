[English](README.md) · [Deutsch](README.de.md) · [Español](README.es.md) · **Français**

# HS-HEIC2AVIF

Convertissez sous Windows des photos HEIC/HEIF (p. ex. d’un iPhone) ainsi que des images JPG et PNG en **AVIF** : par glisser-déposer, en local, sans rien envoyer. Tous les grands navigateurs affichent l’AVIF, le format adapté aux sites web : des fichiers nettement plus petits qu’en JPG à qualité égale. Sur demande, le programme réduit aussi les images et supprime les données GPS et de l’appareil. Un ImageMagick portable est inclus ; il n’y a rien d’autre à installer.

<p>
  <img src="docs/screenshot-fr-hell.png" alt="HS-HEIC2AVIF en apparence claire" width="49%">
  <img src="docs/screenshot-fr-dunkel.png" alt="HS-HEIC2AVIF en apparence sombre" width="49%">
</p>

## Fonctions

- Faites glisser des fichiers HEIC, HEIF, JPG et PNG ou des dossiers entiers (avec sous-dossiers) dans la fenêtre et convertissez-les
- Qualité AVIF en quatre niveaux clairs ; « Très élevée » correspond à peu près à un JPG de qualité 92 avec des fichiers 40 à 60 % plus petits
- Taille maximale des images pour le web (grand côté de 3840, 2560, 1920 ou 1280 pixels) – les images sont seulement réduites
- Suppression facultative des métadonnées (GPS, appareil, date) ; le profil colorimétrique est conservé pour des couleurs justes dans le navigateur
- Sans cette option, les données EXIF, XMP et de couleur sont conservées ; les photos verticales sont correctement orientées
- La liste et la ligne d’état indiquent de combien les fichiers ont diminué
- L’AVIF reprend les dates de création et de modification de l’original ; sortie à côté de l’original ou dans un dossier au choix
- Les AVIF existants sont ignorés ; annulation possible à tout moment sans fichiers incomplets
- Apparence claire et sombre (suit Windows par défaut), thèmes de contraste de Windows
- Accessible : contraste minimal WCAG 2.1 AA, la police suit la taille du texte de Windows, entièrement utilisable au clavier, messages d’état pour les lecteurs d’écran
- Interface et installateur en allemand, anglais, espagnol et français – selon la langue de Windows, modifiable à tout moment
- Script en ligne de commande `HEIC2AVIF_loc.ps1` pour convertir des dossiers entiers sans interface

## Téléchargement et installation

Prérequis : Windows 10 ou 11 (64 bits). Le .NET Framework 4.8 nécessaire fait partie de Windows.

Sous [**Releases**](https://github.com/Kassi65/HS-HEIC2AVIF/releases/latest) :

| Fichier | Description |
|---|---|
| `HS-HEIC2AVIF_Setup.exe` | Programme d’installation (recommandé). Installe sans droits d’administrateur pour l’utilisateur courant, ou (en tant qu’administrateur) pour tous ; entrée dans le menu Démarrer, désinstallation via *Paramètres › Applications*. |
| `HS-HEIC2AVIF.zip` | Version portable : décompresser et lancer `HS-HEIC2AVIF.exe`. Le dossier `ImageMagick` doit rester à côté. |

> **Remarque sur SmartScreen :** le programme et l’installateur ne sont pas signés numériquement. Windows peut afficher « Windows a protégé votre ordinateur » au premier lancement. Choisissez *Informations complémentaires › Exécuter quand même*.

## Utilisation

1. Faites glisser des photos ou des dossiers dans la fenêtre (ou cliquez sur la zone de dépôt).
2. Choisissez l’emplacement – par défaut, le dossier de l’original.
3. Réglez si vous le souhaitez la qualité AVIF, la taille maximale, « remplacer les AVIF existants » et « Supprimer les métadonnées ».
4. Cliquez sur **Convertir en AVIF**.

| Niveau | Taille* | Usage |
|---|---|---|
| Basse | env. 2/5 | fichiers les plus petits, pertes visibles de près |
| Moyenne | env. 3/5 | sites web et e-mail |
| Élevée | env. 4/5 | différence à peine visible |
| Très élevée | 100 % | aucune différence visible avec l’original (par défaut) |

\* par rapport à « Très élevée », mesuré sur une photo iPhone de 18 Mpx

Les photos HEIC donnent des AVIF de taille comparable (l’avantage est la prise en charge par les navigateurs) ; les JPG et PNG donnent des fichiers bien plus petits. Avec « Taille maximale », les photos de téléphone destinées au web diminuent généralement de plus de 90 %.

Ligne de commande (un dossier, avec journal) :

```powershell
.\HEIC2AVIF_loc.ps1 -Source 'D:\Site\images' -Recurse -MaxEdge 1920 -StripMetadata
```

D’autres indications figurent dans [ReadMe.fr.txt](ReadMe.fr.txt), qui accompagne aussi le programme.

## Compiler soi-même

Nécessite un [SDK .NET](https://dotnet.microsoft.com/download) récent (testé avec .NET 10) et, pour l’installateur, [Inno Setup 6](https://jrsoftware.org/isinfo.php) (`winget install JRSoftware.InnoSetup --scope user`).

```powershell
.\build.ps1             # programme, ZIP et installateur → dist\
.\build.ps1 -OhneSetup  # sans Inno Setup
```

## Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

- Committers and reviewers: [Kassi65](https://github.com/Kassi65)
- Approvers: [Kassi65](https://github.com/Kassi65)

Les fichiers du programme et l’installation sont compilés depuis ce dépôt par GitHub Actions ([release.yml](.github/workflows/release.yml)) et signés via SignPath ; chaque signature est approuvée manuellement.

Confidentialité : le programme ne transmet aucune information à d’autres systèmes du réseau, sauf demande expresse de l’utilisateur ou de la personne qui l’installe ou l’utilise. (Original : « This program will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it. »)

## Licence

HS-HEIC2AVIF est publié sous [licence MIT](LICENSE.txt) – © 2026 [HubeSoft](https://hubesoft.de).

Les paquets contiennent sans modification [ImageMagick](https://imagemagick.org) 7.1.2-36 portable ([licence ImageMagick](https://imagemagick.org/license/)). `magick.exe` contient des bibliothèques sous leurs propres licences, entre autres libheif et libde265 (LGPL), aom (BSD) et cairo (MPL) ; la liste complète figure dans `ImageMagick\NOTICE.txt`. HS-HEIC2AVIF appelle uniquement `magick.exe` comme programme séparé.

Page du programme : [hubesoft.de/projekte/hs-heic2avif](https://hubesoft.de/projekte/hs-heic2avif/)
