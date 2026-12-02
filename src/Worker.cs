// Рабочий процесс (отдельный от окна): задания extract (список песен игры), build (кодирование своих песен + установка в игру), restore (вернуть оригиналы).
// Окну пишет строки: STEP <шаг> / PCT <0-100> / ERR <ключ> [подробность] / OK <json>. Устройство игры и запись файлов — Hp.cs.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

static class Worker
{
    static Dictionary<string, object> job;

    public static void Say(string s) { Console.WriteLine(s); Console.Out.Flush(); App.Log("worker> " + s); }
    static void Tell(string step, int done, int all) { Console.WriteLine("STEP " + step); Console.WriteLine("PCT " + (100 * done / Math.Max(1, all))); Console.Out.Flush(); }

    public static int Run(string jobPath)
    {
        try { Console.SetOut(new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false)) { AutoFlush = true }); } catch { }
        try
        {
            job = App.Json.Deserialize<Dictionary<string, object>>(File.ReadAllText(jobPath, Encoding.UTF8));
            string task = (string)job["task"];
            var mx = new System.Threading.Mutex(false, MutexName);
            bool got; try { got = mx.WaitOne(0); } catch (System.Threading.AbandonedMutexException) { got = true; }
            if (!got) { mx.Dispose(); throw new UserError("busyOld"); }
            busyMutex = mx;
            object par; if (job.TryGetValue("parent", out par) && par != null) WatchParent(Convert.ToInt32(par));
            App.Log("worker start: " + task);
            if (task == "extract") Extract();
            else if (task == "build") Build();
            else if (task == "restore") Restore();
            else throw new Exception("unknown task " + task);
            return 0;
        }
        catch (UserError e) { App.Log("worker user error: " + e); Say("ERR " + e.Key + (e.Arg != null ? " " + e.Arg.Replace("\n", " ") : "")); return 2; }
        catch (UnauthorizedAccessException e) { App.Log("worker: " + e); Say("ERR noWrite " + e.Message.Replace("\n", " ")); return 1; }
        catch (IOException e)
        {
            App.Log("worker: " + e);
            int hr = System.Runtime.InteropServices.Marshal.GetHRForException(e) & 0xFFFF;   // 32 / 33 — файл занят (игра запущена)
            Say((hr == 32 || hr == 33 ? "ERR gameRunning " : "ERR crash IOException: ") + e.Message.Replace("\n", " ")); return 1;
        }
        catch (Exception e) { App.Log("worker crash: " + e); Say("ERR crash " + e.GetType().Name + ": " + e.Message.Replace("\n", " ")); return 1; }
        finally { if (busyMutex != null) try { busyMutex.ReleaseMutex(); } catch { } }
    }

    // программа закрылась — выходим и мы (и гасим кодировщик). Файлы игры пишутся в самом конце, через .tmp + замену.
    static void WatchParent(int pid)
    {
        System.Diagnostics.Process parent;
        try { parent = System.Diagnostics.Process.GetProcessById(pid); } catch { Environment.Exit(3); return; }
        new System.Threading.Thread(() =>
        {
            try { parent.WaitForExit(); } catch { return; }
            App.Log("worker: program closed - stopping");
            try { var c = Audio.Current; if (c != null && !c.HasExited) c.Kill(); } catch { }
            Environment.Exit(3);
        }) { IsBackground = true }.Start();
    }

    public static string MutexName { get { return "HotPursuitSoundtrack-worker-" + (App.Root.ToLowerInvariant().GetHashCode() & 0x7fffffff); } }
    static System.Threading.Mutex busyMutex;

    static HpGame Game()
    {
        var g = HpGame.At((string)job["game"]);
        if (g == null) throw new UserError("noGame");
        return g;
    }

    // ---------- список песен игры -> data\ui\tracks.json ----------
    static void Extract()
    {
        var g = Game();
        Tell("read", 0, 1);
        var tracks = HpInstall.GameTracks(g);
        App.WriteJson(Path.Combine(App.UiDir, "tracks.json"), new Dictionary<string, object> {
            { "app", App.Version }, { "fingerprint", job.ContainsKey("fingerprint") ? job["fingerprint"] : Find.Fingerprint(g.Dir) }, { "kind", g.Kind }, { "tracks", tracks } });
        Tell("read", 1, 1);
        Say("OK " + App.Json.Serialize(new Dictionary<string, object> { { "tracks", tracks.Count }, { "kind", g.Kind } }));
    }

    // ---------- сборка: свои песни -> .sps, потом SONGS.BNDL + языки + .sps в игру ----------
    static void Build()
    {
        var g = Game();
        var songs = ((ArrayList)job["songs"]).Cast<Dictionary<string, object>>().ToList();
        var choice = job.ContainsKey("choice") && job["choice"] != null ? (Dictionary<string, object>)job["choice"] : new Dictionary<string, object>();
        // песни игры: по умолчанию — как в игре (tracks.json: def); выбор человека — choice[slot] = [гонки, погоня, на время, RR, свободная езда]
        // (короче 5 — сохранено до 21.11: виды гонок = гонки)
        var tracks = HpInstall.GameTracks(g);
        var game = new List<uint>[HpPlace.N]; for (int p = 0; p < HpPlace.N; p++) game[p] = new List<uint>();
        foreach (var t in tracks)
        {
            string slot = (string)t["slot"]; var f = (bool[])((bool[])t["def"]).Clone();
            object o; if (choice.TryGetValue(slot, out o) && o is ArrayList && ((ArrayList)o).Count >= 2)
            { var a = (ArrayList)o; for (int p = 0; p < HpPlace.N; p++) f[p] = Convert.ToBoolean(a[p < a.Count ? p : 0]); }
            for (int p = 0; p < HpPlace.N; p++) if (f[p]) game[p].Add(uint.Parse(slot));
        }
        var own = new List<HpOwn>();
        Func<Dictionary<string, object>, bool[]> places = s => new[] { B(s, "race"), B(s, "city"), s.ContainsKey("tt") ? B(s, "tt") : B(s, "race"), s.ContainsKey("rr") ? B(s, "rr") : B(s, "race"), s.ContainsKey("free") ? B(s, "free") : B(s, "race") };
        var use = songs.Where(s => places(s).Any(x => x)).ToList();
        int i = 0;
        foreach (var s in use)
        {
            var song = new Song { id = (string)s["id"], title = S(s, "title"), artist = S(s, "artist"), vol = s.ContainsKey("vol") ? Convert.ToDouble(s["vol"]) : 1, lim = !s.ContainsKey("lim") || B(s, "lim") };
            var on = places(s); double pin = s.ContainsKey("pin") && s["pin"] != null ? Convert.ToDouble(s["pin"]) : 4;
            Tell("encode " + (i + 1) + "/" + use.Count + " " + (song.artist != "" ? song.artist + " - " : "") + song.title, i, use.Count);
            var h = new HpOwn { Key = song.id, Title = song.title, Artist = song.artist, On = on };
            double ms;
            // обычная копия — для видов гонок (и погони без плавного старта); погоня с плавным стартом — своя копия
            bool races = on[HpPlace.Race] || on[HpPlace.Tt] || on[HpPlace.Rr] || on[HpPlace.Free];
            if (races || !(on[HpPlace.Pursuit] && pin > 0)) { h.Sps = Audio.PrepareHp(song, out ms); h.LenMs = ms; }
            if (on[HpPlace.Pursuit] && pin > 0) { h.SpsPursuit = Audio.PrepareHp(song, pin, out ms); h.LenPursuitMs = ms; if (h.Sps == null) { h.Sps = h.SpsPursuit; h.LenMs = ms; } }
            own.Add(h);
            i++;
        }
        Tell("install", 0, 1);
        // 02.12 SteamOS / Linux: файлы запущенной игры под Linux не заняты — запись прошла бы молча, поэтому спрашиваем процессы (Linux.cs)
        if (Lx.GameRunning(g.Kind)) throw new UserError("gameRunning");
        var res = HpInstall.Install(g, game, own, x => App.Log("install: " + x));
        Tell("install", 1, 1);
        res["kind"] = g.Kind;
        Say("OK " + App.Json.Serialize(res));
    }

    static void Restore()
    {
        var g = Game();
        Tell("restore", 0, 1);
        if (Lx.GameRunning(g.Kind)) throw new UserError("gameRunning");   // 02.12 SteamOS / Linux (см. Build)
        HpInstall.Restore(g, x => App.Log("restore: " + x));
        Tell("restore", 1, 1);
        Say("OK " + App.Json.Serialize(new Dictionary<string, object> { { "restored", true } }));
    }

    static bool B(Dictionary<string, object> d, string k) { object o; return d.TryGetValue(k, out o) && o is bool && (bool)o; }
    static string S(Dictionary<string, object> d, string k) { object o; return d.TryGetValue(k, out o) && o != null ? o.ToString() : ""; }
}
