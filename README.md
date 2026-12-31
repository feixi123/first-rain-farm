# 苔芽谷 · 河畔农庄美术试玩

[v0.2.0-preview.1 下载](https://github.com/feixi123/first-rain-farm/releases/tag/v0.2.0-preview.1) · [试玩操作与构建说明](Docs/MeadowA.md)

此分支在原游戏旁加入独立试玩场景 `Assets/MeadowA/MeadowA.unity`，包含可以收获的田地、跟随宠物和河岸怪物。以下为预览版实机截图。

![河畔农庄](Docs/Meadow-Farm.png)
![过桥](Docs/Meadow-Bridge.png)

---

# 苔芽谷 · 初雨

一款俯视角像素农场游戏。种出带有随机特性的作物，邀请伙伴在田里帮忙，沿河岸进入矿洞。主线没有期限。

## Windows 试玩

在 [GitHub Releases](https://github.com/feixi123/first-rain-farm/releases/tag/v0.1.0) 的 Assets 里下载 **FirstRain-Setup-v0.1.0-win64.exe**。运行安装程序，选择目录并点击「安装」。双击桌面上的苹果树图标「苔芽谷」开始游玩。无需安装 Unity。

![农场实机画面](Docs/Farm.png)

| 按键 | 操作 |
| --- | --- |
| WASD 或方向键 | 移动、转向 |
| 1 至 6 | 开垦、播种、浇水、挖掘、互动、收获 |
| 空格或鼠标左键 | 使用工具 |
| Q、E、F | 换种、互动、攻击 |
| B、P、J | 背包、伙伴、日志 |
| Esc、F5 | 关闭面板、保存 |

第一天可以在木栅栏之间收获成熟作物，按 P 邀请芽团鼠，再去蓝色摊位买种子。农舍门前按 E 睡到明天。沿东侧小路走到路牌附近，按 E 前往河岸。过桥向北调查紫晶，向东进入矿洞。

存档在 `%USERPROFILE%\AppData\LocalLow\DefaultCompany\FirstRain\first_rain_world.json`，卸载游戏会保留进度。

## 开发

使用 Unity 6000.7.1f1 打开项目，运行 `Assets/Scenes/FirstRain.unity`。入口为 WorldGame，地图在 WorldLandscape，战斗在 WorldCombat，面板在 WorldHUD。早期 Valley 脚本不参与当前场景。

Windows 构建方法为 `FirstRain.EditorTools.FirstRainBuild.BuildWindows`。构建完成后使用 PowerShell 7 运行 `./Installer/Build.ps1 -Compiler 路径\makensis.exe`，在 Builds 下生成安装程序。使用 `FirstRain.exe -force-d3d11 -firstRainSmoke` 运行独立的玩法检查，不读写玩家存档。

美术使用 [cookomn](https://cookomn.itch.io/) 的像素素材和自制角色。各资源许可及来源见 [WorldArt](Assets/Resources/WorldArt/README.md)。首版有农场、河岸、单层洞穴和一只两阶段首领。Docs 中的设计稿包含后续版本规划。