// Patcher per la traduzione italiana di Cuisineer.
// Sostituisce i testi della lingua "Português (BR)" con quelli italiani e rinomina la voce del menu in "Italiano".
// Lavora sempre partendo dalle copie originali salvate nella cartella di backup.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public static class CuisineerITPatcher
{
    static uint BE32(BinaryReader r) { var b = r.ReadBytes(4); return (uint)(b[0] << 24 | b[1] << 16 | b[2] << 8 | b[3]); }
    static string CStr(BinaryReader r) { var l = new List<byte>(); byte c; while ((c = r.ReadByte()) != 0) l.Add(c); return Encoding.UTF8.GetString(l.ToArray()); }

    class Entry { public long PathID, Start, Size, EntryPos; public int ClassID; }

    // ---------- lettura dei testi di una lingua (es. "LOC_EN") dal file del gioco ----------
    // Usato per completare le righe non tradotte e per lo strumento di revisione:
    // i testi originali non vengono distribuiti, si leggono dalla copia installata.
    public static string[] ReadLanguage(string assetsPath, string langName)
    {
        long dataOffset; int version; var objs = ReadTable(assetsPath, out dataOffset, out version);
        using (var fs = File.Open(assetsPath, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            var r = new BinaryReader(fs);
            foreach (var e in objs)
            {
                if (e.ClassID != 114 || e.Size < 1000) continue;
                fs.Seek(dataOffset + e.Start + 28, SeekOrigin.Begin);
                int l = r.ReadInt32(); if (l <= 0 || l > 64) continue;
                string name = Encoding.UTF8.GetString(r.ReadBytes(l));
                if (name != langName) continue;
                while (fs.Position % 4 != 0) r.ReadByte();
                r.ReadInt32(); // campo lingua
                int n = r.ReadInt32(); var res = new string[n];
                for (int i = 0; i < n; i++)
                {
                    int sl = r.ReadInt32(); res[i] = Encoding.UTF8.GetString(r.ReadBytes(sl));
                    while (fs.Position % 4 != 0) r.ReadByte();
                }
                return res;
            }
        }
        return null;
    }

    static List<Entry> ReadTable(string assetsPath, out long dataOffset, out int version)
    {
        var objs = new List<Entry>();
        using (var fs = File.Open(assetsPath, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            var r = new BinaryReader(fs);
            BE32(r); BE32(r); version = (int)BE32(r); dataOffset = BE32(r); r.ReadBytes(4);
            if (version >= 22) { BE32(r); r.ReadBytes(8); long hi = BE32(r); long lo = BE32(r); dataOffset = (hi << 32) | lo; r.ReadBytes(8); }
            CStr(r); r.ReadInt32(); bool tt = r.ReadBoolean(); int tc = r.ReadInt32(); var cls = new List<int>();
            for (int i = 0; i < tc; i++)
            {
                int cid = r.ReadInt32(); r.ReadBoolean(); r.ReadInt16(); if (cid == 114) r.ReadBytes(16); r.ReadBytes(16); cls.Add(cid);
                if (tt) { int nc = r.ReadInt32(); int sb = r.ReadInt32(); r.ReadBytes(nc * 32 + sb); if (version >= 21) { int dc = r.ReadInt32(); r.ReadBytes(dc * 4); } }
            }
            int oc = r.ReadInt32();
            for (int i = 0; i < oc; i++)
            {
                while (fs.Position % 4 != 0) r.ReadByte();
                var e = new Entry(); e.EntryPos = fs.Position; e.PathID = r.ReadInt64();
                e.Start = (version >= 22 ? r.ReadInt64() : r.ReadUInt32()); e.Size = r.ReadUInt32(); e.ClassID = cls[r.ReadInt32()]; objs.Add(e);
            }
        }
        if (version != 22) throw new Exception("Versione del file assets non supportata: " + version);
        return objs;
    }

    // ---------- resources.assets ----------
    public static string PatchAssets(string assetsPath, string[] italian, string targetName)
    {
        long dataOffset; int version; var objs = ReadTable(assetsPath, out dataOffset, out version);

        // trova LOC_EN e l'oggetto di destinazione
        Entry target = null; byte[] targetData = null; int enCount = -1;
        using (var fs = File.Open(assetsPath, FileMode.Open, FileAccess.Read))
        {
            var r = new BinaryReader(fs);
            foreach (var e in objs)
            {
                if (e.ClassID != 114 || e.Size < 1000) continue;
                fs.Seek(dataOffset + e.Start + 28, SeekOrigin.Begin);
                int l = r.ReadInt32(); if (l <= 0 || l > 64) continue;
                string name = Encoding.UTF8.GetString(r.ReadBytes(l));
                if (name == targetName) { target = e; fs.Seek(dataOffset + e.Start, SeekOrigin.Begin); targetData = r.ReadBytes((int)e.Size); }
                if (name == "LOC_EN") { fs.Seek(dataOffset + e.Start + 28 + 4 + 8 + 4, SeekOrigin.Begin); enCount = r.ReadInt32(); }
            }
        }
        if (target == null) throw new Exception("Oggetto " + targetName + " non trovato");
        if (enCount != italian.Length) throw new Exception("Numero di righe diverso: gioco " + enCount + ", traduzione " + italian.Length + ". Il gioco potrebbe essere stato aggiornato.");

        // costruisci il nuovo oggetto: intestazione originale (fino al campo lingua) + array di stringhe italiane
        int p = 28; int nl = BitConverter.ToInt32(targetData, p); p += 4 + nl; while (p % 4 != 0) p++; p += 4; // nome + campo lingua
        var ms = new MemoryStream(); var w = new BinaryWriter(ms);
        w.Write(targetData, 0, p); w.Write(italian.Length);
        foreach (var s in italian) { var d = Encoding.UTF8.GetBytes(s ?? ""); w.Write(d.Length); w.Write(d); while (ms.Position % 4 != 0) w.Write((byte)0); }
        byte[] newData = ms.ToArray();

        using (var fs = File.Open(assetsPath, FileMode.Open, FileAccess.ReadWrite))
        {
            long end = fs.Length; long pad = (16 - (end % 16)) % 16; fs.Seek(end, SeekOrigin.Begin);
            for (int i = 0; i < pad; i++) fs.WriteByte(0);
            long newStart = end + pad; fs.Write(newData, 0, newData.Length);
            long newLen = fs.Length;
            var w2 = new BinaryWriter(fs);
            fs.Seek(target.EntryPos + 8, SeekOrigin.Begin); w2.Write(newStart - dataOffset); w2.Write((uint)newData.Length);
            // aggiorna la dimensione del file nell'intestazione (big endian, offset 24)
            fs.Seek(24, SeekOrigin.Begin); var sz = BitConverter.GetBytes(newLen); Array.Reverse(sz); w2.Write(sz);
        }
        return "Testi italiani scritti in " + targetName + " (" + italian.Length + " righe, " + newData.Length + " byte)";
    }

    // ---------- global-metadata.dat ----------
    public static string PatchMetadata(string metaPath, string oldName, string newName)
    {
        byte[] b = File.ReadAllBytes(metaPath);
        if (BitConverter.ToUInt32(b, 0) != 0xFAB11BAF) throw new Exception("global-metadata.dat non valido");
        int litOff = BitConverter.ToInt32(b, 8), litSize = BitConverter.ToInt32(b, 12);
        int dataOff = BitConverter.ToInt32(b, 16), dataSize = BitConverter.ToInt32(b, 20);
        byte[] oldB = Encoding.UTF8.GetBytes(oldName), newB = Encoding.UTF8.GetBytes(newName);
        if (newB.Length > oldB.Length) throw new Exception("Il nuovo nome e' piu' lungo del vecchio");
        int found = 0;
        for (int i = 0; i < litSize / 8; i++)
        {
            int e = litOff + i * 8; int len = BitConverter.ToInt32(b, e); int idx = BitConverter.ToInt32(b, e + 4);
            if (len != oldB.Length) continue;
            bool eq = true; for (int j = 0; j < len; j++) if (b[dataOff + idx + j] != oldB[j]) { eq = false; break; }
            if (!eq) continue;
            Array.Copy(BitConverter.GetBytes(newB.Length), 0, b, e, 4);
            Array.Copy(newB, 0, b, dataOff + idx, newB.Length);
            found++;
        }
        if (found == 0) throw new Exception("Nome lingua '" + oldName + "' non trovato nel codice del gioco");
        File.WriteAllBytes(metaPath, b);
        return "Voce del menu lingua rinominata: " + oldName + " -> " + newName + " (" + found + ")";
    }
}
