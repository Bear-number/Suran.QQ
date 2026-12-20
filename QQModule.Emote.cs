using System;
using System.IO;
using System.Linq;
using System.Text;
using Alife.Foundation;

namespace Suran.QQ;

/// <summary>本地表情库：Emotes 目录下根目录文件算单个表情，子文件夹算分类（发某分类时随机挑一张）。</summary>
public partial class QQModule
{
    static readonly string[] emoteExtensions = [".png", ".jpg", ".jpeg", ".gif", ".webp"];

    static string EmoteFolder => Path.Combine(AlifePath.StorageFolderPath, "Emotes");

    /// <summary>传文件夹名随机挑一张，传文件名（可省后缀）取那一张；找不到返回空串。</summary>
    static string ResolveEmotePath(string name)
    {
        string clean = (name ?? "").Trim();
        if (clean.Length == 0)
        {
            return "";
        }
        string direct = Path.Combine(EmoteFolder, clean);
        if (Directory.Exists(direct))
        {
            string[] files = Directory.GetFiles(direct, "*.*", SearchOption.TopDirectoryOnly)
                .Where(path => emoteExtensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase))
                .ToArray();
            return files.Length > 0 ? files[Random.Shared.Next(files.Length)] : "";
        }
        if (File.Exists(direct))
        {
            return direct;
        }
        foreach (string extension in emoteExtensions)
        {
            if (File.Exists(direct + extension))
            {
                return direct + extension;
            }
        }
        return "";
    }

    /// <summary>提示词里的表情库清单（每次注入时重扫，新存进去的表情立刻可见）。</summary>
    static string EmoteDocument()
    {
        string folder = EmoteFolder;
        StringBuilder text = new();
        if (Directory.Exists(folder))
        {
            string[] categories = Directory.GetDirectories(folder).Select(Path.GetFileName).OfType<string>().ToArray();
            string[] individual = Directory.GetFiles(folder)
                .Where(path => emoteExtensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase))
                .Select(Path.GetFileNameWithoutExtension).OfType<string>().ToArray();
            if (categories.Length > 0)
                text.AppendLine($"- 分类（传文件夹名随机发一张）：{string.Join("、", categories)}");
            if (individual.Length > 0)
                text.AppendLine($"- 单个表情：{string.Join("、", individual)}");
        }
        if (text.Length == 0)
            text.AppendLine("- 还没有配表情库");
        text.AppendLine($"- 存放位置 {folder.Replace('\\', '/')}：根目录下的文件算单个表情，子文件夹算分类，可以自己往里存");
        return text.ToString().Trim();
    }
}
