# 苔芽谷 · 初雨

在农舍前种一片晨莓，把果实熬成果酱送给伙伴，或带着自制补给过桥去矿洞。干涸河岸的故事由你主动开启，没有期限。

[下载 Windows 64 位安装包](https://github.com/feixi123/first-rain-farm/releases/download/v0.2.0/FirstRain-Setup-v0.2.0-win64.exe) · [v0.2.0 发布说明](https://github.com/feixi123/first-rain-farm/releases/tag/v0.2.0)

运行安装包，选择目录并点击「安装」。双击桌面的「苔芽谷」苹果树图标开始游玩。默认使用 1280 × 720 窗口，玩家无需安装 Unity。

![苔芽农场](Docs/Farm.png)

## 第一天可以做什么

- 走到木栅栏里的成熟作物旁，面朝作物按 6，再按空格。按 B 出售收获，或留两份相同的原料，按 V 制作补给。作物有随机品质和特性，晨莓收获后还可以修枝。
- 按 P 邀请芽团鼠。在田边安排工作，送出晨莓、金盏花或果酱，或带它一起探险。最多三只伙伴同时出战。三种普通伙伴达到 3 级、亲密度达到 3 后可以切换两种进化形态。
- 在蓝色摊位旁按 E 购买种子，在红顶农舍门前按 E 睡到第二天。农场共 48 块可用田地，第二片在南边。

## 过桥之后

沿路向东走到路牌旁按 E，过桥后向北调查紫晶，每天最多两次。按 J 可接取主线，集齐三条线索后挑战旱壳龟。第一阶段用蓄水瓶或河岸木桶旁的水阀削弱防护，第二阶段注意急流。平息首领后，用 4 木材、2 石头和 1 苔瓜修复水路。建好浅水池，再备好 2 个水芽菜，即可收服旱壳龟。

![三路战术对战](Docs/Battle.png)

过桥向东可直接进入矿洞。朝岩壁挥镐开路，往东北找楼梯，西边楼梯通往上一层。每层单独记录挖掘进度。第三层的晶翼龙守着祭坛，击退后靠近祭坛按 E 领取奖励。晶翼龙目前无法收服。

![紫晶深窟](Docs/Mine3.png)

[河岸](Docs/River.png) · [制作台](Docs/Workshop.png) · [矿洞一层](Docs/Mine.png) · [矿洞二层](Docs/Mine2.png) · [地下对战](Docs/Dragon.png)

## 操作

| 按键 | 操作 |
| --- | --- |
| WASD 或方向键 | 移动、转向 |
| 1 至 6 | 开垦、播种、浇水、挖掘、互动、收获 |
| 空格或鼠标左键 | 使用当前工具 |
| Q、E | 换种、互动 |
| Z、X、C | 施肥、除草、修枝 |
| B、V、P、J | 背包、制作、伙伴、日志 |
| F、G、R | 即时攻击、伙伴协同技、河岸放水 |
| T | 带伙伴靠近敌人，切换为三路回合对战 |
| Esc、F5 | 关闭面板或撤退、保存 |

## 存档与开发

存档目录为 `%USERPROFILE%\AppData\LocalLow\DefaultCompany\FirstRain`。游戏优先读取 `first_rain_world.json`，再次保存时保留上一份为 `.bak`。只有没有世界存档时才会尝试导入早期菜单版的 `first_rain_save.json`，原文件保留。卸载游戏保留存档。

使用 Unity 6000.7.1f1 打开项目，运行 `Assets/Scenes/FirstRain.unity`。WorldGame 是入口，WorldLandscape 和 WorldMineArt 负责地图，WorldCombat 和 WorldTactics 负责战斗，WorldHUD 负责面板。早期 Valley 脚本中的数据结构与配方仍用于当前场景和存档迁移。

Windows 构建方法为 `FirstRain.EditorTools.FirstRainBuild.BuildWindows`。使用 PowerShell 7 运行 `./Installer/Build.ps1 -Compiler 路径\makensis.exe` 生成安装程序。运行 `FirstRain.exe -force-d3d11 -firstRainSmoke` 可用独立临时存档自动检查主要流程。

美术使用 [cookomn](https://cookomn.itch.io/) 的像素素材和自制角色，许可及来源见 [WorldArt](Assets/Resources/WorldArt/README.md)。Docs 中的设计稿也包含后续版本规划。
