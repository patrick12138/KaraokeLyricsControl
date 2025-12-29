# Themes - 主题样式模块

[根目录](../CLAUDE.md) > **Themes**

---

## 模块职责

定义 WPF 自定义控件的默认样式和控件模板，包括：
- `KaraokeLyricsControl` 的 ControlTemplate（双行布局 + 指示灯）
- 默认样式配置（背景、边距、对齐方式）

---

## 入口与启动

此模块为纯 XAML 资源字典，在 `App.xaml` 中自动加载：

```xaml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="/Themes/Generic.xaml"/>
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

---

## 对外接口

### `Generic.xaml`

#### 定义的样式

##### `Style TargetType="{x:Type controls:KaraokeLyricsControl}"`

**默认属性**：
- `Background`：`Transparent`
- `HorizontalContentAlignment`：`Center`
- `VerticalContentAlignment`：`Center`

**ControlTemplate 结构**：
```
Border
└── Grid (2 行)
    ├── Grid Row=0 (第一行歌词)
    │   ├── Ellipse (PART_Indicator1) - 绿色指示灯
    │   └── KaraokeTextBlock (PART_Line1)
    └── Grid Row=1 (第二行歌词)
        ├── Ellipse (PART_Indicator2) - 绿色指示灯
        └── KaraokeTextBlock (PART_Line2)
```

**模板部件**：
- `PART_Indicator1`：第一行指示灯（`Ellipse`，12x12，绿色 `#00FF00`）
- `PART_Line1`：第一行歌词文字（`KaraokeTextBlock`）
- `PART_Indicator2`：第二行指示灯
- `PART_Line2`：第二行歌词文字

**绑定关系**：
- `Background` / `BorderBrush` / `BorderThickness` / `Padding`：绑定到 `KaraokeLyricsControl` 的对应属性
- `HorizontalContentAlignment`：控制歌词水平对齐（默认居中）
- 指示灯默认隐藏（`Visibility="Collapsed"`），在控件逻辑中动态显示

---

## 关键依赖与配置

### 依赖项
- **Controls 命名空间**：引用 `KaraokeLyricsControl.Controls` 中的自定义控件

### 布局参数
- **行高分配**：两行各占 50%（`RowDefinition Height="*"`）
- **指示灯间距**：左侧 10 像素边距（`Margin="0,0,10,0"`）
- **指示灯大小**：12x12 像素

---

## 自定义样式指南

### 如何修改指示灯颜色？
在项目中创建新的 ResourceDictionary，覆盖默认样式：

```xaml
<ResourceDictionary xmlns:controls="clr-namespace:KaraokeLyricsControl.Controls">
    <Style TargetType="{x:Type controls:KaraokeLyricsControl}" BasedOn="{StaticResource {x:Type controls:KaraokeLyricsControl}}">
        <Setter Property="Template">
            <Setter.Value>
                <ControlTemplate TargetType="{x:Type controls:KaraokeLyricsControl}">
                    <!-- 修改 Ellipse 的 Fill 属性 -->
                    <Ellipse Fill="Red" ... />
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>
</ResourceDictionary>
```

---

### 如何改为单行显示？
修改 ControlTemplate，删除第二行 Grid：

```xaml
<Grid>
    <Grid.RowDefinitions>
        <RowDefinition Height="*"/>
    </Grid.RowDefinitions>

    <Grid Grid.Row="0">
        <controls:KaraokeTextBlock x:Name="PART_Line1"/>
    </Grid>
    <!-- 删除 PART_Line2 和 PART_Indicator2 -->
</Grid>
```

**注意**：控件逻辑中会尝试获取 `PART_Line2`，需修改 `KaraokeLyricsControl.cs` 中的 `UpdateDisplay` 方法，添加 `null` 检查。

---

### 如何改为垂直滚动模式？
将 Grid 改为 StackPanel + ScrollViewer：

```xaml
<ScrollViewer VerticalScrollBarVisibility="Hidden">
    <StackPanel>
        <controls:KaraokeTextBlock x:Name="PART_Line1"/>
        <controls:KaraokeTextBlock x:Name="PART_Line2"/>
        <controls:KaraokeTextBlock x:Name="PART_Line3"/>
        <!-- 更多行... -->
    </StackPanel>
</ScrollViewer>
```

**注意**：需要大幅修改控件逻辑，支持动态生成多行 `KaraokeTextBlock` 并管理滚动位置。

---

## 测试与质量

**当前状态**：无自动化测试（样式验证通常通过人工预览）

**建议验证**：
- 使用 Visual Studio 设计器预览模板
- 在不同窗口大小下测试对齐效果
- 验证指示灯显示/隐藏逻辑（在 `MainWindow` 中运行时测试）

---

## 常见问题 (FAQ)

### Q1: 为什么指示灯不显示？
**A**: 指示灯默认 `Visibility="Collapsed"`，仅在 `KaraokeLyricsControl.UpdateDisplay` 方法中，当该行为当前行时设置为 `Visible`。

### Q2: 如何修改歌词行间距？
**A**: 在 ControlTemplate 中，修改 Grid 的 `RowDefinition` 高度：
```xaml
<Grid.RowDefinitions>
    <RowDefinition Height="2*"/>  <!-- 第一行占 2/3 -->
    <RowDefinition Height="1*"/>  <!-- 第二行占 1/3 -->
</Grid.RowDefinitions>
```

### Q3: 可以在运行时动态切换样式吗？
**A**: 可以，通过 `Style` 属性或 `Resources` 字典切换：
```csharp
lyricsControl.Style = (Style)FindResource("CustomLyricsStyle");
```

---

## 相关文件清单

| 文件 | 行数 | 职责 |
|------|------|------|
| `Generic.xaml` | 74 | KaraokeLyricsControl 的默认样式 |

---

## 变更记录 (Changelog)

### 2025-12-29 14:37:52
- 初始文档生成
- 扫描默认控件模板
