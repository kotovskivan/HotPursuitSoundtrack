// Где игра: NFS Hot Pursuit Remastered или Hot Pursuit 2010. Ищем сами (Steam-библиотеки, реестр EA, обычные места);
// не нашли — человек один раз выбирает папку, запоминаем. Frosty / Mod Manager тут нет (игра на Chameleon, файлы пишем сами — Hp.cs).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Win32;

static class Find
{
    static readonly string[] SteamDirs = { "Need For Speed Hot Pursuit Remastered", "Need for Speed Hot Pursuit" };   // сначала Remastered (Ваня 21.11)
    static readonly string[] EaNames = { "Need for Speed Hot Pursuit Remastered", "Need for Speed(TM) Hot Pursuit Remastered", "Need for Speed Hot Pursuit" };

    public static bool IsGame(string d) { try { return HpGame.At(d) != null; } catch { return false; } }
    public static string Kind(string d) { var g = HpGame.At(d); return g == null ? null : g.Kind; }
    // один вид пути: без кавычек и без косой черты на конце; корень диска «C:\» как есть
    // под Wine путь можно ввести по-линуксовому: /home/deck/... или ~/... (Z: — корень Linux; 02.12, как Unbound 1.0.6)
    public static string Norm(string p) { p = p.Trim().Trim('"').Trim(); if (Lx.Wine) p = Lx.FromUnix(p); p = Path.GetFullPath(p); return p.Length > 3 ? p.TrimEnd('\\', '/') : p; }

    public static void ResetSearch() { }

    public static string Game()
    {
        var st = Settings.Get();
        if (IsGame(st.gamePath)) return st.gamePath;
        foreach (string c in GameCandidates())
            if (IsGame(c)) { string p = Norm(c); Settings.Edit(s => s.gamePath = p); Remember(p); App.Log("game found: " + p + " (" + Kind(p) + ")"); return p; }
        return null;
    }

    // 21.11 (Ваня: «переключатель какой-то»): обе игры — 2010 и Remastered: kind -> папка (запомненная или найденная; нет — null)
    public static Dictionary<string, string> Games()
    {
        var st = Settings.Get(); var res = new Dictionary<string, string> { { "hp2010", null }, { "hpr", null } };
        if (st.games != null) foreach (var kv in st.games) if (res.ContainsKey(kv.Key) && IsGame(kv.Value) && Kind(kv.Value) == kv.Key) res[kv.Key] = kv.Value;
        if (IsGame(st.gamePath)) res[Kind(st.gamePath)] = st.gamePath;
        foreach (string c in GameCandidates())
        {
            if (res.Values.All(v => v != null)) break;
            try { if (IsGame(c)) { string p = Norm(c), k = Kind(p); if (res[k] == null) res[k] = p; } } catch { }
        }
        return res;
    }
    public static void Remember(string p) { string k = Kind(p); if (k != null) Settings.Edit(s => { if (s.games == null) s.games = new Dictionary<string, string>(); s.games[k] = p; }); }

    // «отпечаток» установленной игры: поменялся (обновление) — список песен читаем заново
    public static string Fingerprint(string game)
    {
        try
        {
            var parts = new List<string>();
            foreach (string f in Directory.GetFiles(game, "*.exe").Select(Path.GetFileName).OrderBy(x => x))
                if (f.StartsWith("NFS", StringComparison.OrdinalIgnoreCase)) { var fi = new FileInfo(Path.Combine(game, f)); parts.Add(f + ":" + fi.Length); }
            string v = Path.Combine(game, "version.txt"); if (File.Exists(v)) parts.Add(File.ReadAllText(v).Trim());
            return string.Join("|", parts);
        }
        catch { return ""; }
    }

    static IEnumerable<string> GameCandidates()
    {
        // 02.12 SteamOS / Linux (как Unbound 1.0.6): библиотеки Steam Linux и SD-карта (реестра Steam под Proton нет)
        if (Lx.Wine) foreach (string lib in Lx.SteamLibraries()) foreach (string d in SteamDirs) yield return Path.Combine(lib, "steamapps", "common", d);
        foreach (string lib in SteamLibraries()) foreach (string d in SteamDirs) yield return Path.Combine(lib, "steamapps", "common", d);
        foreach (string p in EaInstallDirs()) yield return p;
        foreach (var dr in DriveInfo.GetDrives().Where(d => d.DriveType == DriveType.Fixed && d.IsReady))
            foreach (string n in EaNames)
            {
                yield return Path.Combine(dr.Name, "Program Files", "EA Games", n);
                yield return Path.Combine(dr.Name, "Program Files (x86)", "EA Games", n);
                yield return Path.Combine(dr.Name, "EA Games", n);
                yield return Path.Combine(dr.Name, "Games", n);
            }
    }

    static IEnumerable<string> SteamLibraries()
    {
        var roots = new List<string>();
        foreach (var k in new[] { Tuple.Create(Registry.CurrentUser, @"Software\Valve\Steam", "SteamPath"),
                                  Tuple.Create(Registry.LocalMachine, @"SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath"),
                                  Tuple.Create(Registry.LocalMachine, @"SOFTWARE\Valve\Steam", "InstallPath") })
        {
            try { using (var rk = k.Item1.OpenSubKey(k.Item2)) { var v = rk == null ? null : rk.GetValue(k.Item3) as string; if (v != null) roots.Add(v.Replace('/', '\\')); } }
            catch { }
        }
        var libs = new List<string>();
        foreach (string r in roots.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            libs.Add(r);
            string vdf = Path.Combine(r, "steamapps", "libraryfolders.vdf");
            try
            {
                if (File.Exists(vdf))
                    foreach (Match m in Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s*\"([^\"]+)\""))
                        libs.Add(m.Groups[1].Value.Replace("\\\\", "\\"));
            }
            catch { }
        }
        foreach (var dr in DriveInfo.GetDrives().Where(d => d.DriveType == DriveType.Fixed && d.IsReady))
        {
            libs.Add(Path.Combine(dr.Name, "SteamLibrary")); libs.Add(Path.Combine(dr.Name, "Program Files (x86)", "Steam"));
        }
        return libs.Distinct(StringComparer.OrdinalIgnoreCase);
    }

    static IEnumerable<string> EaInstallDirs()
    {
        var res = new List<string>();
        foreach (string root in new[] { @"SOFTWARE\WOW6432Node\EA Games", @"SOFTWARE\EA Games", @"SOFTWARE\WOW6432Node\Electronic Arts", @"SOFTWARE\Electronic Arts" })
        {
            try
            {
                using (var rk = Registry.LocalMachine.OpenSubKey(root))
                {
                    if (rk == null) continue;
                    foreach (string sub in rk.GetSubKeyNames())
                    {
                        if (sub.IndexOf("Hot Pursuit", StringComparison.OrdinalIgnoreCase) < 0) continue;
                        using (var sk = rk.OpenSubKey(sub))
                        {
                            var v = sk == null ? null : (sk.GetValue("Install Dir") ?? sk.GetValue("InstallDir")) as string;
                            if (v != null) res.Add(v);
                        }
                    }
                }
            }
            catch { }
        }
        return res;
    }
}
