#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json.Nodes;

namespace Suran.QQ;

/// <summary>工作台「消息」页签的实时收发记录：只在内存里留最近 300 条，重载清空。</summary>
public partial class QQModule
{
    const int LiveLogCapacity = 300;

    /// <summary>一条收发记录：收 / 缓存 / 推 / 发。</summary>
    public readonly record struct QQLiveLogEntry(
        DateTime Time, string Direction, string Scope, string TargetId, string Target, string Text);

    readonly Queue<QQLiveLogEntry> liveLog = new();
    readonly object liveLogGate = new();

    void LogLive(string direction, bool isGroup, string targetId, string target, string text)
    {
        string flat = (text ?? "").ReplaceLineEndings(" ").Trim();
        if (flat.Length > 300)
            flat = flat[..300] + "…";
        lock (liveLogGate)
        {
            liveLog.Enqueue(new QQLiveLogEntry(DateTime.Now, direction,
                isGroup ? "群" : "私聊", targetId ?? "", target ?? "", flat));
            while (liveLog.Count > LiveLogCapacity)
                liveLog.Dequeue();
        }
    }

    /// <summary>工作台「实时收发」用：最近 take 条，新的在前。</summary>
    public IReadOnlyList<QQLiveLogEntry> RecentLiveLog(int take = 200)
    {
        lock (liveLogGate)
        {
            return liveLog.Reverse().Take(take).ToList();
        }
    }

    public void ClearLiveLog()
    {
        lock (liveLogGate)
        {
            liveLog.Clear();
        }
    }

    /// <summary>发出去的消息记一条「发」：从 payload 里取正文（纯文本 / markdown），媒体和卡片只标类型。</summary>
    void LogOutbound(bool isGroup, string targetId, JsonObject payload)
    {
        string id = targetId.Trim();
        string name = identities == null ? "" : isGroup ? identities.GroupName(id) : identities.DisplayName(id);
        LogLive("发", isGroup, id, name, OutgoingSummary(payload));
    }

    static string OutgoingSummary(JsonObject payload)
    {
        if (payload.TryGetPropertyValue("content", out JsonNode? content)
            && content is JsonValue contentValue
            && contentValue.TryGetValue<string>(out string text) && text.Trim().Length > 0)
        {
            return text.Trim();
        }
        if (payload.TryGetPropertyValue("markdown", out JsonNode? markdown)
            && markdown is JsonObject markdownObject
            && markdownObject.TryGetPropertyValue("content", out JsonNode? markdownContent)
            && markdownContent is JsonValue markdownValue
            && markdownValue.TryGetValue<string>(out string markdownText) && markdownText.Trim().Length > 0)
        {
            return markdownText.Trim();
        }
        long type = payload.TryGetPropertyValue("msg_type", out JsonNode? typeNode)
            && typeNode is JsonValue typeValue && typeValue.TryGetValue<long>(out long parsed)
            ? parsed : 0;
        return type switch
        {
            3 => "[ark 卡片]",
            7 => "[媒体消息]",
            6 => "[输入状态]",
            _ => "[消息类型 " + type.ToString(CultureInfo.InvariantCulture) + "]"
        };
    }
}
