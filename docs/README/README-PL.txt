HOT PURSUIT SOUNDTRACK  v1.0
Własne piosenki w Need for Speed Hot Pursuit (2010) i Hot Pursuit Remastered — jeden program na obie gry.
Darmowe narzędzie fanów: Kitivski + Claude. NIE jest powiązane z Electronic Arts, Criterion Games ani Stellar Entertainment.
Strona: https://kotovskivan.github.io/HotPursuitSoundtrack/
Tłumaczenie zrobione z pomocą AI (Claude).

=====================================================================
CO POTRAFI
  - Włączać i wyłączać utwory gry: 27 utworów wyścigów i 6 utworów pościgów.
  - Dodawać własne piosenki (mp3, flac, wav, ogg, m4a) jako NOWE utwory. Okienko utworu w grze
    pokazuje twój tytuł i wykonawcę.
  - Pięć miejsc, każde z własnymi piosenkami: WYŚCIGI (z pojedynkami i online), JAZDA NA CZAS, RAPID RESPONSE,
    SWOBODNA JAZDA, POŚCIGI (wydarzenia Hot Pursuit i Interceptor oraz pościgi).
  - „Pościg: płynny start” — w pościgu piosenka wchodzi z ciszy w 0–10 sekund,
    zamiast od razu na cały regulator.
  - Piosenki z YouTube / YT Music: link do piosenki, playlisty albo albumu.
    Jeśli to teledysk, program bierze tę samą piosenkę z YT Music — bez wstawek i scenek z teledysku.
  - Spotify i Deezer: link do piosenki, albumu albo playlisty (Spotify — do 100 piosenek na link; większa playlista —
    jako plik .csv z exportify.app). Stamtąd bierze się tylko lista — same piosenki są pobierane z YT Music.
  - Głośność każdej piosenki: 0–300 %, „Auto” i ochrona przed przesterowaniem.
  - Wyszukiwanie, filtr, „Zaznacz” kilka piosenek → „Działania z zaznaczonymi”: gdzie gra, włącz / wyłącz wszędzie, głośność, usuń.
  - Profile: różne zestawy utworów, przełączane jednym kliknięciem.
  - 2010 i Remastered: przełącznik w „Gra i profile”. Każda gra ma własną kopię oryginalnych plików.
  - Okno mówi w 14 językach i wygląda jak menu gry. Animacje można wyłączyć (⚙ Ustawienia).
  - Steam Deck / SteamOS: osobny zip — HotPursuitSoundtrack-1.0-SteamOS.zip (z własnym README).

CZEGO POTRZEBUJESZ
  - Windows 10 lub 11 (Microsoft Edge jest wbudowany — okno go używa).
  - Need for Speed Hot Pursuit Remastered (Steam lub EA app) i / lub Need for Speed Hot Pursuit 2010 (Steam).
  - Nic więcej: ani Frosty, ani menedżera modów, ani Pythona czy .NET.

JAK UŻYWAĆ
  1. Rozpakuj CAŁY zip do zwykłego folderu (Pulpit, Dokumenty, D:\Mods…),
     nie do Program Files.
  2. Uruchom „Hot Pursuit Soundtrack.exe”.
  3. Wybierz język, zaakceptuj warunki. Program sam znajduje grę
     (najpierw Remastered). Nie ta — „Gra i profile” → Gra: 2010 / Remastered,
     albo ⚙ Ustawienia (na dole) → Folder gry.
  4. + Dodaj piosenkę → wybierz plik → zaznacz, gdzie gra → Zapisz.
     Albo ▶ Z YT Music / ♫ Ze Spotify / ♫ Z Deezera → wklej link.
     Wszystkie piosenki mieszkają w folderze „Music” obok programu, jeden numerowany folder na piosenkę:
     Music\1\, Music\2\… — to kolejność w oknie. „+ Dodaj piosenkę” sama tworzy następny folder.
     Ręcznie: nowy numerowany folder z plikiem piosenki + obrazek (jpg, png) na okładkę.
     Usuniesz folder — piosenka znika z programu.
     Okładka jest tylko dla okna programu — gra nie ma okładek utworów.
  5. Każde miejsce potrzebuje co najmniej jednej piosenki (gra musi mieć tam co grać).
  6. ZAMKNIJ GRĘ, potem kliknij „Zainstaluj w grze”. Program zapisuje piosenki prosto do folderu gry;
     za pierwszym razem zachowuje kopię oryginalnych plików (folder data\backup).
  7. Uruchom grę. W wyścigu — twoje piosenki, okienko utworu pokazuje ich nazwy.
  Po każdej zmianie (zaznaczenia, piosenki, inny profil) — znowu „Zainstaluj w grze”.
  2010 i Remastered instaluje się osobno: przełącz grę i kliknij „Zainstaluj w grze” jeszcze raz.

PRZYWRÓĆ ORYGINAŁ
  „Przywróć oryginał” kładzie z powrotem oryginalne pliki muzyki gry, bajt w bajt, z data\backup.
  „Zweryfikuj spójność plików gry” w Steam też przywraca oryginały (twoje piosenki znikną z gry —
  znowu kliknij „Zainstaluj w grze”). Po aktualizacji gry program to zauważa i bierze nowe pliki
  jako oryginały.

OFFLINE
  Program zmienia pliki muzyki gry. Online (wyścigi z innymi graczami, Autolog) — na twoje ryzyko:
  dla pewności przed grą online kliknij „Przywróć oryginał”.

GRA W PROGRAM FILES (EA app)
  Jeśli gra leży w Program Files, Windows nie pozwala programowi tam pisać — okno powie
  „Brak dostępu do folderu gry”. Zamknij program i uruchom go jako administrator
  (prawy klik na exe → „Uruchom jako administrator”).

"SYSTEM WINDOWS OCHRONIŁ TEN KOMPUTER" / "NIEZNANY WYDAWCA"
  Program nie jest podpisany płatnym certyfikatem, więc Windows SmartScreen przed nim ostrzega.
  Kliknij "Więcej informacji" → "Uruchom mimo to". Kod źródłowy jest w folderze "source".

CO JEST W FOLDERZE
  Hot Pursuit Soundtrack.exe   program
  app\web                      okno (strony, teksty w 14 językach)
  app\encoder                  koder audio EA z wtyczki Sound Editor do Frosty Editor — zamienia piosenkę na format gry
  app\yt-dlp.exe               pobiera piosenki z YouTube / YT Music (Unlicense)
  source\                      kod źródłowy programu (GPL v3)
  README\                      ten tekst w innych językach
  data\                        powstaje przy pierwszym uruchomieniu: ustawienia, kopie oryginalnych plików gry, piosenki w formacie gry, log
  Music\                       twoje piosenki, każda w numerowanym folderze: plik, okładka, song.json (wykonawca, tytuł)
  THIRD-PARTY.txt              czego używamy, autorzy, licencje, linki
  W archiwum nie ma plików gry ani EA.

JEŚLI COŚ NIE DZIAŁA
  - Log to data\log.txt („Log” w „Gra i profile”).
  - „Zamknij grę i spróbuj ponownie” — gra była uruchomiona i blokowała swoje pliki.
  - Muzyka się nie zmieniła — czy gra była zamknięta podczas instalacji? Czy wybrana jest właściwa gra (2010 / Remastered)?
  - Zacząć od zera: „Przywróć oryginał”, zamknij program i usuń folder „data” (piosenki w Music zostają).
  - „Zgłoś błąd” (na dole okna) — opisz, co robiłeś, i wklej koniec logu.

USUNĄĆ
  Kliknij „Przywróć oryginał” w każdej grze (2010 i Remastered), potem usuń ten folder.
  Folder już usunięty? „Zweryfikuj spójność plików gry” w Steam przywróci oryginalną muzykę.

---------------------------------------------------------------------
Need for Speed i Hot Pursuit są znakami towarowymi Electronic Arts Inc.
To narzędzie nie zostało stworzone, zatwierdzone ani wspierane przez Electronic Arts, Criterion Games ani Stellar Entertainment.
Podziękowania i licencje: THIRD-PARTY.txt i „Podziękowania” w ⚙ Ustawienia.
