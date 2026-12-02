HOT PURSUIT SOUNDTRACK  v1.0
Your own songs in Need for Speed Hot Pursuit (2010) and Hot Pursuit Remastered — one program for both games.
Free fan-made tool by Kitivski + Claude. NOT affiliated with Electronic Arts, Criterion Games or Stellar Entertainment.
Website: https://kotovskivan.github.io/HotPursuitSoundtrack/

Other languages — folder "README":
  README-UA.txt Українська · README-RU.txt Русский · README-DE.txt Deutsch · README-ES.txt Español
  README-FR.txt Français · README-IT.txt Italiano · README-PL.txt Polski · README-PT.txt Português (Brasil)
  README-TR.txt Türkçe · README-FI.txt Suomi · README-ZH.txt 简体中文 · README-JA.txt 日本語 · README-KO.txt 한국어
Translations made with AI (Claude).

=====================================================================
WHAT IT DOES
  - Turn the game's tracks on/off: 27 race tracks and 6 pursuit tracks.
  - Add your own songs (mp3, flac, wav, ogg, m4a) as NEW tracks. The track pop-up in the game
    shows your title and artist.
  - Five places, each with its own songs: RACES (with duels and online), TIME TRIAL, RAPID RESPONSE,
    FREE DRIVE, PURSUIT (Hot Pursuit and Interceptor events and pursuits).
  - Pursuit: smooth start — in a pursuit your song fades in from silence over 0–10 seconds
    instead of bursting in at full volume.
  - Songs from YouTube / YT Music: a link to a song, a playlist or an album.
    If the link is a music video, the program takes the same song from YT Music — without the video's intros and skits.
  - Spotify and Deezer: a link to a song, an album or a playlist (Spotify — up to 100 songs per link; a bigger playlist —
    as a .csv file from exportify.app). Only the list comes from there — the songs themselves are downloaded from YT Music.
  - Volume of each song: 0–300 %, Auto and overload protection.
  - Search, filter, "Select" several songs → "Actions with selected": where it plays, on / off everywhere, volume, delete.
  - Profiles: different sets of tracks, switch in one click.
  - 2010 and Remastered: the switch in "Game & profiles". Each game keeps its own copy of the original files.
  - The window speaks 14 languages and looks like the game's menu. Animations can be turned off (⚙ Settings).
  - Steam Deck / SteamOS: a separate zip — HotPursuitSoundtrack-1.0-SteamOS.zip (it has its own README).

YOU NEED
  - Windows 10 or 11 (Microsoft Edge is built in — the window uses it).
  - Need for Speed Hot Pursuit Remastered (Steam or EA app) and/or Need for Speed Hot Pursuit 2010 (Steam).
  - Nothing else: no Frosty, no mod manager, no Python or .NET to install.

HOW TO USE
  1. Unpack the WHOLE zip to a normal folder (Desktop, Documents, D:\Mods…),
     not into Program Files.
  2. Start "Hot Pursuit Soundtrack.exe".
  3. Choose the language, accept the terms. The program finds the game by itself
     (Remastered first). Wrong one — "Game & profiles" → Game: 2010 / Remastered,
     or ⚙ Settings (at the bottom) → Game folder.
  4. + Add song → choose a file → tick where it plays → Save.
     Or ▶ From YT Music / ♫ From Spotify / ♫ From Deezer → paste a link.
     All songs live in the "Music" folder next to the program, one numbered folder per song:
     Music\1\, Music\2\… — the order in the window. + Add song creates the next folder itself.
     By hand: a new numbered folder with the song file + a picture (jpg, png) for the cover.
     Delete a folder — the song disappears from the program.
     The cover is only for this program window — the game has no track covers.
  5. Every place needs at least one song (the game must have something to play there).
  6. CLOSE THE GAME, then press "Install into game". The program writes the songs straight into
     the game folder; the first time it keeps a copy of the original files (folder data\backup).
  7. Start the game. Racing — your songs, the track pop-up shows their names.
  After any change (ticks, songs, another profile) — "Install into game" again.
  2010 and Remastered are installed separately: switch the game and press "Install into game" once more.

RESTORE ORIGINAL
  "Restore original" puts the game's own music files back, byte for byte, from data\backup.
  Steam "Verify integrity of game files" also brings back the originals (your songs leave the game —
  press "Install into game" again). After a game update the program notices it and takes the new files
  as the originals.

OFFLINE
  The program changes the game's music files. Online (races with other players, Autolog) — at your own risk:
  to be safe, press "Restore original" before you play online.

GAME IN PROGRAM FILES (EA app)
  If the game sits in Program Files, Windows doesn't let the program write there — the window says
  "No access to the game folder". Close the program and run it as administrator
  (right-click the exe → "Run as administrator").

"WINDOWS PROTECTED YOUR PC" / "UNKNOWN PUBLISHER"
  The program is not signed with a paid certificate, so Windows SmartScreen warns about it.
  Click "More info" → "Run anyway". The source code is in the "source" folder.

WHAT IS IN THE FOLDER
  Hot Pursuit Soundtrack.exe   the program
  app\web                      the window (pages, texts in 14 languages)
  app\encoder                  EA audio encoder from Frosty Editor's Sound Editor plugin — turns a song into the game's format
  app\yt-dlp.exe               downloads songs from YouTube / YT Music (Unlicense)
  source\                      source code of this program (GPL v3)
  README\                      this text in other languages
  data\                        created on first start: your settings, copies of the game's original files, songs in the game's format, log
  Music\                       your songs, one numbered folder each: song file, cover, song.json (artist, title)
  THIRD-PARTY.txt              what we use, authors, licenses, links
  No files of the game or of EA are shipped.

IF SOMETHING DOESN'T WORK
  - The log is data\log.txt ("Log" in "Game & profiles").
  - "Close the game and try again" — the game was running and kept its files locked.
  - Music didn't change — was the game closed while installing? Is the right game selected (2010 / Remastered)?
  - To start over: press "Restore original", close the program and delete the "data" folder (songs in Music stay).
  - Report a bug (at the bottom of the window) — describe what you did and paste the end of the log.

REMOVE
  Press "Restore original" in each game (2010 and Remastered), then delete this folder.
  Already deleted the folder? Steam "Verify integrity of game files" brings the original music back.

---------------------------------------------------------------------
Need for Speed and Hot Pursuit are trademarks of Electronic Arts Inc.
This tool is not made, approved or supported by Electronic Arts, Criterion Games or Stellar Entertainment.
Credits and licenses: THIRD-PARTY.txt and "Credits" in ⚙ Settings.
