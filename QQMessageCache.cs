#nullable enable annotations
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Suran.QQ;

/// <summary>一条收到的消息：群聊按 group_openid 归组，私聊按对方 user_openid 归组。</summary>
public sealed class QQReceivedMessage
{
    public string MessageId { get; init; } = "";

    /// <summary>群 openid；私聊为空。</summary>
    public string GroupId { get; init; } = "";

    /// <summary>发送者 openid；私聊时就是对话对端。</summary>
    public string SenderId { get; init; } = "";

    public string SenderName { get; init; } = "";

    public string Text { get; init; } = "";

    public DateTime Time { get; init; }
}

/// <summary>
/// 收到的消息按会话分文件追加到磁盘：group_&lt;openid&gt;.jsonl / private_&lt;openid&gt;.jsonl。
/// 单文件超过 MaxFileBytes 就轮转：当前文件改名成 .1（覆盖上一个旧档），新消息写入空文件；
/// 只保留 24 小时内的消息（读写都按 24 小时过滤），目录里超过 7 天没更新的文件直接删除。
/// </summary>
public sealed class QQReceivedMessageCache
{
    const long MaxFileBytes = 2 * 1024 * 1024;
    const int RetentionHours = 24;
    const int FileExpireDays = 7;

    static readonly JsonSerializerOptions jsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    readonly object gate = new();
    DateTime lastCleanupUtc = DateTime.MinValue;

    public void Add(string folder, bool isGroup, string targetId, QQReceivedMessage message)
    {
        lock (gate)
        {
            Directory.CreateDirectory(folder);
            DateTime nowUtc = message.Time.Kind == DateTimeKind.Utc ? message.Time : message.Time.ToUniversalTime();
            CleanupExpiredFiles(folder, nowUtc);
            string path = FilePath(folder, isGroup, targetId);
            if (File.Exists(path) && File.GetLastWriteTimeUtc(path) < nowUtc.AddHours(-RetentionHours))
            {
                // 这个会话超过 24 小时没新消息，旧文件已过保留期，直接清掉重来
                File.Delete(path);
                if (File.Exists(path + ".1"))
                {
                    File.Delete(path + ".1");
                }
            }
            if (File.Exists(path) && new FileInfo(path).Length >= MaxFileBytes)
            {
                File.Move(path, path + ".1", true);
            }
            File.AppendAllText(path, JsonSerializer.Serialize(message, jsonOptions) + "\n", Encoding.UTF8);
        }
    }

    /// <summary>某个群或某个私聊对端最近 count 条（只含最近 24 小时），按时间从旧到新。</summary>
    public List<QQReceivedMessage> Recent(string folder, bool isGroup, string targetId, int count)
    {
        lock (gate)
        {
            DateTime cutoff = DateTime.Now.AddHours(-RetentionHours);
            string path = FilePath(folder, isGroup, targetId);
            List<QQReceivedMessage> result = new();
            HashSet<string> seen = new(StringComparer.Ordinal);
            bool expired = false;
            foreach (string file in new[] { path, path + ".1" })
            {
                if (expired || File.Exists(file) == false || result.Count >= count)
                {
                    continue;
                }
                List<string> lines = File.ReadAllLines(file).ToList();
                for (int index = lines.Count - 1; index >= 0 && result.Count < count; index--)
                {
                    if (lines[index].Length == 0)
                    {
                        continue;
                    }
                    QQReceivedMessage? parsed = JsonSerializer.Deserialize<QQReceivedMessage>(lines[index]);
                    if (parsed == null)
                    {
                        continue;
                    }
                    if (parsed.Time < cutoff)
                    {
                        expired = true;
                        break;
                    }
                    if (parsed.MessageId.Length > 0 && seen.Add(parsed.MessageId) == false)
                    {
                        continue;
                    }
                    result.Add(parsed);
                }
            }
            result.Reverse();
            return result;
        }
    }

    void CleanupExpiredFiles(string folder, DateTime nowUtc)
    {
        if (nowUtc - lastCleanupUtc < TimeSpan.FromHours(1))
        {
            return;
        }
        lastCleanupUtc = nowUtc;
        DateTime expireBefore = nowUtc.AddDays(-FileExpireDays);
        foreach (string file in Directory.EnumerateFiles(folder))
        {
            if (File.GetLastWriteTimeUtc(file) < expireBefore)
            {
                File.Delete(file);
            }
        }
    }

    static string FilePath(string folder, bool isGroup, string targetId)
    {
        string safe = new(targetId.Where(char.IsAsciiLetterOrDigit).ToArray());
        return Path.Combine(folder, (isGroup ? "group_" : "private_") + safe + ".jsonl");
    }
}
