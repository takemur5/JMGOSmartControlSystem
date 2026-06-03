# JMGOSmartControlSystem（Unity）

这是一个 Unity 项目仓库（创客展项目），包含多页面 UI、场景切换、基础交互逻辑，以及通过 TCP 向本地服务端发送指令的能力。项目中同时集成了 UnityFigmaBridge，用于从 Figma 导入/管理 UI 资源与预制体。

## 环境要求

- Unity：2021.3.40f1c1（见 `ProjectSettings/ProjectVersion.txt`）
- Git LFS：本仓库包含较大的资源文件（如部分 `*SDF.asset`、`*.mp4`），已配置 LFS 跟踪

## 快速开始

1. 克隆仓库（推荐使用 Git LFS）

   ```bash
   git lfs install
   git clone https://github.com/takemur5/JMGOSmartControlSystem.git
   cd JMGOSmartControlSystem
   git lfs pull
   ```

2. 用 Unity Hub 打开项目根目录

3. 打开入口场景

   - `Assets/Scenes/Menu.unity`
   - 构建场景列表（Build Settings）已包含：`Menu`、`SceneA`、`SceneB`、`SceneC`（见 `ProjectSettings/EditorBuildSettings.asset`）

## 主要内容

- UI 资源与预制体（来自/关联 Figma）
  - `Assets/Figma/Pages`、`Assets/Figma/Screens`、`Assets/Figma/ServerRenderedImages`
  - `Assets/FigmaOutput.json`
- 场景
  - `Assets/Scenes/Menu.unity`
  - `Assets/Scenes/SceneA.unity`
  - `Assets/Scenes/SceneB.unity`
  - `Assets/Scenes/SceneC.unity`
- 核心脚本（节选）
  - `Assets/Scripts/SceneSwitcher.cs`：场景切换（加载 SceneA/SceneB/SceneC）
  - `Assets/Scripts/SendMessageToServer.cs`：TCP 客户端连接并发送消息（默认 `127.0.0.1:5000`）
  - `Assets/Scripts/CheckAndSendMessage.cs`：根据 UI 文本内容触发发送 `message1/message2`
  - `Assets/Scripts/SearchHandler.cs`：输入校验与页面切换（示例：输入 “小猪佩奇”）
  - `Assets/Scripts/PopupManager*.cs`、`NotificationController.cs`：弹窗/提示相关逻辑
  - `Assets/Scripts/DOTween/` 与 `DotweenSlide*.cs`：界面动效相关（DOTween）

## 依赖（Packages）

主要依赖在 `Packages/manifest.json` 中，包括：

- `com.simonoliver.unityfigma`（UnityFigmaBridge）
- `com.unity.textmeshpro`
- `com.unity.mobile.notifications`
- `com.unity.netcode.gameobjects`
- `com.unity.timeline` / `com.unity.ugui` 等

## 注意事项

- 本仓库已忽略 Unity 缓存目录（如 `Library/`、`Logs/` 等），克隆后首次打开会触发 Unity 重新导入资源，时间取决于机器性能。
- 若出现资源缺失/粉色材质等问题，优先确认 Git LFS 是否正常拉取：`git lfs pull`。
