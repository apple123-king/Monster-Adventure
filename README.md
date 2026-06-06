# Monster Adventure

Monster Adventure 是一个基于 Unity 的 3D 冒险项目。项目包含场景、角色控制、AI 行为、地形、美术资源、预制体以及若干第三方资源包。

## 开发环境

- Unity：`2022.3.62f3c1`
- 推荐使用 Unity Hub 打开项目根目录。
- 首次打开时 Unity 会自动生成 `Library/`、`.sln`、`.csproj` 等本地文件，这些文件不需要提交到 Git。

## 快速开始

1. 克隆或下载本项目。
2. 使用 Unity Hub 添加项目根目录。
3. 选择 Unity `2022.3.62f3c1` 或兼容的 `2022.3 LTS` 版本打开。
4. 等待 Unity 完成资源导入和脚本编译。
5. 打开场景：
   - `Assets/_Project/Scenes/SampleScene.unity`
   - `Assets/_Project/Scenes/Test.unity`

## 项目结构

```text
Monster Adventure/
├── Assets/
│   ├── _Project/          # 项目自有资源
│   │   ├── Animations/    # 动画资源
│   │   ├── Audio/         # 音频资源
│   │   ├── FX/            # 特效资源
│   │   ├── Meshes/        # 模型网格
│   │   ├── Prefabs/       # 预制体
│   │   ├── Scenes/        # Unity 场景
│   │   ├── Scripts/       # 游戏脚本
│   │   ├── Terrains/      # 地形资源
│   │   └── Textures/      # 贴图与材质
│   └── ThirdParty/        # 第三方导入资源
├── Packages/              # Unity 包配置
├── ProjectSettings/       # Unity 项目设置
├── PROJECT_STRUCTURE.md   # 目录结构说明
├── .gitignore             # Git 忽略规则
└── README.md
```

## 主要依赖

项目当前使用的 Unity 包包括：

- AI Navigation
- Input System
- Post Processing
- TextMesh Pro
- Timeline
- UGUI
- Visual Scripting

完整依赖请查看 `Packages/manifest.json`。

## 开发约定

- 自己编写或制作的游戏内容放在 `Assets/_Project/`。
- 从 Asset Store 或外部导入的资源放在 `Assets/ThirdParty/`。
- Unity 的 `.meta` 文件需要和资源文件一起提交。
- 不要提交 `Library/`、`Temp/`、`Logs/`、`obj/`、`.vs/`、`UserSettings/`。
- `.sln` 和 `.csproj` 由 Unity 自动生成，不需要提交。

## Git 提交建议

提交项目时通常需要包含：

- `Assets/`
- `Packages/`
- `ProjectSettings/`
- `.gitignore`
- `README.md`
- `PROJECT_STRUCTURE.md`

打开项目后如果 Unity 重新生成了本地缓存文件，确认它们仍然被 `.gitignore` 忽略即可。
