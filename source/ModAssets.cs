/*
 * SymphonyRecomp Achievements add-on
 *
 * (c) Copyright mxd, kia100
 *
 * See LICENSE in the root directory for more info.
 */

using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace SotnAchievements;

//little helper class to open assets if the mod is zipped
public sealed class ModAssets
{
    readonly string _root;
    readonly bool   _zip;
    readonly object _lock = new();
    string?         _prefix;

    ModAssets(string root, bool zip)
    {
        _root = root;
        _zip  = zip;
    }

    public static ModAssets? Open(string? root)
    {
        if (string.IsNullOrEmpty(root)) return null;
        if (Directory.Exists(root))     return new ModAssets(root, false);
        if (File.Exists(root))          return new ModAssets(root, true);
        return null;
    }

    public string Describe(string path) => _zip ? $"{_root}!/{path}" : Path.Combine(_root, path);

    public byte[]? ReadBytes(string path)
    {
        if (!_zip)
        {
            string full = Path.Combine(_root, path);
            return File.Exists(full) ? File.ReadAllBytes(full) : null;
        }

        lock (_lock)
        {
            using var zip = ZipFile.OpenRead(_root);
            _prefix ??= FindPrefix(zip);

            var entry = zip.GetEntry(_prefix + path.Replace('\\', '/'));
            if (entry == null) return null;

            using var src = entry.Open();
            using var dst = new MemoryStream((int)entry.Length);

            src.CopyTo(dst);
            return dst.ToArray();
        }
    }

    public string? ReadText(string path)
    {
        var bytes = ReadBytes(path);
        return bytes == null ? null : Encoding.UTF8.GetString(bytes);
    }

    static string FindPrefix(ZipArchive zip)
    {
        var json = zip.Entries
            .Where(e   => e.Name.Equals("mod.json", StringComparison.OrdinalIgnoreCase))
            .OrderBy(e => e.FullName.Length)
            .FirstOrDefault();

        return json == null ? "" : json.FullName[..^json.Name.Length];
    }
}
