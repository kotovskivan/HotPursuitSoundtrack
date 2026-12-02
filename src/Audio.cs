// Своя песня (48 кГц, стерео, 16 бит — окно присылает готовый PCM) -> кодировщик EA (Tool.exe) -> .sps EALayer3 v1 (кодек 5, как песни HP 2010 / Remastered).
// Песня играет в игре целиком — один файл, без кусков старта / финиша (их делал Unbound).
using System;
using System.Diagnostics;
using System.IO;
using System.Text;

static class Audio
{
    public const int SR = 48000;

    // song.wav пишем сами (из браузера приходит готовый PCM), поэтому заголовок простой: 44 байта
    public static void WriteWav(string path, Stream pcm, long bytes)
    {
        using (var f = File.Create(path))
        {
            WriteHeader(f, bytes);
            var buf = new byte[1 << 20]; long left = bytes;
            while (left > 0) { int n = pcm.Read(buf, 0, (int)Math.Min(buf.Length, left)); if (n <= 0) break; f.Write(buf, 0, n); left -= n; }
            if (left > 0) throw new IOException("upload cut short");
        }
    }
    static void WriteHeader(Stream f, long bytes)
    {
        var w = new BinaryWriter(f, Encoding.ASCII, true);
        w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write((uint)(36 + bytes)); w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
        w.Write(16); w.Write((short)1); w.Write((short)2); w.Write(SR); w.Write(SR * 4); w.Write((short)4); w.Write((short)16);
        w.Write(Encoding.ASCII.GetBytes("data")); w.Write((uint)bytes); w.Flush();
    }

    static byte[] ReadPcm(string wav)
    {
        byte[] all = File.ReadAllBytes(wav);
        if (all.Length < 44 || Encoding.ASCII.GetString(all, 0, 4) != "RIFF") throw new Exception("bad wav " + wav);
        int p = 12;
        while (p + 8 <= all.Length)
        {
            string id = Encoding.ASCII.GetString(all, p, 4); int sz = BitConverter.ToInt32(all, p + 4);
            if (id == "data") { int n = Math.Min(sz, all.Length - p - 8); var d = new byte[n - n % 4]; Buffer.BlockCopy(all, p + 8, d, 0, d.Length); return d; }
            p += 8 + sz + (sz & 1);
        }
        throw new Exception("no data in " + wav);
    }

    // data\songs\<id>\hp\song.sps — перекодируется, только если поменялся звук или громкость (ключ в key.txt). ms — длина песни для SONGS.BNDL
    // fadeIn > 0 — копия для погони с плавным стартом (21.11, Ваня: «резко врывается»): data\songs\<id>\hp-in\song.sps
    public static string PrepareHp(Song s, out double ms) { return PrepareHp(s, 0, out ms); }
    public static string PrepareHp(Song s, double fadeIn, out double ms)
    {
        fadeIn = Math.Round(Math.Max(0, Math.Min(10, fadeIn)), 1);
        string dir = Path.Combine(App.SongsDir, s.id), enc = Path.Combine(dir, fadeIn > 0 ? "hp-in" : "hp");
        string wav = Path.Combine(dir, "song.wav");
        if (!File.Exists(wav)) throw new UserError("songMissing", s.title);
        var wi = new FileInfo(wav);
        ms = Math.Max(0, (wi.Length - 44) / 4.0 / SR * 1000.0);
        string key = wi.Length + "|" + wi.LastWriteTimeUtc.Ticks + (s.vol != 1 ? "|vol" + s.vol.ToString("0.00") + (s.vol > 1 && !s.lim ? "|nolim" : "") : "") + "|hp1" + (fadeIn > 0 ? "|in" + fadeIn.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) : "");
        string sps = Path.Combine(enc, "song.sps"), kf = Path.Combine(enc, "key.txt");
        if (File.Exists(sps) && File.Exists(kf) && File.ReadAllText(kf) == key) return sps;
        Directory.CreateDirectory(enc);
        foreach (string f in Directory.GetFiles(enc)) File.Delete(f);
        byte[] pcm = ReadPcm(wav);
        ms = pcm.Length / 4.0 / SR * 1000.0;
        if (s.vol != 1) Limiter.Apply(pcm, Math.Max(0, Math.Min(3, s.vol)), SR, s.lim);
        if (fadeIn > 0) FadeIn(pcm, fadeIn);
        string w = Path.Combine(enc, "song.wav");
        using (var f = File.Create(w)) { WriteHeader(f, pcm.Length); f.Write(pcm, 0, pcm.Length); }
        pcm = null;
        Encode(w, Path.Combine(enc, "song"));
        File.Delete(w);
        foreach (string f in Directory.GetFiles(enc, "song.sek")) File.Delete(f);
        File.WriteAllText(kf, key);
        return sps;
    }

    // нарастание с тишины за sec секунд: громкость (t/sec)² — тихо в начале, к концу быстрее (на половине −12 дБ), дальше — как есть
    static void FadeIn(byte[] pcm, double sec)
    {
        int n = Math.Min(pcm.Length / 4, (int)(sec * SR));
        for (int i = 0; i < n; i++)
        {
            double g = (double)i / n; g *= g;
            for (int c = 0; c < 2; c++) { int o = i * 4 + c * 2; short v = (short)(pcm[o] | (pcm[o + 1] << 8)); v = (short)Math.Round(v * g); pcm[o] = (byte)v; pcm[o + 1] = (byte)(v >> 8); }
        }
    }

    public static Process Current;   // кодировщик, который работает сейчас
    static void Encode(string wav, string outBase)
    {
        string tool = Path.Combine(App.EncDir, "Tool.exe");
        if (!File.Exists(tool)) throw new UserError("encoderMissing", tool);
        // кодировщик EA не понимает кириллицу в путях — запускаем из папки wav, в аргументах только имена.
        // -ealayer3_int = EALayer3 v1 (кодек 5) — формат песен HP (сверено 21.11 с UI\SONGS\*.SPS: блоки 0x48 / 0x44… / 0x45)
        var psi = new ProcessStartInfo(tool, "-sndplayer -fileformatversion1 -ealayer3_int -seekable \"" + Path.GetFileName(wav) + "\" \"-=" + Path.GetFileName(outBase) + "\"")
        { WorkingDirectory = Path.GetDirectoryName(wav), UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
        using (var p = Process.Start(psi))
        {
            Current = p;
            string o = p.StandardOutput.ReadToEnd(), e = p.StandardError.ReadToEnd();
            p.WaitForExit();
            if (p.ExitCode != 0 || !File.Exists(outBase + ".sps"))
            {
                App.Log("encoder exit " + p.ExitCode + "\n" + o + "\n" + e);
                if (p.ExitCode == -1073741515) throw new UserError("vcMissing", "Tool.exe");
                throw new UserError("encodeFailed", Path.GetFileName(wav));
            }
        }
        // проверка: заголовок SNR v1, кодек 5 (EALayer3 v1)
        var h = new byte[8]; using (var f = File.OpenRead(outBase + ".sps")) f.Read(h, 0, 8);
        if (h[0] != 0x48 || h[4] != 0x15) throw new UserError("encodeFailed", "format " + BitConverter.ToString(h));
    }
}

// ошибка, которую окно покажет на языке человека (key — ключ перевода, arg — подробность)
class UserError : Exception
{
    public string Key, Arg;
    public UserError(string key, string arg = null) : base(key + (arg != null ? ": " + arg : "")) { Key = key; Arg = arg; }
}
