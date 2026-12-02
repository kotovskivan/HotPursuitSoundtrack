// Hot Pursuit Soundtrack на SteamOS / Linux — программа под Proton (Wine). 02.12.2026, первый выпуск (Ваня: «всю хуйню туда пихаем что делали»).
// Основа — Linux.cs Unbound Soundtrack 1.0.6, только общее: пути Linux <-> Wine, библиотеки Steam и SD-карта, папки — в файловом менеджере Linux,
// «игра запущена» и «окно открыто» — по /proc. Ключа, ModData, CryptBase и строки запуска у HP нет: программа сама переписывает файлы музыки
// в папке игры (Hp.cs), игра под Proton читает их как свои.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

static class Lx
{
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern IntPtr GetModuleHandleW(string n);
    [DllImport("kernel32.dll", CharSet = CharSet.Ansi, BestFitMapping = false)] static extern IntPtr GetProcAddress(IntPtr m, string n);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "wine_get_unix_file_name")] static extern IntPtr wine_get_unix_file_name(string dos);
    [DllImport("kernel32.dll")] static extern IntPtr GetProcessHeap();
    [DllImport("kernel32.dll")] static extern bool HeapFree(IntPtr h, int f, IntPtr p);
    [DllImport("ntdll.dll", EntryPoint = "wine_get_version", CallingConvention = CallingConvention.Cdecl)] static extern IntPtr wine_get_version();

    // игры в Steam: папка compatdata/<appid> — признак, что игра (или ее Proton) запущена; exe — имя процесса игры
    static readonly Dictionary<string, string[]> GameProc = new Dictionary<string, string[]> {
        { "hp2010", new[] { "NFS11.exe", "compatdata/47870/" } },
        { "hpr", new[] { "NFS11Remastered.exe", "compatdata/1328660/" } } };

    public static readonly bool Wine = Detect();
    static bool Detect()
    {
        try { IntPtr nt = GetModuleHandleW("ntdll.dll"); return nt != IntPtr.Zero && GetProcAddress(nt, "wine_get_version") != IntPtr.Zero; }
        catch { return false; }
    }
    public static string WineVersion() { try { return Marshal.PtrToStringAnsi(wine_get_version()); } catch { return "?"; } }

    // ---------- пути Linux <-> Wine ----------
    // Z: в Proton — корень Linux (/). Свой путь человек может ввести и как /home/deck/..., и как ~/...
    public static string FromUnix(string u)
    {
        if (string.IsNullOrEmpty(u)) return u;
        if (u == "~" || u.StartsWith("~/")) { string h = UnixHome; if (h != null) u = h + u.Substring(1); }
        return u.StartsWith("/") ? "Z:" + u.Replace('/', '\\') : u;
    }
    public static string ToUnix(string dos)
    {
        if (string.IsNullOrEmpty(dos)) return dos;
        try
        {
            IntPtr p = wine_get_unix_file_name(dos);
            if (p != IntPtr.Zero)
            {
                int n = 0; while (Marshal.ReadByte(p, n) != 0) n++;
                var b = new byte[n]; Marshal.Copy(p, b, 0, n); HeapFree(GetProcessHeap(), 0, p);
                return Encoding.UTF8.GetString(b);   // имена с кириллицей: Linux — UTF-8
            }
        }
        catch { }
        return dos.StartsWith("Z:", StringComparison.OrdinalIgnoreCase) ? dos.Substring(2).Replace('\\', '/') : null;
    }
    // домашняя папка Linux (/home/deck): Proton кладет ее в WINE_HOST_HOME, Wine — в WINEHOMEDIR (\??\Z:\home\deck)
    public static string UnixHome
    {
        get
        {
            string h = Environment.GetEnvironmentVariable("WINE_HOST_HOME");
            if (!string.IsNullOrEmpty(h) && h.StartsWith("/")) return h.TrimEnd('/');
            string w = Environment.GetEnvironmentVariable("WINEHOMEDIR");
            if (!string.IsNullOrEmpty(w)) { string u = ToUnix(w.Replace(@"\??\", "")); if (u != null) return u.TrimEnd('/'); }
            return null;
        }
    }
    public static string Home { get { string u = UnixHome; return u == null ? null : FromUnix(u); } }

    // ---------- Steam на Linux ----------
    static List<string> SteamRoots()
    {
        var r = new List<string>();
        string c = Environment.GetEnvironmentVariable("STEAM_COMPAT_CLIENT_INSTALL_PATH"); if (!string.IsNullOrEmpty(c)) r.Add(c);
        string h = UnixHome;
        if (h != null) foreach (string s in new[] { "/.local/share/Steam", "/.steam/steam", "/.steam/root", "/.var/app/com.valvesoftware.Steam/.local/share/Steam", "/snap/steam/common/.local/share/Steam" }) r.Add(h + s);
        return r.Select(FromUnix).Where(d => { try { return Directory.Exists(d); } catch { return false; } }).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }
    public static List<string> SteamLibraries()
    {
        var libs = new List<string>();
        foreach (string root in SteamRoots())
        {
            libs.Add(root);
            string vdf = Path.Combine(root, "steamapps", "libraryfolders.vdf");
            try
            {
                if (File.Exists(vdf))
                    foreach (Match m in Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s*\"([^\"]+)\""))
                    { string p = m.Groups[1].Value.Replace("\\\\", "\\"); libs.Add(p.StartsWith("/") ? FromUnix(p) : p); }
            }
            catch { }
        }
        foreach (string mnt in Mounts()) { libs.Add(mnt); libs.Add(Path.Combine(mnt, "SteamLibrary")); }
        return Unique(libs.Distinct(StringComparer.OrdinalIgnoreCase).ToList());
    }
    // SD-карта и другие диски: /run/media/<пользователь>/<диск> (SteamOS), /media/<пользователь>/<диск>
    public static List<string> Mounts()
    {
        var res = new List<string>();
        foreach (string top in new[] { "/run/media", "/media", "/mnt" })
            try
            {
                string d = FromUnix(top); if (!Directory.Exists(d)) continue;
                foreach (string u in Directory.GetDirectories(d))
                {
                    if (File.Exists(Path.Combine(u, "steamapps", "libraryfolders.vdf")) || Directory.Exists(Path.Combine(u, "steamapps"))) { res.Add(u); continue; }
                    try { foreach (string disk in Directory.GetDirectories(u)) res.Add(disk); } catch { }
                }
            }
            catch { }
        return Unique(res);
    }
    // одна папка Linux под разными путями (ссылки ~/.steam/steam, ~/.steam/root → ~/.local/share/Steam; SD /run/media/<метка> → /run/media/deck/<метка>):
    // остается первый путь, порядок тот же. Сверяем «устройство:inode» (stat -L) одной командой Linux; не ответил за 5 с — только по пути Linux
    static int uniqueN; static bool uniqueOff;
    static List<string> Unique(List<string> dirs)
    {
        if (!Wine || dirs.Count < 2) return dirs;
        try
        {
            var unix = dirs.Select(d => Directory.Exists(d) ? ToUnix(d) : null).ToList();
            var ask = unix.Where(u => u != null).Distinct().ToList(); var id = new Dictionary<string, string>();
            if (ask.Count > 1 && !uniqueOff)
            {
                string outp = null, name = "unique-" + Interlocked.Increment(ref uniqueN);
                var th = new Thread(() => { try { outp = Sh(name, "for p in " + string.Join(" ", ask.Select(Q)) + "; do stat -L -c %d:%i -- \"$p\" 2>/dev/null || echo; done"); } catch (Exception e) { App.Log("same folders: " + e.Message); } }) { IsBackground = true };
                th.Start();
                if (!th.Join(5000)) { uniqueOff = true; App.Log("same folders: no answer from Linux"); }
                else if (outp != null)
                {
                    string[] ids = outp.Split('\n');
                    for (int i = 0; i < ask.Count && i < ids.Length; i++) if (ids[i].Trim().Length > 0) id[ask[i]] = ids[i].Trim();
                }
            }
            var seen = new HashSet<string>(); var res = new List<string>(); string v;
            for (int i = 0; i < dirs.Count; i++) if (unix[i] == null || seen.Add(id.TryGetValue(unix[i], out v) ? v : unix[i])) res.Add(dirs[i]);
            return res;
        }
        catch (Exception e) { App.Log("same folders: " + e.Message); return dirs; }
    }

    // диски Wine → папки Linux (показ путей в окне: D:\… на SD-карте — это /run/media/…)
    public static Dictionary<string, string> Drives()
    {
        var r = new Dictionary<string, string>();
        try
        {
            foreach (var d in DriveInfo.GetDrives())
            {
                string l = d.Name.Substring(0, 1).ToUpperInvariant();
                if (l == "Z") continue;
                string u = ToUnix(l + @":\");
                if (!string.IsNullOrEmpty(u) && u.StartsWith("/")) r[l] = u.TrimEnd('/');
            }
        }
        catch (Exception e) { App.Log("drives: " + e.Message); }
        return r;
    }

    // ---------- папки — в файловом менеджере Linux (Dolphin), не в Проводнике Wine ----------
    public static void Open(string path)
    {
        if (File.Exists(path)) path = Path.GetDirectoryName(path);
        // winebrowser ждет file:// с путем Windows (file:///Z:/home/...) и сам переводит его в путь Linux для xdg-open
        string url = new Uri(Path.GetFullPath(path)).AbsoluteUri;
        App.Log("open folder: " + url);
        Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "winebrowser.exe"), "\"" + url + "\"") { UseShellExecute = false, CreateNoWindow = true });
    }

    static string Q(string s) { return "'" + s.Replace("'", "'\\''") + "'"; }
    // Команда Linux из Wine: Process.Start(Z:\bin\sh) НЕ ждет ее — процесс Linux уходит в фон, код выхода и вывод теряются.
    // Поэтому скрипт сам пишет вывод и код выхода в файлы, а мы ждем файл с кодом
    static string Sh(string name, string body)
    {
        string script = Path.Combine(App.DataDir, name + ".sh"), outF = Path.Combine(App.DataDir, name + ".out"), errF = Path.Combine(App.DataDir, name + ".err"), rcF = Path.Combine(App.DataDir, name + ".rc");
        foreach (string f in new[] { outF, errF, rcF, rcF + ".tmp" }) if (File.Exists(f)) File.Delete(f);
        string rcU = ToUnix(rcF);
        File.WriteAllText(script, "(\nset -e\n" + body + "\n) > " + Q(ToUnix(outF)) + " 2> " + Q(ToUnix(errF)) + "\necho $? > " + Q(rcU + ".tmp") + "\nmv -f -- " + Q(rcU + ".tmp") + " " + Q(rcU) + "\n", new UTF8Encoding(false));
        Process.Start(new ProcessStartInfo(@"Z:\bin\sh", "\"" + ToUnix(script) + "\"") { UseShellExecute = false, CreateNoWindow = true });
        var until = DateTime.Now.AddMinutes(2);
        while (!File.Exists(rcF)) { if (DateTime.Now > until) throw new Exception(name + ": no answer from Linux"); Thread.Sleep(100); }
        int rc; string rcs = File.ReadAllText(rcF).Trim(); if (!int.TryParse(rcs, out rc)) rc = -1;
        string outp = File.Exists(outF) ? File.ReadAllText(outF, Encoding.UTF8) : "", err = File.Exists(errF) ? File.ReadAllText(errF, Encoding.UTF8) : "";
        foreach (string f in new[] { outF, errF, rcF, script }) try { File.Delete(f); } catch { }
        if (rc != 0) { App.Log(name + ".sh exit " + rcs + ": " + err); throw new Exception(name + ": " + err.Trim()); }
        return outp;
    }

    // процессы Linux — через /proc (команда Linux не нужна). f(аргументы процесса) == true — нашли. Не Wine / ошибка / дольше 5 с — false
    static bool AnyProc(Func<string, bool> f)
    {
        if (!Wine) return false;
        bool hit = false;
        var th = new Thread(() =>
        {
            try
            {
                foreach (string d in Directory.GetDirectories(@"Z:\proc"))
                {
                    string n = Path.GetFileName(d); if (n.Length == 0 || !char.IsDigit(n[0])) continue;
                    string cl;
                    try { using (var fs = new FileStream(Path.Combine(d, "cmdline"), FileMode.Open, FileAccess.Read)) using (var r = new StreamReader(fs, Encoding.UTF8)) cl = r.ReadToEnd(); } catch { continue; }
                    if (cl.Length > 0 && f(cl)) { hit = true; return; }
                }
            }
            catch { }
        }) { IsBackground = true };
        th.Start();
        return th.Join(5000) && hit;
    }
    // игра запущена? Под Linux файлы игры НЕ заняты, пока она работает (у игры свой Proton и свой wineserver) — запись прошла бы молча,
    // а игра со старым списком песен в памяти могла упасть. Поэтому смотрим процессы: exe игры или папка ее Proton (compatdata/<appid>)
    public static bool GameRunning(string kind)
    {
        string[] m; if (kind == null || !GameProc.TryGetValue(kind, out m)) return false;
        return AnyProc(cl => m.Any(x => cl.IndexOf(x, StringComparison.OrdinalIgnoreCase) >= 0));
    }
    // окно программы еще открыто? На SteamOS окно открывает лаунчер steamos/start.sh (программа — с --no-window) браузером со своим
    // профилем «…hot-pursuit-soundtrack-window…»: --profile <папка> / --user-data-dir=<папка>. Пока висит окно Firefox «Покинуть страницу?»,
    // страница молчит — без этой проверки через 3 мин тишины программа выходила при открытом окне
    public static bool WindowAlive() { return AnyProc(cl => WindowArgs(cl.Split('\0'))); }
    static bool WindowArgs(string[] a)
    {
        const string mark = "hot-pursuit-soundtrack-window";
        for (int i = 0; i < a.Length; i++)
            if ((a[i] == "--profile" && i + 1 < a.Length && a[i + 1].Contains(mark)) || ((a[i].StartsWith("--profile=") || a[i].StartsWith("--user-data-dir=")) && a[i].Contains(mark))) return true;
        return false;
    }
}
