// Hp.cs — NFS Hot Pursuit 2010 / Remastered (движок Chameleon, Criterion): бандлы BND2, список песен SONGS.BNDL, строки языков, установка в игру.
// Устройство разобрано 21.11.2026 (паспорт igry/nfs-hp-2010/README.md): песни — UI\SONGS\<id>.SPS (EALayer3 v1), список — UI\SONGS\SONGS.BNDL
// (классы Song / SongList), названия — UI\LANGUAGE\0001..0013.BNDL. Гонки играют плейлист 644360 (XML событий), погоня — 232450 (в exe).
// 21.11: виды гонок (на время / Rapid Response / свободная езда) — свои списки + правка XML в GAMELOGIC\CHALLENGEDEFINITIONS.BNDL (ChalDefs).
// Сборка всегда идет от ОРИГИНАЛОВ (копия в data\backup\<игра>), поэтому повторная установка ничего не накапливает.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

// ---------- BND2 v3: заголовок 0x30, записи по 0x50, данные — 4 области, флаг 1 = zlib на каждый ресурс ----------
class BndRes
{
    public byte[] Entry;   // 0x50 байт записи как в файле (размеры / смещения пересчитываются при записи)
    public byte[] Data;    // область 0, распакованная (у SONGS / LANGUAGE другие области пустые)
    public ulong Id { get { return BitConverter.ToUInt64(Entry, 0); } set { Array.Copy(BitConverter.GetBytes(value), 0, Entry, 0, 8); } }
    public uint Id32 { get { return (uint)Id; } }
    public uint Type { get { return BitConverter.ToUInt32(Entry, 0x44); } }
    public uint ImportOffset { get { return BitConverter.ToUInt32(Entry, 0x40); } set { Array.Copy(BitConverter.GetBytes(value), 0, Entry, 0x40, 4); } }
    public ushort ImportCount { get { return BitConverter.ToUInt16(Entry, 0x48); } set { Array.Copy(BitConverter.GetBytes(value), 0, Entry, 0x48, 2); } }
    public BndRes Clone() { return new BndRes { Entry = (byte[])Entry.Clone(), Data = (byte[])Data.Clone() }; }
}

class Bnd2
{
    public byte[] Header;               // 0x30
    public List<BndRes> Res = new List<BndRes>();
    public byte[] Debug;                // Remastered: после данных — XML ResourceStringTable (флаг 0x08); у 2010 нет
    public uint Flags { get { return BitConverter.ToUInt32(Header, 0x28); } }

    public static Bnd2 Read(string path) { return Parse(File.ReadAllBytes(path), path); }
    public static Bnd2 Parse(byte[] b, string name)
    {
        if (b.Length < 0x30 || Encoding.ASCII.GetString(b, 0, 4) != "bnd2" || BitConverter.ToUInt32(b, 4) != 3) throw new Exception("not BND2 v3: " + name);
        var z = new Bnd2 { Header = b.Take(0x30).ToArray() };
        int cnt = BitConverter.ToInt32(b, 0x10), eoff = BitConverter.ToInt32(b, 0x14);
        var area = new int[4]; for (int k = 0; k < 4; k++) area[k] = BitConverter.ToInt32(b, 0x18 + 4 * k);
        bool zip = (z.Flags & 1) != 0;
        for (int i = 0; i < cnt; i++)
        {
            var e = new byte[0x50]; Array.Copy(b, eoff + i * 0x50, e, 0, 0x50);
            // верхний ниббл размеров — выравнивание (у Remastered без zlib: 0x4…… у данных, 0x7000_0000 у пустых областей) — сам размер в 28 битах
            for (int k = 1; k < 4; k++) if ((BitConverter.ToUInt32(e, 0x20 + 4 * k) & 0x0FFFFFFF) != 0) throw new Exception("BND2: memory area " + k + " is used (" + name + ") — not supported");
            uint dsz = BitConverter.ToUInt32(e, 0x20) & 0x0FFFFFFF, doff = BitConverter.ToUInt32(e, 0x30);
            var raw = new byte[dsz]; Array.Copy(b, area[0] + doff, raw, 0, dsz);
            z.Res.Add(new BndRes { Entry = e, Data = zip ? Zlib.Unpack(raw) : raw });
        }
        int dbg = BitConverter.ToInt32(b, 0x0C);
        if (dbg > 0 && dbg < b.Length) { z.Debug = new byte[b.Length - dbg]; Array.Copy(b, dbg, z.Debug, 0, z.Debug.Length); }
        return z;
    }

    // выравнивание как у игры: данные ресурса — с 16 байт, конец файла — на 0x80
    public byte[] Write()
    {
        bool zip = (Flags & 1) != 0;
        int n = Res.Count, area0 = Al(0x30 + n * 0x50, 16);
        var data = new MemoryStream();
        var entries = new byte[n * 0x50];
        for (int i = 0; i < n; i++)
        {
            var r = Res[i]; var e = (byte[])r.Entry.Clone();
            byte[] stored = zip ? Zlib.Pack(r.Data) : r.Data;
            while (data.Length % 16 != 0) data.WriteByte(0);
            uint usz0 = BitConverter.ToUInt32(e, 0x10);
            Put(e, 0x10, (usz0 & 0xF0000000u) | (uint)r.Data.Length);   // верхний ниббл — выравнивание в памяти, как было
            Put(e, 0x20, (BitConverter.ToUInt32(e, 0x20) & 0xF0000000u) | (uint)stored.Length);
            Put(e, 0x30, (uint)data.Length);
            data.Write(stored, 0, stored.Length);
            Array.Copy(e, 0, entries, i * 0x50, 0x50);
        }
        int end = Al(area0 + (int)data.Length, 0x80);
        var o = new byte[end + (Debug != null ? Debug.Length : 0)];
        Array.Copy(Header, o, 0x30);
        Put(o, 0x0C, (uint)end); Put(o, 0x10, (uint)n); Put(o, 0x14, 0x30);
        Put(o, 0x18, (uint)area0); Put(o, 0x1C, (uint)end); Put(o, 0x20, (uint)end); Put(o, 0x24, (uint)end);
        Array.Copy(entries, 0, o, 0x30, entries.Length);
        var d = data.ToArray(); Array.Copy(d, 0, o, area0, d.Length);
        if (Debug != null) Array.Copy(Debug, 0, o, end, Debug.Length);   // отладочный XML — сразу после данных, без выравнивания (как у игры)
        return o;
    }
    static int Al(int v, int a) { return (v + a - 1) / a * a; }
    public static void Put(byte[] b, int off, uint v) { Array.Copy(BitConverter.GetBytes(v), 0, b, off, 4); }
}

static class Zlib
{
    public static byte[] Unpack(byte[] raw)
    {
        using (var ds = new DeflateStream(new MemoryStream(raw, 2, raw.Length - 2), CompressionMode.Decompress))
        using (var ms = new MemoryStream()) { ds.CopyTo(ms); return ms.ToArray(); }
    }
    public static byte[] Pack(byte[] d)
    {
        var ms = new MemoryStream(); ms.WriteByte(0x78); ms.WriteByte(0xDA);
        using (var ds = new DeflateStream(ms, CompressionLevel.Optimal, true)) ds.Write(d, 0, d.Length);
        uint a = 1, b = 0; foreach (byte x in d) { a = (a + x) % 65521; b = (b + a) % 65521; }
        uint ad = (b << 16) | a;
        ms.WriteByte((byte)(ad >> 24)); ms.WriteByte((byte)(ad >> 16)); ms.WriteByte((byte)(ad >> 8)); ms.WriteByte((byte)ad);
        return ms.ToArray();
    }
}

// ---------- таблица строк языка (ресурс 0x201): 1, N, 0x10, смещение пар; id[N] по возрастанию; (смещение, длина с нулем)[N]; строки UTF-16LE ----------
// 2010 (32 бита): шапка 16 Б (1, N, u32 id, u32 пары), пары по 8 Б. Remastered (64 бита): шапка 24 Б (1, N, u64 id, u64 пары), пары по 16 Б (u64 смещение, u64 длина)
class LangTable
{
    public SortedDictionary<uint, string> S = new SortedDictionary<uint, string>();
    uint one = 1; public bool Wide;
    public static LangTable Parse(byte[] d)
    {
        var t = new LangTable { one = BitConverter.ToUInt32(d, 0) };
        t.Wide = BitConverter.ToUInt32(d, 8) == 24 && BitConverter.ToUInt32(d, 12) == 0;
        int n = BitConverter.ToInt32(d, 4);
        int io = t.Wide ? (int)BitConverter.ToUInt64(d, 8) : BitConverter.ToInt32(d, 8), po = t.Wide ? (int)BitConverter.ToUInt64(d, 16) : BitConverter.ToInt32(d, 12);
        int ps = t.Wide ? 16 : 8;
        for (int i = 0; i < n; i++)
        {
            uint id = BitConverter.ToUInt32(d, io + 4 * i);
            int off = t.Wide ? (int)BitConverter.ToUInt64(d, po + ps * i) : BitConverter.ToInt32(d, po + ps * i);
            int len = t.Wide ? (int)BitConverter.ToUInt64(d, po + ps * i + 8) : BitConverter.ToInt32(d, po + ps * i + 4);
            t.S[id] = Encoding.Unicode.GetString(d, off, Math.Max(0, len - 1) * 2);   // длина — с завершающим нулем
        }
        return t;
    }
    public byte[] Write()
    {
        int n = S.Count, hs = Wide ? 24 : 16, ps = Wide ? 16 : 8, io = hs, po = io + 4 * n, so = po + ps * n;
        var str = new MemoryStream(); var ids = new byte[4 * n]; var pairs = new byte[ps * n]; int i = 0;
        foreach (var kv in S)
        {
            var b = Encoding.Unicode.GetBytes(kv.Value + "\0");
            Bnd2.Put(ids, 4 * i, kv.Key);
            if (Wide) { Array.Copy(BitConverter.GetBytes((ulong)(so + str.Length)), 0, pairs, ps * i, 8); Array.Copy(BitConverter.GetBytes((ulong)(b.Length / 2)), 0, pairs, ps * i + 8, 8); }
            else { Bnd2.Put(pairs, ps * i, (uint)(so + str.Length)); Bnd2.Put(pairs, ps * i + 4, (uint)(b.Length / 2)); }
            str.Write(b, 0, b.Length); i++;
        }
        var o = new byte[(so + str.Length + 15) / 16 * 16];   // конец — нулями до 16 байт, как у игры
        Bnd2.Put(o, 0, one); Bnd2.Put(o, 4, (uint)n);
        if (Wide) { Array.Copy(BitConverter.GetBytes((ulong)io), 0, o, 8, 8); Array.Copy(BitConverter.GetBytes((ulong)po), 0, o, 16, 8); }
        else { Bnd2.Put(o, 8, (uint)io); Bnd2.Put(o, 12, (uint)po); }
        Array.Copy(ids, 0, o, io, ids.Length); Array.Copy(pairs, 0, o, po, pairs.Length);
        var sb = str.ToArray(); Array.Copy(sb, 0, o, so, sb.Length);
        return o;
    }
}

// ---------- SONGS.BNDL: классы Song / SongList, песни, плейлисты, потоки ----------
class HpSong { public uint Id, Album, Artist, Stream, Title; }
class HpList { public uint Id, Feedback; public byte FlagA, FlagB; public List<uint> Songs = new List<uint>(); }
class HpStream { public uint Id; public float Vol, LenMs; public uint Channels; public string Path; }

class SongsDb
{
    public const uint TypeClass = 0x12, TypeObj = 0x13, TypeStream = 0x81;
    public const uint ListRace = 644360, ListPursuit = 232450, ListMenu = 367807;
    public Bnd2 B;
    public bool Wide;           // Remastered (64 бита): шапка объекта 0x30, ссылки в массивах по 16 Б; 2010 — 0x20 и 8 Б
    public uint SongClassHash, ListClassHash; public ulong SongClassRes, ListClassRes;
    public Dictionary<uint, HpSong> Songs = new Dictionary<uint, HpSong>();
    public Dictionary<uint, HpList> Lists = new Dictionary<uint, HpList>();
    public Dictionary<uint, HpStream> Streams = new Dictionary<uint, HpStream>();
    BndRes songTpl, streamTpl;

    // раскладка (сверено 21.11 по SONGS.BNDL обеих игр):
    //   класс 0x12: хеш, id, смещение полей (0x44 / 0x48), имя с 0x11 / 0x15
    //   объект 0x13: хеш класса 0x0C / 0x18, свой id 0x10 / 0x1C, данные с H = 0x20 / 0x30
    //   Song: 4 × u32 с H (альбом, исполнитель, поток, название), импорт класса — с H+0x10
    //   SongList: H+0 всплывашка, H+4 / H+8 указатель массива, H+8 / H+0x10 число, H+0xC / H+0x14 шаг (8 / 16), флаги H+0x10,0x11 / H+0x18,0x19, массив с H+0x14 / H+0x20
    //   поток 0x81: смещение пути 0x08 / 0x10, громкость 0x10 / 0x20, длина мс 0x14 / 0x24, 1 — 0x20 / 0x30, каналы 0x24 / 0x34
    int H { get { return Wide ? 0x30 : 0x20; } }
    int OClass { get { return Wide ? 0x18 : 0x0C; } }
    int OId { get { return Wide ? 0x1C : 0x10; } }
    int Stride { get { return Wide ? 16 : 8; } }
    int ArrStart { get { return H + (Wide ? 0x20 : 0x14); } }
    int SVol { get { return Wide ? 0x20 : 0x10; } }
    int SLen { get { return Wide ? 0x24 : 0x14; } }
    int SCh { get { return Wide ? 0x34 : 0x24; } }
    int SPath(byte[] d) { return Wide ? (int)BitConverter.ToUInt64(d, 0x10) : (int)BitConverter.ToUInt32(d, 0x08); }

    public static SongsDb Read(string path) { return Parse(File.ReadAllBytes(path)); }
    public static SongsDb Parse(byte[] bytes)
    {
        var db = new SongsDb { B = Bnd2.Parse(bytes, "SONGS.BNDL") };
        var cls = db.B.Res.Where(r => r.Type == TypeClass).ToList();
        if (cls.Count == 0) throw new Exception("SONGS.BNDL: no classes");
        db.Wide = BitConverter.ToUInt32(cls[0].Data, 0x08) == 0x48;
        foreach (var r in cls)
        {
            string name = Encoding.ASCII.GetString(r.Data, db.Wide ? 0x15 : 0x11, 0x2F).Split('\0')[0];
            uint h = BitConverter.ToUInt32(r.Data, 0);
            if (name == "Song") { db.SongClassHash = h; db.SongClassRes = r.Id; }
            if (name == "SongList") { db.ListClassHash = h; db.ListClassRes = r.Id; }
        }
        if (db.SongClassRes == 0 || db.ListClassRes == 0) throw new Exception("SONGS.BNDL: no Song / SongList class");
        int H = db.H;
        foreach (var r in db.B.Res)
        {
            var d = r.Data;
            if (r.Type == TypeObj)
            {
                uint ch = U(d, db.OClass);
                if (ch == db.SongClassHash)
                {
                    db.Songs[r.Id32] = new HpSong { Id = r.Id32, Album = U(d, H), Artist = U(d, H + 4), Stream = U(d, H + 8), Title = U(d, H + 12) };
                    if (db.songTpl == null) db.songTpl = r;
                }
                else if (ch == db.ListClassHash)
                {
                    int arr = db.Wide ? (int)BitConverter.ToUInt64(d, H + 8) : (int)U(d, H + 4);
                    int cnt = (int)U(d, db.Wide ? H + 0x10 : H + 8);
                    var l = new HpList { Id = r.Id32, Feedback = U(d, H), FlagA = d[H + (db.Wide ? 0x18 : 0x10)], FlagB = d[H + (db.Wide ? 0x19 : 0x11)] };
                    for (int i = 0; i < cnt; i++) l.Songs.Add((uint)ImportAt(r, arr + db.Stride * i));
                    db.Lists[l.Id] = l;
                }
            }
            else if (r.Type == TypeStream)
            {
                var s = new HpStream { Id = r.Id32, Vol = BitConverter.ToSingle(d, db.SVol), LenMs = BitConverter.ToSingle(d, db.SLen), Channels = U(d, db.SCh) };
                int po = db.SPath(d);
                s.Path = Encoding.ASCII.GetString(d, po, d.Length - po).Split('\0')[0];
                db.Streams[s.Id] = s;
                if (db.streamTpl == null && s.Channels == 2) db.streamTpl = r;
            }
        }
        if (db.songTpl == null || db.streamTpl == null) throw new Exception("SONGS.BNDL: no template song / stream");
        if (!db.Lists.ContainsKey(ListRace) || !db.Lists.ContainsKey(ListPursuit)) throw new Exception("SONGS.BNDL: no race / pursuit list");
        return db;
    }
    static uint U(byte[] d, int o) { return BitConverter.ToUInt32(d, o); }

    // импорт, который ставится в смещение off данных ресурса
    static ulong ImportAt(BndRes r, int off)
    {
        int io = (int)r.ImportOffset;
        for (int j = 0; j < r.ImportCount; j++)
        {
            int o = io + 16 * j;
            if ((BitConverter.ToUInt32(r.Data, o + 8) & 0x7FFFFFFF) == off) return BitConverter.ToUInt64(r.Data, o) & 0xFFFFFFFF;
        }
        throw new Exception("SONGS.BNDL: no import at " + off + " in " + r.Id32);
    }

    // ---- запись: списки пересобираются из Lists, новые песни / потоки добавляются по шаблону ----
    public byte[] Write()
    {
        var res = new List<BndRes>();
        var added = new List<BndRes>();
        foreach (var r in B.Res)
        {
            bool obj = r.Type == TypeObj;
            if (obj && U(r.Data, OClass) == ListClassHash) res.Add(ListRes(r, Lists[r.Id32]));
            else if (obj && U(r.Data, OClass) == SongClassHash && !Songs.ContainsKey(r.Id32)) continue;   // песню удалили из базы
            else if (r.Type == TypeStream && !Streams.ContainsKey(r.Id32)) continue;
            else res.Add(r);
        }
        var have = new HashSet<uint>(res.Select(r => r.Id32));
        foreach (var s in Songs.Values.Where(s => !have.Contains(s.Id))) { var r = SongRes(s); res.Add(r); added.Add(r); }
        foreach (var s in Streams.Values.Where(s => !have.Contains(s.Id))) { var r = StreamRes(s); res.Add(r); added.Add(r); }
        foreach (var l in Lists.Values.Where(l => !have.Contains(l.Id))) { var r = NewListRes(l); res.Add(r); added.Add(r); }   // свои списки (виды гонок, 21.11)
        // порядок как у игры: классы, объекты, потоки; внутри — по id
        res = res.OrderBy(r => r.Type == TypeClass ? 0 : r.Type == TypeObj ? 1 : 2).ThenBy(r => r.Id32).ToList();
        var nb = new Bnd2 { Header = B.Header, Res = res, Debug = DebugXml(res) };
        return nb.Write();
    }

    // Remastered: XML с именами ресурсов (по id). Свои — тем же видом, что у игры; удаленные — убрать. Нет XML (2010) — нет.
    byte[] DebugXml(List<BndRes> res)
    {
        if (B.Debug == null) return null;
        string x = Encoding.ASCII.GetString(B.Debug).TrimEnd('\0');
        if (!x.StartsWith("<ResourceStringTable>")) return B.Debug;
        var lines = new SortedDictionary<ulong, string>();
        foreach (var ln in x.Split('\n'))
        {
            int a = ln.IndexOf("id=\""); if (a < 0) continue;
            ulong id; if (ulong.TryParse(ln.Substring(a + 4, 16), System.Globalization.NumberStyles.HexNumber, null, out id)) lines[id] = ln;
        }
        var keep = new HashSet<ulong>(res.Select(r => r.Id));
        foreach (var k in lines.Keys.Where(k => !keep.Contains(k)).ToList()) lines.Remove(k);
        foreach (var r in res)
            if (!lines.ContainsKey(r.Id))
                lines[r.Id] = "\t<Resource id=\"" + r.Id.ToString("x16") + "\" type=\"" + (r.Type == TypeStream ? "Wave" : r.Type == TypeClass ? "GeneSysDefinition" : "GeneSysInstance")
                    + "\" name=\"GameChanger (ID=" + r.Id32 + ",type=0,index=0)\"/>";
        var sb = new StringBuilder("<ResourceStringTable>\n");
        foreach (var l in lines.Values) sb.Append(l).Append('\n');
        sb.Append("</ResourceStringTable>\n");
        var o = Encoding.ASCII.GetBytes(sb.ToString());
        Array.Resize(ref o, o.Length + 1);   // в конце — нулевой байт, как у игры
        return o;
    }

    BndRes ListRes(BndRes orig, HpList l)
    {
        int n = l.Songs.Count, arr = ArrStart, io = (arr + Stride * n + 15) / 16 * 16, total = io + 16 * (n + 1);
        var d = new byte[total];
        Array.Copy(orig.Data, d, H);                          // шапка: класс, свой id
        Bnd2.Put(d, H, l.Feedback);
        if (Wide)
        {
            Array.Copy(BitConverter.GetBytes((ulong)arr), 0, d, H + 8, 8); Bnd2.Put(d, H + 0x10, (uint)n); Bnd2.Put(d, H + 0x14, 16);
            d[H + 0x18] = l.FlagA; d[H + 0x19] = l.FlagB;
        }
        else
        {
            Bnd2.Put(d, H + 4, (uint)arr); Bnd2.Put(d, H + 8, (uint)n); Bnd2.Put(d, H + 0xC, 8);
            d[H + 0x10] = l.FlagA; d[H + 0x11] = l.FlagB;
        }
        Imp(d, io, ListClassRes, 0);
        for (int i = 0; i < n; i++) Imp(d, io + 16 * (i + 1), 0x0100000000000000UL | l.Songs[i], arr + Stride * i);
        var r = new BndRes { Entry = (byte[])orig.Entry.Clone(), Data = d };
        r.ImportOffset = (uint)io; r.ImportCount = (ushort)(n + 1);
        return r;
    }
    // новый список — по образцу списка гонок (та же шапка класса), свой id в записи и в объекте
    BndRes NewListRes(HpList l)
    {
        var tpl = B.Res.First(x => x.Id32 == ListRace);
        var r = ListRes(tpl, l);
        r.Id = (tpl.Id & 0xFFFFFFFF00000000UL) | l.Id;
        Bnd2.Put(r.Data, OId, l.Id);
        return r;
    }
    BndRes SongRes(HpSong s)
    {
        var r = songTpl.Clone();
        r.Id = 0x0100000000000000UL | s.Id;
        Bnd2.Put(r.Data, OId, s.Id);
        Bnd2.Put(r.Data, H, s.Album); Bnd2.Put(r.Data, H + 4, s.Artist); Bnd2.Put(r.Data, H + 8, s.Stream); Bnd2.Put(r.Data, H + 12, s.Title);
        return r;
    }
    BndRes StreamRes(HpStream s)
    {
        var r = streamTpl.Clone();
        r.Id = 0x0100000000000000UL | s.Id;
        int po = SPath(r.Data);
        var path = Encoding.ASCII.GetBytes(s.Path + "\0");
        var d = new byte[(po + path.Length + 15) / 16 * 16];
        Array.Copy(r.Data, d, po);
        Array.Copy(BitConverter.GetBytes(s.Vol), 0, d, SVol, 4); Array.Copy(BitConverter.GetBytes(s.LenMs), 0, d, SLen, 4);
        Bnd2.Put(d, SCh, s.Channels);
        Array.Copy(path, 0, d, po, path.Length);
        r.Data = d;
        return r;
    }
    static void Imp(byte[] d, int o, ulong id, int off)
    {
        Array.Copy(BitConverter.GetBytes(id), 0, d, o, 8); Bnd2.Put(d, o + 8, 0x80000000u | (uint)off); Bnd2.Put(d, o + 12, 0);
    }
}

// ---------- места (21.11): индексы как в окне и settings.json — [гонки, погоня, на время, Rapid Response, свободная езда] ----------
// Гонки, на время, Rapid Response, свободная езда — каждый вид в XML событий сам говорит «играй список 644360» (CHALLENGEDEFINITIONS.BNDL);
// погоня — список 232450 (ставит exe). Свой список у вида — только если его песни не совпадают с гонками; иначе вид остается на 644360.
// Вид «Гонки» = RaceDefinition (+ дуэль, онлайн, Arms Race, Gauntlet у Remastered) — все, кто играет 644360, кроме трех видов ниже.
static class HpPlace
{
    public const int Race = 0, Pursuit = 1, Tt = 2, Rr = 3, Free = 4, N = 5;
    public static readonly string[] Key = { "race", "pursuit", "tt", "rr", "free" };
    public static readonly string[] Def = { null, null, "TimeTrialsDefinition", "RapidResponseDefinition", "PatrolDefinition" };   // Patrol = свободная езда (NeverEnd, CruisePatrol)
}

// ---------- события: GAMELOGIC\CHALLENGEDEFINITIONS.BNDL — ресурсы 0x70 = XML (u32 длина в байтах с BOM, текст UTF-8, ноль, добивка до 16) ----------
// <ChallengeDefinition Name="RaceDefinition"> … <Primitive type="PlaySongList" songlist="644360" /> (сверено 21.11: 2010 — 11 видов, Remastered — 15)
class ChalDefs
{
    public Bnd2 B;
    public static ChalDefs Read(string path) { return new ChalDefs { B = Bnd2.Read(path) }; }
    public static ChalDefs Parse(byte[] b) { return new ChalDefs { B = Bnd2.Parse(b, "CHALLENGEDEFINITIONS.BNDL") }; }
    static string Xml(BndRes r) { int n = (int)BitConverter.ToUInt32(r.Data, 0); return Encoding.UTF8.GetString(r.Data, 4, n); }
    static string NameOf(string x) { var m = System.Text.RegularExpressions.Regex.Match(x, "<ChallengeDefinition Name=\"([^\"]*)\""); return m.Success ? m.Groups[1].Value : null; }
    BndRes Find(string def) { return B.Res.FirstOrDefault(r => r.Type == 0x70 && NameOf(Xml(r)) == def); }
    // все списки, которые вид включает (songlist="…")
    public List<uint> Lists(string def)
    {
        var r = Find(def); var l = new List<uint>(); if (r == null) return l;
        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(Xml(r), "type=\"PlaySongList\" songlist=\"(\\d+)\"")) l.Add(uint.Parse(m.Groups[1].Value));
        return l;
    }
    // вид def вместо списка from играет to; вернет, сколько мест заменено
    public int SetList(string def, uint from, uint to)
    {
        var r = Find(def); if (r == null) return 0;
        string x = Xml(r), a = "type=\"PlaySongList\" songlist=\"" + from + "\"", b = "type=\"PlaySongList\" songlist=\"" + to + "\"";
        int n = (x.Length - x.Replace(a, "").Length) / a.Length; if (n == 0) return 0;
        var t = Encoding.UTF8.GetBytes(x.Replace(a, b));
        var d = new byte[(4 + t.Length + 1 + 15) / 16 * 16];
        Bnd2.Put(d, 0, (uint)t.Length); Array.Copy(t, 0, d, 4, t.Length);
        r.Data = d;
        return n;
    }
}

// ---------- игра на диске ----------
class HpGame
{
    public string Dir, Kind;    // Kind: "hp2010" / "hpr"
    public string SongsDir { get { return Path.Combine(Dir, "UI", "SONGS"); } }
    public string SongsBndl { get { return Path.Combine(SongsDir, "SONGS.BNDL"); } }
    public string LangDir { get { return Path.Combine(Dir, "UI", "LANGUAGE"); } }
    public static readonly string ChalRel = Path.Combine("GAMELOGIC", "CHALLENGEDEFINITIONS.BNDL");   // XML видов гонок: какой список песен играть
    public List<string> LangFiles() { return Directory.GetFiles(LangDir, "*.BNDL").Select(Path.GetFileName).OrderBy(x => x).ToList(); }

    public static HpGame At(string dir)
    {
        if (dir == null || !File.Exists(Path.Combine(dir, "UI", "SONGS", "SONGS.BNDL")) || !Directory.Exists(Path.Combine(dir, "UI", "LANGUAGE"))) return null;
        string kind = File.Exists(Path.Combine(dir, "NFS11.exe")) ? "hp2010" : "hpr";
        return new HpGame { Dir = dir, Kind = kind };
    }

    // все id ресурсов игры (заголовки бандлов — меньше секунды на 1800 файлов): новые id берем только свободные
    // skip — файлы, которые мы сами пишем (их id берутся из копии оригиналов, иначе прошлая установка сдвигает id)
    public HashSet<uint> UsedIds(ICollection<string> skip = null)
    {
        var used = new HashSet<uint>();
        foreach (string p in Directory.EnumerateFiles(Dir, "*.BNDL", SearchOption.AllDirectories))
        {
            if (skip != null && skip.Any(s => string.Equals(Path.GetFullPath(Path.Combine(Dir, s)), Path.GetFullPath(p), StringComparison.OrdinalIgnoreCase))) continue;
            try
            {
                using (var f = File.OpenRead(p))
                {
                    var h = new byte[0x30]; if (f.Read(h, 0, 0x30) < 0x30 || Encoding.ASCII.GetString(h, 0, 4) != "bnd2") continue;
                    int cnt = BitConverter.ToInt32(h, 0x10), eo = BitConverter.ToInt32(h, 0x14);
                    if (cnt <= 0 || cnt > 1000000) continue;
                    var e = new byte[cnt * 0x50]; f.Position = eo; if (f.Read(e, 0, e.Length) < e.Length) continue;
                    for (int i = 0; i < cnt; i++) used.Add(BitConverter.ToUInt32(e, i * 0x50));
                }
            }
            catch { }
        }
        return used;
    }
}

// ---------- что ставим: своя песня ----------
class HpOwn
{
    public string Key;          // id песни в программе (Song.id)
    public string Title, Artist, Sps;   // Sps — готовый файл .sps (EALayer3 v1)
    public double LenMs; public float Vol = 1;
    public bool[] On = new bool[HpPlace.N];   // места: [гонки, погоня, на время, Rapid Response, свободная езда]
    public string SpsPursuit; public double LenPursuitMs;   // погоня с плавным стартом (21.11, Ваня: «резко врывается») — свой .sps; null — тот же, что Sps
}

static class HpInstall
{
    public const uint IdBase = 0x00E40000;   // свои id — отсюда вверх, только свободные (UsedIds); у игры последовательные id < 0x120000
    public static string Sha(string p) { using (var s = SHA1.Create()) using (var f = File.OpenRead(p)) return BitConverter.ToString(s.ComputeHash(f)).Replace("-", ""); }

    // оригиналы: data\backup\<kind>\ (SONGS.BNDL + LANGUAGE\*.BNDL + manifest.json). Копия делается один раз; если в игре файлы
    // поменялись не нами (обновление / «Проверить целостность»), берем новые как оригинал.
    public static string BackupDir(HpGame g) { return Path.Combine(App.DataDir, "backup", g.Kind); }
    static string ManifestPath(HpGame g) { return Path.Combine(BackupDir(g), "manifest.json"); }

    class Manifest { public Dictionary<string, string> orig = new Dictionary<string, string>(); public Dictionary<string, string> ours = new Dictionary<string, string>(); public List<string> sps = new List<string>(); }

    static Manifest LoadManifest(HpGame g) { return App.ReadJson<Manifest>(ManifestPath(g)) ?? new Manifest(); }

    static List<string> Tracked(HpGame g)
    {
        var l = new List<string> { Path.Combine("UI", "SONGS", "SONGS.BNDL") };
        foreach (string f in g.LangFiles()) l.Add(Path.Combine("UI", "LANGUAGE", f));
        if (File.Exists(Path.Combine(g.Dir, HpGame.ChalRel))) l.Add(HpGame.ChalRel);   // виды гонок (21.11)
        return l;
    }

    public static void EnsureBackup(HpGame g, Action<string> say)
    {
        var m = LoadManifest(g); string bd = BackupDir(g);
        foreach (string rel in Tracked(g))
        {
            string cur = Path.Combine(g.Dir, rel), bak = Path.Combine(bd, rel);
            string h = Sha(cur), ours; m.ours.TryGetValue(rel, out ours);
            bool haveBak = File.Exists(bak) && m.orig.ContainsKey(rel);
            if (haveBak && (h == m.orig[rel] || h == ours)) continue;   // оригинал есть; в игре — он же или наш
            Directory.CreateDirectory(Path.GetDirectoryName(bak));
            File.Copy(cur, bak, true); m.orig[rel] = h; m.ours.Remove(rel);
            say("backup " + rel);
        }
        App.WriteJson(ManifestPath(g), m);
    }

    // собрать и записать: песни игры по местам (game[место] — id Song по порядку; null = как в игре; любую песню игры можно поставить в любое место), свои песни
    public static Dictionary<string, object> Install(HpGame g, List<uint>[] game, List<HpOwn> own, Action<string> say)
    {
        EnsureBackup(g, say);
        string bd = BackupDir(g); var m = LoadManifest(g);
        var db = SongsDb.Read(Path.Combine(bd, "UI", "SONGS", "SONGS.BNDL"));
        var langs = new Dictionary<string, Tuple<Bnd2, LangTable>>();
        foreach (string f in g.LangFiles())
        {
            var b = Bnd2.Read(Path.Combine(bd, "UI", "LANGUAGE", f));
            if (b.Res.Count != 1 || b.Res[0].Type != 0x201) throw new Exception("LANGUAGE " + f + ": unexpected layout");
            langs[f] = Tuple.Create(b, LangTable.Parse(b.Res[0].Data));
        }
        // свободные id: ресурсы — по всем бандлам игры; строки — по всем языкам
        say("ids");
        // у игры строки и ресурсы — один ряд номеров (id из одной базы, не пересекаются) — берем из одного счетчика
        var used = g.UsedIds(Tracked(g));
        used.UnionWith(db.B.Res.Select(r => r.Id32));
        string chalBak = Path.Combine(bd, HpGame.ChalRel);
        var chal = File.Exists(chalBak) ? ChalDefs.Read(chalBak) : null;
        if (chal != null) used.UnionWith(chal.B.Res.Select(r => r.Id32));
        used.UnionWith(langs.Values.SelectMany(t => t.Item2.S.Keys));
        uint next = IdBase;
        Func<uint> newId = () => { while (used.Contains(next)) next++; used.Add(next); return next++; };
        Func<uint> newStr = newId;

        var race = db.Lists[SongsDb.ListRace]; var pur = db.Lists[SongsDb.ListPursuit];
        // песни игры по местам; вида нет (null) — как в игре: гонки / на время / RR / свободная езда = список гонок, погоня — свой
        var lists = new List<uint>[HpPlace.N];
        for (int p = 0; p < HpPlace.N; p++)
        {
            var src = game != null && p < game.Length ? game[p] : null;
            lists[p] = src != null ? src.Where(db.Songs.ContainsKey).Distinct().ToList() : (p == HpPlace.Pursuit ? pur.Songs : race.Songs).ToList();
        }

        var placed = new List<string>(); var newSps = new List<string>();
        Func<string, double, float, uint> addStream = (sps, ms, vol) =>
        {
            uint stid = newId(); string spsName = stid + ".SPS";
            db.Streams[stid] = new HpStream { Id = stid, Vol = vol, LenMs = (float)ms, Channels = 2, Path = "UI\\SONGS\\" + spsName };
            // .sps — в папку песен игры (копируем, только если отличается)
            string dst = Path.Combine(g.SongsDir, spsName);
            if (!File.Exists(dst) || new FileInfo(dst).Length != new FileInfo(sps).Length || Sha(dst) != Sha(sps)) File.Copy(sps, dst, true);
            newSps.Add(spsName);
            return stid;
        };
        foreach (var o in own)
        {
            if (!o.On.Any(x => x)) continue;
            if (!File.Exists(o.Sps) || (o.SpsPursuit != null && !File.Exists(o.SpsPursuit))) throw new UserError("songMissing", o.Title);
            bool races = o.On[HpPlace.Race] || o.On[HpPlace.Tt] || o.On[HpPlace.Rr] || o.On[HpPlace.Free];
            bool pursuitOwn = o.On[HpPlace.Pursuit] && o.SpsPursuit != null;   // погоня — своя копия с плавным стартом
            uint tId = newStr(), aId = newStr();
            string t = (o.Title ?? "").Trim().ToUpperInvariant(), a = (o.Artist ?? "").Trim().ToUpperInvariant();
            foreach (var L in langs.Values) { L.Item2.S[tId] = t; L.Item2.S[aId] = a; }
            if (races || (o.On[HpPlace.Pursuit] && !pursuitOwn))
            {
                uint sid = newId(), stid = addStream(o.Sps, o.LenMs, o.Vol);
                db.Songs[sid] = new HpSong { Id = sid, Album = 0, Artist = aId, Stream = stid, Title = tId };
                for (int p = 0; p < HpPlace.N; p++) if (o.On[p] && !(p == HpPlace.Pursuit && pursuitOwn)) lists[p].Add(sid);
                placed.Add(o.Key + "=" + sid + "/" + stid);
            }
            if (pursuitOwn)
            {
                uint sid = newId(), stid = addStream(o.SpsPursuit, o.LenPursuitMs, o.Vol);
                db.Songs[sid] = new HpSong { Id = sid, Album = 0, Artist = aId, Stream = stid, Title = tId };
                lists[HpPlace.Pursuit].Add(sid);
                placed.Add(o.Key + "=" + sid + "/" + stid + " pursuit");
            }
        }
        // пустой список игра не переживет (выбор песни = случайное % число песен) — не даем
        for (int p = 0; p < HpPlace.N; p++) if (lists[p].Count == 0) throw new UserError(HpPlace.Key[p] + "Empty");
        race.Songs = lists[HpPlace.Race]; pur.Songs = lists[HpPlace.Pursuit];

        // виды гонок: песни как у гонок — остаются на 644360; другие — свой список (по образцу гонок: всплывашка «что играет», те же флаги)
        var own3 = new Dictionary<string, uint>(); bool chalChanged = false;
        for (int p = HpPlace.Tt; p <= HpPlace.Free; p++)
        {
            if (new HashSet<uint>(lists[p]).SetEquals(race.Songs)) continue;
            if (chal == null) throw new Exception("no backup of " + HpGame.ChalRel);
            uint lid = newId();
            db.Lists[lid] = new HpList { Id = lid, Feedback = race.Feedback, FlagA = race.FlagA, FlagB = race.FlagB, Songs = lists[p] };
            if (chal.SetList(HpPlace.Def[p], SongsDb.ListRace, lid) == 0) throw new Exception(HpGame.ChalRel + ": no PlaySongList in " + HpPlace.Def[p]);
            own3[HpPlace.Key[p]] = lid; chalChanged = true;
        }

        say("write");
        var outs = new Dictionary<string, byte[]>();
        outs[Path.Combine("UI", "SONGS", "SONGS.BNDL")] = db.Write();
        foreach (var kv in langs)
        {
            var b = kv.Value.Item1; b.Res[0].Data = kv.Value.Item2.Write();
            outs[Path.Combine("UI", "LANGUAGE", kv.Key)] = b.Write();
        }
        // события: свои списки есть — пересобранный файл; нет — оригинал байт в байт (из копии)
        if (chal != null) outs[HpGame.ChalRel] = chalChanged ? chal.B.Write() : File.ReadAllBytes(chalBak);
        // проверка своей же читалкой до записи в игру
        var check = SongsDb.Parse(outs[Path.Combine("UI", "SONGS", "SONGS.BNDL")]);
        if (check.Lists[SongsDb.ListRace].Songs.Count != race.Songs.Count || check.Lists[SongsDb.ListPursuit].Songs.Count != pur.Songs.Count) throw new Exception("self-check failed: lists");
        if (chal != null)
        {
            var cc = ChalDefs.Parse(outs[HpGame.ChalRel]);
            for (int p = HpPlace.Tt; p <= HpPlace.Free; p++)
            {
                uint want = own3.ContainsKey(HpPlace.Key[p]) ? own3[HpPlace.Key[p]] : SongsDb.ListRace;
                var got = cc.Lists(HpPlace.Def[p]);
                if (got.Count == 0 || got.Any(x => x != want)) throw new Exception("self-check failed: " + HpPlace.Def[p]);
                if (want != SongsDb.ListRace && (!check.Lists.ContainsKey(want) || check.Lists[want].Songs.Count != lists[p].Count)) throw new Exception("self-check failed: list " + HpPlace.Key[p]);
            }
            if (cc.Lists("RaceDefinition").Any(x => x != SongsDb.ListRace)) throw new Exception("self-check failed: RaceDefinition");
        }
        // 02.12 (выпуск 1.0): игра запущена и держит один из файлов — узнаем ДО записи (IOException 32 → Worker: «gameRunning»),
        // иначе часть файлов уже заменена (SONGS новый, языки старые) и в папке игры остается .hpst.tmp
        foreach (var kv in outs) { string p = Path.Combine(g.Dir, kv.Key); if (File.Exists(p)) using (File.Open(p, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { } }
        foreach (var kv in outs)
        {
            string p = Path.Combine(g.Dir, kv.Key), tmp = p + ".hpst.tmp";
            try
            {
                File.WriteAllBytes(tmp, kv.Value);
                if (File.Exists(p)) File.Replace(tmp, p, null); else File.Move(tmp, p);
            }
            catch { try { if (File.Exists(tmp)) File.Delete(tmp); } catch { } throw; }
            m.ours[kv.Key] = Sha(p);
        }
        // старые свои .sps, которые больше не нужны
        foreach (string old in m.sps.Where(x => !newSps.Contains(x))) { string p = Path.Combine(g.SongsDir, old); try { if (File.Exists(p)) File.Delete(p); } catch { } }
        m.sps = newSps;
        App.WriteJson(ManifestPath(g), m);
        var res = new Dictionary<string, object> { { "own", own.Count(o => o.On.Any(x => x)) }, { "sps", newSps.Count }, { "placed", placed }, { "lists", own3 } };
        for (int p = 0; p < HpPlace.N; p++) res[HpPlace.Key[p]] = lists[p].Count;
        return res;
    }

    // вернуть игру как была: оригиналы из копии, свои .sps — удалить
    public static void Restore(HpGame g, Action<string> say)
    {
        var m = LoadManifest(g); string bd = BackupDir(g);
        foreach (var kv in m.orig)
        {
            string bak = Path.Combine(bd, kv.Key), cur = Path.Combine(g.Dir, kv.Key);
            if (!File.Exists(bak)) continue;
            if (File.Exists(cur) && Sha(cur) == kv.Value) continue;
            File.Copy(bak, cur, true); say("restore " + kv.Key);
        }
        foreach (string s in m.sps) { string p = Path.Combine(g.SongsDir, s); try { if (File.Exists(p)) File.Delete(p); } catch { } }
        m.sps.Clear(); m.ours.Clear();
        App.WriteJson(ManifestPath(g), m);
    }

    // список песен игры для окна (из оригинала: копия, если есть, иначе файлы игры); имена — из английского языка (0001)
    public static List<Dictionary<string, object>> GameTracks(HpGame g)
    {
        string bd = BackupDir(g), sb = Path.Combine(bd, "UI", "SONGS", "SONGS.BNDL");
        var m = LoadManifest(g);
        string rel = Path.Combine("UI", "SONGS", "SONGS.BNDL");
        bool useBak = File.Exists(sb) && m.orig.ContainsKey(rel);
        var db = SongsDb.Read(useBak ? sb : g.SongsBndl);
        string lf = Path.Combine(useBak ? Path.Combine(bd, "UI", "LANGUAGE") : g.LangDir, "0001.BNDL");
        var names = File.Exists(lf) ? LangTable.Parse(Bnd2.Read(lf).Res[0].Data).S : new SortedDictionary<uint, string>();
        Func<uint, string> N = id => { string s; return id != 0 && names.TryGetValue(id, out s) ? s : ""; };
        var res = new List<Dictionary<string, object>>();
        var race = db.Lists[SongsDb.ListRace].Songs; var pur = db.Lists[SongsDb.ListPursuit].Songs;
        int k = 0;
        foreach (uint id in race.Concat(pur.Where(x => !race.Contains(x))))
        {
            var s = db.Songs[id]; bool inR = race.Contains(id), inP = pur.Contains(id);
            string title = N(s.Title), artist = N(s.Artist);
            if (title == "") { k++; title = "Pursuit theme " + k; artist = "Need for Speed Hot Pursuit"; }
            HpStream st; db.Streams.TryGetValue(s.Stream, out st);
            res.Add(new Dictionary<string, object> { { "slot", id.ToString() }, { "title", title }, { "artist", artist }, { "album", N(s.Album) },
                { "def", new[] { inR, inP, inR, inR, inR } }, { "len", st != null ? st.LenMs / 1000.0 : 0 } });   // [гонки, погоня, на время, RR, свободная езда]: в игре виды гонок = список гонок
        }
        return res;
    }

    // установлено ли наше сейчас
    public static bool Installed(HpGame g)
    {
        var m = LoadManifest(g); string rel = Path.Combine("UI", "SONGS", "SONGS.BNDL"), ours;
        return m.ours.TryGetValue(rel, out ours) && File.Exists(g.SongsBndl) && Sha(g.SongsBndl) == ours;
    }
}
