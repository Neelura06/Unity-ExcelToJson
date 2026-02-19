

# Excel To Json Converter

Unity 2022 编辑器插件，将 `.xlsx` Excel 文件一键转换为 JSON 文件。

## 功能特性

- ✅ 一键转换所有 Excel 文件
- ✅ 支持选中单个文件转换
- ✅ 支持多种数据类型：`int`, `float`, `string`, `bool`, `int[]`, `float[]`, `string[]`
- ✅ 自定义输入/输出路径
- ✅ 内置日志面板
- ✅ 可导出为 `.unitypackage`

## 安装方式

### 方式一：Clone 仓库
将 `Editor/`、`Plugins/` 文件夹复制到 Unity 项目的 `Assets/` 目录下。

### 方式二：下载 UnityPackage
前往 [Releases](https://github.com/Neelura06/Unity-ExcelToJson/releases) 下载最新的 `.unitypackage` 文件，双击导入。

## Excel 格式规范

| id   | name   | hp   | speed | skills           | isActive |
| ---- | ------ | ---- | ----- | ---------------- | -------- |
| int  | string | int  | float | string[]         | bool     |
| 1001 | 战士   | 500  | 3.5   | 斩击\|突刺\|防御 | true     |
| 1002 | 法师   | 300  | 2.8   | 火球\|冰冻       | true     |

- **第 1 行**：字段名
- **第 2 行**：字段类型
- **第 3 行起**：数据

## 使用方法

1. 菜单栏 → **Tools** → **Excel To Json 转换工具**
2. 设置 Excel 输入路径（默认 `Assets/Res/Excel`）
3. 设置 JSON 输出路径（默认 `Assets/Res/Json`）
4. 点击 **转换所有 Excel 文件** 或 **转换选中的 Excel 文件**

## 依赖

- [EPPlus 4.5.3.3](https://www.nuget.org/packages/EPPlus/4.5.3.3)（已包含在 Plugins 目录中）

## 环境要求

- Unity 2022.3+
- .NET Framework 4.x
