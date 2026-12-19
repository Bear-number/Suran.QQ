using System;
using System.Collections.Generic;

namespace Suran.QQ;

/// <summary>
/// 工具文档分两册：&lt;QQModule/&gt; 放日常用的（发消息、发媒体、找人、查群），
/// &lt;QQManage/&gt; 放管理与后台（群管理、入群审批、频道、面板菜单、原始端点）。
/// 函数照常全部注册，分册只决定说明写进哪一册；名字不在这张表里的自动落到第二册。
/// </summary>
static class QQDocBook
{
    /// <summary>第二册的标签名。</summary>
    public const string ManageName = "QQManage";

    /// <summary>第一册保留的函数；其余进第二册。</summary>
    static readonly HashSet<string> core = new(StringComparer.Ordinal) {
        // 自检
        "QQEnv",
        // 发消息与媒体
        "QQSend", "QQSendText", "QQSendVoice", "QQSendButton", "QQSendArk", "QQSendPictureCard", "QQSendMedia",
        "QQStreamText", "QQTypingNotify", "QQRecall", "QQAnswerInteraction", "QQExpandForward",
        // 找人、身份、分享
        "QQFindPerson", "QQIdentityShow", "QQBindIdentity", "QQUserInfo", "QQGenerateShareLink",
        // markdown 图片素材
        "QQMarkdownImages", "QQUploadMarkdownImage", "QQDeleteMarkdownImage",
        // 查群与最近消息
        "QQGroupInfo", "QQGroupAnnounces", "QQGroupMembers", "QQGroupMemberInfo", "QQGroupBotState", "QQRecentMessages"
    };

    public static bool IsCore(string name) => core.Contains(name);
}
