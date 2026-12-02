HOT PURSUIT SOUNDTRACK  v1.0
Omat biisit Need for Speed Hot Pursuitiin (2010) ja Hot Pursuit Remasterediin — yksi ohjelma molempiin peleihin.
Ilmainen fanien tekemä työkalu: Kitivski + Claude. EI liity Electronic Artsiin, Criterion Gamesiin tai Stellar Entertainmentiin.
Sivusto: https://kotovskivan.github.io/HotPursuitSoundtrack/
Käännös tehty tekoälyllä (Claude).

=====================================================================
MITÄ SE TEKEE
  - Pelin kappaleet päälle ja pois: 27 kisakappaletta ja 6 takaa-ajokappaletta.
  - Omat biisit (mp3, flac, wav, ogg, m4a) UUSINA kappaleina. Pelin kappaleilmoitus
    näyttää oman nimesi ja esittäjäsi.
  - Viisi paikkaa, jokaisessa omat biisit: KISAT (kaksintaistelut ja online mukaan lukien), AIKA-AJO, RAPID RESPONSE,
    VAPAA AJO, TAKAA-AJO (Hot Pursuit- ja Interceptor-tapahtumat sekä takaa-ajot).
  - "Takaa-ajo: pehmeä aloitus" — takaa-ajossa biisi nousee hiljaisuudesta 0–10 sekunnissa
    sen sijaan, että alkaisi heti täysillä.
  - Biisit YouTubesta / YT Musicista: linkki biisiin, soittolistaan tai albumiin.
    Jos linkki on musiikkivideo, ohjelma ottaa saman biisin YT Musicista — ilman videon introja ja sketsejä.
  - Spotify ja Deezer: linkki biisiin, albumiin tai soittolistaan (Spotify — enintään 100 biisiä linkkiä kohden; isompi lista —
    .csv-tiedostona exportify.appista). Sieltä tulee vain lista — itse biisit ladataan YT Musicista.
  - Jokaisen biisin äänenvoimakkuus: 0–300 %, "Auto" ja ylikuormitussuoja.
  - Haku, suodatin, useamman biisin "Valitse" → "Toiminnot valituille": missä soi, päälle / pois kaikkialla, äänenvoimakkuus, poisto.
  - Profiilit: eri kappalekokoelmat, vaihto yhdellä klikkauksella.
  - 2010 ja Remastered: valitsin kohdassa "Peli ja profiilit". Jokaisella pelillä on oma kopio alkuperäisistä tiedostoista.
  - Ikkuna puhuu 14 kieltä ja näyttää pelin valikolta. Animaatiot voi sammuttaa (⚙ Asetukset).
  - Steam Deck / SteamOS: erillinen zip — HotPursuitSoundtrack-1.0-SteamOS.zip (siinä oma README).

TARVITSET
  - Windows 10 tai 11 (Microsoft Edge on valmiina — ikkuna käyttää sitä).
  - Need for Speed Hot Pursuit Remastered (Steam tai EA app) ja / tai Need for Speed Hot Pursuit 2010 (Steam).
  - Ei muuta: ei Frostya, ei modimanageria, ei Pythonia eikä .NETiä.

NÄIN KÄYTÄT
  1. Pura KOKO zip tavalliseen kansioon (Työpöytä, Tiedostot, D:\Mods…),
     ei Program Filesiin.
  2. Käynnistä "Hot Pursuit Soundtrack.exe".
  3. Valitse kieli ja hyväksy ehdot. Ohjelma löytää pelin itse
     (ensin Remastered). Väärä peli — "Peli ja profiilit" → Peli: 2010 / Remastered,
     tai ⚙ Asetukset (alhaalla) → Pelin kansio.
  4. + Lisää biisi → valitse tiedosto → merkitse, missä se soi → Tallenna.
     Tai ▶ YT Musicista / ♫ Spotifysta / ♫ Deezeristä → liitä linkki.
     Kaikki biisit ovat ohjelman vieressä kansiossa "Music", yksi numeroitu kansio biisiä kohden:
     Music\1\, Music\2\… — järjestys ikkunassa. "+ Lisää biisi" luo seuraavan kansion itse.
     Käsin: uusi numeroitu kansio, jossa biisitiedosto + kuva (jpg, png) kansikuvaksi.
     Poistit kansion — biisi katoaa ohjelmasta.
     Kansikuva on vain ohjelman ikkunaa varten — pelissä ei ole kappaleiden kansikuvia.
  5. Jokaisessa paikassa pitää olla vähintään yksi biisi (pelin pitää voida soittaa siellä jotain).
  6. SULJE PELI ja paina "Asenna peliin". Ohjelma kirjoittaa biisit suoraan pelin kansioon;
     ensimmäisellä kerralla se ottaa kopion alkuperäisistä tiedostoista (kansio data\backup).
  7. Käynnistä peli. Kisassa — sinun biisisi, kappaleilmoitus näyttää niiden nimet.
  Jokaisen muutoksen jälkeen (merkinnät, biisit, toinen profiili) — taas "Asenna peliin".
  2010 ja Remastered asennetaan erikseen: vaihda peliä ja paina "Asenna peliin" vielä kerran.

PALAUTA ALKUPERÄINEN
  "Palauta alkuperäinen" laittaa pelin omat musiikkitiedostot takaisin, tavu tavulta, kansiosta data\backup.
  Steamin "Varmista pelitiedostojen eheys" palauttaa myös alkuperäiset (biisisi lähtevät pelistä —
  paina taas "Asenna peliin"). Pelin päivityksen jälkeen ohjelma huomaa sen ja ottaa uudet tiedostot
  alkuperäisiksi.

OFFLINE
  Ohjelma muuttaa pelin musiikkitiedostoja. Online (kisat muiden pelaajien kanssa, Autolog) — omalla vastuulla:
  varmuuden vuoksi paina "Palauta alkuperäinen" ennen online-peliä.

PELI PROGRAM FILESISSA (EA app)
  Jos peli on Program Filesissa, Windows ei anna ohjelman kirjoittaa sinne — ikkuna sanoo
  "Ei pääsyä pelikansioon". Sulje ohjelma ja käynnistä se järjestelmänvalvojana
  (oikea klikkaus exeen → "Suorita järjestelmänvalvojana").

"WINDOWS SUOJASI TIETOKONETTASI" / "TUNTEMATON JULKAISIJA"
  Ohjelmaa ei ole allekirjoitettu maksullisella varmenteella, siksi Windows SmartScreen varoittaa siitä.
  Klikkaa "Lisätietoja" → "Suorita silti". Lähdekoodi on "source"-kansiossa.

MITÄ KANSIOSSA ON
  Hot Pursuit Soundtrack.exe   ohjelma
  app\web                      ikkuna (sivut, tekstit 14 kielellä)
  app\encoder                  EA:n äänikooderi Frosty Editorin Sound Editor -lisäosasta — muuntaa biisin pelin muotoon
  app\yt-dlp.exe               lataa biisejä YouTubesta / YT Musicista (Unlicense)
  source\                      ohjelman lähdekoodi (GPL v3)
  README\                      tämä teksti muilla kielillä
  data\                        syntyy ensimmäisellä käynnistyksellä: asetukset, kopiot pelin alkuperäisistä tiedostoista, biisit pelin muodossa, loki
  Music\                       omat biisisi, kukin numeroidussa kansiossa: tiedosto, kansikuva, song.json (esittäjä, nimi)
  THIRD-PARTY.txt              mitä käytämme, tekijät, lisenssit, linkit
  Pelin tai EA:n tiedostoja ei ole mukana.

JOS JOKIN EI TOIMI
  - Loki on data\log.txt ("Loki" kohdassa "Peli ja profiilit").
  - "Sulje peli ja yritä uudelleen" — peli oli käynnissä ja piti tiedostojaan lukossa.
  - Musiikki ei vaihtunut — oliko peli suljettu asennuksen aikana? Onko oikea peli valittu (2010 / Remastered)?
  - Aloita alusta: "Palauta alkuperäinen", sulje ohjelma ja poista kansio "data" (Musicin biisit jäävät).
  - "Ilmoita virheestä" (ikkunan alaosassa) — kerro, mitä teit, ja liitä lokin loppu.

POISTO
  Paina "Palauta alkuperäinen" kummassakin pelissä (2010 ja Remastered), sitten poista tämä kansio.
  Kansio jo poistettu? Steamin "Varmista pelitiedostojen eheys" palauttaa alkuperäisen musiikin.

---------------------------------------------------------------------
Need for Speed ja Hot Pursuit ovat Electronic Arts Inc:n tavaramerkkejä.
Tätä työkalua eivät ole tehneet, hyväksyneet eivätkä tue Electronic Arts, Criterion Games tai Stellar Entertainment.
Kiitokset ja lisenssit: THIRD-PARTY.txt ja "Kiitokset" kohdassa ⚙ Asetukset.
