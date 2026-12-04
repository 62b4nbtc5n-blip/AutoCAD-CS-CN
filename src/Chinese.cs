using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace CadDustLab;

// Chinese locale support. The game stores every on-screen string as a
// Russian/English pair, so the Chinese locale translates the English side.
// Unknown strings fall back to English instead of failing.
internal static class Chinese
{
    private static readonly Dictionary<string,string> Exact=new(StringComparer.Ordinal)
    {
        // HUD and status
        ["GAME | F6 / Esc — release mouse | WASD | Shift — walk | Ctrl — crouch | B — buy | H — difficulty | G — drop"]
            ="游戏 | F6 / Esc — 释放鼠标 | WASD — 移动 | Shift — 慢走 | Ctrl — 蹲下 | B — 购买 | H — 难度 | G — 丢弃",
        ["AUTOCAD CONTROLS | F6 — enter game | DUSTSTOP — close game"]="AUTOCAD 控制 | F6 — 进入游戏 | DUSTSTOP — 关闭游戏",
        ["Bot"]="机器人",
        ["Health"]="生命",
        ["Armor"]="护甲",
        ["Ammo"]="弹药",
        ["Money"]="金钱",
        ["Kills"]="击杀",
        ["Deaths"]="死亡",
        ["Reloading..."]="换弹中...",
        ["Knife"]="军刀",
        ["ROUND"]="回合",
        ["Next round in 5 seconds"]="5 秒后开始下一回合",
        ["Respawning in 3 seconds"]="3 秒后重生",
        ["Owned"]="已拥有",
        ["  [SELECTED]"]="  【已选】",
        // Language menu
        ["LANGUAGE"]="语言 / LANGUAGE",
        ["0 / L / Esc — close"]="0 / L / Esc — 关闭",
        // Team menu
        ["CHOOSE TEAM"]="选择阵营",
        ["1  TERRORISTS — T"]="1  恐怖分子 — T",
        ["2  COUNTER-TERRORISTS — CT"]="2  反恐精英 — CT",
        ["Switching teams starts a new round. Bots balance the teams to 5 vs 5."]
            ="切换阵营会开始新回合，机器人会把双方补成 5 对 5。",
        ["M / Esc — close. F6 — release controls"]="M / Esc — 关闭。F6 — 释放控制",
        // Difficulty menu
        ["BOT DIFFICULTY"]="机器人难度",
        ["Easy"]="简单",
        ["Normal"]="普通",
        ["Hard"]="困难",
        ["Expert"]="专家",
        ["Changes reaction time, accuracy, bursts and pursuit"]="影响反应速度、精度、点射节奏和追击",
        ["H / Esc — close. F6 — release controls"]="H / Esc — 关闭。F6 — 释放控制",
        // Buy menu
        ["BUY WEAPONS"]="购买武器",
        ["PISTOLS"]="手枪",
        ["SHOTGUNS"]="霰弹枪",
        ["SUBMACHINE GUNS"]="冲锋枪",
        ["RIFLES"]="步枪",
        ["MACHINE GUN"]="机枪",
        ["1  Pistols"]="1  手枪",
        ["2  Shotguns"]="2  霰弹枪",
        ["3  Submachine guns"]="3  冲锋枪",
        ["4  Rifles"]="4  步枪",
        ["5  Machine gun"]="5  机枪",
        ["6  Primary ammo"]="6  主武器弹药",
        ["7  Pistol ammo"]="7  手枪弹药",
        ["8  Kevlar vest"]="8  防弹衣",
        ["0 / B / Esc  Close"]="0 / B / Esc  关闭",
        ["0  Back     B / Esc  Close"]="0  返回     B / Esc  关闭",
        // Purchase notices
        ["B — buy. Money and ammo are limited."]="B — 购买。金钱和弹药都有限。",
        ["Not enough money"]="金钱不足",
        ["Buy a weapon first"]="请先购买武器",
        ["Ammo reserve is full"]="备用弹药已满",
        ["Armor is already full"]="护甲已满",
        ["Bought Kevlar for $650"]="已购买防弹衣，花费 $650",
        ["Invalid choice. 0 — back, B — close"]="无效选项。0 — 返回，B — 关闭",
        ["No grenades available"]="暂无手雷",
        ["Empty slot. B — buy"]="空槽位。B — 购买",
        ["You already own this weapon"]="你已拥有这件武器",
        ["No spare ammo. B–6 / B–7 — buy"]="没有备用弹药。B–6 / B–7 — 购买",
        // Death and spectator
        ["YOU DIED"]="你已阵亡",
        ["CHASE CAM"]="跟随视角",
        ["FREE CAMERA"]="自由视角",
        ["MAP"]="地图",
        ["Space — camera | LMB / RMB — switch bot | Hold Space for 1.2 s to restart"]
            ="空格 — 切换视角 | 左/右键 — 换机器人 | 长按空格 1.2 秒重开本回合",
        // Scoreboard
        ["DUST 2 — SCOREBOARD"]="DUST 2 — 计分板",
        ["Player"]="玩家",
        ["Status"]="状态",
        ["COUNTER-TERRORISTS — CT"]="反恐精英 — CT",
        ["TERRORISTS — T"]="恐怖分子 — T",
        ["Alive"]="存活",
        ["Dead"]="已阵亡",
        ["Hold Tab to view the scoreboard"]="按住 Tab 查看计分板",
        // Warmup and pause
        ["ROUND WARMUP"]="回合准备",
        ["SECONDS TO START"]="秒后开始",
        ["B — BUY"]="B — 购买",
        ["PAUSED — AUTOCAD CONTROLS"]="已暂停 — AUTOCAD 控制",
        ["F6 — ENTER GAME"]="F6 — 进入游戏",
        ["Press L to change language"]="按 L 打开语言菜单",
        ["F6, then L to change language"]="按 F6 进入游戏，再按 L 切换语言",
        // Round results and feed
        ["COUNTER-TERRORISTS WIN"]="反恐精英胜利",
        ["TERRORISTS WIN"]="恐怖分子胜利",
        ["DRAW"]="平局",
        ["You"]="你",
        // Plan and map lettering
        ["DUST 2 MAP | SPECTATING"]="DUST 2 地图 | 观战",
        ["Blue — defenders (CT), red — attackers (T)"]="蓝色 — 守卫方（CT），红色 — 进攻方（T）",
        ["MID"]="中路",
        ["TN — TUNNELS"]="TN — 隧道",
        ["WALLS — HATCHED"]="墙体 — 填充",
        ["PASSAGES — OPEN"]="通道 — 无填充",
    };

    private static readonly (Regex Pattern,string Replacement)[] Rules=
    {
        (new Regex(@"^Round (\d+)\. Starts in (\d+) s\. B — buy, H — difficulty$"),"第 $1 回合，$2 秒后开始。B — 购买，H — 难度"),
        (new Regex(@"^You joined (.+)\. Teams balanced to 5 vs 5\. B — buy$"),"你加入了 $1 队，双方已平衡为 5 对 5。B — 购买"),
        (new Regex(@"^Bought (\d+) rounds for \$(\d+)$"),"已购买 $1 发弹药，花费 $$$2"),
        (new Regex(@"^Bought (.+) for \$(\d+)$"),"已购买 $1，花费 $$$2"),
        (new Regex(@"^Difficulty: (.+)$"),"难度：$1"),
        (new Regex(@"^Picked up (.+)$"),"已拾取 $1"),
        (new Regex(@"^ROUND STARTS IN (\d+) S$"),"回合将在 $1 秒后开始"),
        (new Regex(@"^Spectating in ([\d.]+) s \| Hold Space for 1\.2 s to restart$"),"$1 秒后进入观战 | 长按空格 1.2 秒重开本回合"),
        (new Regex(@"^(\d+) — No grenades available$"),"$1 — 暂无手雷"),
        (new Regex(@"^(\d+) — Empty slot\. B — buy$"),"$1 — 空槽位。B — 购买"),
        (new Regex(@"^You  >  (.+)$"),"你  >  $1"),
        (new Regex(@"^(.+)  >  You$"),"$1  >  你"),
        (new Regex(@"^Balance: \$(\d+)\. Ammo sold separately\.$"),"余额：$$$1，弹药需单独购买。"),
    };

    private static readonly ConcurrentDictionary<string,string> Cache=new(StringComparer.Ordinal);

    internal static string Of(string english)
    {
        if(english.Length==0)return english;
        if(Cache.TryGetValue(english,out var cached))return cached;
        string result=Translate(english);
        if(Cache.Count>8192)Cache.Clear();
        Cache[english]=result;
        return result;
    }

    private static string Translate(string text)
    {
        if(Exact.TryGetValue(text,out var exact))return exact;
        foreach(var rule in Rules)
            if(rule.Pattern.IsMatch(text))return rule.Pattern.Replace(text,rule.Replacement);
        return text;
    }
}
