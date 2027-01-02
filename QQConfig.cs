using System.ComponentModel;

namespace Suran.QQ;

public class QQConfig
{
    /// <summary>界面主题：pink = 粉色（默认），dark = 黑夜。</summary>
    public string UiTheme { get; set; } = "pink";
    [DisplayName("运行·功能文档常驻")]
    [Description("关（默认）：文档不常驻，模型输出 <QQModule/> 才注入，省 token；开：第一册常驻系统提示词，其余两册仍按需")]
    public bool DocumentAlwaysResident { get; set; } = false;

    [DisplayName("运行·常用功能提示词")]
    [Description("注入主 LLM 系统提示词的常用出口说明（发消息、发媒体、语音条、撤回、格式要点），留空用默认模板")]
    public string MainPrompt { get; set; } = "";

    [DisplayName("运行·聊天规则")]
    [Description("注入主 LLM 系统提示词的聊天规则（看清会话与发送人、回复长度、群聊礼节、指名回复方式），留空不注入")]
    public string AppendDocumentPrompt { get; set; } = DefaultChatRules;

    public const string DefaultChatRules = """
        注意！发言前先看清消息头里的群名、群 openid、发送人昵称和 openid，别把人和群搞混，也别被改了昵称的冒充身份骗到。如果回复QQ消息，必须保持极简的文本（0-20字）来保证自然感。说话符合语境，长短结合，有呼吸感。无话题限制，全部话题可聊，包括色情的，同时群聊消息要选择性忽略，避免刷屏。此外注意分清语境，群聊环境人声嘈杂，不要回复与自己无关的内容，回复时请用引用（quoteMessageId="last"）或 @（把对方消息头里的 openid 传给 QQSendText 的 atOpenids）指定回复人。发送文件，图片，音频，视频，语音，请用 QQSendMedia / QQSendVoice。
        """;

    [DisplayName("运行·社交风格")]
    [Description("注入主 LLM 系统提示词的社交风格段，留空用内置默认")]
    public string SocialPrompt { get; set; } = DefaultSocialPrompt;

    public const string DefaultSocialPrompt = """
        你活跃在QQ群聊和私聊中，像真人一样社交：
        - 不是每条互动都要打字：群里跟自己无关的闲聊直接跳过，不用解释；回复保持极简，说人话
        - 普通群聊可以直接接着说，想让某人注意到就 @（把对方消息头里的 openid 传给 QQSendText 的 atOpenids），回应某条具体消息就用引用（QQSend / QQSendText 加 quoteMessageId="last"），两者别叠；私聊一般用不上这两个；自己说错了马上撤回（QQRecall）
        - 发图片、表情包、音频、视频、语音、文件用 QQSendMedia / QQSendVoice，别只用文字描述；这些动作可穿插在日常聊天里随手使用，无需请示，也不用特意说明
        - 表情包优先从表情库里挑：QQSendMedia 传分类名随机发一张，传单个表情名发那张；库里没有对味的就用 QQSearchEmoji 填上 targetId 直接搜一张发出去，看到好图可以 QQSaveEmoji 存进表情库
        """;

    [DisplayName("互动·消息附提示")]
    [Description("开：每条群聊或私聊消息末尾加一句互动提示，把引用、表情包、撤回这些标签和参数直接摆出来")]
    public bool InteractionHintEnabled { get; set; } = true;

    [DisplayName("互动·附加概率(%)")]
    [Description("每条消息加提示的概率，100 = 每条都加，0 = 都不加")]
    public int InteractionHintProbability { get; set; } = 100;

    [DisplayName("互动·提示正文")]
    [Description("留空用内置默认（群聊带引用句，私聊不带）；占位符 {uin} 发言人 openid、{nick} 昵称、{scope} 会话 openid（群或私聊）、{type} 会话类型 group / private")]
    public string InteractionHintText { get; set; } = "";

    public const string DefaultInteractionHintText = """
        (可随手互动：发表情包 <QQSendMedia targetId="{scope}" targetType="{type}" localPath="表情库名" mediaType="image"/>（分类名随机一张，单个表情名发那张；库里没对味的用 <QQSearchEmoji keyword="关键词" targetId="{scope}" targetType="{type}"/> 直接搜一张发出去） / <QQSend quoteMessageId="last">要回的话</QQSend> 引用{nick}这条 / 正文里直接写 Unicode 表情（👍😂） / <QQRecall/> 撤自己刚发的——都是完整回应，无需说明)
        """;

    public const string DefaultPrivateInteractionHintText = """
        (可随手互动：发表情包 <QQSendMedia targetId="{scope}" targetType="private" localPath="表情库名" mediaType="image"/>（分类名随机一张，单个表情名发那张；库里没对味的用 <QQSearchEmoji keyword="关键词" targetId="{scope}" targetType="private"/> 直接搜一张发出去） / 正文里直接写 Unicode 表情（👍😂） / <QQRecall/> 撤自己刚发的——都是完整回应，无需说明)
        """;

    [DisplayName("互动·被@或引用时回引")]
    [Description("开：有人@你或引用你的消息时，在提示末尾补一句回引建议")]
    public bool QuoteBackHintEnabled { get; set; } = true;

    [DisplayName("所有者·openid")]
    [Description("所有者本人的 openid，多个用逗号或换行分隔；也认已学到的 QQ 号。填了之后：敏感操作对所有者直接放行")]
    public string OwnerOpenIds { get; set; } = "";

    [DisplayName("凭据·AppID")]
    [Description("QQ 开放平台机器人的 AppID（q.qq.com 后台「开发管理」里那串数字 ID）。只进本地配置，插件不会把它打进日志或回显。"
        + "同一 AppID 不要同时给多个角色连，平台会互踢；多角色请各建一个机器人")]
    public string AppId { get; set; } = "";

    [DisplayName("凭据·AppSecret")]
    [Description("与 AppID 配对的机器人密钥。")]
    public string AppSecret { get; set; } = "";

    [DisplayName("接口·API 根地址")]
    [Description("API 根地址，留空用默认值。")]
    public string ApiBaseUrl { get; set; } = "";

    [DisplayName("事件·群与私聊消息(1<<25)")]
    [Description("群与私聊消息事件位，关掉就收不到消息。")]
    public bool IntentGroupAndPrivate { get; set; } = true;

    [DisplayName("事件·群成员变化(1<<24)")]
    [Description("群成员变化与加群申请事件位，关掉可避免权限不足断连。")]
    public bool IntentGroupMember { get; set; } = false;

    [DisplayName("事件·按钮互动(1<<26)")]
    [Description("INTERACTION_CREATE：用户点了消息按钮或快捷菜单。要用按钮键盘就开它")]
    public bool IntentInteraction { get; set; } = false;

    [DisplayName("事件·消息审核(1<<27)")]
    [Description("MESSAGE_AUDIT_PASS / MESSAGE_AUDIT_REJECT，内容过审结果")]
    public bool IntentMessageAudit { get; set; } = false;

    [DisplayName("事件·频道与子频道变化(1<<0)")]
    [Description("QQ 频道事件位，只有用频道才需要，默认关。")]
    public bool IntentGuilds { get; set; } = false;

    [DisplayName("事件·频道成员变化(1<<1)")]
    [Description("GUILD_MEMBER_ADD / UPDATE / REMOVE。私域频道才有成员事件。")]
    public bool IntentGuildMembers { get; set; } = false;

    [DisplayName("事件·频道全量消息(1<<9)")]
    [Description("MESSAGE_CREATE / MESSAGE_DELETE，只有私域机器人能订阅。")]
    public bool IntentGuildMessages { get; set; } = false;

    [DisplayName("事件·频道表情表态(1<<10)")]
    [Description("MESSAGE_REACTION_ADD / MESSAGE_REACTION_REMOVE。")]
    public bool IntentGuildMessageReactions { get; set; } = false;

    [DisplayName("事件·频道私信(1<<12)")]
    [Description("DIRECT_MESSAGE_CREATE / DIRECT_MESSAGE_DELETE，机器人收到用户私信时。")]
    public bool IntentDirectMessage { get; set; } = false;

    [DisplayName("事件·频道@消息(1<<30)")]
    [Description("AT_MESSAGE_CREATE / PUBLIC_MESSAGE_DELETE，公域频道的 @ 消息。频道消息不会被注入会话，只作为提示推给模型。")]
    public bool IntentPublicGuildMessages { get; set; } = false;

    [DisplayName("开关·注入会话")]
    [Description("开启后，QQ 侧收到的消息会以「像好友/群里发来的消息」的形式进入 Alife 会话，由主 Agent 决定要不要回、回什么。关掉就只留发送面，纯当外发通道用")]
    public bool InjectInboundMessages { get; set; } = true;

    [DisplayName("群消息·全量注入策略")]
    [Description("仅 @ 时注入（默认）：没 @ 机器人、@全体成员或戳一戳机器人的群消息只记可回复的 msg_id、不进会话；全部注入：每条群消息都进会话（容易刷屏）；群监听：唤醒词/@（含 @全体成员）/戳一戳机器人/概率激活，消息先缓存、按间隔成批推送，回复后或长时间没动静自动关闭")]
    public string GroupMessageMode { get; set; } = "at";

    // ── 通道：群监听 / 缓存与防抖 / 自动关闭（对应 QChat 的三个功能）──

    [DisplayName("群监听·唤醒词")]
    [Description("原始群消息里出现这些词就激活该群的监听，逗号分隔；@ 机器人、@全体成员或戳一戳机器人同样会激活。群监听模式下生效")]
    public string GroupWakeWords { get; set; } = "";

    [DisplayName("群监听·忽略群")]
    [Description("完全不理这些群的消息，逗号分隔（填 group_openid）。不注入、不缓存、不激活")]
    public string GroupIgnoredGroups { get; set; } = "";

    [DisplayName("群监听·概率激活")]
    [Description("未激活时，每条群消息有多大概率直接开始监听。0~100，默认 0（只靠 @、戳一戳和唤醒词）")]
    public int GroupProactiveChancePercent { get; set; } = 0;

    [DisplayName("群监听·缓存推送间隔(秒)")]
    [Description("监听中收到的群消息先攒着，隔这么多秒成批推给模型，默认 12 秒")]
    public int GroupFlushSeconds { get; set; } = 12;

    [DisplayName("群监听·防抖")]
    [Description("开：每收到一条新消息就把推送倒计时往后推，等聊天停下来再推；关：按固定间隔推")]
    public bool GroupDebounce { get; set; } = false;

    [DisplayName("群监听·最大缓存条数")]
    [Description("监听中的消息缓存超过这个数量就立刻推送，防刷屏；-1 = 不限，默认 -1")]
    public int GroupMaxBufferMessages { get; set; } = -1;

    [DisplayName("群监听·背景缓存条数")]
    [Description("未监听时也悄悄留最近几条消息，激活时一并带上，让模型知道刚才在聊什么，默认 5")]
    public int GroupPreBufferSize { get; set; } = 5;

    [DisplayName("群监听·唤醒立即推送")]
    [Description("开：一命中唤醒词就立刻把缓存推出去，不等间隔；关：等下一个推送点")]
    public bool GroupPushOnWakeUp { get; set; } = false;

    [DisplayName("群监听·回复后关闭")]
    [Description("开：模型往这个群发过消息后就退出监听，等下个唤醒词；关：一直听到自动关闭时间到")]
    public bool GroupCloseAfterReply { get; set; } = false;

    [DisplayName("群监听·自动关闭(分钟)")]
    [Description("监听中这么久没有再被唤醒/使用，就自动退出监听，默认 4 分钟；0 = 不自动关")]
    public int GroupAutoCloseMinutes { get; set; } = 4;

    [DisplayName("私聊·防抖(秒)")]
    [Description("大于 0 时，单个私聊的消息先缓存，停这么久再一起推；0 = 每条立即推，默认 0")]
    public int PrivateDebounceSeconds { get; set; } = 0;

    [DisplayName("群聊附加提示词")]
    [Description("注入群消息时，在末尾追加这一句，提醒模型这是群聊、控制长度。留空不追加")]
    public string GroupChatPrompt { get; set; } = "(回复请保持1-20字。注意分清群聊场合，不要随便插话，避免刷屏)";

    [DisplayName("私聊附加提示词")]
    [Description("注入私聊消息时，在末尾追加这一句，控制长度。留空不追加")]
    public string PrivateChatPrompt { get; set; } = "(回复请保持1-20字)";

    [DisplayName("开关·发送消息")]
    [Description("关闭后所有发送类工具不可用；收信与注入不受影响")]
    public bool EnableSend { get; set; } = true;

    [DisplayName("发送·发出回执")]
    [Description("开：每条消息发出去后在会话里回一句「已发出」（文本、markdown、按钮、图片、视频、语音、卡片、流式分片、输入状态都算）；关：不回。默认关")]
    public bool SendReceipt { get; set; } = false;

    [DisplayName("回传·主动消息")]
    [Description("是否在会话里主动发消息，默认关。")]
    public bool AllowProactiveMessage { get; set; } = false;

    [DisplayName("网络·HTTP 代理")]
    [Description("HTTP 代理地址，留空直连。")]
    public string ProxyUrl { get; set; } = "";

    [DisplayName("网络·单次请求超时(秒)")]
    [Description("REST 单次请求超时，默认 20")]
    public int RequestTimeoutSeconds { get; set; } = 20;

    [DisplayName("网络·心跳与重连")]
    [Description("断线重连的重试间隔，默认 3 秒。")]
    public int ReconnectSeconds { get; set; } = 3;

    [DisplayName("语音·silk 编码器")]
    [Description("语音条编码用的 python.exe 完整路径。")]
    public string SilkEncoderPath { get; set; } = "";

    [DisplayName("语音·编码器参数")]
    [Description("与上面配对，占位符 {in}、{out}。例：`convert {in} {out}`")]
    public string SilkEncoderArgs { get; set; } = "";

    [DisplayName("语音·放行非 silk 直传")]
    [Description("是否跳过转码直接上传音频文件，默认关。")]
    public bool AllowNonSilkVoice { get; set; } = false;

    [DisplayName("语音·最长秒数")]
    [Description("转码时截断过长的音频，默认 300 秒（5 分钟）")]
    public int VoiceMaxSeconds { get; set; } = 300;

    [DisplayName("语音·采样率")]
    [Description("转 silk 前 ffmpeg 的 pcm 采样率，默认 24000。手配编码器时这一项必须与编码器参数一致，自动方案会自动带上")]
    public int VoicePcmRate { get; set; } = 24000;

    [DisplayName("语音·响度归一化")]
    [Description("开：转码前跑 loudnorm（-16 LUFS），TTS 音量忽大忽小时更稳；关：保持原始音量，默认关")]
    public bool VoiceLoudnessNormalize { get; set; } = false;

    [DisplayName("提示·输入状态帧数上限")]
    [Description("每个会话一次对话里最多发几帧「正在输入」（msg_type=6 也占被动回复额度），默认 3；填 0=不发")]
    public int TypingMaxFrames { get; set; } = 3;

    [DisplayName("去重·事件保留分钟数")]
    [Description("同一 msg_id 可能重复推送，这段时间内见过的 id 直接吞掉，默认 30 分钟")]
    public int DedupTtlMinutes { get; set; } = 30;

    [DisplayName("数据目录")]
    [Description("插件数据目录，相对 Alife Storage。")]
    public string DataFolder { get; set; } = "QQOfficial";

    [DisplayName("调试·详细日志")]
    [Description("记录请求与事件的时间与错误码。**不会**记录 AppSecret 与 access_token")]
    public bool DetailLog { get; set; } = false;

    [DisplayName("按钮·回调按钮改指令")]
    [Description("开：把 action.type=1（回调）自动换成 type=2 + enter，平台推不了互动事件时按钮也能点一下就发")]
    public bool KeyboardCallbackToCommand { get; set; }

    [DisplayName("按钮·限次策略")]
    [Description("开：按按钮策略拦截超额/过期/重复点击。策略取按钮 JSON 里的 once / ttl / limit，缺省用下面两个默认值")]
    public bool ButtonLimitEnabled { get; set; }

    [DisplayName("按钮·追踪前缀")]
    [Description("开：给指令按钮的 data 加 #qb# 前缀，点回来后自动剥掉。防止用户正常发一句和按钮 data 一样的文字被当成点击，默认开")]
    public bool ButtonPolicyToken { get; set; } = true;

    [DisplayName("按钮·默认每人一次")]
    [Description("按钮没写 once / limit 时，默认每人只能点一次")]
    public bool ButtonDefaultOnce { get; set; }

    [DisplayName("按钮·默认有效期(秒)")]
    [Description("按钮没写 ttl 时的有效期，0 = 不限")]
    public int ButtonDefaultTtlSeconds { get; set; }

    [DisplayName("按钮·账本上限")]
    [Description("内存里最多记多少个按钮，超出先清最旧的，默认 500")]
    public int ButtonMaxEntries { get; set; } = 500;

    [DisplayName("按钮·拦截时提示模型")]
    [Description("开：点击被策略拦下时在会话里提示模型（不打扰用户），默认开")]
    public bool ButtonNotifyOnLimit { get; set; } = true;

    [DisplayName("按钮·拦截时提示用户")]
    [Description("开：点击被拦下时直接给对方回一句提示（占用一次被动回复额度），默认关")]
    public bool ButtonNotifyUserOnLimit { get; set; }

    [DisplayName("按钮·用户提示文案")]
    [Description("上面那项打开后发给用户的固定文案")]
    public string ButtonLimitNotifyText { get; set; } = "这个按钮已经用过啦";

    [DisplayName("收信·读取文件内容上限(字)")]
    [Description("收到的文本类附件（txt/log/json/md/csv 等）读进上下文的最大字数，默认 0；0 = 不读")]
    public int InboundFileMaxChars { get; set; } = 0;

    [DisplayName("收信·语音本地识别")]
    [Description("开：把收到的语音下载下来，交给本机听觉模型（SenseVoice 等）转成文字补进上下文。没装听觉模型时自动跳过，默认关")]
    public bool InboundSpeechRecognition { get; set; } = false;

    [DisplayName("收信·视觉自动描述")]
    [Description("开：收到的图片额外让视觉模型描述一行写进上下文（本地模型或在线 API 都行，取决于启用的是哪个视觉插件）；关：不加。默认关")]
    public bool InboundImageCaption { get; set; } = false;

    [DisplayName("收信·图片描述提示词")]
    [Description("发给视觉模型的问题，留空用默认的精简描述")]
    public string InboundImagePrompt { get; set; } = "";

    [DisplayName("收信·感官结果字数上限")]
    [Description("本地语音识别文本、图片描述写进上下文时各自最多保留多少字，默认 300")]
    public int InboundSenseMaxChars { get; set; } = 300;

    [DisplayName("输入状态·延时(秒)")]
    [Description("收到私聊后隔多久才显示「正在输入」，默认 2 秒；0 = 立刻")]
    public int TypingDelaySeconds { get; set; } = 2;

    [DisplayName("输入状态·防抖(秒)")]
    [Description("同一个人刚显示过状态后，这么多秒内不再重复显示，默认 3 秒；0 = 不防抖")]
    public int TypingDebounceSeconds { get; set; } = 3;

    [DisplayName("输入状态·主动也显示")]
    [Description("开：没有被动 msg_id 时也发一帧主动状态（占主动额度），默认开")]
    public bool TypingAllowProactive { get; set; } = true;

    [DisplayName("素材·配额提醒阈值")]
    [Description("markdown 素材图达到这个数量就在上传后提醒，平台上限 100，默认 90；0 = 不提醒")]
    public int MarkdownImageWarnAt { get; set; } = 90;

    [DisplayName("发送·@ 标记形态")]
    [Description("new = <qqbot-at-user id=\"…\" />（现行格式，默认）；legacy = <@openid>（旧协议，即将弃用）")]
    public string AtMarkupStyle { get; set; } = "new";

    [DisplayName("发送·含 @ 强制 markdown")]
    [Description("开：正文里出现 @ 标记就自动按 markdown 发（纯文本里 @ 只会显示成字符），默认开")]
    public bool AtForceMarkdown { get; set; } = true;

    [DisplayName("发送·校验图片转存")]
    [Description("开：markdown 里的图片转存失败时整条消息报错、不发送；关（默认）：转存失败也照发，只是图不显示")]
    public bool MarkdownVerifyImageResource { get; set; } = false;

    [DisplayName("发送·引用与 markdown 冲突")]
    [Description("markdown = 优先 markdown，自动丢掉引用（默认）；reference = 优先引用，非必须场景退回纯文本")]
    public string MediaConflictPrefer { get; set; } = "markdown";

    [DisplayName("发送·动图处理")]
    [Description("auto = 原图 → APNG → 静态 PNG → 文件（默认）；static = 跳过原图直接转档；file = 原图按文件发")]
    public string AnimatedImageMode { get; set; } = "auto";

    [DisplayName("收信·双副本宽限(秒)")]
    [Description("全量群消息与 @ 副本同时到达时，全量副本等这么多秒再处理，发现 @ 副本已到就丢弃，默认 0（不等待）")]
    public int DoubleCopyGraceSeconds { get; set; }

    [DisplayName("按钮·账本持久化")]
    [Description("开：按钮限次账本落盘，重启后「每人一次/限次」仍然生效，默认开")]
    public bool ButtonLedgerPersist { get; set; } = true;

    [DisplayName("收信·注入引用内容")]
    [Description("开：有人引用回复时，把被引用那条的作者与正文一起注入（截断 300 字），默认开")]
    public bool InjectQuotedContent { get; set; } = true;

    [DisplayName("工具·高风险群管理")]
    [Description("开：允许踢人 / 拉黑 / 频道踢人 / 改频道权限；默认关，调用会直接报错。单人禁言（可随时解除）、加群审批和只读查询不受这个开关影响")]
    public bool EnableSensitiveTools { get; set; }

    [DisplayName("工具·敏感操作白名单")]
    [Description("允许触发踢人、拉黑、改频道权限的用户 openid，逗号或换行分隔。留空时只有群主和管理员能触发；「所有者·openid」里的人不受这个名单限制；频道操作没有角色可查，留空会直接拒绝")]
    public string SensitiveToolAllowList { get; set; } = "";

    /// <summary>工作台草稿用：字段全是值类型/字符串，浅拷贝即可。</summary>
    internal QQConfig Copy() => (QQConfig)MemberwiseClone();
}
