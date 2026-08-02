# 东方夜雀食堂物品管理器

这是一个用于《东方夜雀食堂》的 BepInEx IL2CPP Mod。进入游戏后按 `F1` 打开窗口，可以搜索物品、设置数量，然后点击按钮把物品加入仓库。

![](./assets/toshow.png)

## 适合谁使用

- 想在单机存档里快速补物品、食材、酒水、料理、厨具、食谱、徽章或金钱的玩家。
- 已经安装好 BepInEx 6 IL2CPP 的玩家。
- 想学习这个 Mod 如何实现的开发者。

## 功能

- 按 `F1` 打开或关闭物品管理器。
- 支持按名称、ID、分类、来源搜索。
- 支持设置获取数量。
- 支持手动输入 ID 获取。
- 使用静态物品表，避免游戏内动态数据库读取导致卡死或闪退。
- 内置基础游戏和 DLC 物品表。
- 会按 DLC 启用情况显示物品。检测到玩家没有启用对应 DLC 时，会隐藏该 DLC 的物品。

## 文件说明

| 路径 | 作用 |
| --- | --- |
| `dist/ItemManager.dll` | 玩家直接安装用的 Mod 文件 |
| `config/items.csv` | 静态物品表，包含基础游戏和 DLC 条目 |
| `src/ItemManagerPlugin.cs` | Mod 源码 |
| `src/Stubs/` | 编译用的最小依赖桩文件 |
| `build.ps1` | 开发者重新编译用的脚本 |

## 安装步骤：普通玩家看这里

### 第 1 步：确认已经安装 BepInEx

这个 Mod 需要 BepInEx 6 IL2CPP，是BepInEx 6 IL2CPP，IL2CPP版本。

也就是说下载的BepInEx安装包中需要带有`IL2CPP`，下载地址是 [winx86](https://github.com/BepInEx/BepInEx/releases/download/v6.0.0-pre.2/BepInEx-Unity.IL2CPP-win-x86-6.0.0-pre.2.zip) · [linux](https://github.com/BepInEx/BepInEx/releases/download/v6.0.0-pre.2/BepInEx-Unity.IL2CPP-linux-x64-6.0.0-pre.2.zip) · [mac](https://github.com/BepInEx/BepInEx/releases/download/v6.0.0-pre.2/BepInEx-Unity.IL2CPP-macos-x64-6.0.0-pre.2.zip)

发布地址是 https://github.com/BepInEx/BepInEx/releases

如果你的游戏目录里已经有这些文件或文件夹，说明大概率已经安装过：

- `BepInEx`
- `doorstop_config.ini`
- `winhttp.dll`

如果没有，请先安装 BepInEx 6 IL2CPP，并启动一次游戏。启动一次后，游戏目录里会自动生成 `BepInEx\plugins` 和 `BepInEx\config` 等文件夹。

### 第 2 步：找到游戏目录

Steam 版常见路径类似这样：

```text
C:\Program Files (x86)\Steam\steamapps\common\Touhou Mystia Izakaya
```

你也可以在 Steam 里这样找：

1. 打开 Steam。
2. 在库里右键《东方夜雀食堂》。
3. 点“管理”。
4. 点“浏览本地文件”。

打开后看到 `Touhou Mystia Izakaya.exe` 的那个文件夹，就是游戏目录。

### 第 3 步：复制 Mod 文件

把本仓库里的这个文件：

```text
dist\ItemManager.dll
```

复制到游戏目录里的：

```text
BepInEx\plugins\ItemManager.dll
```

如果 `plugins` 文件夹不存在，请先启动一次游戏，让 BepInEx 自动创建。

### 第 4 步：复制物品表

把本仓库里的这个文件：

```text
config\items.csv
```

复制到游戏目录里的：

```text
BepInEx\config\ItemManager\items.csv
```

如果 `ItemManager` 文件夹不存在，可以手动新建。

最终应该长这样：

```text
游戏目录
├─ BepInEx
│  ├─ plugins
│  │  └─ ItemManager.dll
│  └─ config
│     └─ ItemManager
│        └─ items.csv
└─ Touhou Mystia Izakaya.exe
```

### 第 5 步：启动游戏并使用

1. 启动游戏。
2. 进入存档。
3. 按键盘 `F1`。
4. 在窗口里选择分类，比如“食材”或“道具”。
5. 输入数量。
6. 点击“获取”。

如果想关闭窗口，再按一次 `F1`。

## DLC 物品显示规则

`items.csv` 里包含基础游戏和 DLC 条目。每一行最后一列 `source` 表示来源：

- `core`：基础游戏
- `dlc1`：DLC1
- `dlc2`：DLC2
- `dlc3`：DLC3
- `dlc4`：DLC4
- `dlc5`：DLC5
- `dlcmusic`：音乐挑战 DLC

Mod 会检查游戏目录里的 DLC 资源文件，并读取 `steam_settings\configs.app.ini` 里的 DLC appid 配置。当前 DLC 开启时，对应物品会显示；当前 DLC 没开启时，对应物品会隐藏。

## 常见问题

### 按 F1 没反应

先检查 `ItemManager.dll` 是否放在：

```text
BepInEx\plugins\ItemManager.dll
```

然后打开：

```text
BepInEx\LogOutput.log
```

搜索 `Item Manager loaded`。如果找不到，说明 Mod 没有被 BepInEx 加载。

### 窗口打开了，但列表是空的

检查 `items.csv` 是否放在：

```text
BepInEx\config\ItemManager\items.csv
```

文件名要保持 `items.csv`。

### 有些 DLC 物品看不到

这通常说明游戏当前没有启用对应 DLC，或者游戏目录里缺少对应 DLC 资源。Mod 会自动隐藏未启用 DLC 的物品，避免添加后出现错误。

### 获取后游戏里没有出现

请先进入存档，再打开窗口操作。部分类型需要打开仓库、背包或对应菜单后刷新显示。

### 旧版本报错或卡死

请确认已经覆盖为新版 `ItemManager.dll`，并且完全退出游戏后重新启动。BepInEx 只会在游戏启动时加载 DLL。

## 开发者：重新编译

在仓库根目录打开 PowerShell，运行：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

编译成功后会生成：

```text
dist\ItemManager.dll
```

如果想编译后直接安装到某个游戏目录，可以运行：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1 -GameDir "D:\Games\Touhou Mystia Izakaya"
```

这个命令会自动复制：

- `dist\ItemManager.dll` 到 `BepInEx\plugins`
- `config\items.csv` 到 `BepInEx\config\ItemManager`

## 版本

当前 Mod 版本：`0.3.0`

物品表来源：从《东方夜雀食堂》`v4.4.0e` 的中文语言资源中整理生成。

## 注意

这个工具适合单机自用和学习交流。修改存档前建议先备份存档，避免误操作。
