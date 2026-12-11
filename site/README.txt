САЙТ HOT PURSUIT SOUNDTRACK — https://kotovskivan.github.io/HotPursuitSoundtrack/  (адрес будущий: репо еще НЕ создано)
Одна программа и одна страница на NFS Hot Pursuit 2010 и Hot Pursuit Remastered (Ваня 21.11: «для RE и 2010 будет одна страница»).
Собран 21.11.2026 по образцу сайта Heat. Выпущен 02.12.2026 (released = yes): первый экран, блок NFS Own Music, «Что будет уметь»,
«Что нужно», «Как дела». 14 языков, uk — главный. Переводы — ИИ (Claude).

ПУБЛИКАЦИЯ (первый раз, после «да» Вани) — как у Heat:
  1. gh repo create kotovskivan/HotPursuitSoundtrack --public; папка HotPursuitSoundtrack = main (пока только site\)
  2. ветка gh-pages = site\gotovo (git worktree), GitHub Pages -> gh-pages / root
  3. дальше — opublikovat.cmd (исходник site -> main, gotovo -> gh-pages)
  4. Search Console: файл googleeef38fee5f2ab13e.html уже в static (один на аккаунт); sitemap — tools\google\gapi.py

ВЫПУСК ПРОГРАММЫ
  sajt.txt: released = yes, version / size / versions; teksty: строка «log <версия>»;
  shablon.html: добавить разделы как у Heat — скрины, «Как пользоваться», помощь, «Что нового», окно «Скачать».
  Своя карточка в блоке NFS Own Music станет «Готово» сама. Хаб: igry.txt обе строки hp soon -> ready + hp_version / hp_download / hp_code.

ЧТО ГДЕ
  shablon.html  разметка и стиль (менять — Claude). Стиль — из файлов игры: черный фон, косые плашки и тонкие косые линии
                (экраны загрузки 2010), красный — гонщики, синий — полиция («мигалка» = подпись Soundtrack), жирный курсив капсом.
                Шрифт игры (UI\FONTS Remastered) — DIN-подобный; на сайте Bahnschrift (это DIN 1451, есть в Windows) — файлов шрифта нет.
  sobrat.py     сборщик -> gotovo\  (prosmotr.cmd — http://localhost:8768/)
  teksty\       14 языков. Общие строки (хаб, подвал, кнопки) взяты с сайта Heat, про HP — свои.
  static\video\hero.mp4  фон первого экрана: 26 с, 1280x544, 3,2 МБ, без звука — 7 кусков заставки 2010 (UI\MOVIES\735005.VP6:
                3.75-6.6, 10.25-14.85, 25.02-26.2, 28.65-31.1, 43.1-48.3, 48.5-53.8, 53.95-58.5 с) — без логотипов EA / Criterion,
                надписи PROTECT & SERVE и кадров-вспышек (черные / белые кадры-склейки искал по яркости, YAVG < 20 / > 200).
                VP6 ffmpeg читает только с начала (перемотка -ss ломает декодер) — сначала весь ролик в mp4, потом резать.
                Ролики Remastered — Bink 2 (KB2j), ffmpeg их не читает.
  static\img\bg.jpg      постер до видео (первый кадр hero.mp4)
  static\img\hub-hp.jpg  карточка HP: скрин Вани из Remastered (его Lancer + полиция), раскрашенный GPT — inputs\Іскри між машинами на швидкості.png;
                как вырезать — outputs\nfs-own-music\dizajn\README.txt (строка hp); то же фото — хаб img\hp.jpg, сайты Unbound / Heat.
  static\img\og.jpg, bg.jpg — полицейский Mustang из UI\MOVIES\275249.VP6 (8 с); исходник превью — outputs\nfs-hp\sajt-dizajn\og.html
  static\img\hub-unbound.jpg, hub-heat.jpg — копии с сайта Heat
  static\favicon*.png / .ico, apple-touch-icon.png   значок «HP-сигнал» (02.12; favicon.svg — тот же, на случай старых ссылок)
  og.jpg (превью ссылки 1200x630) — ЕЩЕ НЕТ: снять с первого экрана перед публикацией.

11.12: страницы берут webp (bg.webp, hub-*.webp, hub-*-s.webp), телефон — video\hero-m.mp4. Меняешь jpg / hero.mp4 — пересобрать и копии:
  ffmpeg -i bg.jpg -c:v libwebp -quality 78 bg.webp
  ffmpeg -i hero.mp4 -an -vf "crop=960:544,scale=720:408:flags=lanczos,fps=24" -c:v libx264 -preset veryslow -crf 33 -pix_fmt yuv420p -movflags +faststart hero-m.mp4
  title до 60 знаков, описание 140-160 (под поисковые запросы); h1 = heroTag + лого.

11.12: раздел 06 «Вопросы и ответы» (teksty: hFaq, q1-q4, a1-a4; .faq в shablon.html) + FAQPage в JSON-LD (sobrat.py).
