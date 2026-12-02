// Окна программы — как ПАУЗА игры (21.11 (шаг 2), шаг 2 дизайна «как меню игры»; стили — dialog.css).
// askYesNo({title, html, yes, no, buttons, start, cls, tall, re, onRelang, onOpen}) -> Promise<значение кнопки | false>.  no: null — одна кнопка.
// Клавиши: ↑/↓ (←/→, Tab) — выбор, Enter / пробел — нажать, Esc — «нет» (одна кнопка — она; o.esc — свое значение; 24.11).
// Было до 21.11 (шаг 2): полоса во всю ширину с лентой + глитч по айдентике Unbound (копия — outputs/nfs-hp/dizajn-okna/web-do-shag2/).
(function () {
  const tr = k => (typeof t === "function" ? t(k) : k);
  // 29.11 (из Unbound, песочница-2 п.2): «клик-щит». Клик, который закрыл окно / меню / панель песни, дальше не идет — и повторные (двойной, тройной клик) тоже:
  // пока клики идут чаще ms, щит продлевается. Было: окно уходило, второй клик попадал в строку под мышью и молча выключал трек / открывал чужую песню.
  // Ест только настоящие клики мыши (isTrusted, у click — detail > 0): el.click() из кода и Enter / Space на кнопке (detail 0) проходят.
  // gesture — щит с нажатия (pointerdown): съесть и его click, даже если кнопку держали дольше ms
  let eatUntil = 0, eatMs = 400, eatTill = false;
  window.eatClicks = (ms = 400, gesture = false) => { eatMs = ms; eatUntil = Math.max(eatUntil, performance.now() + ms); eatTill = gesture; };
  const eat = e => {
    if (!e.isTrusted || (e.type === "click" && !e.detail)) return;
    const now = performance.now(), down = e.type === "pointerdown" || e.type === "mousedown";
    if (now < eatUntil) { if (down) { eatUntil = now + eatMs; eatTill = true; } if (e.type === "click") eatTill = false; }
    else if (eatTill && !down) { if (e.type === "click") eatTill = false; }
    else { if (e.type === "pointerdown") eatTill = false; return; }
    e.preventDefault(); e.stopPropagation(); e.stopImmediatePropagation();
  };
  ["pointerdown", "mousedown", "pointerup", "mouseup", "click", "dblclick", "auxclick", "contextmenu"].forEach(t => addEventListener(t, eat, true));
  // лого справа в верхней полосе — то же, что в главном окне
  const LOGO = '<div class="hlogo" translate="no"><img src="img/logo-hp.svg" alt="HOT PURSUIT"><span class="plate">SOUNDTRACK</span></div>';
  // подвал: «фанатская программа» (как POWERED BY AUTOLOG) + подсказки клавиш
  const OWN = '<div class="pz-own" translate="no"><small>fan-made · not affiliated with EA</small><b><i></i>NFS OWN MUSIC</b></div>';
  const hint = (k, key, cls) => `<button type="button" class="h${cls ? " " + cls : ""}"><span class="k">${k}</span><span data-i18n="${key}">${tr(key)}</span></button>`;
  const SB = '<span class="sb"><i></i><i></i><i></i><b></b></span>';

  // ЛЕСЕНКА (Ваня 21.11: «наверное стоит тоже сделать лесенкой?»): строки текста и кнопки идут вдоль косого края панели (−12°, как список паузы).
  // Сдвиг строки на высоте y тела окна = (H − y) · tg 12°, H — высота тела: внизу 0, вверху ~145 px. Текст — невидимый клин .lad-f (float + shape-outside),
  // его высота = высоте текста (иначе текст растянется на всю панель); кнопки — --x. Окна с живым содержимым (onOpen: списки, поля) — текст целиком
  // отступом сверху (списки и поля под клин не подстраиваются), сетки (языки, «+») и «Дякуємо» — без лесенки.
  const K = Math.tan(12 * Math.PI / 180);
  function ladder(back) {
    const body = back.querySelector(".dlg-body"), text = back.querySelector(".dlg-text");
    if (!body || !text || !back.isConnected) return;
    const H = body.clientHeight, grid = back.matches(".dlg-lang, .dlg-pick, .dlg-thanks"), px = v => Math.max(0, v).toFixed(1) + "px";
    // сброс: клин, отступы блоков, отступ текста
    text.querySelectorAll(":scope > .lad-f, :scope > .lad-end").forEach(e => e.remove());
    for (const c of text.children) c.style.marginLeft = "";
    text.style.marginLeft = "";
    const over = () => text.scrollHeight > text.clientHeight + 2;
    let done = grid;
    if (!grid && !over()) {
      if (back.classList.contains("lad-lines") && getComputedStyle(text).display === "block") {   // простой текст — каждая строка
        const f = document.createElement("i"), end = document.createElement("i"), y0 = text.offsetTop;
        f.className = "lad-f"; f.setAttribute("aria-hidden", "true"); end.className = "lad-end"; end.style.display = "block";
        text.prepend(f); text.appendChild(end);
        // блоки со своим фоном / рамкой (желтое примечание Spotify…): клин сдвигает только строки, а фон оставался ровным и вылезал за край —
        // такой блок сдвигаем целиком по лесенке (22.11)
        const boxed = [...text.children].filter(c => { if (c === f || c === end) return false; const s = getComputedStyle(c);
          return s.backgroundColor !== "rgba(0, 0, 0, 0)" || parseFloat(s.borderLeftWidth) > 0; });
        let h = 0;
        for (let k = 0; k < 4; k++) {   // клин сужает строки → текст выше → клин еще раз по новой высоте
          const w0 = (H - y0) * K, he = Math.max(0, Math.min(h, H - y0)), w1 = (H - y0 - he) * K;
          Object.assign(f.style, { width: px(w0), height: h + "px", shapeOutside: `polygon(0 0, ${px(w0)} 0, ${px(w1)} ${he}px, 0 ${he}px)` });
          boxed.forEach(c => c.style.marginLeft = px((H - c.offsetTop) * K));
          const nh = end.offsetTop - y0;
          if (Math.abs(nh - h) < 2) break;
          h = nh;
        }
        done = !over();
        if (!done) { f.remove(); end.remove(); boxed.forEach(c => c.style.marginLeft = ""); }
      } else {   // живое содержимое (поля, списки) — по блокам
        for (const c of text.children) c.style.marginLeft = px((H - c.offsetTop) * K);
        done = !over();
        if (!done) for (const c of text.children) c.style.marginLeft = "";
      }
    }
    // текст листается (не влез) — ровным блоком под верх косого края: при прокрутке лесенка не совпала бы с краем
    if (!done) text.style.marginLeft = px(H * K);
    if (!grid) body.querySelectorAll(":scope > :not(.dlg-text):not(.dlg-btns)").forEach(e => e.style.marginLeft = px((H - e.offsetTop) * K));   // полоса и журнал «идет работа»
    if (!back.classList.contains("dlg-lang"))
      back.querySelectorAll(".dlg-btns > .dlg-btn").forEach(b => b.style.setProperty("--x", px((H - b.offsetTop - b.offsetHeight / 2) * K)));
  }
  // содержимое меняется на ходу (списки YouTube, папки) — лесенку заново, не чаще кадра
  function watchLadder(back) {
    let q = 0;
    const go = () => { if (!q) q = requestAnimationFrame(() => { q = 0; ladder(back); }); };
    const text = back.querySelector(".dlg-text");
    new ResizeObserver(go).observe(text);
    new MutationObserver(go).observe(text, { childList: true, subtree: true, characterData: true });
  }
  const ladderAll = () => document.querySelectorAll(".dlg-back:not(.out)").forEach(ladder);
  window.addEventListener("resize", () => requestAnimationFrame(ladderAll));

  // открыть: полосы въезжают (CSS .show). Если в этот момент уходит другое окно — полосы уже стоят: новое встает сразу (swap), старое прячется
  function openFx(back) {
    const prev = [...document.querySelectorAll(".dlg-back.out")];
    if (prev.length) { back.classList.add("swap"); prev.forEach(p => p.classList.add("under")); }
    back.classList.add("show");
  }
  // закрыть: полосы уезжают за 0,12 с → cb
  function closeFx(back, cb) {
    back.classList.add("out");
    setTimeout(cb, 130);
  }

  window.askYesNo = function (o) {
    return new Promise(resolve => {
      const back = document.createElement("div");
      back.className = "dlg-back" + (o.tall ? " dlg-tall" : "") + (o.cls ? " " + o.cls : "") + (o.onOpen ? "" : " lad-lines");
      // o.buttons: [{label, val}] — свои кнопки (выбор языка), o.start — какая подсвечена сначала; Esc — false
      const btns = o.buttons || [{ label: o.yes || "YES", val: true }];
      if (!o.buttons && o.no !== null) btns.push({ label: o.no || "NO", val: false });
      const canEsc = btns.length > 1;
      back.innerHTML =
        '<div class="dlg" role="alertdialog" aria-modal="true" aria-labelledby="dlg-t">' +
        '<div class="pz-pan"></div>' +
        '<div class="dlg-body">' +
        `<div class="dlg-text">${o.html || ""}</div>` +
        '<div class="dlg-btns">' + btns.map((b, i) =>
          `<button class="dlg-btn${i === (o.start > 0 ? o.start : 0) ? " focus" : ""}" data-i="${i}">${SB}<span class="lbl"></span></button>`).join("") +
        "</div></div>" +
        `<div class="pz-lbt"><h1 class="pz-t dlg-title" id="dlg-t"></h1>${LOGO}</div>` +
        `<div class="pz-lbb">${OWN}<div class="pz-hints">${hint("↵", "hSel", "h-sel")}${canEsc ? hint("Esc", "hBack", "h-back") : ""}</div></div>` +
        "</div>";
      back.querySelector(".dlg-title").textContent = o.title || "";
      back.querySelectorAll(".dlg-btn .lbl").forEach((el, i) => el.textContent = btns[i].label);
      // первые окна (соглашение → папка игры): язык можно сменить прямо там (R1-05) — переключатель в нижней полосе (index.html window.dlgLang)
      if (document.body.classList.contains("booting") && typeof window.dlgLang === "function") {
        const s = document.createElement("div"); s.className = "lang pz-lang"; back.querySelector(".pz-lbb").appendChild(s); window.dlgLang(s);
      }
      document.body.appendChild(back);
      const els = [...back.querySelectorAll(".dlg-btn")];
      let cur = 0, closed = false;
      const focus = i => { cur = (i + els.length) % els.length; els.forEach((e, k) => e.classList.toggle("focus", k === cur)); els[cur].focus({ preventScroll: true }); };
      const done = v => {
        if (closed) return; closed = true;
        document.removeEventListener("keydown", key, true);
        closeFx(back, () => back.remove());
        window.eatClicks();   // 29.11: второй клик двойного по кнопке окна — не в то, что под окном (и не в кнопку следующего окна)
        resolve(v);   // сразу: следующее окно открывается поверх, пока это уходит — «переключение»
      };
      // 29.11 (из Unbound, песочница-1 1.0.6 находка 8 — Ваня: «критическая ошибка»): Enter ×6 при первом запуске проскакивал язык и соглашение.
      // Зажатую клавишу (e.repeat) окно не принимает никогда; o.keyDelay (мс) — Enter / Space не принимать первые keyDelay после появления окна,
      // и пока их жмут чаще keyDelay (каждое лишнее нажатие продлевает); мышь — сразу
      const t0 = performance.now(); let kLast = 0;
      const keyTooSoon = e => {
        if (e.repeat) return true;
        if (!o.keyDelay) return false;
        const now = performance.now();
        if (now - Math.max(t0, kLast) < o.keyDelay) { kLast = now; return true; }
        return false;
      };
      const key = e => {
        if (e.target && e.target.tagName === "INPUT" && e.key !== "Escape") return;   // поле ввода внутри окна — клавиши его
        // переключатель языка поверх первых окон (R1-05): Esc закрывает список языков, Enter открывает его — не «Вийти» / не кнопка окна
        if (document.querySelector(".lsel.open") || (e.target && e.target.closest && e.target.closest(".lang"))) return;
        if (back.classList.contains("dlg-lang") && (e.key === "ArrowUp" || e.key === "ArrowDown")) {   // сетка языков: ↑↓ — на строку (3 в строке, первая — одна)
          e.preventDefault(); const d = e.key === "ArrowDown" ? 1 : -1;
          focus(cur === 0 ? (d > 0 ? 1 : els.length - 1) : (cur + d * 3 < 1 ? 0 : cur + d * 3 > els.length - 1 ? (d > 0 ? 0 : cur) : cur + d * 3)); return;
        }
        if (["ArrowRight", "ArrowLeft", "ArrowUp", "ArrowDown", "Tab"].includes(e.key)) { e.preventDefault(); focus(cur + (e.key === "ArrowLeft" || e.key === "ArrowUp" || e.shiftKey ? -1 : 1)); }
        else if (e.key === "Enter" || e.key === " ") { e.preventDefault(); if (!keyTooSoon(e)) press(btns[cur].val); }
        // 24.11 (из песочницы Unbound 1.0.6): Esc закрывает и окна с одной кнопкой (справка, «Дякуємо», «OK») — как ее нажатие;
        // o.esc — что вернуть на Esc, если «нет» окна что-то делает (ошибка: «Відкрити лог» — Esc его не открывает)
        else if (e.key === "Escape") { e.preventDefault(); done(o.esc !== undefined ? o.esc : canEsc ? false : btns[0].val); }
      };
      // o.canClose(v) — окно со своим полем: false — не закрывать (24.11: Enter в окне ссылок до курсора в поле закрывал его с пустым списком)
      const press = v => { if (v && o.canClose && !o.canClose(v)) return; done(v); };
      els.forEach((e, i) => { e.addEventListener("mouseenter", () => focus(i)); e.addEventListener("click", () => press(btns[i].val)); });
      back.querySelector(".h-sel").onclick = () => press(btns[cur].val);
      if (canEsc) back.querySelector(".h-back").onclick = () => done(o.esc !== undefined ? o.esc : false);   // подсказка «Esc» — как сама клавиша
      document.addEventListener("keydown", key, true);
      openFx(back);
      requestAnimationFrame(() => focus(o.start > 0 ? o.start : 0));
      // o.re() — те же {title, html, yes, no} на новом языке (язык сменили, пока окно открыто); живое содержимое (onOpen) не трогаем — для него o.onRelang
      if (o.re || o.onRelang) back._re = () => {
        if (o.re) {
          const x = o.re();
          back.querySelector(".dlg-title").textContent = x.title || "";
          if (x.html != null && !o.onOpen) back.querySelector(".dlg-text").innerHTML = x.html;
          const labels = x.buttons ? x.buttons.map(b => b.label) : [x.yes || "YES"].concat(x.no !== null ? [x.no || "NO"] : []);
          back.querySelectorAll(".dlg-btn .lbl").forEach((el, i) => { if (labels[i] != null) el.textContent = labels[i]; });
        }
        if (o.onRelang) o.onRelang(back);
      };
      if (o.onOpen) o.onOpen(back.querySelector(".dlg-text"), done);   // живое содержимое (выбор папки и т.п.)
      ladder(back);
      if (o.onOpen) watchLadder(back);
    });
  };
  window.relangDialogs = () => document.querySelectorAll(".dlg-back").forEach(b => {
    b.querySelectorAll(".pz-hints [data-i18n]").forEach(e => e.textContent = tr(e.dataset.i18n));
    if (b._re) b._re();
    ladder(b);
  });

  // «идет работа»: та же пауза, без кнопок — заголовок, шаг, полоса прогресса (pct < 0 — бегущая), внизу справа «/////»
  let busy = null;
  window.showBusy = function (title, text, stop) {   // stop = {label, fn}: кнопка «Стоп» под полосой, Esc — то же
    if (!busy) {
      busy = document.createElement("div");
      busy.className = "dlg-back dlg-busy lad-lines";
      busy.innerHTML = '<div class="dlg" role="status" aria-live="polite"><div class="pz-pan"></div>' +
        '<div class="dlg-body"><div class="dlg-text"><p class="busy-step"></p></div><div class="busy-bar"><i></i></div><div class="busy-log"></div></div>' +
        `<div class="pz-lbt"><h1 class="pz-t dlg-title"></h1>${LOGO}</div>` +
        `<div class="pz-lbb">${OWN}<div class="pz-hints"></div><div class="pz-load"><i></i><i></i><i></i><i></i><i></i></div></div></div>`;
      document.body.appendChild(busy);
      openFx(busy);
    }
    busy.querySelector(".dlg-title").textContent = title || "";
    setStop(stop);
    updateBusy(text, -1);
  };
  function setStop(o) {
    let row = busy.querySelector(".dlg-btns");
    const hints = busy.querySelector(".pz-hints");
    busy.onStop = o ? o.fn : null;
    if (!o) { if (row) row.remove(); hints.innerHTML = ""; return; }
    if (!row) {
      row = document.createElement("div"); row.className = "dlg-btns";
      row.innerHTML = `<button class="dlg-btn focus">${SB}<span class="lbl"></span></button>`;
      busy.querySelector(".dlg-body").appendChild(row);
    }
    row.querySelector(".lbl").textContent = o.label;
    row.querySelector("button").onclick = () => busy && busy.onStop && busy.onStop();
    ladder(busy);
    hints.innerHTML = `<button type="button" class="h"><span class="k">Esc</span><span></span></button>`;
    hints.querySelector("span:not(.k)").textContent = o.label;
    hints.querySelector("button").onclick = () => busy && busy.onStop && busy.onStop();
  }
  document.addEventListener("keydown", e => { if (busy && busy.onStop && e.key === "Escape") { e.preventDefault(); busy.onStop(); } }, true);
  // строка под полосой (ошибка / замена / повтор) — видно сразу, по ходу работы; kind: err | warn
  window.busyLog = function (text, kind) {
    if (!busy) return;
    const box = busy.querySelector(".busy-log"), d = document.createElement("div");
    d.className = kind || ""; d.textContent = text; box.appendChild(d); box.scrollTop = box.scrollHeight;
    ladder(busy);
  };
  window.updateBusy = function (text, pct) {
    if (!busy) return;
    if (text != null) { busy.querySelector(".busy-step").textContent = text; ladder(busy); }
    const bar = busy.querySelector(".busy-bar");
    bar.classList.toggle("run", !(pct >= 0));
    bar.querySelector("i").style.width = pct >= 0 ? Math.min(100, pct) + "%" : "";
  };
  window.hideBusy = function () {
    if (!busy) return;
    const b = busy; busy = null;
    closeFx(b, () => b.remove());
  };
})();
