HOT PURSUIT SOUNDTRACK  v1.0
Tes propres chansons dans Need for Speed Hot Pursuit (2010) et Hot Pursuit Remastered — un seul programme pour les deux jeux.
Outil gratuit fait par des fans : Kitivski + Claude. Sans AUCUN lien avec Electronic Arts, Criterion Games ou Stellar Entertainment.
Site : https://kotovskivan.github.io/HotPursuitSoundtrack/
Traduction faite avec l'IA (Claude).

=====================================================================
CE QU'IL FAIT
  - Activer et désactiver les titres du jeu : 27 titres de course et 6 titres de poursuite.
  - Ajouter tes chansons (mp3, flac, wav, ogg, m4a) comme NOUVEAUX titres. L'encart du titre dans le jeu
    affiche ton titre et ton artiste.
  - Cinq endroits, chacun avec ses chansons : COURSES (avec duels et en ligne), CONTRE-LA-MONTRE, RAPID RESPONSE,
    CONDUITE LIBRE, POURSUITE (épreuves Hot Pursuit et Interceptor, et poursuites).
  - « Poursuite : départ en douceur » — en poursuite, ta chanson monte depuis le silence en 0 à 10 secondes
    au lieu de démarrer d'un coup à plein volume.
  - Chansons de YouTube / YT Music : un lien vers une chanson, une playlist ou un album.
    Si c'est un clip, le programme prend la même chanson sur YT Music — sans les intros ni les scènes du clip.
  - Spotify et Deezer : un lien vers une chanson, un album ou une playlist (Spotify — jusqu'à 100 chansons par lien ; une playlist plus grande —
    en fichier .csv depuis exportify.app). Seule la liste vient de là — les chansons sont téléchargées depuis YT Music.
  - Volume de chaque chanson : 0–300 %, « Auto » et protection contre la saturation.
  - Recherche, filtre, « Sélectionner » plusieurs chansons → « Actions sur la sélection » : où elle joue, activer / désactiver partout, volume, supprimer.
  - Profils : différents ensembles de titres, on change en un clic.
  - 2010 et Remastered : le sélecteur dans « Jeu et profils ». Chaque jeu garde sa propre copie des fichiers d'origine.
  - La fenêtre parle 14 langues et ressemble au menu du jeu. Les animations peuvent être désactivées (⚙ Réglages).
  - Steam Deck / SteamOS : un zip à part — HotPursuitSoundtrack-1.0-SteamOS.zip (avec son propre README).

IL TE FAUT
  - Windows 10 ou 11 (Microsoft Edge est intégré — la fenêtre l'utilise).
  - Need for Speed Hot Pursuit Remastered (Steam ou EA app) et / ou Need for Speed Hot Pursuit 2010 (Steam).
  - Rien d'autre : ni Frosty, ni gestionnaire de mods, ni Python, ni .NET.

UTILISATION
  1. Extrais le zip ENTIER dans un dossier normal (Bureau, Documents, D:\Mods…),
     pas dans Program Files.
  2. Lance « Hot Pursuit Soundtrack.exe ».
  3. Choisis la langue, accepte les conditions. Le programme trouve le jeu tout seul
     (Remastered d'abord). Pas le bon — « Jeu et profils » → Jeu : 2010 / Remastered,
     ou ⚙ Réglages (en bas) → Dossier du jeu.
  4. + Ajouter une chanson → choisis un fichier → coche où elle joue → Enregistrer.
     Ou ▶ Depuis YT Music / ♫ Depuis Spotify / ♫ Depuis Deezer → colle un lien.
     Toutes les chansons vivent dans le dossier « Music » à côté du programme, un dossier numéroté par chanson :
     Music\1\, Music\2\… — c'est l'ordre dans la fenêtre. « + Ajouter une chanson » crée le dossier suivant tout seul.
     À la main : un nouveau dossier numéroté avec le fichier de la chanson + une image (jpg, png) pour la pochette.
     Tu supprimes un dossier — la chanson disparaît du programme.
     La pochette ne sert qu'à la fenêtre du programme — le jeu n'a pas de pochettes de titres.
  5. Chaque endroit a besoin d'au moins une chanson (le jeu doit pouvoir y jouer quelque chose).
  6. FERME LE JEU, puis clique sur « Installer dans le jeu ». Le programme écrit les chansons directement dans le
     dossier du jeu ; la première fois, il garde une copie des fichiers d'origine (dossier data\backup).
  7. Lance le jeu. En course — tes chansons, l'encart du titre affiche leurs noms.
  Après chaque changement (cases, chansons, autre profil) — de nouveau « Installer dans le jeu ».
  2010 et Remastered s'installent séparément : change de jeu et clique encore sur « Installer dans le jeu ».

RESTAURER L'ORIGINAL
  « Restaurer l'original » remet les fichiers de musique du jeu, octet par octet, depuis data\backup.
  « Vérifier l'intégrité des fichiers du jeu » dans Steam remet aussi les originaux (tes chansons quittent le jeu —
  clique de nouveau sur « Installer dans le jeu »). Après une mise à jour du jeu, le programme le remarque et prend les
  nouveaux fichiers comme originaux.

HORS LIGNE
  Le programme modifie les fichiers de musique du jeu. En ligne (courses avec d'autres joueurs, Autolog) — à tes risques :
  par sécurité, clique sur « Restaurer l'original » avant de jouer en ligne.

JEU DANS PROGRAM FILES (EA app)
  Si le jeu est dans Program Files, Windows n'autorise pas le programme à y écrire — la fenêtre dit
  « Pas d'accès au dossier du jeu ». Ferme le programme et lance-le en administrateur
  (clic droit sur l'exe → « Exécuter en tant qu'administrateur »).

"WINDOWS A PROTÉGÉ VOTRE ORDINATEUR" / "ÉDITEUR INCONNU"
  Le programme n'est pas signé avec un certificat payant, donc Windows SmartScreen affiche un avertissement.
  Clique sur "Informations complémentaires" → "Exécuter quand même". Le code source est dans le dossier "source".

CONTENU DU DOSSIER
  Hot Pursuit Soundtrack.exe   le programme
  app\web                      la fenêtre (pages, textes en 14 langues)
  app\encoder                  encodeur audio EA du plugin Sound Editor de Frosty Editor — convertit une chanson au format du jeu
  app\yt-dlp.exe               télécharge les chansons depuis YouTube / YT Music (Unlicense)
  source\                      code source du programme (GPL v3)
  README\                      ce texte dans d'autres langues
  data\                        créé au premier lancement : tes réglages, copies des fichiers d'origine du jeu, chansons au format du jeu, log
  Music\                       tes chansons, un dossier numéroté chacune : fichier, pochette, song.json (artiste, titre)
  THIRD-PARTY.txt              ce qu'on utilise, auteurs, licences, liens
  Aucun fichier du jeu ni d'EA n'est fourni.

SI QUELQUE CHOSE NE MARCHE PAS
  - Le log est data\log.txt (« Log » dans « Jeu et profils »).
  - « Ferme le jeu et réessaie » — le jeu était lancé et verrouillait ses fichiers.
  - La musique n'a pas changé — le jeu était-il fermé pendant l'installation ? Le bon jeu est-il choisi (2010 / Remastered) ?
  - Repartir de zéro : « Restaurer l'original », ferme le programme et supprime le dossier « data » (les chansons de Music restent).
  - « Signaler un bug » (en bas de la fenêtre) — décris ce que tu as fait et colle la fin du log.

DÉSINSTALLER
  Clique sur « Restaurer l'original » dans chaque jeu (2010 et Remastered), puis supprime ce dossier.
  Dossier déjà supprimé ? « Vérifier l'intégrité des fichiers du jeu » dans Steam remet la musique d'origine.

---------------------------------------------------------------------
Need for Speed et Hot Pursuit sont des marques d'Electronic Arts Inc.
Cet outil n'est ni créé, ni approuvé, ni soutenu par Electronic Arts, Criterion Games ou Stellar Entertainment.
Crédits et licences : THIRD-PARTY.txt et « Crédits » dans ⚙ Réglages.
