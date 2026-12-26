using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;

namespace Suran.QQ;

/// <summary>
/// 官方机器人接口的失败。文档原话：「请不要依据 message 来判定一个请求是否失败，message 可能会随时调整」，
/// 所以这里只认数字码——但两套接口看的键不一样：
/// 取 token 的 /app/getAppAccessToken 用 code（且失败时 HTTP 仍是 200），其余 /v2 OpenAPI 用 err_code。
/// </summary>
public class QQApiException(string operation, int code, string message, string traceId) : Exception(Describe(operation, code, message, traceId))
{
    public string Operation { get; } = operation;
    public int Code { get; } = code;
    public string RawMessage { get; } = message;
    public string TraceId { get; } = traceId;

    // 排查指南取自官方文档的码表与本地既有记录；话术要让模型能自己决定下一步，而不是只报一个数字
    static readonly Dictionary<int, string> hints = new()
    {
        [100001] = "取凭证太频繁，退避后再试（access_token 有效期内重复取会返回同一个值，没必要重取）",
        [100007] = "AppID 无效或账号状态不正常（被封禁/已删除）",
        [100016] = "AppID 或 AppSecret 与开放平台后台不一致，去 q.qq.com 复制重来",
        [10004] = "这个 AppID 对应的账号不存在",
        [11253] = "该能力是白名单（内邀）权限，你还没开通——群信息/成员详情/bot_state 这类接口都会撞它",
        [11001] = "接口本身回「不支持的调用」：这个 app 的能力集里没有它（频道类 /users/@me/guilds 就是这样）。纯群聊用途别走频道类接口",
        [40011002] = "同上，err_code 形态：该 app 不支持这类调用（频道/子频道类接口对纯群聊就是这个）。要频道能力得在开放平台单独申请",
        [40034005] = "被动回复用的 msg_id 已过期，改成主动发送或重新拿一条消息的 id",
        [40034024] = "msg_id 无效或不属于当前会话（越权）",
        [40034026] = "event_id 已过期，被动回复窗口是事件后 60 分钟",
        [40034027] = "这个事件不支持回复",
        [40034100] = "主动消息配额超了（账号未认证 30/qpm，单群/单关系 20/qpm，单个好友每天 1000 条）",
        [40011026] = "鉴权失败：机器人不是群成员，先拉进群再调用",
        [40011027] = "AccessToken 无效或过期（已自动刷新重试；仍失败就检查 AppID/AppSecret 与服务器时间）",
        [40011028] = "用户或群已注销，关系链失效：清掉本地会话缓存并停止再向它发送",
        [40034100] = "主动消息配额超了：单聊企业/个人认证 10/qps、未认证 5/qps 且 30/qpm；群聊 60/qpm（未认证 30/qpm）；单关系 20/qpm，每个好友/群每天 1000 条",
        [40034101] = "机器人不是群成员，先把机器人拉进群",
        [40034105] = "主动消息发送失败、无权限：检查机器人权限设置与群聊主动消息开关",
        [40034122] = "召回消息已达区间上限，这个周期不能再发",
        [40034123] = "这条消息不支持召回",
        [40184001] = "对方与你没有好友关系，查不了用户信息、也发不了单聊消息",
        [40034128] = "被动回复超时或次数用完：群 60 分钟内最多 5 次（你是群主/管理员时 50 次）、单聊 60 分钟内最多 4 次",
        [40103011] = "操作失败：机器人在 WEB 管理端关闭了「移除群成员」权限开关",
        [40103012] = "操作失败：群主关闭了机器人的「移除群成员」操作权限",
        [40054002] = "机器人被禁言，等解禁后再发",
        [40054003] = "机器人不是群成员，先拉进群",
        [40054004] = "对方与机器人没有好友关系，发不了单聊消息",
        [40054005] = "同一 msg_id + 同一 msg_seq 被判去重（本插件每条回复会自动递增 msg_seq；若反复出现，检查是不是外部也在用同一个 seq）",
        [40054007] = "消息长度超限，缩短内容后再发",
        [40054010] = "不允许发送 URL，去掉消息里的链接",
        [40054013] = "用户已拒收消息，停止再向该用户发送",
        [40054018] = "消息过长或异常，缩短或检查内容后再发",
        [40061001] = "消息 id 形态不对：显示态 qqo-xxx 要先反解成真实 id 才能撤回",
        [40062003] = "无操作权限：你不是群管理员，或目标不是普通成员发的消息，撤不了",
        [40064004] = "已超出撤回时限：发送超过 2 分钟的消息不能撤回",
        [40064009] = "这条消息已被其他成员撤回",
        [40064010] = "这条消息已被自己撤回过了，不能重复撤",
        [50065001] = "消息撤回失败，平台内部错误，稍后重试",
        [305007] = "按钮样式不合法，render_data.style 只认 0、1、3、4",
        [40034029] = "按钮行列超限（最多 5 行 × 5 列，action.data ≤ 100 字符）",
        [630002] = "互动回调数据更新获取 AppID 失败",
        [304080] = "file_info 无效或已过期，重新上传拿新的",
        [850018] = "被禁言，发不出去",
        [850019] = "文件格式不支持",
        [850026] = "平台拉不到这个 URL（外链不可达或需要鉴权）",
        [850027] = "平台拉取超时",
        [850031] = "文件体积超限",
        [40093001] = "分片上传可重试",
        [40093002] = "当天分片上传配额用完",
        [50002] = "流式接口限流，退避后重试并把 index 往前推",
        [40035001] = "素材图片格式不支持（扩展名与 Content-Type 必须是 png/jpeg/gif/webp 且两者一致）",
        [40035002] = "素材图片超过大小上限（默认 10MB）",
        [40035003] = "上传任务不存在、已超过 4 小时过期、或不属于当前账号——重新 prepare 一次",
        [40035006] = "服务端内部错误（COS 处理、链接生成失败），可稍后重试",
        [40035008] = "要删除的 image_id 不存在"
    };

    static string Describe(string operation, int code, string message, string traceId)
    {
        string hint = hints.TryGetValue(code, out string text)
            ? "｜" + text
            : code is >= 50000000 and <= 59999999 ? "｜平台服务内部错误，已做指数退避重试；仍失败请稍后再试" : "";
        string trace = traceId.Length > 0 ? "｜trace " + traceId : "";
        return operation + " 失败：" + code.ToString(CultureInfo.InvariantCulture) + " " + message + hint + trace;
    }

    /// <summary>从响应体里取失败码：先看 err_code（/v2 接口），再看 code（token 接口），都没有就是成功</summary>
    public static bool TryReadFailure(JsonElement body, out int code, out string message, out string traceId)
    {
        code = 0;
        message = "";
        traceId = "";
        if (body.ValueKind != JsonValueKind.Object)
        {
            return false;
        }
        long? errCode = ReadNumber(body, "err_code") ?? ReadNumber(body, "code");
        if (errCode == null || errCode.Value == 0)
        {
            return false;
        }
        code = (int)errCode.Value;
        message = ReadString(body, "message") ?? ReadString(body, "msg") ?? "";
        traceId = ReadString(body, "trace_id") ?? "";
        return true;
    }

    static long? ReadNumber(JsonElement body, string name)
    {
        if (body.TryGetProperty(name, out JsonElement value) == false)
        {
            return null;
        }
        if (value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out long number))
        {
            return number;
        }
        return value.ValueKind == JsonValueKind.String && long.TryParse(value.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out long parsed)
            ? parsed
            : null;
    }

    static string ReadString(JsonElement body, string name) =>
        body.TryGetProperty(name, out JsonElement value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
}
