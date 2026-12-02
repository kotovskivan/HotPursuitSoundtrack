HOT PURSUIT SOUNDTRACK  v1.0
Le tue canzoni in Need for Speed Hot Pursuit (2010) e Hot Pursuit Remastered — un solo programma per entrambi i giochi.
Strumento gratuito fatto da fan: Kitivski + Claude. NON affiliato a Electronic Arts, Criterion Games o Stellar Entertainment.
Sito: https://kotovskivan.github.io/HotPursuitSoundtrack/
Traduzione fatta con l'IA (Claude).

=====================================================================
COSA FA
  - Attivare e disattivare i brani del gioco: 27 brani delle gare e 6 degli inseguimenti.
  - Aggiungere le tue canzoni (mp3, flac, wav, ogg, m4a) come brani NUOVI. Il riquadro del brano nel gioco
    mostra il tuo titolo e artista.
  - Cinque posti, ognuno con le sue canzoni: GARE (con duelli e online), PROVA A TEMPO, RAPID RESPONSE,
    GUIDA LIBERA, INSEGUIMENTO (eventi Hot Pursuit e Interceptor, e inseguimenti).
  - «Inseguimento: avvio dolce» — in un inseguimento la canzone sale dal silenzio in 0–10 secondi
    invece di partire subito a tutto volume.
  - Canzoni da YouTube / YT Music: un link a una canzone, una playlist o un album.
    Se è un videoclip, il programma prende la stessa canzone da YT Music — senza intro e scenette del video.
  - Spotify e Deezer: un link a una canzone, un album o una playlist (Spotify — fino a 100 canzoni per link; una playlist più grande —
    come file .csv da exportify.app). Da lì arriva solo la lista — le canzoni vengono scaricate da YT Music.
  - Volume di ogni canzone: 0–300 %, «Auto» e protezione dalla saturazione.
  - Ricerca, filtro, «Seleziona» più canzoni → «Azioni sulle selezionate»: dove suona, attiva / disattiva ovunque, volume, elimina.
  - Profili: set di brani diversi, si cambiano con un clic.
  - 2010 e Remastered: il selettore in «Gioco e profili». Ogni gioco tiene la sua copia dei file originali.
  - La finestra parla 14 lingue e somiglia al menu del gioco. Le animazioni si possono disattivare (⚙ Impostazioni).
  - Steam Deck / SteamOS: uno zip a parte — HotPursuitSoundtrack-1.0-SteamOS.zip (con il suo README).

TI SERVE
  - Windows 10 o 11 (Microsoft Edge è integrato — la finestra lo usa).
  - Need for Speed Hot Pursuit Remastered (Steam o EA app) e / o Need for Speed Hot Pursuit 2010 (Steam).
  - Nient'altro: niente Frosty, niente mod manager, niente Python o .NET.

COME SI USA
  1. Estrai TUTTO lo zip in una cartella normale (Desktop, Documenti, D:\Mods…),
     non in Program Files.
  2. Avvia «Hot Pursuit Soundtrack.exe».
  3. Scegli la lingua e accetta le condizioni. Il programma trova il gioco da solo
     (prima Remastered). Non è quello giusto — «Gioco e profili» → Gioco: 2010 / Remastered,
     oppure ⚙ Impostazioni (in basso) → Cartella del gioco.
  4. + Aggiungi canzone → scegli un file → spunta dove suona → Salva.
     Oppure ▶ Da YT Music / ♫ Da Spotify / ♫ Da Deezer → incolla un link.
     Tutte le canzoni stanno nella cartella «Music» accanto al programma, una cartella numerata per canzone:
     Music\1\, Music\2\… — l'ordine nella finestra. «+ Aggiungi canzone» crea da sola la cartella successiva.
     A mano: una nuova cartella numerata con il file della canzone + un'immagine (jpg, png) per la copertina.
     Elimini una cartella — la canzone sparisce dal programma.
     La copertina serve solo alla finestra del programma — il gioco non ha copertine dei brani.
  5. Ogni posto ha bisogno di almeno una canzone (il gioco deve poter suonare qualcosa lì).
  6. CHIUDI IL GIOCO, poi premi «Installa nel gioco». Il programma scrive le canzoni direttamente nella
     cartella del gioco; la prima volta tiene una copia dei file originali (cartella data\backup).
  7. Avvia il gioco. In gara — le tue canzoni, il riquadro del brano mostra i loro nomi.
  Dopo ogni modifica (spunte, canzoni, altro profilo) — di nuovo «Installa nel gioco».
  2010 e Remastered si installano separatamente: cambia gioco e premi ancora «Installa nel gioco».

RIPRISTINA ORIGINALE
  «Ripristina originale» rimette i file musicali del gioco, byte per byte, da data\backup.
  «Verifica l'integrità dei file di gioco» su Steam rimette anch'esso gli originali (le tue canzoni escono dal gioco —
  premi di nuovo «Installa nel gioco»). Dopo un aggiornamento del gioco il programma se ne accorge e prende i nuovi file
  come originali.

OFFLINE
  Il programma cambia i file musicali del gioco. Online (gare con altri giocatori, Autolog) — a tuo rischio:
  per sicurezza premi «Ripristina originale» prima di giocare online.

GIOCO IN PROGRAM FILES (EA app)
  Se il gioco è in Program Files, Windows non lascia scrivere il programma lì — la finestra dice
  «Nessun accesso alla cartella del gioco». Chiudi il programma e avvialo come amministratore
  (clic destro sull'exe → «Esegui come amministratore»).

"PC PROTETTO DA WINDOWS" / "AUTORE SCONOSCIUTO"
  Il programma non è firmato con un certificato a pagamento, quindi Windows SmartScreen mostra un avviso.
  Clicca su "Ulteriori informazioni" → "Esegui comunque". Il codice sorgente è nella cartella "source".

COSA C'È NELLA CARTELLA
  Hot Pursuit Soundtrack.exe   il programma
  app\web                      la finestra (pagine, testi in 14 lingue)
  app\encoder                  encoder audio EA dal plugin Sound Editor di Frosty Editor — converte la canzone nel formato del gioco
  app\yt-dlp.exe               scarica canzoni da YouTube / YT Music (Unlicense)
  source\                      codice sorgente del programma (GPL v3)
  README\                      questo testo in altre lingue
  data\                        creata al primo avvio: impostazioni, copie dei file originali del gioco, canzoni nel formato del gioco, log
  Music\                       le tue canzoni, una cartella numerata ciascuna: file, copertina, song.json (artista, titolo)
  THIRD-PARTY.txt              cosa usiamo, autori, licenze, link
  Nessun file del gioco o di EA è incluso.

SE QUALCOSA NON VA
  - Il log è data\log.txt («Log» in «Gioco e profili»).
  - «Chiudi il gioco e riprova» — il gioco era aperto e bloccava i suoi file.
  - La musica non è cambiata — il gioco era chiuso durante l'installazione? È scelto il gioco giusto (2010 / Remastered)?
  - Ricominciare da zero: «Ripristina originale», chiudi il programma ed elimina la cartella «data» (le canzoni in Music restano).
  - «Segnala un bug» (in basso nella finestra) — descrivi cosa hai fatto e incolla la fine del log.

RIMUOVERE
  Premi «Ripristina originale» in ogni gioco (2010 e Remastered), poi elimina questa cartella.
  Cartella già eliminata? «Verifica l'integrità dei file di gioco» su Steam rimette la musica originale.

---------------------------------------------------------------------
Need for Speed e Hot Pursuit sono marchi di Electronic Arts Inc.
Questo strumento non è creato, approvato né supportato da Electronic Arts, Criterion Games o Stellar Entertainment.
Crediti e licenze: THIRD-PARTY.txt e «Crediti» in ⚙ Impostazioni.
