# PDF 交叉合并工具 (PDF Interleaved Merge)

这是一个基于 C# 和 WPF (.NET 8.0) 开发的专业 PDF 处理工具，使用了 **ModernWpf** 框架提供现代化的 Windows 11 风格界面。旨在解决文档双面扫描后（奇数页正序、偶数页倒序）的合并问题。

## 1. 项目简介
本程序通过模拟人工整理纸张的逻辑，将两份 PDF 文件按页码交叉插入：
- **PDF A**: 包含所有奇数页 (1, 3, 5, ...)，按正序排列。
- **PDF B**: 包含所有偶数页 (N, N-2, ... 2)，按倒序排列（常见于自动输稿器反向扫描的结果）。
- **结果**: 生成一份完整顺序 (1, 2, 3, 4, ...) 的 PDF 文档。

## 2. 技术栈
- **框架**: .NET 8.0 (Windows Desktop)
- **开发语言**: C# 12
- **UI 框架**: WPF (Windows Presentation Foundation)
- **UI 库**: [ModernWpf](https://github.com/Kinnara/ModernWpf) (提供 WinUI 风格的现代 UI)
- **PDF 库**: [PdfSharp 6.1.1](https://github.com/empira/PDFsharp) (MIT 协议，轻量且高性能)

## 3. 目录结构
```text
PDFInterleavedMerge/
├── Services/
│   └── PdfMergeService.cs    # 核心业务逻辑层（PDF 处理）
├── App.xaml                  # 应用程序资源与配置
├── App.xaml.cs               # 应用程序逻辑
├── MainWindow.xaml           # UI 布局定义（ModernWpf 风格）
├── MainWindow.xaml.cs        # UI 逻辑层（事件处理与异步调用）
└── PDFInterleavedMerge.csproj # 项目配置文件
```

## 4. 核心功能与优化
- **现代化 UI**: 引入 ModernWpf 框架，界面紧凑、交互友好，支持 Windows 11 视觉风格。
- **异步合并**: 使用 `await Task.Run(...)` 执行合并任务，确保处理大文件时界面不假死。
- **自动打开**: 增加“合并完成后自动打开文件”选项（默认开启），提升操作效率。
- **实时日志**: 底部设有日志输出框，实时显示合并进度与验证信息。

## 5. 核心程序逻辑

### 5.1 PdfMergeService (业务层)
负责具体的 PDF 读写与页面重排。
- **事件 `OnLog`**: 允许 UI 层订阅日志回调，实现非侵入式的日志记录。
- **方法 `MergeInterleaved(pathA, pathB, outputPath)`**:
    1. **初始化**: 使用 `PdfReader.Open` 以 `Import` 模式打开源文件。
    2. **验证**: 计算预期页数，检查 A 和 B 的页数是否符合奇偶对齐逻辑。
    3. **循环合并**:
       - 奇数步：从 A 正序提取。
       - 偶数步：从 B 倒序提取 (实现倒序重排)。
    4. **保存**: 将重组后的 `PdfDocument` 保存。

### 5.2 MainWindow (表现层)
- **响应式布局**: 采用 Grid 和 StackPanel 结合，保证界面整洁。
- **ModernWpf 控件**: 使用 `ui:ControlHelper.PlaceholderText` 和 `ui:AccentButtonStyle` 等增强视觉效果。
- **线程安全**: 使用 `Dispatcher.Invoke` 确保后台线程日志能安全更新到 WPF UI。

## 6. 使用说明
1. 运行程序。
2. 在 **PDF A** 栏选择奇数页 PDF 文件。
3. 在 **PDF B** 栏选择偶数页（倒序）PDF 文件。
4. 指定 **输出路径**。
5. (可选) 勾选 **合并完成后自动打开文件**。
6. 点击 **开始合并**。
7. 合并完成后，程序将根据设置自动打开生成的 PDF。

## 7. 软件工程实践
- **模块化**: 逻辑与界面完全分离。
- **健壮性**: 包含详细的文件检查、页数验证及异常处理。
- **代码规范**: 遵循现代 C# 编码实践，使用异步编程模型。
