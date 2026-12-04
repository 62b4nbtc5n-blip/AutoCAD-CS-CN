# AutoCAD-CS 简体中文版（非官方）

在 [mihonder/AutoCAD-CS](https://github.com/mihonder/AutoCAD-CS) v1.1.0 基础上重新编译的中文加强版：
用 AutoCAD 的矢量绘图玩 Counter-Strike 1.6，地图 Dust 2，5 对 5 机器人对战。

> 这是一个同人原型，不是 Valve 或 Autodesk 的产品。

[English](README.en.md) | [Русский（上游原文）](README.upstream.ru.md)

## 这个版本改了什么

### 1. 简体中文界面（四个模块全部汉化）

- 游戏内按 `L` 打开语言菜单：`1` 俄语 / `2` 英语 / `3` 中文
- 默认跟随系统语言，中文 Windows 启动即为中文
- 汉化范围：HUD、购买菜单、难度、选队、计分板、回合结算、击杀提示、死亡与观战、平面图图例
- 中文字体使用系统黑体 `simhei.ttf`，缺失时依次回退微软雅黑、宋体
- 实现方式：新增 `src/Chinese.cs` 翻译表，`GameText.Pick` 在中文模式下按英文原文查表，查不到则回退英文，不会崩

### 2. 队伍配色（经典样式）

| 阵营 | 颜色 |
| --- | --- |
| CT 守卫方 | 蓝色 `#2F7BD8` |
| T 进攻方 | 红色 `#D8453A` |

颜色跟着**队伍**走，不跟「敌我」走：你在 T 就是红的，按 `M` 换到 CT 就变蓝。
线稿模式（插件在 AutoCAD 里的实际渲染方式）单独调过明暗 —— 剪影压暗、轮廓提亮，
黑底图纸上两队一眼可分。计分板标题 / 玩家名、死亡观战平面图的角色标记同步着色。
实现见 `src/TeamColors.cs`。

### 3. 没有改动的部分

地图几何、武器数值、AI、命中判定、回合规则、渲染坐标 —— 全部保持原样。

## 兼容性

| AutoCAD | 模块运行时 | Autodesk API |
| --- | --- | --- |
| 2020 | .NET Framework 4.7 | 23.1 |
| 2021–2024 | .NET Framework 4.8 | 24.0 |
| 2025–2026 | .NET 8 | 25.0 |
| 2027 | .NET 10 | 26.0 |

完整版 AutoCAD + Windows x64。不支持 AutoCAD LT、macOS、32 位，也不支持中望 / 浩辰 / 天正等第三方 CAD。

## 安装

1. 到 [Releases](../../releases) 下载 `CS16-v1.2.0-AutoCAD2020-2027-Chinese.zip`
2. 解压到任意文件夹（路径可以有空格）
3. AutoCAD 里新建一张空白图纸，输入 `_APPLOAD`
4. 选择根目录的 `CS16.lsp` → 加载 → 关闭
5. 输入 `CS16` 回车，按 `F6` 接管键鼠

## 操作

| 键 | 作用 |
| --- | --- |
| F6 | 捕获 / 释放键鼠 |
| Esc | 返回或暂停，长按释放控制 |
| WASD / Shift / Ctrl / Space | 移动 / 慢走 / 蹲下 / 跳 |
| 左键 / 右键 | 开火 / 开镜 |
| 1 2 3、滚轮 | 切换武器 |
| B | 购买（再按数字） |
| R | 换弹 |
| G / E | 丢弃 / 拾取 |
| H | 机器人难度 |
| M | 选队（随时可换，会开新回合并重置 16000 资金） |
| L | 切换语言 |
| Tab | 计分板 |
| F5 | 新回合 |
| `DUSTSTOP` | 退出并还原图纸视图 |

## 对局规则

每回合 5 分钟，开局 3 秒准备；一方全灭即结束，时间到判 CT 胜；
没有局数上限和赛点，比分一直累计；赢方 +3250、输方 +1400，上限 16000。

## 编译

需要 .NET SDK 8（net47 / net48 / net8.0）和 .NET SDK 10（net10.0）：

```bash
dotnet build src/CadDustLab.csproj -c Release
```

Autodesk 的 .NET API 通过 NuGet 包 `AutoCAD.NET`（依赖 `AutoCAD.NET.Core` / `AutoCAD.NET.Model`）还原，
不需要安装 AutoCAD。只编某一个版本可以加 `-f net8.0-windows` 这样的参数。
最小依赖：只编 AutoCAD 2020–2026 用 .NET SDK 8；要连 2027 模块一起编，需要 .NET SDK 10。

游戏逻辑可以脱离 AutoCAD 跑离线检查：

```bash
cd tests/preview
dotnet run -f net8.0 -c Release -- --language   # 三语界面与菜单
dotnet run -f net8.0 -c Release -- --draft      # 线稿渲染、遮挡、角色配色
```

## 目录结构

```
assets/        地图、角色帧、武器数据（上游素材，未改动）
distribution/  打包模板：APPLOAD 入口、PackageContents.xml
scripts/       生成单文件 CS16.lsp 与打包脚本
src/           游戏逻辑 + AutoCAD 适配层
tests/         离线检查程序（不依赖 AutoCAD）
```

## 许可证与素材声明

本仓库不附 LICENSE，与上游保持一致，遵循 [THIRD-PARTY.txt](THIRD-PARTY.txt) 中的约定：
这是同人原型，不是 Valve 或 Autodesk 的产品；Counter-Strike / Dust 2 的几何、角色与武器素材
版权归各自权利方，不随本项目授予再分发权。本次改动仅涉及代码层（语言资源、队伍配色）。

## 致谢

- 原作者 [mihonder](https://github.com/mihonder/AutoCAD-CS) —— 整个游戏引擎和渲染器都是他写的
- [XT512/AutoCAD-CS-CN](https://github.com/XT512/AutoCAD-CS-CN) —— 队伍配色的混色算法参考
