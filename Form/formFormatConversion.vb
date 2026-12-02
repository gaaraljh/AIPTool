Imports Inventor
Imports Microsoft
Imports Microsoft.VisualBasic
'Imports Microsoft.VisualBasic.Compatibility
Imports stdole
Imports System
Imports System.Collections.ObjectModel
Imports System.IO
Imports System.Windows.Forms
Imports Inventor.DocumentTypeEnum
Imports System.Collections.Generic

Public Class FormFormatConversion
    Dim boolRun As Boolean = True
    Dim intConverted As Integer = 0   '已转换完成数（用于 TLS剩余数量 显示）

    ' 自定义排除项：用户输入的关键字（路径/文件名含该关键字即排除，多个用 | 分隔）
    Private m_str自定义排除关键字 As String = ""

    Public Sub New()
        InitializeComponent()
        AddHandler tsmi排除标准件.CheckedChanged, AddressOf On排除项菜单状态变化
        AddHandler tsmi排除库文件.CheckedChanged, AddressOf On排除项菜单状态变化
        AddHandler tsmi排除结构件.CheckedChanged, AddressOf On排除项菜单状态变化
        AddHandler tsmi排除自定义.Click, AddressOf On自定义排除项点击
    End Sub

    ''' <summary>
    ''' 供 BOM 工具调用：打开（或激活）格式转换窗体，并把指定的文件路径加入文件列表。
    ''' </summary>
    Public Shared Function AppendFilesFromBom(ByVal filePaths As IEnumerable(Of String)) As Integer
        If filePaths Is Nothing Then Return 0
        Dim paths As New List(Of String)()
        For Each p As String In filePaths
            If Not String.IsNullOrEmpty(p) AndAlso System.IO.File.Exists(p) AndAlso Not paths.Contains(p) Then paths.Add(p)
        Next
        If paths.Count = 0 Then Return 0

        FormManager.ShowForm(Of FormFormatConversion)()
        For Each f As Form In System.Windows.Forms.Application.OpenForms
            If TypeOf f Is FormFormatConversion Then
                Dim target As FormFormatConversion = CType(f, FormFormatConversion)

                ' 自动勾选“工程图”和“零部件”，并同步两个按钮的可用性
                target.工程图ToolStripButton.Checked = True
                target.零部件ToolStripButton.Checked = True
                target.工程图ToolStripButton_Click(target.工程图ToolStripButton, EventArgs.Empty)
                target.零部件ToolStripButton_Click(target.零部件ToolStripButton, EventArgs.Empty)

                ' 直接逐项加入，不再经过 AddFilesInListView 的排除项/扩展名过滤
                target.Lvw文件列表.BeginUpdate()
                Dim added As Integer = 0
                For Each p As String In paths
                    Dim exists As Boolean = False
                    For Each li As ListViewItem In target.Lvw文件列表.Items
                        If String.Equals(li.Text, p, StringComparison.OrdinalIgnoreCase) Then
                            exists = True
                            Exit For
                        End If
                    Next
                    If Not exists Then
                        target.Lvw文件列表.Items.Add(p)
                        added += 1
                    End If
                Next
                target.Lvw文件列表.EndUpdate()
                target.Lvw文件列表.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize)
                target.Update剩余数量()
                Return added
            End If
        Next
        Return 0
    End Function

    ''' <summary>点击"排除项"按钮：弹出下拉勾选菜单</summary>
    Private Sub 添加排除项ToolStripButton3_Click(sender As Object, e As EventArgs) Handles 添加排除项ToolStripButton3.Click
        If Not 添加排除项ToolStripButton3.Enabled Then Exit Sub
        ctx排除项.Show(System.Windows.Forms.Cursor.Position)
    End Sub

    ''' <summary>三个可勾选菜单项状态同步到原按钮，保持既有排除逻辑不变</summary>
    Private Sub On排除项菜单状态变化(sender As Object, e As EventArgs)
        排除标准件ToolStripButton2.Checked = tsmi排除标准件.Checked
        排除库文件ToolStripButton2.Checked = tsmi排除库文件.Checked
        排除结构件ToolStripButton.Checked = tsmi排除结构件.Checked
        更新排除项按钮文字()
    End Sub

    ''' <summary>自定义排除项：弹出输入框收集关键字，确认后用于路径过滤</summary>
    Private Sub On自定义排除项点击(sender As Object, e As EventArgs)
        Dim input As String = InputBox("请输入要排除的路径关键字（多个关键字用 | 分隔，留空则取消自定义排除）：",
                                       "自定义排除项", m_str自定义排除关键字)
        m_str自定义排除关键字 = input.Trim()
        tsmi排除自定义.Checked = (m_str自定义排除关键字 <> "")
        更新排除项按钮文字()
    End Sub

    Private Sub 更新排除项按钮文字()
        Dim n As Integer = 0
        If tsmi排除标准件.Checked Then n += 1
        If tsmi排除库文件.Checked Then n += 1
        If tsmi排除结构件.Checked Then n += 1
        If tsmi排除自定义.Checked Then n += 1
        添加排除项ToolStripButton3.Text = If(n > 0, "排除项 (" & n & ")", "排除项")
    End Sub

    ''' <summary>判断路径是否命中自定义排除关键字</summary>
    Private Function IsCustomExcluded(strFullName As String) As Boolean
        If String.IsNullOrEmpty(m_str自定义排除关键字) Then Return False
        For Each kw As String In m_str自定义排除关键字.Split("|"c)
            Dim k As String = kw.Trim()
            If k <> "" AndAlso InStr(strFullName, k, CompareMethod.Text) > 0 Then Return True
        Next
        Return False
    End Function

    ''' <summary>
    ''' 更新“TLS剩余数量”标签：格式为 剩余值/总数（如 7/8）。
    ''' 总数取文件列表项数，剩余值 = 总数 - 已转换完成数。
    ''' </summary>
    Private Sub Update剩余数量()
        Dim intTotal As Integer = Lvw文件列表.Items.Count
        Dim intDone As Integer = Math.Min(intConverted, intTotal)
        TLS剩余数量.Text = (intTotal - intDone).ToString() & "/" & intTotal.ToString()
    End Sub

    ''' <summary>
    ''' 加载文件列表到Listview
    ''' </summary>
    ''' <param name="oListView">listview 控件</param>
    ''' <param name="oFileList">文件列表</param>
    ''' <param name="IsContainIdw">是否添加工程图</param>
    ''' <param name="IsContainIpt">是否添加零部件</param>
    ''' <remarks></remarks>
    Private Sub AddFilesInListView(ByVal oListView As ListView, ByVal oFileList As List(Of String),
                                      ByVal IsContainIdw As Boolean, ByVal IsContaindwg As Boolean, ByVal IsContainIpt As Boolean)
        Dim strExtension As String

        For Each strInventorDocumentFullFileName As String In oFileList
            If IsItemInListView(oListView, strInventorDocumentFullFileName) = True Then
                Continue For
            End If

            If Strings.InStr(strInventorDocumentFullFileName, "OldVersions") <> 0 Then
                Continue For
            End If

            If IsFileExists(strInventorDocumentFullFileName) = False Then   '跳过不存在的文件
                Continue For
            End If

            '排除标准件：Content Center Files + 设计加速器 + Tube and Pipe
            If 排除标准件ToolStripButton2.Checked = True AndAlso
               ((ContentCenterFiles <> "" AndAlso InStr(strInventorDocumentFullFileName, ContentCenterFiles) > 0) OrElse
                InStr(strInventorDocumentFullFileName, "设计加速器") > 0 OrElse
                LCase(strInventorDocumentFullFileName).Contains("design accelerator") OrElse
                LCase(strInventorDocumentFullFileName).Contains("tube and pipe")) Then
                Continue For
            End If

            '排除库文件：路径含“外购件库”“库文件”“零件库”关键字
            If 排除库文件ToolStripButton2.Checked = True AndAlso
               (InStr(strInventorDocumentFullFileName, "外购件库") > 0 OrElse
                InStr(strInventorDocumentFullFileName, "库文件") > 0 OrElse
                InStr(strInventorDocumentFullFileName, "零件库") > 0) Then
                Continue For
            End If

            '自定义排除项
            If IsCustomExcluded(strInventorDocumentFullFileName) Then Continue For

            strExtension = GetFileExtensionLCase(strInventorDocumentFullFileName)

            Select Case strExtension
                Case IPT, IAM
                    If IsContainIpt = True Then
                        oListView.Items.Add(strInventorDocumentFullFileName)
                    End If
                Case IDW
                    If IsContainIdw = True Then
                        oListView.Items.Add(strInventorDocumentFullFileName)
                    End If
                Case DWG
                    If IsContaindwg = True Then
                        oListView.Items.Add(strInventorDocumentFullFileName)
                    End If
            End Select

        Next

    End Sub

    '添加文件
    Private Sub 添加文件ToolStripButton_Click(sender As Object, e As EventArgs) Handles 添加文件ToolStripButton.Click

        Dim strFilter As String = "Autodesk Inventor文件(*.idw;*.dwg;*.iam;*.ipt)|*.idw;*.dwg;*.iam;*.ipt"


        If 零部件ToolStripButton.Checked = True And 工程图ToolStripButton.Checked = True Then
            strFilter = "Autodesk Inventor文件(*.idw;*.dwg;*.iam;*.ipt)|*.idw;*.dwg;*.iam;*.ipt" '添加过滤文件
        ElseIf 零部件ToolStripButton.Checked = True Then
            strFilter = "Autodesk Inventor 零部件(*.iam;*.ipt)|*.iam;*.ipt|Autodesk Inventor 零件(*.ipt)|*.ipt|Autodesk Inventor 部件(*.iam)|*.iam"
        ElseIf 工程图ToolStripButton.Checked = True Then
            strFilter = "Autodesk Inventor 工程图(*.idw;*.dwg)|*.idw;*.dwg" '添加过滤文件
        End If

        Dim strFile = IO.Path.Combine(ThisApplication.FileLocations.Workspace, "选择文件")
        Dim oFileList As List(Of String)
        oFileList = OpenFileDialog(strFilter, True, strFile）

        If oFileList Is Nothing Then
            Exit Sub
        End If

        AddFilesInListView(Lvw文件列表, oFileList, 工程图ToolStripButton.Checked, 工程图ToolStripButton.Checked, 零部件ToolStripButton.Checked)

        intConverted = 0
        Update剩余数量()
    End Sub

    '添加文件夹
    Private Sub 添加文件夹ToolStripButton_Click(sender As Object, e As EventArgs) Handles 添加文件夹ToolStripButton.Click
        Dim strFile = IO.Path.Combine(ThisApplication.FileLocations.Workspace, "选择一个文件确定文件夹")
        Dim strDestinationFolder As String = OpenFolderDialog(strFile)

        If strDestinationFolder Is Nothing Then
            Exit Sub
        End If

        Dim strExtension As String
        Dim strdwgExtension As String
        Dim oFileList As List(Of String)

        If 零部件ToolStripButton.Checked = True Then
            strExtension = IPT
            oFileList = GetAllFilesByExtension(strDestinationFolder, strExtension)

            AddFilesInListView(Lvw文件列表, oFileList, 工程图ToolStripButton.Checked, 工程图ToolStripButton.Checked, 零部件ToolStripButton.Checked)

            strExtension = IAM
            oFileList = GetAllFilesByExtension(strDestinationFolder, strExtension)

            AddFilesInListView(Lvw文件列表, oFileList, 工程图ToolStripButton.Checked, 工程图ToolStripButton.Checked, 零部件ToolStripButton.Checked)

        End If

        If 工程图ToolStripButton.Checked = True Then
            strExtension = IDW
            oFileList = GetAllFilesByExtension(strDestinationFolder, strExtension)

            AddFilesInListView(Lvw文件列表, oFileList, 工程图ToolStripButton.Checked, 工程图ToolStripButton.Checked, 零部件ToolStripButton.Checked)

        End If
        If 工程图ToolStripButton.Checked = True Then
            strdwgExtension = DWG
            oFileList = GetAllFilesByExtension(strDestinationFolder, strdwgExtension)

            AddFilesInListView(Lvw文件列表, oFileList, 工程图ToolStripButton.Checked, 工程图ToolStripButton.Checked, 零部件ToolStripButton.Checked)

        End If

        intConverted = 0
        Update剩余数量()
    End Sub

    '选择文件夹
    Private Sub 浏览ToolStripButton_Click(sender As Object, e As EventArgs) Handles 浏览ToolStripButton.Click
        'Dim strFile = IO.Path.Combine(ThisApplication.FileLocations.Workspace, "选择一个文件确定文件夹")
        'Dim strDestinationFolder As String = OpenFolderDialog(strFile)

        'If strDestinationFolder Is Nothing Then
        '    Exit Sub
        'End If
        Dim folderBrowserDialog As New FolderBrowserDialog（）

        folderBrowserDialog.RootFolder = System.Environment.SpecialFolder.MyComputer
        folderBrowserDialog.Description = "请选择一个文件夹"

        If folderBrowserDialog.ShowDialog() = DialogResult.OK Then
            ' 获取用户选择的文件夹路径
            Dim selectedFolderPath As String = folderBrowserDialog.SelectedPath
            指定文件夹ToolStripTextBox.Text = selectedFolderPath

        End If


        '指定文件夹ToolStripTextBox.Text = strDestinationFolder
    End Sub

    Private Sub FrmSaveAs_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.Icon = My.Resources.GLTool48

        Dim toolTip As New ToolTip With {
            .AutoPopDelay = 0,
            .InitialDelay = 0,
            .ReshowDelay = 500
        }

        工程图ToolStripButton.Image = My.Resources.工程图16.ToBitmap
        零部件ToolStripButton.Image = My.Resources.部件16.ToBitmap
        移出文件ToolStripButton.Image = My.Resources.移出文件16.ToBitmap
        清空列表ToolStripButton.Image = My.Resources.清空列表16.ToBitmap
        静默转换ToolStripButton.Image = My.Resources.静默16.ToBitmap
        替换ToolStripButton.Image = My.Resources.左右交换16.ToBitmap

        添加文件ToolStripButton.Image = My.Resources.打开文件16.ToBitmap
        添加文件夹ToolStripButton.Image = My.Resources.打开文件夹16.ToBitmap
        从部件导入ToolStripButton.Image = My.Resources.部件16.ToBitmap
        导入当前部件ToolStripButton.Image = My.Resources.当前部件16.ToBitmap
        排除结构件ToolStripButton.Image = My.Resources.内存文件16.ToBitmap

        DWGToolStripButton.Image = My.Resources.文件Dwg16.ToBitmap
        DXFToolStripButton.Image = My.Resources.文件Dxf16.ToBitmap
        PDFToolStripButton.Image = My.Resources.文件Pdf16.ToBitmap
        JPGToolStripButton.Image = My.Resources.图片16.ToBitmap

        STPToolStripButton.Image = My.Resources.零件16.ToBitmap
        XTToolStripButton.Image = My.Resources.零件16.ToBitmap

        格式分类ToolStripButton.Image = My.Resources.格式分类16.ToBitmap
        黑色PDFToolStripButton.Image = My.Resources.清除随机颜色16.ToBitmap
        指定文件夹ToolStripButton.Image = My.Resources.打开文件夹16.ToBitmap
        浏览ToolStripButton.Image = My.Resources.查询16.ToBitmap
        添加排除项ToolStripButton3.Image = My.Resources.清除日期16.ToBitmap
        排除库文件ToolStripButton2.Image = My.Resources.采购件16.ToBitmap
        排除标准件ToolStripButton2.Image = My.Resources.标准件16.ToBitmap
        排除结构件ToolStripButton.Image = My.Resources.结构件16.ToBitmap


        开始转换ToolStripButton2.Image = My.Resources.格式转换16.ToBitmap
        关闭ToolStripButton.Image = My.Resources.关闭16.ToBitmap


        '排除项按钮可用性（与添加文件等按钮一致）
        添加排除项ToolStripButton3.Enabled = 零部件ToolStripButton.Checked OrElse 工程图ToolStripButton.Checked

        Lvw文件列表.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize)

        SetWindowSizeAndCenter(Me)

        Update剩余数量()
    End Sub

    '移除选择列
    Private Sub 移出文件ToolStripButton_Click(sender As Object, e As EventArgs) Handles 移出文件ToolStripButton.Click, tsmi移出.Click
        ListViewDel(Lvw文件列表)
        intConverted = 0
        Update剩余数量()
    End Sub


    Private Sub Lvw文件列表_DragDrop(sender As Object, e As DragEventArgs) Handles Lvw文件列表.DragDrop

        Dim filePaths As String() = CType(e.Data.GetData(DataFormats.FileDrop), String())

        Dim strExtension As String
        Dim strDWGExtension As String

        For Each strDestinationFileFolder As String In filePaths

            If IO.Directory.Exists(strDestinationFileFolder) Then

                Dim oFileList As List(Of String)

                If 零部件ToolStripButton.Checked = True Then
                    strExtension = IPT
                    oFileList = GetAllFilesByExtension(strDestinationFileFolder, strExtension)

                    AddFilesInListView(Lvw文件列表, oFileList, 工程图ToolStripButton.Checked, 工程图ToolStripButton.Checked, 零部件ToolStripButton.Checked)

                    'For Each strFullFileName As String In oFileList
                    '    If Strings.InStr(strFullFileName, "OldVersions") = 0 Then
                    '        If IsItemInListView(lvw文件列表, strFullFileName) = False Then
                    '            lvw文件列表.Items.Add(strFullFileName)
                    '        End If
                    '    End If
                    'Next

                    strExtension = IAM
                    oFileList = GetAllFilesByExtension(strDestinationFileFolder, strExtension)

                    AddFilesInListView(Lvw文件列表, oFileList, 工程图ToolStripButton.Checked, 工程图ToolStripButton.Checked, 零部件ToolStripButton.Checked)

                    'For Each strFullFileName As String In oFileList
                    '    If Strings.InStr(strFullFileName, "OldVersions") = 0 Then
                    '        If IsItemInListView(lvw文件列表, strFullFileName) = False Then
                    '            lvw文件列表.Items.Add(strFullFileName)
                    '        End If
                    '    End If
                    'Next
                End If

                If 工程图ToolStripButton.Checked = True Then
                    strExtension = IDW
                    oFileList = GetAllFilesByExtension(strDestinationFileFolder, strExtension)

                    AddFilesInListView(Lvw文件列表, oFileList, 工程图ToolStripButton.Checked, 工程图ToolStripButton.Checked, 零部件ToolStripButton.Checked)

                    'For Each strFullFileName As String In oFileList
                    '    If Strings.InStr(strFullFileName, "OldVersions") = 0 Then
                    '        If IsItemInListView(lvw文件列表, strFullFileName) = False Then
                    '            lvw文件列表.Items.Add(strFullFileName)
                    '        End If
                    '    End If
                    'Next
                End If


                If 工程图ToolStripButton.Checked = True Then
                    strDWGExtension = DWG
                    oFileList = GetAllFilesByExtension(strDestinationFileFolder, strDWGExtension)

                    AddFilesInListView(Lvw文件列表, oFileList, 工程图ToolStripButton.Checked, 工程图ToolStripButton.Checked, 零部件ToolStripButton.Checked)

                    'For Each strFullFileName As String In oFileList
                    '    If Strings.InStr(strFullFileName, "OldVersions") = 0 Then
                    '        If IsItemInListView(lvw文件列表, strFullFileName) = False Then
                    '            lvw文件列表.Items.Add(strFullFileName)
                    '        End If
                    '    End If
                    'Next
                End If


            ElseIf IO.File.Exists(strDestinationFileFolder) Then

                If Strings.InStr(strDestinationFileFolder, "OldVersions") <> 0 Then
                    Continue For
                End If

                '排除标准件：Content Center Files + 设计加速器 + Tube and Pipe
                If 排除标准件ToolStripButton2.Checked = True AndAlso
                   ((ContentCenterFiles <> "" AndAlso InStr(strDestinationFileFolder, ContentCenterFiles) > 0) OrElse
                    InStr(strDestinationFileFolder, "设计加速器") > 0 OrElse
                    LCase(strDestinationFileFolder).Contains("design accelerator") OrElse
                    LCase(strDestinationFileFolder).Contains("tube and pipe")) Then Continue For
                '排除库文件：路径含“外购件库”“库文件”“零件库”关键字
                If 排除库文件ToolStripButton2.Checked = True AndAlso
                   (InStr(strDestinationFileFolder, "外购件库") > 0 OrElse
                    InStr(strDestinationFileFolder, "库文件") > 0 OrElse
                    InStr(strDestinationFileFolder, "零件库") > 0) Then Continue For

                '自定义排除项
                If IsCustomExcluded(strDestinationFileFolder) Then Continue For

                If IsItemInListView(Lvw文件列表, strDestinationFileFolder) = False Then

                    strExtension = GetFileExtensionLCase(strDestinationFileFolder)

                    Select Case strExtension
                        Case IPT, IAM
                            If 零部件ToolStripButton.Checked = True Then
                                Lvw文件列表.Items.Add(strDestinationFileFolder)
                            End If
                        Case IDW
                            If 工程图ToolStripButton.Checked = True Then
                                Lvw文件列表.Items.Add(strDestinationFileFolder)
                            End If
                        Case DWG
                            If 工程图ToolStripButton.Checked = True Then
                                Lvw文件列表.Items.Add(strDestinationFileFolder)
                            End If

                    End Select

                End If

            End If

        Next

        intConverted = 0
        Update剩余数量()
    End Sub

    Private Sub Lvw文件列表_DragEnter(sender As Object, e As DragEventArgs) Handles Lvw文件列表.DragEnter
        If e.Data.GetDataPresent(DataFormats.FileDrop) Then
            e.Effect = DragDropEffects.Copy
        End If
    End Sub

    Private Sub Lvw文件列表_KeyDown(sender As Object, e As KeyEventArgs) Handles Lvw文件列表.KeyDown
        Select Case e.KeyCode
            Case Keys.Delete
                ListViewDel(Lvw文件列表)
        End Select
    End Sub

    '清空文件列表
    Private Sub 清空列表ToolStripButton_Click(sender As Object, e As EventArgs) Handles 清空列表ToolStripButton.Click, tsmi清空.Click
        Lvw文件列表.Items.Clear()
        intConverted = 0
        Update剩余数量()
    End Sub

    Private Sub 工程图ToolStripButton_Click(sender As Object, e As EventArgs) Handles 工程图ToolStripButton.Click
        If 工程图ToolStripButton.Checked = True Then
            DWGToolStripButton.Enabled = True
            DXFToolStripButton.Enabled = True
            PDFToolStripButton.Enabled = True
            JPGToolStripButton.Enabled = True

            添加文件ToolStripButton.Enabled = True
            添加文件夹ToolStripButton.Enabled = True

            从部件导入ToolStripButton.Enabled = True
            导入当前部件ToolStripButton.Enabled = True
            添加排除项ToolStripButton3.Enabled = True
            排除结构件ToolStripButton.Enabled = True

        Else
            DWGToolStripButton.Checked = False
            DXFToolStripButton.Checked = False
            PDFToolStripButton.Checked = False
            JPGToolStripButton.Checked = False

            DWGToolStripButton.Enabled = False
            DXFToolStripButton.Enabled = False
            PDFToolStripButton.Enabled = False
            JPGToolStripButton.Enabled = False

            添加文件ToolStripButton.Enabled = 零部件ToolStripButton.Checked
            添加文件夹ToolStripButton.Enabled = 零部件ToolStripButton.Checked

            从部件导入ToolStripButton.Enabled = 零部件ToolStripButton.Checked
            导入当前部件ToolStripButton.Enabled = 零部件ToolStripButton.Checked
            添加排除项ToolStripButton3.Enabled = 零部件ToolStripButton.Checked
            排除结构件ToolStripButton.Enabled = 零部件ToolStripButton.Checked
        End If
    End Sub

    Private Sub 零部件ToolStripButton_Click(sender As Object, e As EventArgs) Handles 零部件ToolStripButton.Click
        If 零部件ToolStripButton.Checked = True Then
            JPGToolStripButton.Enabled = True
            STPToolStripButton.Enabled = True
            XTToolStripButton.Enabled = True

            添加文件ToolStripButton.Enabled = True
            添加文件夹ToolStripButton.Enabled = True

            从部件导入ToolStripButton.Enabled = True
            导入当前部件ToolStripButton.Enabled = True
            添加排除项ToolStripButton3.Enabled = True
            排除结构件ToolStripButton.Enabled = True

        Else
            JPGToolStripButton.Checked = False
            STPToolStripButton.Checked = False
            XTToolStripButton.Checked = False
            JPGToolStripButton.Enabled = False
            STPToolStripButton.Enabled = False
            XTToolStripButton.Enabled = False

            添加文件ToolStripButton.Enabled = 工程图ToolStripButton.Checked
            添加文件夹ToolStripButton.Enabled = 工程图ToolStripButton.Checked

            从部件导入ToolStripButton.Enabled = 工程图ToolStripButton.Checked
            导入当前部件ToolStripButton.Enabled = 工程图ToolStripButton.Checked
            添加排除项ToolStripButton3.Enabled = 工程图ToolStripButton.Checked
            排除结构件ToolStripButton.Enabled = 工程图ToolStripButton.Checked
        End If
    End Sub

    Private Sub 指定文件夹ToolStripButton_Click(sender As Object, e As EventArgs) Handles 指定文件夹ToolStripButton.Click
        浏览ToolStripButton.Enabled = 指定文件夹ToolStripButton.Checked
    End Sub

    Private Sub 导入已打开的文件ToolStripButton_Click(sender As Object, e As EventArgs) Handles ToolStripButton4.Click
        Dim oInventorDocument As Document
        Dim strInventorDocumentFullFileName As String

        If ThisApplication.Documents.VisibleDocuments.Count = 0 Then
            Exit Sub
        End If

        For Each oInventorDocument In ThisApplication.Documents.VisibleDocuments
            strInventorDocumentFullFileName = oInventorDocument.FullFileName

            '排除标准件：Content Center Files + 设计加速器 + Tube and Pipe
            If 排除标准件ToolStripButton2.Checked = True AndAlso
               ((ContentCenterFiles <> "" AndAlso InStr(strInventorDocumentFullFileName, ContentCenterFiles) > 0) OrElse
                InStr(strInventorDocumentFullFileName, "设计加速器") > 0 OrElse
                LCase(strInventorDocumentFullFileName).Contains("design accelerator") OrElse
                LCase(strInventorDocumentFullFileName).Contains("tube and pipe")) Then Continue For
            '排除库文件：路径含“外购件库”“库文件”“零件库”关键字
            If 排除库文件ToolStripButton2.Checked = True AndAlso
               (InStr(strInventorDocumentFullFileName, "外购件库") > 0 OrElse
                InStr(strInventorDocumentFullFileName, "库文件") > 0 OrElse
                InStr(strInventorDocumentFullFileName, "零件库") > 0) Then Continue For

            '自定义排除项
            If IsCustomExcluded(strInventorDocumentFullFileName) Then Continue For

            If IsItemInListView(Lvw文件列表, strInventorDocumentFullFileName) = False Then

                If GetFileExtensionLCase(strInventorDocumentFullFileName) = IDW And 工程图ToolStripButton.Checked = True Then
                    Lvw文件列表.Items.Add(strInventorDocumentFullFileName)
                End If

                If GetFileExtensionLCase(strInventorDocumentFullFileName) = IPT And 零部件ToolStripButton.Checked = True Then
                    Lvw文件列表.Items.Add(strInventorDocumentFullFileName)
                End If

                If GetFileExtensionLCase(strInventorDocumentFullFileName) = IAM And 零部件ToolStripButton.Checked = True Then
                    Lvw文件列表.Items.Add(strInventorDocumentFullFileName)
                End If

                If GetFileExtensionLCase(strInventorDocumentFullFileName) = DWG And 零部件ToolStripButton.Checked = True Then
                    Lvw文件列表.Items.Add(strInventorDocumentFullFileName)
                End If
            End If

        Next

        intConverted = 0
        Update剩余数量()
    End Sub

    Private Sub 导入当前部件ToolStripButton_Click(sender As Object, e As EventArgs) Handles 导入当前部件ToolStripButton.Click

        SetStatusBarText()

        If IsInventorOpenDocument() = False Then
            Exit Sub
        End If

        Dim oInventorDocument As Inventor.Document
        oInventorDocument = ThisApplication.ActiveDocument

        If oInventorDocument.DocumentType <> kAssemblyDocumentObject Then
            MessageBox.Show(”该功能仅适用于部件。“, GLTool, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim oInventorAssemblyDocument As AssemblyDocument
        oInventorAssemblyDocument = oInventorDocument

        LoadBOM(oInventorAssemblyDocument, Lvw文件列表, 工程图ToolStripButton.Checked, 工程图ToolStripButton.Checked, 零部件ToolStripButton.Checked)

        intConverted = 0
        Update剩余数量()

        Me.TopMost = True
        Me.TopMost = False
    End Sub

    ''' <summary>
    ''' 从文件加载BOM
    ''' </summary>
    ''' <param name="oInventorAssemblyDocument">部件对象</param>
    ''' <param name="olistiview">加载到listview对象</param>
    ''' <param name="IsContainIdw">是否加载工程图</param>
    ''' <param name="IsContainIpt">是否加载零部件</param>
    ''' <remarks></remarks>
    Private Sub LoadBOM(ByVal oInventorAssemblyDocument As AssemblyDocument, ByVal olistiview As ListView,
                                     ByVal IsContainIdw As Boolean, ByVal IsContaindwg As Boolean, ByVal IsContainIpt As Boolean)
        Dim OInteractionEvents As InteractionEvents = ThisApplication.CommandManager.CreateInteractionEvents
        OInteractionEvents.Start()
        OInteractionEvents.SetCursor(CursorTypeEnum.kCursorTypeWindows, 32514)

        ThisApplication.UserInterfaceManager.DoEvents()

        Lvw文件列表.BeginUpdate()

        '按装配树遍历 Occurrences（比 BOM 视图可靠，能读取到所有层级的子零部件）
        Dim oOccs As ComponentOccurrences = oInventorAssemblyDocument.ComponentDefinition.Occurrences
        If 按装配顺序ToolStripButton2.Checked = True Then
            '按装配顺序：深度优先，每个部件的子件紧跟其后，按层级添加
            LoadAssemblyTreeDFS(oOccs, olistiview, IsContainIdw, IsContaindwg, IsContainIpt)
        Else
            '默认：按层级广度遍历（先所有顶层，再逐层子件）
            LoadAssemblyTreeBFS(oOccs, olistiview, IsContainIdw, IsContaindwg, IsContainIpt)
        End If

        Lvw文件列表.EndUpdate()

        OInteractionEvents.SetCursor(CursorTypeEnum.kCursorTypeDefault)
        OInteractionEvents.Stop()

    End Sub

    ''' <summary>
    ''' 把一个零部件（含其对应工程图）的文件名加入列表，供装配树遍历复用。
    ''' </summary>
    Private Sub AddOccurrenceFiles(ByVal olistiview As ListView, ByVal strFullFileName As String,
                                   ByVal IsContainIdw As Boolean, ByVal IsContaindwg As Boolean, ByVal IsContainIpt As Boolean)
        Dim oFileList As New List(Of String)()

        If IsContainIpt = True Then
            oFileList.Add(strFullFileName)
        End If
        If IsContainIdw = True Then
            Dim strDrawingFullName As String = GetChangeExtensionDocument(strFullFileName, IDW)
            If strDrawingFullName <> "" Then oFileList.Add(strDrawingFullName)
        End If
        If IsContaindwg = True Then
            Dim strdwgDrawingFullName As String = GetChangeExtensionDocument(strFullFileName, DWG)
            If strdwgDrawingFullName <> "" Then oFileList.Add(strdwgDrawingFullName)
        End If

        AddFilesInListView(olistiview, oFileList, IsContainIdw, IsContaindwg, IsContainIpt)
    End Sub

    ''' <summary>
    ''' 判断某个部件的“子件”是否要跳过（排除结构件：FileName 含 Frame 的部件自身保留，
    ''' 但其子零件不再添加）。标准件/库文件由 AddFilesInListView 统一处理。
    ''' </summary>
    Private Function IsSkipChildOccurrences(ByVal strFullFileName As String) As Boolean
        If 排除结构件ToolStripButton.Checked = True AndAlso InStr(LCase(strFullFileName), "frame") > 0 Then
            Return True
        End If
        Return False
    End Function

    ''' <summary>
    ''' 按装配顺序（深度优先）遍历装配树：每个部件加入后立即递归其子件，
    ''' 使每个部件的子零部件紧跟在其后，按层级顺序添加到列表。
    ''' </summary>
    Private Sub LoadAssemblyTreeDFS(ByVal oOccurrences As ComponentOccurrences, ByVal olistiview As ListView,
                                    ByVal IsContainIdw As Boolean, ByVal IsContaindwg As Boolean, ByVal IsContainIpt As Boolean)
        If oOccurrences Is Nothing Then Exit Sub

        For Each oOcc As ComponentOccurrence In oOccurrences
            Try
                Dim strFullFileName As String = oOcc.ReferencedDocumentDescriptor.FullDocumentName

                AddOccurrenceFiles(olistiview, strFullFileName, IsContainIdw, IsContaindwg, IsContainIpt)

                '递归下一级：子件紧跟父件之后；排除结构件时跳过 Frame 部件的子件
                If IsSkipChildOccurrences(strFullFileName) = False AndAlso
                   oOcc.SubOccurrences IsNot Nothing AndAlso oOcc.SubOccurrences.Count > 0 Then
                    LoadAssemblyTreeDFS(oOcc.SubOccurrences, olistiview, IsContainIdw, IsContaindwg, IsContainIpt)
                End If
            Catch
            End Try
        Next
    End Sub

    ''' <summary>
    ''' 按层级广度遍历装配树：先加入所有顶层部件，再逐层加入子件。
    ''' </summary>
    Private Sub LoadAssemblyTreeBFS(ByVal oOccurrences As ComponentOccurrences, ByVal olistiview As ListView,
                                    ByVal IsContainIdw As Boolean, ByVal IsContaindwg As Boolean, ByVal IsContainIpt As Boolean)
        If oOccurrences Is Nothing Then Exit Sub

        Dim oCurrentLevel As New List(Of ComponentOccurrence)()
        For Each oOcc As ComponentOccurrence In oOccurrences
            oCurrentLevel.Add(oOcc)
        Next

        Do While oCurrentLevel.Count > 0
            Dim oNextLevel As New List(Of ComponentOccurrence)()

            For Each oOcc As ComponentOccurrence In oCurrentLevel
                Try
                    Dim strFullFileName As String = oOcc.ReferencedDocumentDescriptor.FullDocumentName

                    AddOccurrenceFiles(olistiview, strFullFileName, IsContainIdw, IsContaindwg, IsContainIpt)

                    '收集下一级，供下一轮按层添加；排除结构件时跳过 Frame 部件的子件
                    If IsSkipChildOccurrences(strFullFileName) = False AndAlso
                       oOcc.SubOccurrences IsNot Nothing AndAlso oOcc.SubOccurrences.Count > 0 Then
                        For Each oSubOcc As ComponentOccurrence In oOcc.SubOccurrences
                            oNextLevel.Add(oSubOcc)
                        Next
                    End If
                Catch
                End Try
            Next

            oCurrentLevel = oNextLevel
        Loop
    End Sub

    ''' <summary>
    '''从BOM加载数据 
    ''' </summary>
    ''' <param name="oBOMRows">被加载的BOMs对象</param>
    ''' <param name="olistiview">加载到listview对象</param>
    ''' <param name="IsContainIdw">是否加载工程图</param>
    ''' <param name="IsContainIpt">是否加载零部件</param>
    ''' <remarks></remarks>
    Private Sub LoadBOMSub(ByVal oBOMRows As BOMRowsEnumerator, ByVal olistiview As ListView,
                                      ByVal IsContainIdw As Boolean, ByVal IsContaindwg As Boolean, ByVal IsContainIpt As Boolean)
        'Create a new ProgressBar object.
        'Dim oProgressBar As Inventor.ProgressBar
        'oProgressBar = ThisApplication.CreateProgressBar(False, iStepCount, "当前文件： ")
        'On Error Resume Next

        Dim strInventorDocumentFullFileNames As New List(Of String)()

        For Each oBomRow As BOMRow In oBOMRows
            Dim strInventorDocumentFullFileName As String = oBomRow.ComponentDefinitions(1).Document.FullFileName

            Debug.Print(strInventorDocumentFullFileName)

            If IsContainIpt Then
                strInventorDocumentFullFileNames.Add(strInventorDocumentFullFileName)
            End If

            If IsContainIdw = True Then
                Dim strDrawingFullName As String
                strDrawingFullName = GetChangeExtensionDocument(strInventorDocumentFullFileName, IDW)
                If strDrawingFullName <> "" Then
                    strInventorDocumentFullFileNames.Add(strDrawingFullName)
                End If
            End If

            If IsContaindwg = True Then
                Dim strdwgDrawingFullName As String
                strdwgDrawingFullName = GetChangeExtensionDocument(strInventorDocumentFullFileName, DWG)
                If strdwgDrawingFullName <> "" Then
                    strInventorDocumentFullFileNames.Add(strdwgDrawingFullName)
                End If
            End If

        Next

        AddFilesInListView(olistiview, strInventorDocumentFullFileNames, IsContainIdw, IsContaindwg, IsContainIpt)

        For Each oBomrow As BOMRow In oBOMRows
            '排除结构件：Frame（框架）文件中的子零件不再添加到列表
            If 排除结构件ToolStripButton.Checked = True Then
                Try
                    Dim strParentFullName As String = oBomrow.ComponentDefinitions(1).Document.FullFileName
                    If InStr(LCase(strParentFullName), "frame") > 0 Then Continue For
                Catch
                End Try
            End If

            '遍历下一级
            If (oBomrow.ChildRows IsNot Nothing) Then
                LoadBOMSub(oBomrow.ChildRows, olistiview, IsContainIdw, IsContaindwg, IsContainIpt)
            End If

999:
            'oProgressBar.UpdateProgress()
        Next

    End Sub

    Private Sub 从部件导入ToolStripButton_Click(sender As Object, e As EventArgs) Handles 从部件导入ToolStripButton.Click
        SetStatusBarText()

        Dim strFilter As String
        strFilter = "Autodesk Inventor 部件(*.iam)|*.iam" '添加过滤文件

        Dim strFile = IO.Path.Combine(ThisApplication.FileLocations.Workspace, "选择部件文件")

        Dim oFileList As List(Of String)
        oFileList = OpenFileDialog(strFilter, True, strFile)

        If oFileList Is Nothing Then
            Exit Sub
        End If

        Dim oInventorAssemblyDocument As AssemblyDocument

        For Each strFullFileName As String In oFileList
            oInventorAssemblyDocument = ThisApplication.Documents.Open(strFullFileName.ToString, True)
            LoadBOM(oInventorAssemblyDocument, Lvw文件列表, 工程图ToolStripButton.Checked, 工程图ToolStripButton.Checked, 零部件ToolStripButton.Checked)
        Next

        intConverted = 0
        Update剩余数量()

        Me.TopMost = True
        Me.TopMost = False
    End Sub

    Private Sub 开始转换ToolStripButton2_Click(sender As Object, e As EventArgs) Handles 开始转换ToolStripButton2.Click
        On Error Resume Next
        Dim strFormatFullFileName As String = Nothing         'dwg 文件全文件名
        Dim strInventorDocumentFullFileName As String = Nothing   '文档文件名

        If Lvw文件列表.Items.Count = 0 Then
            MessageBox.Show(”未添加文件。“, GLTool, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim OInteractionEvents As InteractionEvents = ThisApplication.CommandManager.CreateInteractionEvents
        OInteractionEvents.Start()
        OInteractionEvents.SetCursor(CursorTypeEnum.kCursorTypeWindows, 32514)
        ThisApplication.UserInterfaceManager.DoEvents()
        ThisApplication.SilentOperation = True

        str模型匹配检查标记 = 3

        Dim intCount As Integer = 0

        With 进度ToolStripProgressBar
            .Minimum = 0
            .Maximum = Lvw文件列表.Items.Count
            .Value = 0
            .Height = 20
        End With

        intConverted = 0
        Update剩余数量()

        For Each oListViewItem As ListViewItem In Lvw文件列表.Items
            System.Windows.Forms.Application.DoEvents()
            ThisApplication.UserInterfaceManager.DoEvents()

            '当前项标记颜色
            'oListViewItem.ForeColor = Drawing.Color.BlueViolet

            ' 将itemToSelect设置为选中状态
            Lvw文件列表.SelectedItems.Clear() ' 清除所有已选中的项
            Lvw文件列表.FocusedItem = oListViewItem ' 设置焦点到要选中的项
            oListViewItem.Selected = True

            '判断接下来是否执行转换进程
            If boolRun = False Then
                Exit Sub
            End If

            strInventorDocumentFullFileName = oListViewItem.Text

            If IsFileExists(strInventorDocumentFullFileName) = False Then   '跳过不存在的文件
                Continue For
            End If

            'if InStr(InvDocFullFileName, ContentCenterFiles) > 0 Then    '跳过零件库文件
            '    GoTo 999
            'End if

            str模型匹配检查标记 = 3

            Dim oInventorDocument As Inventor.Document
            oInventorDocument = ThisApplication.Documents.Open(strInventorDocumentFullFileName, 静默转换ToolStripButton.Checked Xor True)

            Dim oFileNameInfo As FileNameInfo
            oFileNameInfo = GetFileNameInfo(strInventorDocumentFullFileName)

            Dim strFormatFulFileName As String
            Dim oFormatFileNameInfo As FileNameInfo
            oFormatFileNameInfo = oFileNameInfo

            Dim intAllBlack As Integer = 0

            If 黑色PDFToolStripButton.Checked = True Then
                intAllBlack = 1
            End If

            Dim strNewFolder As String = ""
            If 指定文件夹ToolStripButton.Checked = True Then
                strNewFolder = 指定文件夹ToolStripTextBox.Text
            Else
                strNewFolder = oFileNameInfo.Folder
            End If

            If 格式分类ToolStripButton.Checked = True Then

                Select Case oInventorDocument.DocumentType
                    Case kDrawingDocumentObject
                        If DWGToolStripButton.Checked = True Then
                            oFormatFileNameInfo.Folder = IO.Path.Combine(strNewFolder, "Dwg")

                            If IsDirectoryExists(oFormatFileNameInfo.Folder) = False Then
                                IO.Directory.CreateDirectory(oFormatFileNameInfo.Folder)
                            End If

                            strFormatFulFileName = IO.Path.Combine(oFormatFileNameInfo.Folder, oFormatFileNameInfo.AddStringName & DWG)

                            DrawingSaveAsDwgSub(oInventorDocument.FullDocumentName, strFormatFulFileName, 替换ToolStripButton.Checked)

                        End If

                        If DXFToolStripButton.Checked = True Then
                            oFormatFileNameInfo.Folder = IO.Path.Combine(strNewFolder, "Dxf")

                            If IsDirectoryExists(oFormatFileNameInfo.Folder) = False Then
                                IO.Directory.CreateDirectory(oFormatFileNameInfo.Folder)
                            End If

                            strFormatFulFileName = IO.Path.Combine(oFormatFileNameInfo.Folder, oFormatFileNameInfo.OnlyName & DXF)

                            DrawingSaveAsPdfSub(oInventorDocument.FullDocumentName, strFormatFulFileName, 替换ToolStripButton.Checked， intAllBlack)
                        End If

                        If PDFToolStripButton.Checked = True Then
                            oFormatFileNameInfo.Folder = IO.Path.Combine(strNewFolder, "Pdf")

                            If IsDirectoryExists(oFormatFileNameInfo.Folder) = False Then
                                IO.Directory.CreateDirectory(oFormatFileNameInfo.Folder)
                            End If

                            strFormatFulFileName = IO.Path.Combine(oFormatFileNameInfo.Folder, oFormatFileNameInfo.OnlyName & PDF)

                            DrawingSaveAsPdfSub(oInventorDocument.FullDocumentName, strFormatFulFileName, 替换ToolStripButton.Checked, intAllBlack)
                        End If

                        If JPGToolStripButton.Checked = True Then
                            oFormatFileNameInfo.Folder = IO.Path.Combine(strNewFolder, "Jpg")

                            If IsDirectoryExists(oFormatFileNameInfo.Folder) = False Then
                                IO.Directory.CreateDirectory(oFormatFileNameInfo.Folder)
                            End If

                            strFormatFulFileName = IO.Path.Combine(oFormatFileNameInfo.Folder, oFormatFileNameInfo.FileName & ".jpg")

                            ExportToBitmap(oInventorDocument, strFormatFulFileName, 替换ToolStripButton.Checked)

                        End If

                    Case kAssemblyDocumentObject, kPartDocumentObject

                        If STPToolStripButton.Checked = True Then

                            oFormatFileNameInfo.Folder = IO.Path.Combine(strNewFolder, "Stp")
                            If IsDirectoryExists(oFormatFileNameInfo.Folder) = False Then
                                IO.Directory.CreateDirectory(oFormatFileNameInfo.Folder)
                            End If

                            strFormatFulFileName = IO.Path.Combine(oFormatFileNameInfo.Folder, oFormatFileNameInfo.OnlyName & STP)

                            AsmIptSaveAsStpSub(oInventorDocument, strFormatFulFileName, 替换ToolStripButton.Checked)
                        End If

                        If XTToolStripButton.Checked = True Then
                            oFormatFileNameInfo.Folder = IO.Path.Combine(strNewFolder, "X_T")

                            If IsDirectoryExists(oFormatFileNameInfo.Folder) = False Then
                                IO.Directory.CreateDirectory(oFormatFileNameInfo.Folder)
                            End If

                            strFormatFulFileName = IO.Path.Combine(oFormatFileNameInfo.Folder, oFormatFileNameInfo.OnlyName & ".x_t")

                            AsmIptSaveAsStpSub(oInventorDocument, strFormatFulFileName, 替换ToolStripButton.Checked)
                        End If

                        If JPGToolStripButton.Checked = True Then
                            oFormatFileNameInfo.Folder = IO.Path.Combine(strNewFolder, "Jpg")

                            If IsDirectoryExists(oFormatFileNameInfo.Folder) = False Then
                                IO.Directory.CreateDirectory(oFormatFileNameInfo.Folder)
                            End If

                            strFormatFulFileName = IO.Path.Combine(oFormatFileNameInfo.Folder, oFormatFileNameInfo.FileName & ".jpg")

                            CreatJpgSub(oInventorDocument, strFormatFulFileName, 替换ToolStripButton.Checked)

                        End If

                End Select
            Else
                Select Case oInventorDocument.DocumentType
                    Case kDrawingDocumentObject
                        If DWGToolStripButton.Checked = True Then
                            strFormatFulFileName = IO.Path.Combine(oFormatFileNameInfo.Folder, oFormatFileNameInfo.AddStringName & DWG)

                            DrawingSaveAsDwgSub(oInventorDocument.FullDocumentName, strFormatFulFileName, 替换ToolStripButton.Checked)
                        End If

                        If DXFToolStripButton.Checked = True Then
                            strFormatFulFileName = IO.Path.Combine(oFormatFileNameInfo.Folder, oFormatFileNameInfo.OnlyName & DXF)

                            DrawingSaveAsDwgSub(oInventorDocument.FullDocumentName, strFormatFulFileName, 替换ToolStripButton.Checked)
                        End If

                        If PDFToolStripButton.Checked = True Then
                            strFormatFulFileName = IO.Path.Combine(oFormatFileNameInfo.Folder, oFormatFileNameInfo.OnlyName & PDF)

                            DrawingSaveAsPdfSub(oInventorDocument.FullDocumentName, strFormatFulFileName, 替换ToolStripButton.Checked, intAllBlack)
                        End If

                        If JPGToolStripButton.Checked = True Then
                            strFormatFulFileName = IO.Path.Combine(oFormatFileNameInfo.Folder, oFormatFileNameInfo.FileName & ".jpg")

                            ExportToBitmap(oInventorDocument, strFormatFulFileName, 替换ToolStripButton.Checked)

                        End If

                    Case kAssemblyDocumentObject, kPartDocumentObject

                        If STPToolStripButton.Checked = True Then
                            strFormatFulFileName = IO.Path.Combine(oFormatFileNameInfo.Folder, oFormatFileNameInfo.OnlyName & STP)
                            AsmIptSaveAsStpSub(oInventorDocument, strFormatFulFileName, 替换ToolStripButton.Checked)

                        End If

                        If XTToolStripButton.Checked = True Then
                            strFormatFulFileName = IO.Path.Combine(oFormatFileNameInfo.Folder, oFormatFileNameInfo.OnlyName & ".x_t")

                            AsmIptSaveAsStpSub(oInventorDocument, strFormatFulFileName, 替换ToolStripButton.Checked)
                        End If

                        If JPGToolStripButton.Checked = True Then

                            strFormatFulFileName = IO.Path.Combine(oFormatFileNameInfo.Folder, oFormatFileNameInfo.FileName & ".jpg")

                            CreatJpgSub(oInventorDocument, strFormatFulFileName, 替换ToolStripButton.Checked)

                        End If

                End Select

            End If

            '关闭，不保存文件

            If 转换后关闭ToolStripButton.Checked = True Then
                oInventorDocument.Close(True)
            End If

            'lvwFileListView.Items(i).Text = strInventorDrawingFullFileName & "        完成"
999:
            intCount += 1
            进度ToolStripProgressBar.Value = intCount
            intConverted = intCount
            Update剩余数量()
        Next

        OInteractionEvents.SetCursor(CursorTypeEnum.kCursorTypeDefault)
        OInteractionEvents.Stop()
        ThisApplication.SilentOperation = False

        str模型匹配检查标记 = 1

        MessageBox.Show(”格式转换完成。“, GLTool, MessageBoxButtons.OK, MessageBoxIcon.Information)

    End Sub

    Private Sub 关闭ToolStripButton_Click(sender As Object, e As EventArgs) Handles 关闭ToolStripButton.Click, Me.Closing
        FormManager.CloseAndDisposeForm(Of FormFormatConversion)()
    End Sub

    Private Sub Lvw文件列表_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Lvw文件列表.SelectedIndexChanged

    End Sub

    Private Sub TLS剩余数量_Click(sender As Object, e As EventArgs) Handles TLS剩余数量.Click

    End Sub

    Private Sub ToolStrip文档格式_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles ToolStrip文档格式.ItemClicked

    End Sub
End Class