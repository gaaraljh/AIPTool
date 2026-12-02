'
Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Runtime.InteropServices
Imports System.Threading
Imports System.Windows.Forms
Imports Inventor
Imports Inventor.DocumentTypeEnum
Imports Excel = Microsoft.Office.Interop.Excel

''' <summary>
''' BOM 工具独立窗体（不依赖 Class/clsBomTool.vb）。
''' 打开窗体或点“刷新全表格”时读取当前装配体，按层级显示零部件；
''' 支持列标题排序与 Excel 式勾选筛选、类型图标（来自 Inventor 命令定义）、
''' 自定义 iProperty 列、缩略图，以及把当前结果输出到格式转换窗体。
''' </summary>
Public Class FormBomTool

    #Region "常量"

    Private Const GUID_DESIGN_TRACKING As String = "{32853F0F-3444-11D1-9E93-0060B03C1CA6}"
    Private Const GUID_USER_DEFINED As String = "{D5CDD505-2E9C-101B-9397-08002B2CF9AE}"

    ' 列 Key
    Private Const K_IDX As String = "cIdx"
    Private Const K_TYPE As String = "cType"
    Private Const K_STOCK As String = "cStock"
    Private Const K_PNO As String = "cPno"
    Private Const K_MAT As String = "cMat"
    Private Const K_QTY As String = "cQty"
    Private Const K_DESC As String = "cDesc"
    Private Const K_BOM As String = "cBom"
    Private Const K_DWG As String = "cDwg"
    Private Const K_THUMB As String = "cThumb"
    Private Const K_PATH As String = "cPath"
    Private Const K_PROP_PREFIX As String = "cProp_"

    ' BOMStructure 枚举数值（Inventor 各版本稳定）
    Private Const BOM_NORMAL As Integer = 51970
    Private Const BOM_PURCHASED As Integer = 51971
    Private Const BOM_INSEPARABLE As Integer = 51972
    Private Const BOM_PHANTOM As Integer = 51973
    Private Const BOM_REFERENCE As Integer = 51974

    ' BOM 结构下拉可选项（与 Inventor BOMStructure 一一对应）
    Private Shared ReadOnly BOM_STRUCT_ITEMS As String() = {
        "普通", "外购", "不可拆分", "虚拟件", "参考件"
    }

    ' 外观常量
    Private Const HEADER_BACK_COLOR As Integer = &HFF6C5CE7    ' ARGB(255,108,92,231) 紫色
    Private Const FILTER_ICON_COLOR As Integer = &HFFFFC307    ' ARGB(255,255,193,7) 黄色
    Private Const GRID_ROW_HEIGHT As Integer = 30
    Private Const THUMBNAIL_PIXELS As Integer = 64
    Private Const TYPE_ICON_SIZE As Integer = 20

    ' 列宽自适应范围（防止路径等超长内容把列撑得过大）
    Private Const COL_WIDTH_MIN As Integer = 60
    Private Const COL_WIDTH_MAX As Integer = 420
    Private Const COL_WIDTH_PADDING As Integer = 16

#End Region

#Region "数据模型"

    Private Class BomItem
        Public Property LevelNo As String = ""
        Public Property Level As Integer = 1
        Public Property PartType As String = "零件"
        Public Property FilePath As String = ""
        Public Property FileName As String = ""
        Public Property StockNumber As String = ""
        Public Property PartNumber As String = ""
        Public Property Material As String = ""
        Public Property Description As String = ""
        Public Property Qty As Integer = 1
        Public Property BomStruct As String = "普通"
        Public Property HasDrawing As String = "无"
        Public Property Thumbnail As System.Drawing.Image = Nothing
        Public Property IsContentCenter As Boolean = False
        Public ReadOnly Property Props As Dictionary(Of String, String) =
            New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
    End Class

    Private Class ColDef
        Public Property Key As String = ""
        Public Property Title As String = ""
        Public Property Width As Integer = 100
        Public Property PropName As String = ""

        Public Sub New()
        End Sub

        Public Sub New(key As String, title As String, width As Integer, Optional propName As String = "")
            Me.Key = key
            Me.Title = title
            Me.Width = width
            Me.PropName = propName
        End Sub
    End Class

#End Region

#Region "字段"

    ''' <summary>装配体读取的完整原始行（未筛选/未合并），筛选与合并都从它重算</summary>
    Private ReadOnly m_sourceRows As New List(Of BomItem)()
    ''' <summary>当前显示行（由 m_sourceRows 经筛选/合并计算得到）</summary>
    Private ReadOnly m_rows As New List(Of BomItem)()
    Private ReadOnly m_cols As New List(Of ColDef)()
    Private ReadOnly m_allPropNames As New List(Of String)()
    Private ReadOnly m_typeIcons As New Dictionary(Of String, System.Drawing.Image)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly m_filters As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) ' 列→手工输入的关键字

    Private m_sortKey As String = ""
    Private m_sortAsc As Boolean = True
    Private m_busy As Boolean = False
    Private m_boldFont As System.Drawing.Font = Nothing
    Private m_headerMenu As ContextMenuStrip = Nothing

    Private Shared ReadOnly FILTER_ITEM_CHECKED_FONT As New System.Drawing.Font("Microsoft YaHei", 9.0F, FontStyle.Bold)
    Private Shared ReadOnly FILTER_ITEM_PLAIN_FONT As New System.Drawing.Font("Microsoft YaHei", 9.0F, FontStyle.Regular)

#End Region

#Region "构造与生命周期"

    Public Sub New()
        InitializeComponent()
        ' 默认开启零件代号合并：内容一致的零部件合并为一行、数量累加
        tsmiMergePno.Checked = True
        WireEvents()
        LoadInventorTypeIcons()
    End Sub

    ''' <summary>
    ''' 窗体运行期间锁定 Enter：在按键分发到控件及宿主程序（Inventor）之前拦截，
    ''' 防止 Enter 被主程序识别为快捷键。返回 True 表示完全消费该按键。
    ''' </summary>
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If (keyData And Keys.KeyCode) = Keys.Enter Then
            ' 若正在编辑单元格，先提交编辑内容，再吞掉 Enter
            Try
                If DGViewBomList IsNot Nothing AndAlso DGViewBomList.IsCurrentCellInEditMode Then
                    DGViewBomList.EndEdit()
                End If
            Catch ex As Exception
                LogDebug("ProcessCmdKey.EndEdit", ex)
            End Try
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub WireEvents()
        AddHandler DGViewBomList.ColumnHeaderMouseClick, AddressOf OnColumnHeaderMouseClick
        AddHandler DGViewBomList.CellPainting, AddressOf OnGridCellPainting
        AddHandler DGViewBomList.CellDoubleClick, AddressOf OnGridCellDoubleClick
        AddHandler DGViewBomList.CellEndEdit, AddressOf OnGridCellEndEdit
        AddHandler btnFilter.Click, AddressOf OnBtnFilterClick

        ctxFilter.ShowImageMargin = True   ' 显示原生勾选框（Designer 里为 False）
        For Each item As ToolStripMenuItem In New ToolStripMenuItem() {
            tsmiStd, tsmiRef, tsmiMergePno, tsmiOnlyPart,
            tsmiOnlyAssem, tsmiOnlySheet, tsmiOnlyWeld}
            AddHandler item.CheckedChanged, AddressOf OnTopFilterItemCheckedChanged
            UpdateFilterItemAppearance(item)
        Next

        AddHandler Me.Disposed, AddressOf OnFormDisposed
    End Sub

    Private Sub OnFormDisposed(sender As Object, e As EventArgs)
        If m_headerMenu IsNot Nothing Then
            m_headerMenu.Dispose()
            m_headerMenu = Nothing
        End If
        If m_boldFont IsNot Nothing Then
            m_boldFont.Dispose()
            m_boldFont = Nothing
        End If
        For Each img As System.Drawing.Image In m_typeIcons.Values
            img.Dispose()
        Next
        m_typeIcons.Clear()
    End Sub

    Private Sub FormBomTool_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Me.KeyPreview = True
            CmBoxPropertyList.DropDownStyle = ComboBoxStyle.DropDownList
            InitGridBaseColumns()
            RefreshAllBom()
        Catch ex As Exception
            LogError("FormBomTool_Load", ex)
            Label3.Text = "初始化失败：" & ex.Message
        End Try
    End Sub

#End Region

#Region "工具栏事件"

    Private Sub BtnRefreshExcel_Click(sender As Object, e As EventArgs) Handles BtnRefreshExcel.Click
        RefreshAllBom()
    End Sub

    Private Sub BtnExPort_Click(sender As Object, e As EventArgs) Handles BtnExPort.Click
        ExportGridToExcel()
    End Sub

    Private Sub OnBtnFilterClick(sender As Object, e As EventArgs)
        Try
            ctxFilter.Show(System.Windows.Forms.Cursor.Position)
        Catch ex As Exception
            LogError("OnBtnFilterClick", ex)
            MessageBox.Show("打开筛选菜单失败：" & ex.Message, "筛选选项",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub OnTopFilterItemCheckedChanged(sender As Object, e As EventArgs)
        Dim item As ToolStripMenuItem = TryCast(sender, ToolStripMenuItem)
        If item IsNot Nothing Then UpdateFilterItemAppearance(item)
        OnFilterOptionChanged(sender, e)
    End Sub

    ''' <summary>顶部快速筛选变化时同步状态并重新过滤表格</summary>
    Private Sub OnFilterOptionChanged(sender As Object, e As EventArgs)
        ChkBStanPart.Checked = tsmiStd.Checked
        ChkBRefePart.Checked = tsmiRef.Checked
        ChkBMergePartNumber.Checked = tsmiMergePno.Checked
        ChkBOnlyPart.Checked = tsmiOnlyPart.Checked
        ChkBOnlyAssem.Checked = tsmiOnlyAssem.Checked
        ChkBOnlySheet.Checked = tsmiOnlySheet.Checked
        ChkBOnlyWeld.Checked = tsmiOnlyWeld.Checked

        btnFilter.Text = If(FilterCount() > 0,
                            "⚙ 筛选选项 (" & FilterCount() & ") ▾",
                            "⚙ 筛选选项 ▾")

        ApplyFilters()
        ApplySortAndFilter()
        UpdateStatusCount("（已按筛选条件过滤）")
    End Sub

    Private Function FilterCount() As Integer
        Dim count As Integer = 0
        For Each item As ToolStripMenuItem In New ToolStripMenuItem() {
            tsmiStd, tsmiRef, tsmiMergePno, tsmiOnlyPart,
            tsmiOnlyAssem, tsmiOnlySheet, tsmiOnlyWeld}
            If item.Checked Then count += 1
        Next
        Return count
    End Function

#End Region

#Region "列定义与表格构建"

    Private Sub InitGridBaseColumns()
        m_cols.Clear()
        m_cols.Add(New ColDef(K_IDX, "序号", 60))
        m_cols.Add(New ColDef(K_TYPE, "类型", 100))
        m_cols.Add(New ColDef(K_STOCK, "库存编号", 130))
        m_cols.Add(New ColDef(K_PNO, "零件代号", 150))
        m_cols.Add(New ColDef(K_MAT, "材料", 110))
        m_cols.Add(New ColDef(K_QTY, "数量", 70))
        m_cols.Add(New ColDef(K_DESC, "描述", 180))
        m_cols.Add(New ColDef(K_BOM, "BOM结构", 90))
        m_cols.Add(New ColDef(K_DWG, "是否有工程图", 100))
        m_cols.Add(New ColDef(K_THUMB, "缩略图", 90))
        m_cols.Add(New ColDef(K_PATH, "文件路径", 280))
    End Sub

    Private Sub BuildGridColumns()
        DGViewBomList.Columns.Clear()
        DGViewBomList.AllowUserToAddRows = False
        DGViewBomList.AllowUserToDeleteRows = False
        DGViewBomList.RowHeadersVisible = False
        DGViewBomList.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DGViewBomList.MultiSelect = False
        DGViewBomList.EnableHeadersVisualStyles = False

        For Each c As ColDef In m_cols
            Dim col As DataGridViewColumn
            If c.Key = K_THUMB Then
                col = CreateImageColumn(c)
            ElseIf c.Key = K_BOM Then
                col = CreateBomStructColumn(c)
            Else
                col = CreateTextColumn(c)
            End If
            DGViewBomList.Columns.Add(col)
        Next

        Dim hdr As DataGridViewCellStyle = DGViewBomList.ColumnHeadersDefaultCellStyle
        hdr.BackColor = System.Drawing.Color.FromArgb(HEADER_BACK_COLOR)
        hdr.ForeColor = System.Drawing.Color.White
        hdr.Alignment = DataGridViewContentAlignment.MiddleCenter
        DGViewBomList.ColumnHeadersHeight = 32
    End Sub

    ''' <summary>
    ''' 列是否可编辑：序号/类型/工程图/缩略图/文件路径为只读；
    ''' 库存编号/零件代号/数量/材料/描述/BOM结构/自定义属性列可编辑。
    ''' </summary>
    Private Shared Function IsColumnEditable(key As String) As Boolean
        Select Case key
            Case K_IDX, K_TYPE, K_DWG, K_THUMB, K_PATH
                Return False
            Case K_STOCK, K_PNO, K_QTY, K_MAT, K_DESC, K_BOM
                Return True
            Case Else
                Return key.StartsWith(K_PROP_PREFIX, StringComparison.Ordinal)
        End Select
    End Function

    Private Shared Function CreateTextColumn(c As ColDef) As DataGridViewColumn
        Dim isReadOnly As Boolean = Not IsColumnEditable(c.Key)
        Return New DataGridViewTextBoxColumn With {
            .Name = c.Key,
            .HeaderText = c.Title,
            .Width = c.Width,
            .ReadOnly = isReadOnly,
            .SortMode = DataGridViewColumnSortMode.Programmatic
        }
    End Function

    ''' <summary>BOM结构列：下拉列表，选项为 Inventor 标准 BOM 结构类型</summary>
    Private Shared Function CreateBomStructColumn(c As ColDef) As DataGridViewColumn
        Dim cb As New DataGridViewComboBoxColumn With {
            .Name = c.Key,
            .HeaderText = c.Title,
            .Width = c.Width,
            .ReadOnly = False,
            .SortMode = DataGridViewColumnSortMode.Programmatic,
            .DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox,
            .FlatStyle = FlatStyle.Flat
        }
        For Each text As String In BOM_STRUCT_ITEMS
            cb.Items.Add(text)
        Next
        Return cb
    End Function

    Private Shared Function CreateImageColumn(c As ColDef) As DataGridViewColumn
        Return New DataGridViewImageColumn With {
            .Name = c.Key,
            .HeaderText = c.Title,
            .Width = c.Width,
            .ReadOnly = True,
            .ImageLayout = DataGridViewImageCellLayout.Zoom,
            .SortMode = DataGridViewColumnSortMode.Programmatic
        }
    End Function

#End Region

#Region "表格绘制"

    ''' <summary>表头绘制排序/筛选图标；类型列绘制 Inventor 类型图标</summary>
    Private Sub OnGridCellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.ColumnIndex < 0 Then Return
        Try
            If e.RowIndex = -1 Then
                PaintHeader(e)
            ElseIf e.RowIndex >= 0 AndAlso
                   DGViewBomList.Columns(e.ColumnIndex).Name = K_TYPE Then
                PaintTypeCell(e)
            End If
        Catch ex As Exception
            LogError("OnGridCellPainting", ex)
        End Try
    End Sub

    Private Sub PaintHeader(e As DataGridViewCellPaintingEventArgs)
        Dim key As String = DGViewBomList.Columns(e.ColumnIndex).Name
        Dim hasFilter As Boolean = m_filters.ContainsKey(key)
        Dim sorted As Boolean = (key = m_sortKey)

        e.Handled = True
        ' 显式绘制表头背景（不依赖默认样式，避免白字白底）
        Using bg As New System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(HEADER_BACK_COLOR))
            e.Graphics.FillRectangle(bg, e.CellBounds)
        End Using
        Using border As New System.Drawing.Pen(System.Drawing.Color.FromArgb(90, 76, 190))
            e.Graphics.DrawRectangle(border, e.CellBounds.X, e.CellBounds.Y,
                                     e.CellBounds.Width - 1, e.CellBounds.Height - 1)
        End Using

        Dim txt As String = Convert.ToString(e.FormattedValue)
        Dim fnt As System.Drawing.Font = e.CellStyle.Font
        Dim txtW As Integer = TextRenderer.MeasureText(txt, fnt).Width
        Dim editable As Boolean = IsColumnEditable(key)
        Dim pencilW As Integer = If(editable, 14, 0)
        Dim cx As Integer = e.CellBounds.X + (e.CellBounds.Width - txtW - pencilW) \ 2
        Dim cy As Integer = e.CellBounds.Y + (e.CellBounds.Height - fnt.Height) \ 2
        TextRenderer.DrawText(e.Graphics, txt, fnt,
                              New System.Drawing.Point(cx, cy), System.Drawing.Color.White)
        ' 可编辑列表头画笔形图标；只读列（工程图/缩略图/文件路径等）不画
        If editable Then DrawPencilIcon(e.Graphics, cx + txtW + 3, cy + 1)

        Using iconFont As New System.Drawing.Font("Microsoft YaHei", 9.0F, FontStyle.Bold)
            Dim iconX As Integer = e.CellBounds.Right - 20
            Dim iconY As Integer = e.CellBounds.Y + (e.CellBounds.Height - 16) \ 2
            If hasFilter Then
                TextRenderer.DrawText(e.Graphics, "▽", iconFont,
                                      New System.Drawing.Point(iconX, iconY),
                                      System.Drawing.Color.FromArgb(FILTER_ICON_COLOR))
                iconX -= 14
            End If
            If sorted Then
                TextRenderer.DrawText(e.Graphics, If(m_sortAsc, "▲", "▼"), iconFont,
                                      New System.Drawing.Point(iconX, iconY),
                                      System.Drawing.Color.White)
            ElseIf Not hasFilter Then
                ' 无排序/筛选时也显示下拉箭头，提示该列可点击排序/筛选
                TextRenderer.DrawText(e.Graphics, "▾", iconFont,
                                      New System.Drawing.Point(iconX, iconY),
                                      System.Drawing.Color.FromArgb(200, 210, 230))
            End If
        End Using
    End Sub

    ''' <summary>在表头绘制“可编辑”笔形图标（白色斜笔）</summary>
    Private Shared Sub DrawPencilIcon(g As System.Drawing.Graphics, x As Integer, y As Integer)
        Using pen As New System.Drawing.Pen(System.Drawing.Color.FromArgb(235, 240, 255), 2)
            ' 笔杆
            g.DrawLine(pen, x + 2, y + 9, x + 9, y + 2)
            ' 笔尖
            g.DrawLine(pen, x + 2, y + 9, x + 1, y + 12)
            g.DrawLine(pen, x + 2, y + 9, x + 5, y + 10)
            ' 笔尾
            g.DrawLine(pen, x + 8, y + 1, x + 11, y + 4)
        End Using
    End Sub

    Private Sub PaintTypeCell(e As DataGridViewCellPaintingEventArgs)
        e.Handled = True
        e.PaintBackground(e.CellBounds, True)

        Dim kind As String = Convert.ToString(e.FormattedValue)
        Dim icon As System.Drawing.Image = Nothing
        If Not String.IsNullOrEmpty(kind) Then m_typeIcons.TryGetValue(kind, icon)

        Dim x As Integer = e.CellBounds.X + 4
        Dim iconSz As Integer = Math.Min(TYPE_ICON_SIZE, e.CellBounds.Height - 4)
        If icon IsNot Nothing Then
            e.Graphics.DrawImage(icon, New System.Drawing.Rectangle(
                x, e.CellBounds.Y + (e.CellBounds.Height - iconSz) \ 2, iconSz, iconSz))
            x += iconSz + 4
        End If

        Dim fg As System.Drawing.Color = e.CellStyle.ForeColor
        If fg.ToArgb() = System.Drawing.Color.Empty.ToArgb() Then
            fg = DGViewBomList.DefaultCellStyle.ForeColor
        End If
        Using br As New System.Drawing.SolidBrush(fg)
            e.Graphics.DrawString(kind, e.CellStyle.Font, br,
                                  CSng(x),
                                  CSng(e.CellBounds.Y + (e.CellBounds.Height - e.CellStyle.Font.Height) \ 2))
        End Using
    End Sub

    ''' <summary>从 Inventor 命令定义加载各类型的图标</summary>
    Private Sub LoadInventorTypeIcons()
        m_typeIcons.Clear()
        Dim kinds As String() = {"零件", "部件", "钣金件", "焊件", "标准件"}
        If ThisApplication Is Nothing Then
            For Each kind As String In kinds
                m_typeIcons(kind) = CreateFallbackTypeIcon(kind, TYPE_ICON_SIZE)
            Next
            Return
        End If

        Dim candidates As New Dictionary(Of String, String()) From {
            {"零件", New String() {"AppNewPartCmd", "PartNewCmd", "AppCreatePartCmd"}},
            {"部件", New String() {"AppNewAssemblyCmd", "AssemblyNewCmd", "AppCreateAssemblyCmd"}},
            {"钣金件", New String() {"AppNewSheetMetalPartCmd", "SheetMetalNewCmd",
                                   "AppCreateSheetMetalPartCmd", "SheetMetalPartCmd"}},
            {"焊件", New String() {"AppNewWeldmentAssemblyCmd", "WeldmentNewCmd",
                                  "AppCreateWeldmentCmd", "CreateWeldmentCmd"}},
            {"标准件", New String() {"AppPlaceContentCenterPartCmd", "ContentCenterPlacePartCmd",
                                   "AppContentCenterCmd", "ContentCenterCmd"}}
        }

        For Each kv As KeyValuePair(Of String, String()) In candidates
            For Each cmdName As String In kv.Value
                Try
                    Dim cd As ControlDefinition =
                        ThisApplication.CommandManager.ControlDefinitions.Item(cmdName)
                    If cd Is Nothing OrElse cd.LargeIcon Is Nothing Then Continue For
                    Dim img As System.Drawing.Image =
                        ClsPictureConverter.PictureDispToImage(cd.LargeIcon)
                    If img IsNot Nothing Then
                        m_typeIcons(kv.Key) = img
                        Exit For
                    End If
                Catch ex As Exception
                    LogDebug("LoadInventorTypeIcons/" & cmdName, ex)
                End Try
            Next
            ' 取不到 Inventor 图标时用自绘图标兜底，保证类型列一定有图标
            If Not m_typeIcons.ContainsKey(kv.Key) Then
                m_typeIcons(kv.Key) = CreateFallbackTypeIcon(kv.Key, TYPE_ICON_SIZE)
            End If
        Next
    End Sub

    ''' <summary> Inventor 图标不可用时的自绘类型图标（方块/装配/折角/焊件/圆点）</summary>
    Private Shared Function CreateFallbackTypeIcon(kind As String, size As Integer) As System.Drawing.Image
        Dim bmp As New System.Drawing.Bitmap(size, size)
        Using g As System.Drawing.Graphics = System.Drawing.Graphics.FromImage(bmp)
            g.Clear(System.Drawing.Color.Transparent)
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias
            Dim blue As System.Drawing.Color = System.Drawing.Color.FromArgb(60, 130, 200)
            Dim light As System.Drawing.Color = System.Drawing.Color.FromArgb(150, 195, 235)
            Select Case kind
                Case "部件", "焊件"
                    Using b1 As New System.Drawing.SolidBrush(light),
                          b2 As New System.Drawing.SolidBrush(blue)
                        g.FillRectangle(b1, New System.Drawing.Rectangle(2, 2, 10, 10))
                        g.FillRectangle(b2, New System.Drawing.Rectangle(7, 7, 10, 10))
                    End Using
                Case "钣金件"
                    Using p As New System.Drawing.Pen(blue, 3)
                        g.DrawLine(p, 3, 4, 3, 15)
                        g.DrawLine(p, 3, 15, 15, 15)
                    End Using
                Case "标准件"
                    Using b As New System.Drawing.SolidBrush(blue)
                        g.FillEllipse(b, New System.Drawing.Rectangle(4, 4, size - 8, size - 8))
                    End Using
                Case Else
                    Using b As New System.Drawing.SolidBrush(blue)
                        g.FillRectangle(b, New System.Drawing.Rectangle(3, 3, size - 6, size - 6))
                    End Using
            End Select
        End Using
        Return bmp
    End Function

#End Region

#Region "排序与 Excel 式筛选"

    Private Sub OnColumnHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs)
        If e.ColumnIndex < 0 OrElse e.Button <> MouseButtons.Left Then Return
        Dim key As String = DGViewBomList.Columns(e.ColumnIndex).Name
        If key = K_THUMB Then Return

        ' 注意：ContextMenuStrip.Show 是非阻塞的，不能用 Using 包裹，否则菜单刚显示就被 Dispose
        If m_headerMenu IsNot Nothing Then
            m_headerMenu.Dispose()
            m_headerMenu = Nothing
        End If

        Dim menu As New ContextMenuStrip() With {.ShowImageMargin = True}
        menu.Items.Add(CreateSortMenuItem("↑ 升序排序", key, True))
        menu.Items.Add(CreateSortMenuItem("↓ 降序排序", key, False))
        menu.Items.Add(New ToolStripSeparator())
        Dim miFilter As New ToolStripMenuItem("🔍 按关键字筛选…")
        AddHandler miFilter.Click, Sub(sender2 As Object, e2 As EventArgs) PromptColumnFilter(key)
        menu.Items.Add(miFilter)
        Dim miClear As New ToolStripMenuItem("✕ 清除本列筛选")
        miClear.Enabled = m_filters.ContainsKey(key)
        AddHandler miClear.Click, Sub(sender2 As Object, e2 As EventArgs) ClearColumnFilter(key)
        menu.Items.Add(miClear)
        m_headerMenu = menu
        menu.Show(System.Windows.Forms.Cursor.Position)
    End Sub

    Private Function CreateSortMenuItem(text As String, key As String, ascending As Boolean) As ToolStripMenuItem
        Dim mi As New ToolStripMenuItem(text)
        AddHandler mi.Click, Sub(sender As Object, e As EventArgs) ApplySort(key, ascending)
        Return mi
    End Function

    ''' <summary>手工输入该列筛选关键字（留空清除）</summary>
    Private Sub PromptColumnFilter(key As String)
        Dim col As DataGridViewColumn = DGViewBomList.Columns(key)
        Dim title As String = If(col IsNot Nothing, col.HeaderText, key)
        Dim oldValue As String = If(m_filters.ContainsKey(key), m_filters(key), "")
        Dim input As String = InputBox("筛选 """ & title & """ 包含的关键字（留空则清除筛选）：", "列筛选", oldValue)
        If input Is Nothing Then Return
        input = input.Trim()
        If input = "" Then m_filters.Remove(key) Else m_filters(key) = input
        ApplySortAndFilter()
    End Sub

    Private Sub ClearColumnFilter(key As String)
        m_filters.Remove(key)
        ApplySortAndFilter()
    End Sub

    ''' <summary>顶部筛选菜单项勾选状态可视化（符号 + 颜色）</summary>
    Private Shared Sub UpdateFilterItemAppearance(mi As ToolStripMenuItem)
        Dim label As String = Convert.ToString(mi.Tag)
        If String.IsNullOrEmpty(label) Then
            label = mi.Text
            If label.StartsWith("✓", StringComparison.Ordinal) OrElse label.StartsWith("☐", StringComparison.Ordinal) Then
                label = label.Substring(1).Trim()
            End If
            mi.Tag = label
        End If
        mi.Text = If(mi.Checked, "✓  " & label, "☐  " & label)
        mi.ForeColor = If(mi.Checked, System.Drawing.Color.FromArgb(25, 118, 210),
                          System.Drawing.SystemColors.ControlText)
    End Sub

    Private Sub ApplySort(key As String, ascending As Boolean)
        m_sortKey = key
        m_sortAsc = ascending
        ApplySortAndFilter()
    End Sub

    ''' <summary>按当前筛选条件与排序状态重绑定表格</summary>
    Private Sub ApplySortAndFilter()
        Dim visible As New List(Of BomItem)()
        For Each item As BomItem In m_rows
            If IsRowVisible(item) Then visible.Add(item)
        Next

        If Not String.IsNullOrEmpty(m_sortKey) Then
            Dim key As String = m_sortKey
            Dim ascending As Boolean = m_sortAsc
            visible.Sort(Function(a, b) CompareCellText(
                             GetCellText(a, key), GetCellText(b, key), ascending))
        End If

        BindGridRows(visible)
        UpdateSortGlyphs()
    End Sub

    ''' <summary>按当前可见行的内容调整列宽；缩略图列保持固定宽度</summary>
    Private Sub AutoFitGridColumns(rows As IEnumerable(Of BomItem))
        Dim fnt As System.Drawing.Font = DGViewBomList.Font
        For Each col As DataGridViewColumn In DGViewBomList.Columns
            If col.Name = K_THUMB Then
                col.Width = 90
                Continue For
            End If

            Dim needed As Integer = TextRenderer.MeasureText(col.HeaderText, fnt).Width
            For Each item As BomItem In rows
                Dim textWidth As Integer = TextRenderer.MeasureText(GetCellText(item, col.Name), fnt).Width
                If textWidth > needed Then needed = textWidth
            Next
            col.Width = Math.Max(COL_WIDTH_MIN, Math.Min(COL_WIDTH_MAX, needed + COL_WIDTH_PADDING))
        Next
    End Sub

    Private Function IsRowVisible(item As BomItem) As Boolean
        For Each kv As KeyValuePair(Of String, String) In m_filters
            If InStr(GetCellText(item, kv.Key), kv.Value, CompareMethod.Text) = 0 Then Return False
        Next
        Return True
    End Function

    Private Sub UpdateSortGlyphs()
        For Each col As DataGridViewColumn In DGViewBomList.Columns
            col.HeaderCell.SortGlyphDirection =
                If(col.Name = m_sortKey,
                   If(m_sortAsc, SortOrder.Ascending, SortOrder.Descending),
                   SortOrder.None)
        Next
    End Sub

    Private Shared Function CompareCellText(a As String, b As String, ascending As Boolean) As Integer
        Dim result As Integer
        If a.Contains(".") OrElse b.Contains(".") Then
            ' 层级号（1 / 1.1 / 1.10 / 2）：按点分段逐段数值比较
            result = CompareHierarchyNo(a, b)
        Else
            Dim na As Double, nb As Double
            If Double.TryParse(a, na) AndAlso Double.TryParse(b, nb) Then
                result = na.CompareTo(nb)
            Else
                result = String.Compare(a, b, StringComparison.OrdinalIgnoreCase)
            End If
        End If
        Return If(ascending, result, -result)
    End Function

    ''' <summary>层级序号比较：1 &lt; 1.1 &lt; 1.2 &lt; 1.10 &lt; 2，逐段按整数比较</summary>
    Private Shared Function CompareHierarchyNo(a As String, b As String) As Integer
        Dim pa() As String = a.Split("."c)
        Dim pb() As String = b.Split("."c)
        Dim n As Integer = Math.Min(pa.Length, pb.Length)
        For i As Integer = 0 To n - 1
            Dim na As Integer, nb As Integer
            Dim numA As Boolean = Integer.TryParse(pa(i), na)
            Dim numB As Boolean = Integer.TryParse(pb(i), nb)
            Dim cmp As Integer
            If numA AndAlso numB Then
                cmp = na.CompareTo(nb)
            Else
                cmp = String.Compare(pa(i), pb(i), StringComparison.OrdinalIgnoreCase)
            End If
            If cmp <> 0 Then Return cmp
        Next
        ' 前缀相同则段数少者在前（1 在 1.1 之前）
        Return pa.Length.CompareTo(pb.Length)
    End Function

    Private Sub BindGridRows(rows As IEnumerable(Of BomItem))
        DGViewBomList.Rows.Clear()
        For Each item As BomItem In rows
            Dim index As Integer = DGViewBomList.Rows.Add()
            Dim dr As DataGridViewRow = DGViewBomList.Rows(index)
            dr.Tag = item
            dr.Height = GRID_ROW_HEIGHT
            If item.Level = 1 Then dr.DefaultCellStyle.Font = GetBoldFont()

            For Each c As ColDef In m_cols
                SetCellValue(dr.Cells(c.Key), item, c)
            Next
        Next
    End Sub

    Private Function GetBoldFont() As System.Drawing.Font
        If m_boldFont Is Nothing Then
            m_boldFont = New System.Drawing.Font(DGViewBomList.Font, FontStyle.Bold)
        End If
        Return m_boldFont
    End Function

    Private Shared Sub SetCellValue(cell As DataGridViewCell, item As BomItem, col As ColDef)
        Select Case col.Key
            Case K_IDX : cell.Value = item.LevelNo
            Case K_TYPE : cell.Value = item.PartType
            Case K_STOCK : cell.Value = item.StockNumber
            Case K_PNO : cell.Value = item.PartNumber
            Case K_MAT : cell.Value = item.Material
            Case K_QTY : cell.Value = item.Qty
            Case K_DESC : cell.Value = item.Description
            Case K_BOM
                Dim bomText As String = item.BomStruct
                ' ComboBox 列的值必须在 Items 中，否则 DataGridView 会抛异常
                Dim cb As DataGridViewComboBoxCell = TryCast(cell, DataGridViewComboBoxCell)
                If cb IsNot Nothing AndAlso Not String.IsNullOrEmpty(bomText) AndAlso
                   Not cb.Items.Contains(bomText) Then cb.Items.Add(bomText)
                cell.Value = If(String.IsNullOrEmpty(bomText), Nothing, CObj(bomText))
            Case K_DWG : cell.Value = item.HasDrawing
            Case K_PATH : cell.Value = item.FilePath
            Case K_THUMB
                If item.Thumbnail IsNot Nothing Then cell.Value = item.Thumbnail
            Case Else
                If col.Key.StartsWith(K_PROP_PREFIX, StringComparison.Ordinal) Then
                    Dim value As String = Nothing
                    If item.Props.TryGetValue(col.PropName, value) Then cell.Value = value
                End If
        End Select
    End Sub

    Private Function GetCellText(item As BomItem, key As String) As String
        Select Case key
            Case K_IDX : Return item.LevelNo
            Case K_TYPE : Return item.PartType
            Case K_STOCK : Return item.StockNumber
            Case K_PNO : Return item.PartNumber
            Case K_MAT : Return item.Material
            Case K_QTY : Return item.Qty.ToString()
            Case K_DESC : Return item.Description
            Case K_BOM : Return item.BomStruct
            Case K_DWG : Return item.HasDrawing
            Case K_PATH : Return item.FilePath
            Case K_THUMB : Return If(item.Thumbnail Is Nothing, "", "有")
            Case Else
                If key.StartsWith(K_PROP_PREFIX, StringComparison.Ordinal) Then
                    For Each c As ColDef In m_cols
                        If c.Key = key Then
                            Dim value As String = Nothing
                            Return If(item.Props.TryGetValue(c.PropName, value), value, "")
                        End If
                    Next
                End If
        End Select
        Return ""
    End Function

#End Region

#Region "单元格交互：双击打开 / 编辑写回"

    ''' <summary>双击序号或类型列：打开该零部件；其它列：进入编辑模式</summary>
    Private Sub OnGridCellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        Dim colName As String = DGViewBomList.Columns(e.ColumnIndex).Name
        Dim item As BomItem = TryCast(DGViewBomList.Rows(e.RowIndex).Tag, BomItem)
        If item Is Nothing Then Return

        If colName = K_IDX OrElse colName = K_TYPE Then
            OpenPartDocument(item.FilePath)
        ElseIf Not DGViewBomList.Columns(e.ColumnIndex).ReadOnly Then
            DGViewBomList.CurrentCell = DGViewBomList.Rows(e.RowIndex).Cells(e.ColumnIndex)
            DGViewBomList.BeginEdit(True)
        End If
    End Sub

    ''' <summary>用 ShellExecute 打开文档（等同资源管理器双击，避免插件内 Documents.Open 只读）</summary>
    Private Sub OpenPartDocument(filePath As String)
        Try
            If String.IsNullOrEmpty(filePath) OrElse Not System.IO.File.Exists(filePath) Then
                ShowInfo("文件不存在：" & filePath, "打开零部件")
                Return
            End If
            Dim psi As New System.Diagnostics.ProcessStartInfo With {
                .FileName = filePath,
                .UseShellExecute = True,
                .Verb = "open"
            }
            System.Diagnostics.Process.Start(psi)
        Catch ex As Exception
            LogError("OpenPartDocument", ex)
            MessageBox.Show("打开文档失败：" & ex.Message, "打开零部件",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>编辑结束（Enter 或切换选择）：把新值写回零部件 iProperty</summary>
    Private Sub OnGridCellEndEdit(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        Dim col As DataGridViewColumn = DGViewBomList.Columns(e.ColumnIndex)
        Dim item As BomItem = TryCast(DGViewBomList.Rows(e.RowIndex).Tag, BomItem)
        If item Is Nothing Then Return
        If col.Name = K_IDX OrElse col.Name = K_TYPE OrElse col.Name = K_THUMB Then Return

        Dim newValue As String = SafeText(DGViewBomList.Rows(e.RowIndex).Cells(e.ColumnIndex).Value)
        Dim propName As String = ColumnToPropertyName(col)
        If String.IsNullOrEmpty(propName) Then Return

        ' 同步内存模型
        SetCellText(item, col.Name, propName, newValue)

        If propName = "BOMStructure" Then
            ' BOM 结构：写回零部件文档的 ComponentDefinition.BOMStructure
            WriteBomStructToDocument(item.FilePath, newValue)
            Return
        End If
        If Not String.IsNullOrEmpty(item.FilePath) AndAlso
           System.IO.File.Exists(item.FilePath) Then
            WritePropertyToDocument(item.FilePath, propName, newValue)
        End If
    End Sub

    ''' <summary>列 Key 映射到 iProperty 名称；自定义属性列用其列名</summary>
    Private Function ColumnToPropertyName(col As DataGridViewColumn) As String
        Select Case col.Name
            Case K_STOCK : Return "Stock Number"
            Case K_PNO : Return "Part Number"
            Case K_MAT : Return "Material"
            Case K_DESC : Return "Description"
            Case K_BOM : Return "BOMStructure"
            Case Else
                If col.Name.StartsWith(K_PROP_PREFIX, StringComparison.Ordinal) Then
                    Return col.HeaderText
                End If
        End Select
        Return ""
    End Function

    Private Shared Sub SetCellText(item As BomItem, key As String, propName As String, value As String)
        Select Case key
            Case K_STOCK : item.StockNumber = value
            Case K_PNO : item.PartNumber = value
            Case K_MAT : item.Material = value
            Case K_DESC : item.Description = value
            Case K_BOM : item.BomStruct = value
            Case Else
                If key.StartsWith(K_PROP_PREFIX, StringComparison.Ordinal) Then
                    item.Props(propName) = value
                End If
        End Select
    End Sub

    ''' <summary>把属性值写回 Inventor 文档（Design Tracking 优先，其次 User Defined）</summary>
    Private Sub WritePropertyToDocument(filePath As String, propName As String, value As String)
        Try
            Dim doc As Document = ThisApplication.Documents.Open(filePath, False)
            If doc Is Nothing Then Return
            Try
                For Each guid As String In New String() {GUID_DESIGN_TRACKING, GUID_USER_DEFINED}
                    Try
                        doc.PropertySets.Item(guid).Item(propName).Value = value
                        doc.Save()
                        Exit For
                    Catch : End Try
                Next
            Finally
                doc.Close(False)
            End Try
        Catch ex As Exception
            LogError("WritePropertyToDocument/" & propName, ex)
            MessageBox.Show("写回属性失败：" & ex.Message, "编辑单元格",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ''' <summary>BOM 结构文本 → Inventor BOMStructureEnum 数值</summary>
    Private Shared Function BomStructTextToEnum(text As String) As Integer
        Select Case text
            Case "外购" : Return BOM_PURCHASED
            Case "不可拆分" : Return BOM_INSEPARABLE
            Case "虚拟件" : Return BOM_PHANTOM
            Case "参考件" : Return BOM_REFERENCE
            Case Else : Return BOM_NORMAL
        End Select
    End Function

    ''' <summary>把 BOM 结构写回零部件文档的 ComponentDefinition.BOMStructure</summary>
    Private Sub WriteBomStructToDocument(filePath As String, text As String)
        If String.IsNullOrEmpty(filePath) OrElse Not System.IO.File.Exists(filePath) Then Return
        Try
            Dim doc As Document = ThisApplication.Documents.Open(filePath, False)
            If doc Is Nothing Then Return
            Try
                Dim bomEnum As Integer = BomStructTextToEnum(text)
                If TypeOf doc Is PartDocument Then
                    CType(doc, PartDocument).ComponentDefinition.BOMStructure = bomEnum
                ElseIf TypeOf doc Is AssemblyDocument Then
                    CType(doc, AssemblyDocument).ComponentDefinition.BOMStructure = bomEnum
                End If
                doc.Save()
            Finally
                doc.Close(False)
            End Try
        Catch ex As Exception
            LogError("WriteBomStructToDocument", ex)
            MessageBox.Show("写回 BOM 结构失败：" & ex.Message, "编辑单元格",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

#End Region

#Region "数据加载"

    Private Sub RefreshAllBom()
        If m_busy Then Return
        m_busy = True
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim asmDoc As AssemblyDocument = GetActiveAssembly()
            If asmDoc Is Nothing Then Return
            Me.Text = "BOM工具  -  " & asmDoc.DisplayName

            m_sourceRows.Clear()
            m_rows.Clear()
            Dim topDef As AssemblyComponentDefinition = asmDoc.ComponentDefinition
            If topDef?.Occurrences Is Nothing Then Return

            Dim qtyMap As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            CountOccurrences(topDef.Occurrences, qtyMap)
            WalkOccurrences(topDef.Occurrences, 1, "", qtyMap, m_sourceRows)

            ApplyFilters()
            CollectPropertyNames(asmDoc)

            BuildGridColumns()
            ApplySortAndFilter()
            AutoFitGridColumns(m_rows)
            RefreshPropertyGrid()
            UpdateStatusCount()
            LoadThumbnailsAsync()
        Catch ex As Exception
            LogError("RefreshAllBom", ex)
            MessageBox.Show("读取装配体失败：" & ex.Message, "BOM工具",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            m_busy = False
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    Private Shared Function GetActiveAssembly() As AssemblyDocument
        If ThisApplication Is Nothing OrElse ThisApplication.ActiveEditDocument Is Nothing Then
            MessageBox.Show("请先打开一个装配体（.iam）文档。", "BOM工具",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If
        If Not TypeOf ThisApplication.ActiveEditDocument Is AssemblyDocument Then
            MessageBox.Show("BOM工具需要在装配体（.iam）环境中运行。", "BOM工具",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If
        Return CType(ThisApplication.ActiveEditDocument, AssemblyDocument)
    End Function

    Private Sub CountOccurrences(occs As ComponentOccurrences,
                                 qtyMap As Dictionary(Of String, Integer))
        If occs Is Nothing Then Return
        For Each occ As ComponentOccurrence In occs
            Try
                If occ.Suppressed Then Continue For
                Dim fp As String = GetOccurrencePath(occ)
                If Not String.IsNullOrEmpty(fp) Then
                    If qtyMap.ContainsKey(fp) Then qtyMap(fp) += 1 Else qtyMap.Add(fp, 1)
                End If
                If occ.DefinitionDocumentType = kAssemblyDocumentObject Then
                    CountOccurrences(occ.SubOccurrences, qtyMap)
                End If
            Catch ex As Exception
                LogDebug("CountOccurrences", ex)
            End Try
        Next
    End Sub

    Private Sub WalkOccurrences(occs As ComponentOccurrences, level As Integer, parentNo As String,
                                qtyMap As Dictionary(Of String, Integer), rows As List(Of BomItem))
        If occs Is Nothing Then Return
        Dim n As Integer = 0
        For Each occ As ComponentOccurrence In occs
            Try
                If occ.Suppressed Then Continue For
                n += 1
                Dim no As String = If(String.IsNullOrEmpty(parentNo), n.ToString(),
                                      parentNo & "." & n.ToString())
                Dim item As BomItem = BuildItem(occ, qtyMap)
                If item IsNot Nothing Then
                    item.Level = level
                    item.LevelNo = no
                    rows.Add(item)
                End If
                If occ.DefinitionDocumentType = kAssemblyDocumentObject AndAlso
                   occ.SubOccurrences IsNot Nothing Then
                    WalkOccurrences(occ.SubOccurrences, level + 1, no, qtyMap, rows)
                End If
            Catch ex As Exception
                LogDebug("WalkOccurrences", ex)
            End Try
        Next
    End Sub

    Private Shared Function BuildItem(occ As ComponentOccurrence,
                                      qtyMap As Dictionary(Of String, Integer)) As BomItem
        Dim item As New BomItem()
        Dim doc As Document = Nothing
        Try : doc = occ.Definition.Document : Catch ex As Exception : LogDebug("BuildItem/Document", ex) : End Try

        If doc Is Nothing Then
            item.FileName = occ.Name
            item.PartType = "零件"
            Return item
        End If

        Try
            item.FilePath = If(String.IsNullOrEmpty(doc.FullFileName), doc.FullDisplayName, doc.FullFileName)
        Catch ex As Exception
            LogDebug("BuildItem/FullFileName", ex)
        End Try
        If Not String.IsNullOrEmpty(item.FilePath) Then
            item.FileName = System.IO.Path.GetFileNameWithoutExtension(item.FilePath)
        End If

        Try : item.IsContentCenter = occ.IsContentCenter : Catch : End Try
        item.PartType = GetPartType(doc, item.IsContentCenter)
        If qtyMap.ContainsKey(item.FilePath) Then item.Qty = qtyMap(item.FilePath) Else item.Qty = 1

        item.BomStruct = BomStructText(occ)
        item.HasDrawing = If(GetDrawingFiles(item.FilePath).Count > 0, "有", "无")
        item.StockNumber = ReadProp(doc, "Stock Number")
        item.PartNumber = ReadProp(doc, "Part Number")
        item.Material = ReadProp(doc, "Material")
        item.Description = ReadProp(doc, "Description")
        ReadAllProps(doc, item.Props)
        Return item
    End Function

    Private Shared Function GetOccurrencePath(occ As ComponentOccurrence) As String
        Try
            Dim d As Document = occ.Definition.Document
            Return If(String.IsNullOrEmpty(d.FullFileName), d.FullDisplayName, d.FullFileName)
        Catch : End Try
        Return ""
    End Function

    #End Region

    #Region "Inventor 互操作"

    Private Shared Function GetPartType(doc As Document, isCC As Boolean) As String
        If doc Is Nothing Then Return "零件"
        Try
            If doc.DocumentType = kPartDocumentObject Then
                Dim cd As ComponentDefinition = CType(doc, PartDocument).ComponentDefinition
                If TypeOf cd Is WeldmentComponentDefinition Then Return "焊件"
                If TypeOf cd Is SheetMetalComponentDefinition Then Return "钣金件"
                Return If(isCC, "标准件", "零件")
            ElseIf doc.DocumentType = kAssemblyDocumentObject Then
                Dim cd As ComponentDefinition = CType(doc, AssemblyDocument).ComponentDefinition
                If TypeOf cd Is WeldmentComponentDefinition Then Return "焊件"
                Return If(isCC, "标准件", "部件")
            End If
        Catch ex As Exception
            LogDebug("GetPartType", ex)
        End Try
        Return "零件"
    End Function

    Private Shared Function BomStructText(occ As ComponentOccurrence) As String
        Try
            Select Case CInt(occ.BOMStructure)
                Case BOM_PURCHASED : Return "外购"
                Case BOM_INSEPARABLE : Return "不可拆分"
                Case BOM_PHANTOM : Return "虚拟件"
                Case BOM_REFERENCE : Return "参考件"
                Case Else : Return "普通"
            End Select
        Catch : End Try
        Return "普通"
    End Function

    Private Shared Function ReadProp(doc As Document, propName As String) As String
        If doc Is Nothing OrElse String.IsNullOrEmpty(propName) Then Return ""
        Try
            Dim value As Object = Nothing
            For Each guid As String In New String() {GUID_DESIGN_TRACKING, GUID_USER_DEFINED}
                Try
                    value = doc.PropertySets.Item(guid).Item(propName).Value
                    If value IsNot Nothing Then Return SafeText(value)
                Catch : End Try
            Next
        Catch ex As Exception
            LogDebug("ReadProp/" & propName, ex)
        End Try
        Return ""
    End Function

    Private Shared Sub ReadAllProps(doc As Document, props As Dictionary(Of String, String))
        If doc Is Nothing OrElse props Is Nothing Then Return
        Try
            For Each name As String In EnumeratePropertyNames(doc)
                If Not props.ContainsKey(name) Then
                    props.Add(name, SafeText(TryGetPropertyValue(doc, name)))
                End If
            Next
        Catch ex As Exception
            LogDebug("ReadAllProps", ex)
        End Try
    End Sub

    Private Shared Function TryGetPropertyValue(doc As Document, propName As String) As Object
        For Each guid As String In New String() {GUID_DESIGN_TRACKING, GUID_USER_DEFINED}
            Try
                Dim value As Object = doc.PropertySets.Item(guid).Item(propName).Value
                If value IsNot Nothing Then Return value
            Catch : End Try
        Next
        Return Nothing
    End Function

    Private Shared Iterator Function EnumeratePropertyNames(doc As Document) As IEnumerable(Of String)
        If doc Is Nothing Then Return
        For Each guid As String In New String() {GUID_DESIGN_TRACKING, GUID_USER_DEFINED}
            Dim setObj As PropertySet = Nothing
            Try : setObj = doc.PropertySets.Item(guid) : Catch : Continue For : End Try
            If setObj Is Nothing Then Continue For
            For Each p As [Property] In setObj
                Yield p.Name
            Next
        Next
    End Function

    Private Sub CollectPropertyNames(asmDoc As AssemblyDocument)
        m_allPropNames.Clear()
        For Each name As String In EnumeratePropertyNames(asmDoc)
            If Not m_allPropNames.Contains(name) Then m_allPropNames.Add(name)
        Next
        For Each item As BomItem In m_rows
            For Each name As String In item.Props.Keys
                If Not m_allPropNames.Contains(name) Then m_allPropNames.Add(name)
            Next
        Next
        m_allPropNames.Sort(Function(a, b) String.Compare(a, b, StringComparison.OrdinalIgnoreCase))

        CmBoxPropertyList.Items.Clear()
        For Each name As String In m_allPropNames
            CmBoxPropertyList.Items.Add(name)
        Next
    End Sub

    Private Shared Function SafeText(value As Object) As String
        If value Is Nothing Then Return ""
        Try : Return Convert.ToString(value).Trim() : Catch : Return "" : End Try
    End Function

    #End Region

    #Region "工程图文件"

    Private Shared Function GetDrawingFiles(partPath As String) As List(Of String)
        Dim result As New List(Of String)()
        Try
            If String.IsNullOrEmpty(partPath) Then Return result
            Dim dir As String = System.IO.Path.GetDirectoryName(partPath)
            Dim baseName As String = System.IO.Path.GetFileNameWithoutExtension(partPath)
            If String.IsNullOrEmpty(dir) OrElse String.IsNullOrEmpty(baseName) Then Return result

            For Each ext As String In New String() {".idw", ".dwg"}
                Dim drawingPath As String = System.IO.Path.Combine(dir, baseName & ext)
                If System.IO.File.Exists(drawingPath) Then result.Add(drawingPath)
            Next
        Catch ex As Exception
            LogDebug("GetDrawingFiles", ex)
        End Try
        Return result
    End Function

    #End Region

    #Region "筛选（顶部快速筛选）"

    ''' <summary>从原始数据源重算显示行（筛选 + 零件代号合并）</summary>
    Private Sub ApplyFilters()
        m_rows.Clear()
        m_rows.AddRange(FilterRows(m_sourceRows))
    End Sub

    ''' <summary>合并键：零件代号优先，代号为空时用文件路径</summary>
    Private Shared Function GetMergeKey(item As BomItem) As String
        Dim pno As String = If(item.PartNumber, "").Trim()
        If Not String.IsNullOrEmpty(pno) Then Return pno
        Return If(item.FilePath, "").Trim()
    End Function

    Private Function FilterRows(source As IEnumerable(Of BomItem)) As List(Of BomItem)
        Dim result As New List(Of BomItem)()
        If Not tsmiMergePno.Checked Then
            For Each item As BomItem In source
                If ShouldExclude(item) Then Continue For
                result.Add(item)
            Next
            Return result
        End If

        ' 合并模式：相同零件代号（空则文件路径）合并为一行，数量累加，其余列取第一行值。
        ' 用新对象承载合并结果，避免修改 m_sourceRows，保证取消勾选后能还原逐行显示。
        Dim groups As New Dictionary(Of String, BomItem)(StringComparer.OrdinalIgnoreCase)
        For Each item As BomItem In source
            If ShouldExclude(item) Then Continue For
            Dim key As String = GetMergeKey(item)
            If String.IsNullOrEmpty(key) Then
                result.Add(item)
                Continue For
            End If

            Dim first As BomItem = Nothing
            If groups.TryGetValue(key, first) Then
                first.Qty += item.Qty
            Else
                first = CloneBomItem(item)
                groups.Add(key, first)
                result.Add(first)
            End If
        Next
        Return result
    End Function

    ''' <summary>浅复制一行，用于合并结果的承载对象（不改动原始数据）</summary>
    Private Shared Function CloneBomItem(src As BomItem) As BomItem
        Dim copy As New BomItem() With {
            .LevelNo = src.LevelNo, .Level = src.Level, .PartType = src.PartType,
            .FilePath = src.FilePath, .FileName = src.FileName,
            .StockNumber = src.StockNumber, .PartNumber = src.PartNumber,
            .Material = src.Material, .Description = src.Description,
            .Qty = src.Qty, .BomStruct = src.BomStruct, .HasDrawing = src.HasDrawing,
            .Thumbnail = src.Thumbnail, .IsContentCenter = src.IsContentCenter
        }
        For Each kv As KeyValuePair(Of String, String) In src.Props
            copy.Props(kv.Key) = kv.Value
        Next
        Return copy
    End Function

    Private Function ShouldExclude(item As BomItem) As Boolean
        If tsmiStd.Checked AndAlso item.IsContentCenter Then Return True
        If tsmiRef.Checked AndAlso
           (item.PartType = "标准件" OrElse item.BomStruct = "参考件" OrElse
            item.BomStruct = "虚拟件") Then Return True
        If tsmiOnlyPart.Checked AndAlso item.PartType <> "零件" Then Return True
        If tsmiOnlyAssem.Checked AndAlso item.PartType <> "部件" Then Return True
        If tsmiOnlySheet.Checked AndAlso item.PartType <> "钣金件" Then Return True
        If tsmiOnlyWeld.Checked AndAlso item.PartType <> "焊件" Then Return True
        Return False
    End Function

    #End Region

    #Region "缩略图"

    Private Sub LoadThumbnailsAsync()
        If m_busy Then Return
        Dim snapshot As New List(Of BomItem)(m_rows)
        Dim th As New Thread(Sub() ThumbWorker(snapshot))
        th.IsBackground = True
        th.Start()
    End Sub

    Private Sub ThumbWorker(rows As IEnumerable(Of BomItem))
        For Each item As BomItem In rows
            Try
                If String.IsNullOrEmpty(item.FilePath) OrElse
                   Not System.IO.File.Exists(item.FilePath) Then Continue For
                Dim img As System.Drawing.Image = GetFileThumbnail(item.FilePath, THUMBNAIL_PIXELS)
                If img Is Nothing Then Continue For
                item.Thumbnail = img
                UpdateThumbCell(item, img)
            Catch ex As Exception
                LogDebug("ThumbWorker", ex)
            End Try
        Next
    End Sub

    Private Sub UpdateThumbCell(item As BomItem, img As System.Drawing.Image)
        Try
            If DGViewBomList.IsHandleCreated AndAlso DGViewBomList.InvokeRequired Then
                DGViewBomList.BeginInvoke(
                    New Action(Of BomItem, System.Drawing.Image)(AddressOf UpdateThumbCell), item, img)
                Return
            End If
            For Each dr As DataGridViewRow In DGViewBomList.Rows
                If ReferenceEquals(dr.Tag, item) Then
                    If DGViewBomList.Columns.Contains(K_THUMB) Then dr.Cells(K_THUMB).Value = img
                    Exit For
                End If
            Next
        Catch ex As Exception
            LogDebug("UpdateThumbCell", ex)
        End Try
    End Sub

    Private Shared Function GetFileThumbnail(filePath As String, size As Integer) As System.Drawing.Image
        Dim factory As IFileThumb = Nothing
        Dim hbm As IntPtr = IntPtr.Zero
        Try
            Dim riid As New Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b")
            If SHCreateItemFromParsingName(filePath, IntPtr.Zero, riid, factory) <> 0 Then Return Nothing
            If factory Is Nothing Then Return Nothing
            If factory.GetImage(New System.Drawing.Size(size, size), 1UI, hbm) <> 0 Then Return Nothing
            If hbm = IntPtr.Zero Then Return Nothing

            Using src As System.Drawing.Bitmap = System.Drawing.Bitmap.FromHbitmap(hbm)
                Return New System.Drawing.Bitmap(src)
            End Using
        Catch ex As Exception
            LogDebug("GetFileThumbnail", ex)
            Return Nothing
        Finally
            If hbm <> IntPtr.Zero Then DeleteObject(hbm)
            If factory IsNot Nothing Then Marshal.ReleaseComObject(factory)
        End Try
    End Function

    <ComImport()>
    <Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b")>
    <InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Private Interface IFileThumb
        Function GetImage(<[In]()> size As System.Drawing.Size,
                          <[In]()> flags As UInteger,
                          <Out()> ByRef phbm As IntPtr) As Integer
    End Interface

    <DllImport("shell32.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function SHCreateItemFromParsingName(
        <[In]()> pszPath As String, pbc As IntPtr,
        <[In]()> ByRef riid As Guid,
        <Out(), MarshalAs(UnmanagedType.Interface)> ByRef ppv As IFileThumb) As Integer
    End Function

    <DllImport("gdi32.dll")>
    Private Shared Function DeleteObject(<[In]()> hObject As IntPtr) As Boolean
    End Function

    #End Region

    #Region "列管理"

    Private Sub BtnAddPropety_Click(sender As Object, e As EventArgs) Handles BtnAddPropety.Click
        Dim propName As String = CmBoxPropertyList.Text.Trim()
        If String.IsNullOrEmpty(propName) Then
            ShowInfo("请先从下拉列表选择要显示的属性。", "列管理")
            Return
        End If
        If m_cols.Any(Function(c) c.PropName = propName) Then
            ShowInfo("该属性列已存在。", "列管理")
            Return
        End If

        m_cols.Add(New ColDef(K_PROP_PREFIX & Guid.NewGuid().ToString("N"), propName, 130, propName))
        BuildGridColumns()
        ApplySortAndFilter()
        RefreshPropertyGrid()
    End Sub

    Private Sub RefreshPropertyGrid()
        DGViewPropertyList.Rows.Clear()
        For Each c As ColDef In m_cols
            If String.IsNullOrEmpty(c.PropName) Then Continue For
            Dim i As Integer = DGViewPropertyList.Rows.Add()
            DGViewPropertyList.Rows(i).Cells(0).Value = c.PropName
            DGViewPropertyList.Rows(i).Cells(1).Value = "移除"
        Next
    End Sub

    Private Sub DGViewPropertyList_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGViewPropertyList.CellContentClick
        If e.RowIndex < 0 OrElse e.ColumnIndex <> 1 Then Return
        Dim propName As String = Convert.ToString(DGViewPropertyList.Rows(e.RowIndex).Cells(0).Value)
        For i As Integer = m_cols.Count - 1 To 0 Step -1
            If m_cols(i).PropName = propName Then
                m_cols.RemoveAt(i)
                Exit For
            End If
        Next
        RefreshGridAfterColumnChange()
    End Sub

    Private Sub BtnUp_Click(sender As Object, e As EventArgs) Handles BtnUp.Click
        MovePropCol(-1)
    End Sub

    Private Sub BtnDown_Click(sender As Object, e As EventArgs) Handles BtnDown.Click
        MovePropCol(1)
    End Sub

    Private Sub MovePropCol(delta As Integer)
        If DGViewPropertyList.CurrentRow Is Nothing Then Return
        Dim propName As String = Convert.ToString(DGViewPropertyList.CurrentRow.Cells(0).Value)
        For i As Integer = 0 To m_cols.Count - 1
            If m_cols(i).PropName <> propName Then Continue For
            Dim j As Integer = i + delta
            If j >= 0 AndAlso j < m_cols.Count AndAlso
               Not String.IsNullOrEmpty(m_cols(j).PropName) Then
                Dim tmp As ColDef = m_cols(i)
                m_cols(i) = m_cols(j)
                m_cols(j) = tmp
                RefreshGridAfterColumnChange()
            End If
            Exit For
        Next
    End Sub

    Private Sub RefreshGridAfterColumnChange()
        BuildGridColumns()
        ApplySortAndFilter()
        RefreshPropertyGrid()
    End Sub

    #End Region

    #Region "导出到格式转换"

    Private Sub Out2ForConbtn_Click(sender As Object, e As EventArgs) Handles Out2ForConbtn.Click
        Try
            Dim paths As List(Of String) = CollectExportPaths()
            If paths.Count = 0 Then
                ShowInfo("当前表格没有可输出的文件。", "输出到格式转换")
                Return
            End If
            Dim added As Integer = FormFormatConversion.AppendFilesFromBom(paths)
            Label3.Text = "  已输出 " & added.ToString() & " 个文件到格式转换"
            ShowInfo("已输出 " & added.ToString() &
                     " 个文件到格式转换（工程图/零部件已自动勾选）。", "输出到格式转换")
        Catch ex As Exception
            LogError("Out2ForConbtn_Click", ex)
            MessageBox.Show("输出到格式转换失败：" & ex.Message, "输出到格式转换",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' 收集当前表格中“显示”的所有行对应的零部件完整路径及同名工程图完整路径。
    ''' 直接遍历 DataGridView 的可见行（Tag 为 BomItem），确保列筛选/排序后的结果一致，
    ''' 不再把被筛选隐藏的项（m_rows 中仍存在）输出。
    ''' </summary>
    Private Function CollectExportPaths() As List(Of String)
        Dim paths As New List(Of String)()
        For Each dr As DataGridViewRow In DGViewBomList.Rows
            If dr.IsNewRow Then Continue For
            Dim item As BomItem = TryCast(dr.Tag, BomItem)
            If item Is Nothing OrElse String.IsNullOrEmpty(item.FilePath) Then Continue For
            AddDistinct(paths, item.FilePath)
            For Each drawing As String In GetDrawingFiles(item.FilePath)
                AddDistinct(paths, drawing)
            Next
        Next
        Return paths
    End Function

    Private Shared Sub AddDistinct(list As List(Of String), value As String)
        If Not list.Contains(value) Then list.Add(value)
    End Sub

    #End Region

    #Region "Excel 导出"

    ''' <summary>把当前表格（含筛选/排序结果）按列顺序原样导出到 Excel</summary>
    Private Sub ExportGridToExcel()
        Try
            If DGViewBomList.Rows.Count = 0 Then
                ShowInfo("当前表格没有可导出的数据。", "Excel导出")
                Return
            End If

            Dim dlg As New SaveFileDialog With {
                .Filter = "Excel 工作簿 (*.xlsx)|*.xlsx|Excel 97-2003 (*.xls)|*.xls",
                .FileName = "BOM_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".xlsx",
                .Title = "导出 BOM 表格"
            }
            If dlg.ShowDialog() <> DialogResult.OK Then Return

            Dim xlApp As Excel.Application = Nothing
            Dim xlBook As Excel.Workbook = Nothing
            Dim xlSheet As Excel.Worksheet = Nothing
            Try
                xlApp = New Excel.Application With {.Visible = False, .DisplayAlerts = False}
                xlBook = xlApp.Workbooks.Add()
                xlSheet = CType(xlBook.Worksheets(1), Excel.Worksheet)
                xlSheet.Name = "BOM"

                ' 表头：与 DGViewBomList 列顺序/文字一致
                For c As Integer = 0 To DGViewBomList.Columns.Count - 1
                    xlSheet.Cells(1, c + 1).Value = DGViewBomList.Columns(c).HeaderText
                Next

                ' 数据行：与当前可见表格逐格一致（缩略图列写入图片占位）
                For r As Integer = 0 To DGViewBomList.Rows.Count - 1
                    For c As Integer = 0 To DGViewBomList.Columns.Count - 1
                        Dim cell As DataGridViewCell = DGViewBomList.Rows(r).Cells(c)
                        Dim colName As String = DGViewBomList.Columns(c).Name
                        If colName = K_THUMB AndAlso TryCast(cell.Value, System.Drawing.Image) IsNot Nothing Then
                            xlSheet.Cells(r + 2, c + 1).Value = "有"
                        Else
                            xlSheet.Cells(r + 2, c + 1).Value = SafeText(cell.Value)
                        End If
                    Next
                Next

                ' 表头样式与列宽
                Dim headerRange As Excel.Range = xlSheet.Range(
                    xlSheet.Cells(1, 1), xlSheet.Cells(1, DGViewBomList.Columns.Count))
                headerRange.Font.Bold = True
                headerRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(
                    System.Drawing.Color.FromArgb(HEADER_BACK_COLOR))
                headerRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                headerRange.EntireColumn.AutoFit()

                xlSheet.Activate()
                xlApp.ActiveWindow.FreezePanes = False
                xlSheet.Range("A2").Select()
                xlApp.ActiveWindow.FreezePanes = True

                xlBook.SaveAs(dlg.FileName)
                Marshal.ReleaseComObject(headerRange)
                headerRange = Nothing
                xlBook.Close(False)
                xlApp.Quit()
                ShowInfo("已导出 " & DGViewBomList.Rows.Count.ToString() & " 行到：" & dlg.FileName, "Excel导出")
            Finally
                ReleaseExcelCom(xlSheet, xlBook, xlApp)
            End Try
        Catch ex As Exception
            LogError("ExportGridToExcel", ex)
            MessageBox.Show("Excel导出失败：" & ex.Message, "Excel导出",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Shared Sub ReleaseExcelCom(sheet As Microsoft.Office.Interop.Excel.Worksheet,
                                       book As Microsoft.Office.Interop.Excel.Workbook,
                                       app As Microsoft.Office.Interop.Excel.Application)
        If sheet IsNot Nothing Then Marshal.ReleaseComObject(sheet)
        If book IsNot Nothing Then Marshal.ReleaseComObject(book)
        If app IsNot Nothing Then
            app.Quit()
            Marshal.ReleaseComObject(app)
        End If
    End Sub

    #End Region

    #Region "辅助方法"

    Private Sub UpdateStatusCount(Optional suffix As String = "")
        Label3.Text = "  共 " & m_rows.Count.ToString() & " 个零部件" & suffix
    End Sub

    Private Shared Sub ShowInfo(message As String, title As String)
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Shared Sub LogDebug(location As String, ex As Exception)
        System.Diagnostics.Debug.WriteLine("FormBomTool." & location & ": " & ex.Message)
    End Sub

    Private Shared Sub LogError(location As String, ex As Exception)
        System.Diagnostics.Debug.WriteLine("FormBomTool." & location & " ERROR: " & ex.ToString())
    End Sub

    #End Region

End Class
