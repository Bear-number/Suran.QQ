using System;
using System.Linq;
using Alife.Framework;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace Suran.QQ;

/// <summary>
/// QQ 官方机器人的设置页——和 BreezeTTS 一样「配置页只放简单设置」：
/// 这里只留凭据、连接状态和两个总开关；事件订阅、收信注入、听觉视觉、
/// 发送格式、按钮、群监听、语音条、调试等全部在「角色工作台 → QQ官方」里。
///
/// 字段控件由 <see cref="QQConfigFields"/> 提供，和工作台共用同一份代码。
/// 本页直接改 <c>Configuration</c> 本体，保存交给框架渲染的按钮。
/// </summary>
public partial class QQModuleUI : ModuleUIBase<QQModule, QQConfig>
{
    /// <summary>共享字段渲染器：本页只用它渲染 Simple</summary>
    QQConfigFields fields;

    protected override void OnInitialized()
    {
        fields = new QQConfigFields(this, () => StateHasChanged(), ResolveModule);
    }

    protected override void BuildRenderTree(RenderTreeBuilder b)
    {
        if (Configuration == null)
        {
            b.AddContent(0, "Configuration NULL");
            return;
        }

        int i = 0;
        b.OpenElement(i++, "div");
        b.AddAttribute(i++, "class", "br-page br-compact qqcfg-root");
        b.AddAttribute(i++, "data-theme", QQConfigFields.ThemeOf(Configuration?.UiTheme));
        b.AddAttribute(i++, "style",
            "height:auto;min-height:0;max-width:100%;overflow:visible;padding:22px;"
            + "display:grid;gap:16px;align-content:start;");

        QQConfigFields.Styles(b, ref i);
        InjectCfgStyles(b, ref i);

        BuildHero(b, ref i);

        QQConfigFields.Panel(b, ref i, "连接状态", () =>
        {
            QQConfigFields.GatewayStatus(b, ref i, ResolveModule());
        });

        fields.Simple(b, ref i, Configuration);

        QQConfigFields.Panel(b, ref i, "完整功能在「角色工作台 → QQ官方」", () =>
        {
            AddHint(b, ref i, "事件订阅、收信与注入、听觉与视觉、发送与格式、按钮、群监听规则、语音条、运行与调试，"
                + "以及每个群的实时监听状态，都在工作台那一页。");
            AddHint(b, ref i, "那里改的是草稿，底部点「保存设置」才生效，误改可以「撤销改动」。"
                + "本页只留最常用的凭据和两个总开关，改完用页面下方的保存按钮。");
        });

        b.CloseElement();
    }

    /// <summary>宿主没把 Module 传进来时（角色没起/刚重载），退一步从活动容器里找同一个模块实例。</summary>
    QQModule ResolveModule()
    {
        if (Module != null)
        {
            return Module;
        }
        return ChatActivity?.Container?.Instances.OfType<QQModule>().FirstOrDefault();
    }

    void BuildHero(RenderTreeBuilder b, ref int i)
    {
        bool dark = QQConfigFields.ThemeOf(Configuration?.UiTheme) == "dark";

        b.OpenElement(i++, "div");
        b.AddAttribute(i++, "class", "br-hero");
        b.AddAttribute(i++, "style", "margin-bottom:16px;"
            + "--br-hero-image:url(\"" + QQHeroAssets.HeroImage + "\");");

        b.OpenElement(i++, "div");
        b.AddAttribute(i++, "class", "br-hero-art");
        b.CloseElement();

        b.OpenElement(i++, "img");
        b.AddAttribute(i++, "class", "br-hero-mascot");
        b.AddAttribute(i++, "src", "https://cdn.jsdelivr.net/npm/simple-icons@11.14.0/icons/tencentqq.svg");
        b.AddAttribute(i++, "alt", "");
        b.CloseElement();

        b.OpenElement(i++, "div");
        b.AddAttribute(i++, "class", "br-hero-copy");

        b.OpenElement(i++, "p");
        b.AddAttribute(i++, "class", "br-kicker");
        b.AddContent(i++, "QQ OFFICIAL · OPENAPI");
        b.CloseElement();

        b.OpenElement(i++, "h1");
        b.AddAttribute(i++, "class", "br-hero-title");
        b.OpenElement(i++, "span");
        b.AddAttribute(i++, "class", "br-title-line");
        b.AddContent(i++, "把 QQ 官方机器人的消息，");
        b.CloseElement();
        b.OpenElement(i++, "span");
        b.AddAttribute(i++, "class", "br-title-line br-title-line--accent");
        b.OpenElement(i++, "em");
        b.AddContent(i++, "接进对话里");
        b.CloseElement();
        b.OpenElement(i++, "b");
        b.AddContent(i++, "。");
        b.CloseElement();
        b.CloseElement();
        b.CloseElement();

        b.OpenElement(i++, "p");
        b.AddAttribute(i++, "class", "br-hero-lead");
        b.AddContent(i++, "自己取 access_token 并续期、连 WebSocket 网关收事件，把 QQ 侧消息按会话形状注入 Alife，"
            + "回复由模型调用发送工具发出。事件订阅、收信注入、群监听、语音条与调试都在「角色工作台 → QQ官方」里。");
        b.CloseElement();

        b.OpenElement(i++, "div");
        b.AddAttribute(i++, "class", "br-pills");
        b.AddAttribute(i++, "style", "margin-top:12px;");
        HeroNode(b, ref i, "填凭据");
        HeroNode(b, ref i, "连网关");
        HeroNode(b, ref i, "收发消息");
        b.CloseElement();

        b.OpenElement(i++, "div");
        b.AddAttribute(i++, "style", "display:flex;gap:8px;flex-wrap:wrap;margin-top:16px;");
        b.OpenElement(i++, "button");
        b.AddAttribute(i++, "type", "button");
        b.AddAttribute(i++, "class", "br-button br-small br-ghost");
        b.AddAttribute(i++, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () =>
        {
            if (Configuration != null)
                Configuration.UiTheme = dark ? "pink" : "dark";
            StateHasChanged();
        }));
        b.AddContent(i++, dark ? "◐ 粉色主题" : "◑ 黑夜主题");
        b.CloseElement();
        b.CloseElement();

        b.CloseElement();   // br-hero-copy

        b.OpenElement(i++, "span");
        b.AddAttribute(i++, "class", "br-hero-ticket");
        b.AddAttribute(i++, "aria-hidden", "true");
        b.OpenElement(i++, "strong");
        b.AddContent(i++, "QQ OFFICIAL");
        b.CloseElement();
        b.OpenElement(i++, "span");
        b.AddContent(i++, "OPENAPI ✦");
        b.CloseElement();
        b.CloseElement();

        b.CloseElement();
    }

    /// <summary>紧凑模式会压矮 hero 并隐藏票根，配置页要和工台入口一样高。</summary>
    static void InjectCfgStyles(RenderTreeBuilder b, ref int seq)
    {
        b.OpenElement(seq++, "style");
        b.AddContent(seq++, """
            .br-page.qqcfg-root .br-hero{min-height:clamp(430px,41vw,486px);}
            .br-page.qqcfg-root .br-hero-copy{width:56%;max-width:800px;padding:38px 42px 30px;}
            .br-page.qqcfg-root .br-hero-title{font-size:clamp(38px,4.05vw,60px);}
            .br-page.qqcfg-root .br-title-line--accent{font-size:1.06em;}
            .br-page.qqcfg-root .br-kicker{margin-bottom:18px;}
            .br-page.qqcfg-root .br-hero-ticket{display:block !important;}
            """);
        b.CloseElement();
    }

    static void HeroNode(RenderTreeBuilder b, ref int i, string text)
    {
        b.OpenElement(i++, "span");
        b.AddContent(i++, text);
        b.CloseElement();
    }

    static void HeroArrow(RenderTreeBuilder b, ref int i)
    {
        b.OpenElement(i++, "span");
        b.AddAttribute(i++, "class", "gs-arrow");
        b.AddContent(i++, "→");
        b.CloseElement();
    }

    static void AddHint(RenderTreeBuilder b, ref int seq, string text)
    {
        b.OpenElement(seq++, "div");
        b.AddAttribute(seq++, "class", "br-note");
        b.AddContent(seq++, text);
        b.CloseElement();
    }
}
