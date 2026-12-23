using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alife.Foundation;
using Alife.Function.FunctionCaller;

namespace Suran.QQ;

/// <summary>收到的消息缓存与查询：群聊、私聊分文件落盘，带真实 msg_id，供模型回看和引用。</summary>
public partial class QQModule
{
    readonly QQReceivedMessageCache receivedMessages = new();

    string MessagesFolder => Path.Combine(AlifePath.StorageFolderPath, Configuration.DataFolder.Trim(), "messages");
    string SentMessagesFolder => Path.Combine(MessagesFolder, "sent");

    void RememberSentMessage(bool isGroup, string targetId, string messageId, string refIdx, string text)
    {
        if (refIdx.Length == 0 && text.Length == 0)
        {
            return;
        }
        receivedMessages.Add(SentMessagesFolder, isGroup, targetId, new QQReceivedMessage
        {
            MessageId = refIdx.Length > 0 ? refIdx : messageId,
            GroupId = isGroup ? targetId : "",
            SenderId = "",
            SenderName = "我",
            Text = text,
            Time = DateTime.Now
        });
    }

    void RememberReceivedMessage(bool isGroup, string targetId, string senderId, string display, string messageId, string text)
    {
        receivedMessages.Add(MessagesFolder, isGroup, targetId, new QQReceivedMessage
        {
            MessageId = messageId,
            GroupId = isGroup ? targetId : "",
            SenderId = senderId,
            SenderName = display,
            Text = text,
            Time = DateTime.Now
        });
    }

    [XmlFunction(FunctionMode.OneShot)]
    [Description("查某个群或私聊最近 24 小时的聊天记录（含自己发的，按时间从旧到新，每条带真实 msg_id，可用于引用回复、撤回、总结）。"
        + "targetType：group 传 group_openid，private 传 user_openid；count 1~50，默认 20；已落盘，重载后仍可查")]
    public async Task QQRecentMessages(string targetId, string targetType = "group", int count = 20)
    {
        bool isGroup = IsGroupTarget(targetType, out string targetError);
        if (targetError.Length > 0)
        {
            throw new Exception(targetError);
        }
        string target = Need(targetId, "targetId");
        int want = Math.Clamp(count, 1, 50);
        List<QQReceivedMessage> list = receivedMessages.Recent(MessagesFolder, isGroup, target, want);
        List<QQReceivedMessage> sent = receivedMessages.Recent(SentMessagesFolder, isGroup, target, want);
        if (sent.Count > 0)
        {
            list.AddRange(sent);
            list = list.OrderBy(message => message.Time).TakeLast(want).ToList();
        }
        string where = isGroup ? "群 " + target : "与 " + target + " 的私聊";
        if (list.Count == 0)
        {
            interactor.Poke(where + " 没有消息记录");
            await Task.CompletedTask;
            return;
        }
        StringBuilder text = new();
        text.AppendLine(where + " 最近 " + list.Count.ToString(CultureInfo.InvariantCulture) + " 条消息"
            + "（[消息ID:xxx] 可给引用回复 / QQRecall）：");
        foreach (QQReceivedMessage message in list)
        {
            text.AppendLine("[" + message.Time.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + "] "
                + message.SenderId + "(" + message.SenderName + ") [消息ID:" + message.MessageId + "] " + message.Text);
        }
        interactor.Poke(text.ToString().TrimEnd());
        await Task.CompletedTask;
    }
}
