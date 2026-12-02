HOT PURSUIT SOUNDTRACK  v1.0
Eigene Songs in Need for Speed Hot Pursuit (2010) und Hot Pursuit Remastered — ein Programm für beide Spiele.
Kostenloses Fan-Tool von Kitivski + Claude. NICHT verbunden mit Electronic Arts, Criterion Games oder Stellar Entertainment.
Website: https://kotovskivan.github.io/HotPursuitSoundtrack/
Übersetzung mit KI (Claude).

=====================================================================
WAS ES KANN
  - Spiel-Tracks an- und ausschalten: 27 Renn-Tracks und 6 Verfolgungs-Tracks.
  - Eigene Songs (mp3, flac, wav, ogg, m4a) als NEUE Tracks hinzufügen. Die Track-Einblendung im Spiel
    zeigt deinen Titel und Interpreten.
  - Fünf Orte, jeder mit eigenen Songs: RENNEN (mit Duellen und online), ZEITFAHREN, RAPID RESPONSE,
    FREIE FAHRT, VERFOLGUNG (Hot-Pursuit- und Interceptor-Events und Verfolgungen).
  - „Verfolgung: sanfter Start“ — in einer Verfolgung blendet dein Song in 0–10 Sekunden aus der Stille ein,
    statt sofort voll loszulegen.
  - Songs aus YouTube / YT Music: ein Link zu einem Song, einer Playlist oder einem Album.
    Ist es ein Musikvideo, nimmt das Programm denselben Song aus YT Music — ohne Intros und Szenen aus dem Video.
  - Spotify und Deezer: ein Link zu einem Song, Album oder einer Playlist (Spotify — bis zu 100 Songs pro Link; größere Playlist —
    als .csv-Datei von exportify.app). Von dort kommt nur die Liste — die Songs selbst werden aus YT Music geladen.
  - Lautstärke jedes Songs: 0–300 %, „Auto“ und Übersteuerungsschutz.
  - Suche, Filter, mehrere Songs „Auswählen“ → „Aktionen für Auswahl“: wo er läuft, überall an / aus, Lautstärke, löschen.
  - Profile: verschiedene Track-Sets, mit einem Klick gewechselt.
  - 2010 und Remastered: der Schalter in „Spiel & Profile“. Jedes Spiel hat seine eigene Kopie der Originaldateien.
  - Das Fenster spricht 14 Sprachen und sieht aus wie das Spielmenü. Animationen lassen sich ausschalten (⚙ Einstellungen).
  - Steam Deck / SteamOS: eigenes zip — HotPursuitSoundtrack-1.0-SteamOS.zip (mit eigenem README).

DU BRAUCHST
  - Windows 10 oder 11 (Microsoft Edge ist eingebaut — das Fenster nutzt ihn).
  - Need for Speed Hot Pursuit Remastered (Steam oder EA app) und / oder Need for Speed Hot Pursuit 2010 (Steam).
  - Sonst nichts: kein Frosty, kein Mod-Manager, kein Python oder .NET.

SO GEHT'S
  1. Entpacke das GANZE zip in einen normalen Ordner (Desktop, Dokumente, D:\Mods…),
     nicht in Program Files.
  2. Starte „Hot Pursuit Soundtrack.exe“.
  3. Wähle die Sprache, stimme den Bedingungen zu. Das Programm findet das Spiel selbst
     (zuerst Remastered). Falsches Spiel — „Spiel & Profile“ → Spiel: 2010 / Remastered,
     oder ⚙ Einstellungen (unten) → Spielordner.
  4. + Song hinzufügen → Datei wählen → ankreuzen, wo er läuft → Speichern.
     Oder ▶ Aus YT Music / ♫ Aus Spotify / ♫ Aus Deezer → Link einfügen.
     Alle Songs liegen im Ordner „Music“ neben dem Programm, ein nummerierter Ordner pro Song:
     Music\1\, Music\2\… — die Reihenfolge im Fenster. „+ Song hinzufügen“ legt den nächsten Ordner selbst an.
     Von Hand: ein neuer nummerierter Ordner mit der Song-Datei + einem Bild (jpg, png) als Cover.
     Ordner gelöscht — der Song verschwindet aus dem Programm.
     Das Cover ist nur für das Programmfenster — das Spiel hat keine Track-Cover.
  5. Jeder Ort braucht mindestens einen Song (das Spiel muss dort etwas spielen können).
  6. SCHLIESS DAS SPIEL, dann „Ins Spiel installieren“. Das Programm schreibt die Songs direkt in den
     Spielordner; beim ersten Mal sichert es die Originaldateien (Ordner data\backup).
  7. Starte das Spiel. Im Rennen — deine Songs, die Track-Einblendung zeigt ihre Namen.
  Nach jeder Änderung (Häkchen, Songs, anderes Profil) — wieder „Ins Spiel installieren“.
  2010 und Remastered werden getrennt installiert: Spiel umschalten und noch einmal „Ins Spiel installieren“.

ORIGINAL WIEDERHERSTELLEN
  „Original wiederherstellen“ legt die eigenen Musikdateien des Spiels zurück, Byte für Byte, aus data\backup.
  „Integrität der Spieldateien überprüfen“ in Steam bringt die Originale ebenfalls zurück (deine Songs verschwinden aus dem Spiel —
  wieder „Ins Spiel installieren“). Nach einem Spiel-Update merkt das Programm das und nimmt die neuen Dateien
  als Originale.

OFFLINE
  Das Programm ändert die Musikdateien des Spiels. Online (Rennen mit anderen Spielern, Autolog) — auf eigenes Risiko:
  sicherheitshalber vor dem Online-Spiel „Original wiederherstellen“ drücken.

SPIEL IN PROGRAM FILES (EA app)
  Liegt das Spiel in Program Files, lässt Windows das Programm dort nicht schreiben — das Fenster meldet
  „Kein Zugriff auf den Spielordner“. Schließ das Programm und starte es als Administrator
  (Rechtsklick auf die exe → „Als Administrator ausführen“).

"DER COMPUTER WURDE DURCH WINDOWS GESCHÜTZT" / "UNBEKANNTER HERAUSGEBER"
  Das Programm ist nicht mit einem kostenpflichtigen Zertifikat signiert, deshalb warnt Windows SmartScreen davor.
  Klick auf "Weitere Informationen" → "Trotzdem ausführen". Der Quellcode liegt im Ordner "source".

WAS IM ORDNER IST
  Hot Pursuit Soundtrack.exe   das Programm
  app\web                      das Fenster (Seiten, Texte in 14 Sprachen)
  app\encoder                  EA-Audio-Encoder aus dem Sound-Editor-Plugin von Frosty Editor — wandelt einen Song ins Format des Spiels
  app\yt-dlp.exe               lädt Songs aus YouTube / YT Music (Unlicense)
  source\                      Quellcode des Programms (GPL v3)
  README\                      dieser Text in anderen Sprachen
  data\                        entsteht beim ersten Start: Einstellungen, Kopien der Originaldateien des Spiels, Songs im Spielformat, Log
  Music\                       deine Songs, je ein nummerierter Ordner: Song-Datei, Cover, song.json (Interpret, Titel)
  THIRD-PARTY.txt              was verwendet wird, Autoren, Lizenzen, Links
  Dateien des Spiels oder von EA sind nicht enthalten.

WENN ETWAS NICHT GEHT
  - Das Log ist data\log.txt („Log“ in „Spiel & Profile“).
  - „Schließ das Spiel und versuch es nochmal“ — das Spiel lief und hielt seine Dateien gesperrt.
  - Musik hat sich nicht geändert — war das Spiel beim Installieren geschlossen? Ist das richtige Spiel gewählt (2010 / Remastered)?
  - Neu anfangen: „Original wiederherstellen“, Programm schließen und den Ordner „data“ löschen (Songs in Music bleiben).
  - „Fehler melden“ (unten im Fenster) — beschreibe, was du gemacht hast, und füge das Ende des Logs ein.

ENTFERNEN
  In jedem Spiel (2010 und Remastered) „Original wiederherstellen“ drücken, dann diesen Ordner löschen.
  Ordner schon gelöscht? „Integrität der Spieldateien überprüfen“ in Steam bringt die Originalmusik zurück.

---------------------------------------------------------------------
Need for Speed und Hot Pursuit sind Marken von Electronic Arts Inc.
Dieses Tool wurde nicht von Electronic Arts, Criterion Games oder Stellar Entertainment erstellt, genehmigt oder unterstützt.
Credits und Lizenzen: THIRD-PARTY.txt und „Credits“ in ⚙ Einstellungen.
