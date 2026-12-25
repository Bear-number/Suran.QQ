using System;
using System.Collections.Generic;

namespace Suran.QQ;

/// <summary>
/// 工具文档分三册：&lt;QQModule/&gt; 放日常用的（发消息、发媒体、找人、查群），
/// &lt;QQManage/&gt; 放群管理与后台（群管理、入群审批、面板菜单、原始端点），
/// &lt;QQChannel/&gt; 放频道与子频道。函数照常全部注册，分册只决定说明写进哪一册；
/// 名字不在这两张表里的自动落到管理册。
/// </summary>
static class QQDocBook
{
    /// <summary>管理册的标签名。</summary>
    public const string ManageName = "QQManage";

    /// <summary>频道册的标签名。</summary>
    public const string ChannelName = "QQChannel";

    /// <summary>日常册保留的函数。</summary>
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

    /// <summary>频道册的函数：频道、子频道、频道成员/身份组/权限、频道消息与私信。</summary>
    static readonly HashSet<string> channel = new(StringComparer.Ordinal) {
        // 频道与子频道
        "QQMyGuilds", "QQGuildChannels", "QQCreateGuildChannel", "QQUpdateGuildChannel", "QQGuildChannelInfo",
        // 频道成员与身份组
        "QQGuildMembers", "QQGuildMember", "QQGuildKickMember", "QQGuildMemberRole",
        "QQGuildRoles", "QQCreateGuildRole", "QQUpdateGuildRole", "QQDeleteGuildRole", "QQGuildRoleMembers",
        // 权限与禁言
        "QQChannelPermission", "QQUpdateChannelPermission", "QQChannelRolePermission", "QQUpdateChannelRolePermission",
        "QQGuildApiPermissions", "QQRequestApiPermission", "QQGuildMuteMember", "QQGuildMuteAll",
        // 精华、日程、语音、论坛帖子
        "QQChannelPins", "QQChannelPin", "QQChannelSchedules", "QQCreateSchedule", "QQUpdateSchedule", "QQDeleteSchedule",
        "QQChannelMic", "QQChannelThreads", "QQChannelThread", "QQUpdateThread", "QQDeleteThread",
        "QQThreadPosts", "QQCreateThreadPost", "QQDeleteThreadPost",
        // 频道消息、表态、私信
        "QQChannelMessages", "QQChannelReaction", "QQChannelReactionUsers",
        "QQChannelSendText", "QQChannelSendEmbed", "QQChannelRecall",
        "QQDirectMessageCreate", "QQDirectMessageSend", "QQDirectMessageRecall"
    };

    public static bool IsCore(string name) => core.Contains(name);

    public static bool IsChannel(string name) => channel.Contains(name);
}
