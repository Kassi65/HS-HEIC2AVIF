HS-HEIC2AVIF 1.1.1
==================
HubeSoft – Licence MIT – https://hubesoft.de

Convertit des photos HEIC/HEIF (p. ex. d'un iPhone) ainsi que des images JPG
et PNG en AVIF. Tous les grands navigateurs affichent l'AVIF, idéal pour les
sites web : des fichiers nettement plus petits qu'en JPG à qualité égale.
La conversion a lieu sur votre propre PC, rien n'est envoyé sur Internet.

Installation
------------
Prérequis : Windows 10 ou 11 (64 bits).

Avec le programme d'installation (recommandé) :
  Lancez HS-HEIC2AVIF_Setup.exe et suivez l'assistant. Aucun droit
  d'administrateur n'est nécessaire. HS-HEIC2AVIF figure ensuite dans le
  menu Démarrer ; désinstallation via Paramètres Windows > Applications.

Remarque sur Windows SmartScreen :
  Le programme et l'installateur ne sont pas signés numériquement. Au
  premier lancement, Windows peut afficher "Windows a protégé votre
  ordinateur" ou "Éditeur inconnu". Choisissez "Informations
  complémentaires" > "Exécuter quand même".

Sans installation (portable) :
  Décompressez le fichier ZIP et double-cliquez sur HS-HEIC2AVIF.exe. Ne
  supprimez ni ne déplacez le dossier "ImageMagick" : il doit rester à côté
  du programme.

Utilisation
-----------
1. Faites glisser dans la fenêtre des fichiers HEIC, HEIF, JPG ou PNG ou des
   dossiers entiers (les sous-dossiers sont inclus). Vous pouvez aussi
   utiliser "Ajouter des photos …" ou déposer des fichiers directement sur
   HS-HEIC2AVIF.exe.
2. Choisissez l'emplacement : par défaut le dossier de l'original, ou un
   autre dossier.
3. Réglages facultatifs :
   Qualité AVIF
     Basse        fichiers les plus petits (env. 2/5), pertes visibles de près
     Moyenne      bien pour le web et l'e-mail (env. 3/5 de la taille)
     Élevée       différence à peine visible (env. 4/5 de la taille)
     Très élevée  aucune différence visible avec l'original (par défaut)
     Les tailles se rapportent à "Très élevée". "Très élevée" correspond à
     peu près à un JPG de qualité 92 avec des fichiers 40 à 60 % plus petits.
   Taille maximale
     Taille d'origine (par défaut) ou grand côté de 3840, 2560, 1920 ou
     1280 pixels au maximum. Les images sont réduites, jamais agrandies.
   Options
     "remplacer les AVIF existants" : sinon ils sont ignorés.
     "Supprimer les métadonnées" : supprime les données EXIF et XMP (lieu/GPS,
     appareil, date de prise de vue). Recommandé pour les images publiées. Le
     profil colorimétrique est conservé pour que les couleurs restent justes.
   Les réglages sont enregistrés.
4. Cliquez sur "Convertir en AVIF". La liste et la ligne d'état indiquent de
   combien les fichiers ont diminué.

Remarques
---------
- Sans "Supprimer les métadonnées", les données EXIF, XMP et le profil
  colorimétrique sont conservés (date, appareil, objectif, GPS, etc.).
- Les photos prises en hauteur sont correctement orientées.
- Le fichier AVIF reprend les dates de création et de modification de
  l'original.
- Les photos HEIC donnent des AVIF de taille comparable (les deux formats
  compressent à peu près aussi bien) ; l'avantage est que les navigateurs
  affichent l'AVIF. Les JPG et PNG donnent des fichiers bien plus petits.
- Selon la taille de l'image et le PC, chaque photo demande quelques
  secondes (l'AVIF est coûteux à calculer). Avec "Taille maximale", c'est
  nettement plus rapide.
- Un double-clic sur une ligne affiche le fichier dans l'Explorateur ; Suppr
  retire les entrées sélectionnées de la liste.
- La conversion peut être annulée à tout moment ; aucun fichier incomplet ne
  subsiste.
- Menu "Langue" : "Comme Windows" (par défaut) suit la langue d'affichage de
  Windows (allemand, anglais, espagnol ou français, sinon anglais). Le
  changement est immédiat et enregistré. Le paramètre /lang:de, /lang:en,
  /lang:es ou /lang:fr ne vaut que pour ce lancement.
- Menu "Apparence" : "Système" (par défaut) suit le mode clair ou sombre de
  Windows ; on peut aussi fixer "Clair" ou "Sombre".
  Les choix sont enregistrés dans
  %APPDATA%\HubeSoft\HS-HEIC2AVIF\einstellungen.ini
- Clavier : Alt affiche les raccourcis (p. ex. Alt+E pour convertir, Alt+A
  pour le menu Apparence) ; Tab passe d'un champ à l'autre.
- Accessibilité : la police suit le réglage "Taille du texte" de Windows
  (10 pt au minimum), tous les textes respectent le contraste minimal
  WCAG 2.1 AA et les messages d'état sont annoncés aux lecteurs d'écran. Les
  thèmes de contraste de Windows sont appliqués.

Ligne de commande
-----------------
Pour les utilisateurs avancés, HEIC2AVIF_loc.ps1 est fourni. Il convertit un
dossier entier sans interface et y écrit un fichier journal :
  .\HEIC2AVIF_loc.ps1 -Source 'D:\Photos\iPhone' -Recurse
  .\HEIC2AVIF_loc.ps1 -Source 'D:\Site\images' -MaxEdge 1920 -StripMetadata
Autres paramètres : -Quality 1-100 (80 par défaut), -Overwrite,
-Language de|en|es|fr (par défaut : comme Windows).
Il utilise le même ImageMagick fourni et doit donc lui aussi rester à côté du
dossier "ImageMagick".

Licence
-------
HS-HEIC2AVIF : licence MIT, Copyright (c) 2026 HubeSoft (voir LICENSE.txt).
Contient ImageMagick 7 (licence ImageMagick, voir ImageMagick\LICENSE.txt).

Composants tiers
----------------
La version portable d'ImageMagick 7.1.2-36 Q16 x64 (ImageMagick\magick.exe)
de https://imagemagick.org est fournie sans modification, provenant de
  https://github.com/ImageMagick/ImageMagick/releases/tag/7.1.2-36
magick.exe contient des bibliothèques liées statiquement sous leurs propres
licences, entre autres libheif et libde265 (décodage HEIC), glib, fribidi,
libraw et liblzma sous GNU LGPL, cairo sous Mozilla Public License ainsi
qu'aom (encodage AV1, licence BSD de l'Alliance for Open Media).
Liste complète, versions et textes des licences : ImageMagick\NOTICE.txt.
Le code source de ces bibliothèques est disponible dans les dépôts indiqués,
sous https://github.com/ImageMagick (révisions exactes dans NOTICE.txt).
HS-HEIC2AVIF appelle uniquement magick.exe comme programme séparé ; la
licence MIT de HS-HEIC2AVIF ne s'applique pas à ImageMagick.

Site web : https://hubesoft.de

Versions
--------
1.1.1  Script en ligne de commande : noms de paramètres en anglais (les noms
       allemands restent valables) ; plus d'erreur avec d'autres langues.
1.1.0  Interface, installateur et documentation en allemand, anglais,
       espagnol et français.
1.0.0  Première version.
