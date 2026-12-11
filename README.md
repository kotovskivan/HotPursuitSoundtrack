# Hot Pursuit Soundtrack

Your own songs in **Need for Speed Hot Pursuit (2010)** and **Hot Pursuit Remastered** (PC) — one program for both games.
Free fan-made tool by **Kitivski + Claude** (Claude — AI by Anthropic). Not affiliated with Electronic Arts, Criterion Games or Stellar Entertainment.

- Add your songs (mp3, flac, wav, ogg, m4a) as **new tracks** — the in-race track pop-up shows your title and artist. The game's
  27 race tracks and 6 pursuit tracks stay; turn any of them on or off.
- **Five places:** races (with duels and online), time trial, Rapid Response, free drive, pursuit — tick where each song plays.
- **Pursuit: smooth start** — in a pursuit your song fades in from silence over 0–10 s instead of bursting in.
- Songs from **YouTube / YT Music** (via yt-dlp), **Spotify** and **Deezer** (only the list comes from there, the songs are downloaded from YT Music).
- **Song volume** 0–300 % with Auto and overload protection; profiles; search, filter, select several; interface in **14 languages**.
- **Restore original** — the game's own music back in one click, byte for byte. Steam "Verify integrity" also brings it back.
- **Steam Deck / SteamOS** — a separate zip with a launcher (Proton from Steam). No launch options needed.
- No Frosty, no mod manager. **Online — at your own risk:** press Restore original before playing online.

**Download:** [**HotPursuitSoundtrack.zip** (latest)](https://github.com/kotovskivan/HotPursuitSoundtrack/releases/latest/download/HotPursuitSoundtrack.zip) ·
**Also on:** [Nexus Mods](https://www.nexusmods.com/needforspeed3hotpursuitremastered/mods/51) · [NFSMods](https://nfsmods.xyz/mod/8254) · [NFSAddons](https://www.nfsaddons.com/downloads/nfshp2010/tools/11730/hot-pursuit-soundtrack-add-your-own-music-2010-remastered.html)
**Guide with screenshots (UA/EN):** [Steam · Remastered](https://steamcommunity.com/sharedfiles/filedetails/?id=3849740870) · [Steam · 2010](https://steamcommunity.com/sharedfiles/filedetails/?id=3849741325)

**Website:** [UA](https://kotovskivan.github.io/HotPursuitSoundtrack/) · [EN](https://kotovskivan.github.io/HotPursuitSoundtrack/en/) · [DE](https://kotovskivan.github.io/HotPursuitSoundtrack/de/) · [ES](https://kotovskivan.github.io/HotPursuitSoundtrack/es/) · [FR](https://kotovskivan.github.io/HotPursuitSoundtrack/fr/) · [IT](https://kotovskivan.github.io/HotPursuitSoundtrack/it/) · [PL](https://kotovskivan.github.io/HotPursuitSoundtrack/pl/) · [PT](https://kotovskivan.github.io/HotPursuitSoundtrack/pt/) · [TR](https://kotovskivan.github.io/HotPursuitSoundtrack/tr/) · [RU](https://kotovskivan.github.io/HotPursuitSoundtrack/ru/) · [ZH](https://kotovskivan.github.io/HotPursuitSoundtrack/zh/) · [JA](https://kotovskivan.github.io/HotPursuitSoundtrack/ja/) · [KO](https://kotovskivan.github.io/HotPursuitSoundtrack/ko/) · [FI](https://kotovskivan.github.io/HotPursuitSoundtrack/fi/) ·
**All Need for Speed games:** [NFS Own Music](https://kotovskivan.github.io/NFSOwnMusic/) ·
**Also:** [Unbound Soundtrack](https://github.com/kotovskivan/UnboundSoundtrack) · [Heat Soundtrack](https://github.com/kotovskivan/HeatSoundtrack)

## How it works

`Hot Pursuit Soundtrack.exe` is a small C# (.NET Framework 4.8) program: a local HTTP server on 127.0.0.1 plus a Microsoft Edge
`--app` window for the interface (`web/`). Heavy jobs run in the same exe as `--worker`. Hot Pursuit runs on Criterion's Chameleon
engine (not Frostbite), so the program reads and writes the game files itself (`src/Hp.cs`):

- **Songs:** `UI\SONGS\<id>.SPS` — EA SNR v1 with EALayer3; your song is encoded with the EA audio encoder (`-ealayer3_int`).
- **Song list:** `UI\SONGS\SONGS.BNDL` — a BND2 v3 bundle (zlib): classes `Song` / `SongList`, objects, streams (path, volume, length).
  Playlists: 644360 races, 232450 pursuit, 367807 menu (not touched). New songs and lists get free ids (from 0x00E40000) checked against all bundles.
- **Names:** `UI\LANGUAGE\0001…0013.BNDL` — string tables; title / artist go into all 13 languages. Remastered: 64-bit layout + a debug XML block (kept and extended).
- **Places:** `GAMELOGIC\CHALLENGEDEFINITIONS.BNDL` — event XML; time trial, Rapid Response and free drive (`PatrolDefinition`) get their own
  `PlaySongList` only if their songs differ from races. Pursuit — the pursuit list (set by the exe); smooth start — a separate copy of the song with a fade-in.
- **Safety:** before the first install the originals go to `data\backup\<game>\` with a manifest (sha1); every install starts from the originals;
  a game update (new originals) is noticed. Before writing, the program checks that the game doesn't hold its files (game running → "close the game").
- **SteamOS:** `steamos/start.sh` starts the exe through Proton from Steam and opens the window in Firefox / Chromium; `src/Linux.cs` — Linux paths,
  Steam libraries and SD card, "game running" via `/proc`.

## Build

```
build.cmd "<folder with the EA encoder files>"
```
The encoder (`Tool.exe`, `libmp3lame.dll`) comes from the Sound Editor plugin of Frosty Editor
([HarGabt's Frosty Toolsuite](https://github.com/HarGabt/FrostyToolsuite)). 
- `libatrac9.dll` is our own empty stub (`stub\`, GPL v3, no Sony code): `Tool.exe` does not start without a file of this name,
  but does not use it for EALayer3. `build.cmd` builds it if `gcc` is on PATH (for example
  [w64devkit](https://github.com/skeeto/w64devkit)), otherwise copy it from the release zip.

yt-dlp: put the official `yt-dlp.exe` into `out\Hot Pursuit Soundtrack\app\`.

## Credits

[Frosty Toolsuite](https://github.com/HarGabt/FrostyToolsuite) — the EA audio encoder · [yt-dlp](https://github.com/yt-dlp/yt-dlp) ·
[vgmstream](https://github.com/vgmstream/vgmstream) and [Ghidra](https://github.com/NationalSecurityAgency/ghidra) — how the game's music works.

License: **GNU GPL v3** — use it, share it, change it; keep the credit "Kitivski + Claude" and the source open.
Need for Speed and Hot Pursuit are trademarks of Electronic Arts Inc.

## Changelog

- **1.0** (2026-12-02) — first release.
