using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Alife.Foundation;
using Alife.Function.FunctionCaller;

namespace Suran.QQ;

/// <summary>本地表情库：Emotes 目录下根目录文件算单个表情，子文件夹算分类（发某分类时随机挑一张）；支持存图与在线搜表情。</summary>
public partial class QQModule
{
    static readonly string[] emoteExtensions = [".png", ".jpg", ".jpeg", ".gif", ".webp"];
    const int emoteMaxBytes = 10 * 1024 * 1024;

    static readonly HttpClient emoteHttp = CreateEmoteHttp();

    static string EmoteFolder => Path.Combine(AlifePath.StorageFolderPath, "Emotes");

    static bool IsEmoteFile(string path) =>
        emoteExtensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase);

    static HttpClient CreateEmoteHttp()
    {
        HttpClient client = new() { Timeout = TimeSpan.FromSeconds(60) };
        client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
        client.DefaultRequestHeaders.TryAddWithoutValidation("Referer", "https://qq.com/");
        return client;
    }

    [XmlFunction(FunctionMode.OneShot)]
    [Description("把图片存进本地表情库（Storage/Emotes），之后用 QQSendMedia 按名字发送。source 给图片网址或本地路径，name 带后缀（png/jpg/jpeg/gif/webp），category 可选，存进分类子文件夹")]
    public async Task QQSaveEmoji(
        [Description("图片网址或本地图片路径")] string source,
        [Description("保存的文件名，如 猫猫.gif")] string name,
        [Description("分类子文件夹名，可省略")] string category = "")
    {
        string rawSource = (source ?? "").Trim();
        string fileName = Path.GetFileName((name ?? "").Trim());
        if (rawSource.Length == 0 || fileName.Length == 0)
            throw new Exception("source 和 name 都要填");
        if (IsEmoteFile(fileName) == false)
            throw new Exception("文件名要带支持的图片后缀：" + string.Join("/", emoteExtensions));

        string folder = Path.GetFileName((category ?? "").Trim());
        string baseDir = EmoteFolder;
        string dir = folder.Length > 0 ? Path.Combine(baseDir, folder) : baseDir;
        Directory.CreateDirectory(dir);

        string stem = Path.GetFileNameWithoutExtension(fileName);
        string ext = Path.GetExtension(fileName);
        string dest = Path.Combine(dir, fileName);
        for (int n = 2; File.Exists(dest); n++)
            dest = Path.Combine(dir, $"{stem}_{n}{ext}");

        byte[] bytes;
        if (rawSource.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            rawSource.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            using HttpResponseMessage response = await emoteHttp.GetAsync(rawSource, HttpCompletionOption.ResponseHeadersRead, DestroyCancellationToken);
            if (response.IsSuccessStatusCode == false)
                throw new Exception("图片下载失败：HTTP " + ((int)response.StatusCode));
            if (response.Content.Headers.ContentLength > emoteMaxBytes)
                throw new Exception($"图片超过 {emoteMaxBytes / 1024 / 1024}MB");
            bytes = await response.Content.ReadAsByteArrayAsync(DestroyCancellationToken);
        }
        else
        {
            if (File.Exists(rawSource) == false)
                throw new Exception("本地图片不存在：" + rawSource);
            bytes = await File.ReadAllBytesAsync(rawSource, DestroyCancellationToken);
        }
        if (bytes.Length == 0)
            throw new Exception("图片内容为空");
        if (bytes.Length > emoteMaxBytes)
            throw new Exception($"图片超过 {emoteMaxBytes / 1024 / 1024}MB");

        await File.WriteAllBytesAsync(dest, bytes, DestroyCancellationToken);
        string saved = Path.GetFileName(dest);
        string shown = folder.Length > 0 ? folder + "/" + saved : saved;
        interactor.Poke($"[表情库] 已保存：{shown}（发的时候 QQSendMedia 的 localPath 填这个）");
    }

    [XmlFunction(FunctionMode.OneShot)]
    [Description("按关键词搜腾讯在线表情：填了 targetId（可同时给 targetType）就直接挑第一张发出去；不填只返回图片网址，供 QQSendMedia 发或 QQSaveEmoji 存")]
    public async Task QQSearchEmoji(
        [Description("关键词，如：开心、猫猫、冒头")] string keyword,
        [Description("发到哪：group / private，和 targetId 一起填就直接发出去")] string targetType = "",
        [Description("目标群 openid 或用户 openid；填了就直接挑第一张发出去")] string targetId = "",
        [Description("没填 targetId 时返回几张，默认 5，最多 10")] int count = 5)
    {
        string key = (keyword ?? "").Trim();
        if (key.Length == 0)
            throw new Exception("keyword 不能为空");
        if (key.Length > 20)
            key = key[..20];
        int take = Math.Clamp(count, 1, 10);
        string url = "https://h5api.sginput.qq.com/wxbq/search?key=" + Uri.EscapeDataString(key) + "&page=1&num=" + take;
        using HttpResponseMessage response = await emoteHttp.GetAsync(url, DestroyCancellationToken);
        response.EnsureSuccessStatusCode();
        using JsonDocument doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(DestroyCancellationToken));

        List<string> urls = [];
        foreach (JsonElement item in QQJson.Array(doc.RootElement, "data"))
        {
            string imageUrl = QQJson.Text(item, "indexUrl").Trim();
            if (imageUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                urls.Add(imageUrl);
            if (urls.Count >= take)
                break;
        }
        if (urls.Count == 0)
        {
            interactor.Poke($"[在线表情] 没搜到「{key}」，换个关键词或从本地表情库发");
            return;
        }

        string target = (targetId ?? "").Trim();
        if (target.Length > 0)
        {
            await QQSendMedia(target, "image", "", urls[0], targetType.Trim().Length > 0 ? targetType.Trim() : "group");
            return;
        }

        StringBuilder text = new();
        text.AppendLine($"[在线表情] 「{key}」搜到 {urls.Count} 张：");
        for (int i = 0; i < urls.Count; i++)
            text.AppendLine($"{i + 1}. {urls[i]}");
        interactor.Poke(text.ToString().Trim());
    }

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
                .Where(path => IsEmoteFile(path))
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
                .Where(path => IsEmoteFile(path))
                .Select(Path.GetFileNameWithoutExtension).OfType<string>().ToArray();
            if (categories.Length > 0)
                text.AppendLine($"- 分类（传文件夹名随机发一张）：{string.Join("、", categories)}");
            if (individual.Length > 0)
                text.AppendLine($"- 单个表情：{string.Join("、", individual)}");
        }
        if (text.Length == 0)
            text.AppendLine("- 还没有配表情库");
        text.AppendLine($"- 存放位置 {folder.Replace('\\', '/')}：根目录下的文件算单个表情，子文件夹算分类，可以自己往里存");
        text.AppendLine("- 存表情：`<QQSaveEmoji source=\"图片网址或本地路径\" name=\"名字.gif\"/>`，存完 QQSendMedia 的 localPath 填存下来的名字");
        text.AppendLine("- 在线找表情：`<QQSearchEmoji keyword=\"关键词\" targetId=\"...\" targetType=\"group|private\"/>`，填了 targetId 直接发第一张；不填只返回图片网址");
        return text.ToString().Trim();
    }
}
