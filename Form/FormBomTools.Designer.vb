<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormBomTools
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    ' ── 顶部横幅 ──
    Friend WithEvents pnlBanner As System.Windows.Forms.Panel
    Friend WithEvents lblBannerTitle As System.Windows.Forms.Label
    Friend WithEvents lblBannerSub As System.Windows.Forms.Label
    Friend WithEvents btnPinTop As System.Windows.Forms.Button

    ' ── 第一步：导出规则与参数配置 ──
    Friend WithEvents grpStep1 As System.Windows.Forms.GroupBox
    Friend WithEvents lblMachining As System.Windows.Forms.Label
    Friend WithEvents numMachining As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblExpandLevel As System.Windows.Forms.Label
    Friend WithEvents cmbExpandLevel As System.Windows.Forms.ComboBox
    Friend WithEvents lblLevelSep As System.Windows.Forms.Label
    Friend WithEvents txtLevelSep As System.Windows.Forms.TextBox
    Friend WithEvents lblLevelSepHint As System.Windows.Forms.Label
    Friend WithEvents lblSortRule As System.Windows.Forms.Label
    Friend WithEvents cmbSortRule As System.Windows.Forms.ComboBox
    Friend WithEvents lblWeightDigits As System.Windows.Forms.Label
    Friend WithEvents numWeightDigits As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblWeightHint As System.Windows.Forms.Label
    Friend WithEvents chkSkipRef As System.Windows.Forms.CheckBox
    Friend WithEvents chkSkipCC As System.Windows.Forms.CheckBox
    Friend WithEvents lblExcelFormat As System.Windows.Forms.Label
    Friend WithEvents rdoXls As System.Windows.Forms.RadioButton
    Friend WithEvents rdoXlsx As System.Windows.Forms.RadioButton
    Friend WithEvents chkBeautify As System.Windows.Forms.CheckBox
    Friend WithEvents chkAutoOpen As System.Windows.Forms.CheckBox
    Friend WithEvents lblSavePath As System.Windows.Forms.Label
    Friend WithEvents txtSavePath As System.Windows.Forms.TextBox
    Friend WithEvents btnBrowse As System.Windows.Forms.Button
    Friend WithEvents grpSigners As System.Windows.Forms.GroupBox
    Friend WithEvents lblDesigner As System.Windows.Forms.Label
    Friend WithEvents txtDesigner As System.Windows.Forms.TextBox
    Friend WithEvents lblReviewer As System.Windows.Forms.Label
    Friend WithEvents txtReviewer As System.Windows.Forms.TextBox
    Friend WithEvents lblApprover As System.Windows.Forms.Label
    Friend WithEvents txtApprover As System.Windows.Forms.TextBox
    Friend WithEvents grpPrint As System.Windows.Forms.GroupBox
    Friend WithEvents chkPrintPortrait As System.Windows.Forms.CheckBox
    Friend WithEvents chkPrintLandscape As System.Windows.Forms.CheckBox

    ' ── 第二步：定制导出列 ──
    Friend WithEvents pnlStep2 As System.Windows.Forms.Panel
    Friend WithEvents lblStep2Title As System.Windows.Forms.Label
    Friend WithEvents dgvColumns As System.Windows.Forms.DataGridView
    Friend WithEvents colExport As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents colHeaderName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colFieldType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colPropName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnMoveUp As System.Windows.Forms.Button
    Friend WithEvents btnMoveDown As System.Windows.Forms.Button
    Friend WithEvents btnAddColumn As System.Windows.Forms.Button
    Friend WithEvents btnDeleteColumn As System.Windows.Forms.Button
    Friend WithEvents btnRestoreColumns As System.Windows.Forms.Button
    Friend WithEvents btnSelectAll As System.Windows.Forms.Button

    ' ── 第三步：导出效果实时预览 ──
    Friend WithEvents pnlStep3 As System.Windows.Forms.Panel
    Friend WithEvents lblStep3Title As System.Windows.Forms.Label
    Friend WithEvents btnRefreshPreview As System.Windows.Forms.Button
    Friend WithEvents lblProjectInfo As System.Windows.Forms.Label
    Friend WithEvents lblStats As System.Windows.Forms.Label
    Friend WithEvents dgvPreview As System.Windows.Forms.DataGridView
    Friend WithEvents dgvColIdx As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvColLevel As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvColCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvColName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvColSpec As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvColMat As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvColQty As System.Windows.Forms.DataGridViewTextBoxColumn

    ' ── 底部 ──
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents btnSaveConfig As System.Windows.Forms.Button
    Friend WithEvents btnExport As System.Windows.Forms.Button

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        pnlBanner = New Panel()
        lblBannerTitle = New Label()
        lblBannerSub = New Label()
        btnPinTop = New Button()
        grpStep1 = New GroupBox()
        lblMachining = New Label()
        numMachining = New NumericUpDown()
        lblExpandLevel = New Label()
        cmbExpandLevel = New ComboBox()
        lblLevelSep = New Label()
        txtLevelSep = New System.Windows.Forms.TextBox()
        lblLevelSepHint = New Label()
        lblSortRule = New Label()
        cmbSortRule = New ComboBox()
        lblWeightDigits = New Label()
        numWeightDigits = New NumericUpDown()
        lblWeightHint = New Label()
        chkSkipRef = New CheckBox()
        chkSkipCC = New CheckBox()
        lblExcelFormat = New Label()
        rdoXls = New RadioButton()
        rdoXlsx = New RadioButton()
        chkBeautify = New CheckBox()
        chkAutoOpen = New CheckBox()
        lblSavePath = New Label()
        txtSavePath = New System.Windows.Forms.TextBox()
        btnBrowse = New Button()
        grpSigners = New GroupBox()
        lblDesigner = New Label()
        txtDesigner = New System.Windows.Forms.TextBox()
        lblReviewer = New Label()
        txtReviewer = New System.Windows.Forms.TextBox()
        lblApprover = New Label()
        txtApprover = New System.Windows.Forms.TextBox()
        grpPrint = New GroupBox()
        chkPrintPortrait = New CheckBox()
        chkPrintLandscape = New CheckBox()
        pnlStep2 = New Panel()
        lblStep2Title = New Label()
        dgvColumns = New DataGridView()
        colExport = New DataGridViewCheckBoxColumn()
        colHeaderName = New DataGridViewTextBoxColumn()
        colFieldType = New DataGridViewTextBoxColumn()
        colPropName = New DataGridViewTextBoxColumn()
        btnMoveUp = New Button()
        btnMoveDown = New Button()
        btnAddColumn = New Button()
        btnDeleteColumn = New Button()
        btnRestoreColumns = New Button()
        btnSelectAll = New Button()
        pnlStep3 = New Panel()
        lblStep3Title = New Label()
        btnRefreshPreview = New Button()
        lblProjectInfo = New Label()
        lblStats = New Label()
        dgvPreview = New DataGridView()
        dgvColIdx = New DataGridViewTextBoxColumn()
        dgvColLevel = New DataGridViewTextBoxColumn()
        dgvColCode = New DataGridViewTextBoxColumn()
        dgvColName = New DataGridViewTextBoxColumn()
        dgvColSpec = New DataGridViewTextBoxColumn()
        dgvColMat = New DataGridViewTextBoxColumn()
        dgvColQty = New DataGridViewTextBoxColumn()
        lblStatus = New Label()
        btnSaveConfig = New Button()
        btnExport = New Button()
        pnlBanner.SuspendLayout()
        grpStep1.SuspendLayout()
        CType(numMachining, ComponentModel.ISupportInitialize).BeginInit()
        CType(numWeightDigits, ComponentModel.ISupportInitialize).BeginInit()
        grpSigners.SuspendLayout()
        grpPrint.SuspendLayout()
        pnlStep2.SuspendLayout()
        CType(dgvColumns, ComponentModel.ISupportInitialize).BeginInit()
        pnlStep3.SuspendLayout()
        CType(dgvPreview, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlBanner
        ' 
        pnlBanner.BackColor = Drawing.Color.FromArgb(CByte(23), CByte(32), CByte(54))
        pnlBanner.Controls.Add(lblBannerTitle)
        pnlBanner.Controls.Add(lblBannerSub)
        pnlBanner.Controls.Add(btnPinTop)
        pnlBanner.Dock = DockStyle.Top
        pnlBanner.Location = New System.Drawing.Point(0, 0)
        pnlBanner.Name = "pnlBanner"
        pnlBanner.Size = New Size(1406, 58)
        pnlBanner.TabIndex = 0
        ' 
        ' lblBannerTitle
        ' 
        lblBannerTitle.AutoSize = True
        lblBannerTitle.BackColor = Drawing.Color.Transparent
        lblBannerTitle.Font = New Font("微软雅黑", 15F, FontStyle.Bold)
        lblBannerTitle.ForeColor = Drawing.Color.White
        lblBannerTitle.Location = New System.Drawing.Point(18, 6)
        lblBannerTitle.Name = "lblBannerTitle"
        lblBannerTitle.Size = New Size(774, 40)
        lblBannerTitle.TabIndex = 0
        lblBannerTitle.Text = "✦ 一键导出 BOM 表 · 高自由度参数定制与实时预览中心"
        ' 
        ' lblBannerSub
        ' 
        lblBannerSub.AutoSize = True
        lblBannerSub.BackColor = Drawing.Color.Transparent
        lblBannerSub.Font = New Font("微软雅黑", 8.5F)
        lblBannerSub.ForeColor = Drawing.Color.FromArgb(CByte(160), CByte(174), CByte(192))
        lblBannerSub.Location = New System.Drawing.Point(20, 35)
        lblBannerSub.Name = "lblBannerSub"
        lblBannerSub.Size = New Size(850, 23)
        lblBannerSub.TabIndex = 1
        lblBannerSub.Text = "装配自动作为第1级 | 自动生成《项目明细表》表头 | 支持 A4竖版 / A4横版 打印自适应模板 | 配置自动保存记忆"
        ' 
        ' btnPinTop
        ' 
        btnPinTop.BackColor = Drawing.Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnPinTop.Cursor = Cursors.Hand
        btnPinTop.FlatAppearance.BorderSize = 0
        btnPinTop.FlatStyle = FlatStyle.Flat
        btnPinTop.Font = New Font("微软雅黑", 9F)
        btnPinTop.ForeColor = Drawing.Color.White
        btnPinTop.Location = New System.Drawing.Point(922, 14)
        btnPinTop.Name = "btnPinTop"
        btnPinTop.Size = New Size(140, 30)
        btnPinTop.TabIndex = 1
        btnPinTop.Text = "★ 窗口置顶: 关闭"
        btnPinTop.UseVisualStyleBackColor = False
        ' 
        ' grpStep1
        ' 
        grpStep1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        grpStep1.BackColor = Drawing.Color.FromArgb(CByte(248), CByte(250), CByte(252))
        grpStep1.Controls.Add(lblMachining)
        grpStep1.Controls.Add(numMachining)
        grpStep1.Controls.Add(lblExpandLevel)
        grpStep1.Controls.Add(cmbExpandLevel)
        grpStep1.Controls.Add(lblLevelSep)
        grpStep1.Controls.Add(txtLevelSep)
        grpStep1.Controls.Add(lblLevelSepHint)
        grpStep1.Controls.Add(lblSortRule)
        grpStep1.Controls.Add(cmbSortRule)
        grpStep1.Controls.Add(lblWeightDigits)
        grpStep1.Controls.Add(numWeightDigits)
        grpStep1.Controls.Add(lblWeightHint)
        grpStep1.Controls.Add(chkSkipRef)
        grpStep1.Controls.Add(chkSkipCC)
        grpStep1.Controls.Add(lblExcelFormat)
        grpStep1.Controls.Add(rdoXls)
        grpStep1.Controls.Add(rdoXlsx)
        grpStep1.Controls.Add(chkBeautify)
        grpStep1.Controls.Add(chkAutoOpen)
        grpStep1.Controls.Add(lblSavePath)
        grpStep1.Controls.Add(txtSavePath)
        grpStep1.Controls.Add(btnBrowse)
        grpStep1.Controls.Add(grpSigners)
        grpStep1.Controls.Add(grpPrint)
        grpStep1.Font = New Font("微软雅黑", 9F, FontStyle.Bold)
        grpStep1.Location = New System.Drawing.Point(12, 66)
        grpStep1.Name = "grpStep1"
        grpStep1.Size = New Size(344, 937)
        grpStep1.TabIndex = 2
        grpStep1.TabStop = False
        grpStep1.Text = "⚙ 第一步: BOM 导出规则与参数配置"
        ' 
        ' lblMachining
        ' 
        lblMachining.Font = New Font("微软雅黑", 9F)
        lblMachining.Location = New System.Drawing.Point(14, 28)
        lblMachining.Name = "lblMachining"
        lblMachining.Size = New Size(104, 20)
        lblMachining.TabIndex = 0
        lblMachining.Text = "加工参数 (裁数):"
        lblMachining.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numMachining
        ' 
        numMachining.Font = New Font("微软雅黑", 9F)
        numMachining.Location = New System.Drawing.Point(120, 25)
        numMachining.Maximum = New Decimal(New Integer() {999, 0, 0, 0})
        numMachining.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numMachining.Name = "numMachining"
        numMachining.Size = New Size(198, 31)
        numMachining.TabIndex = 3
        numMachining.Value = New Decimal(New Integer() {2, 0, 0, 0})
        ' 
        ' lblExpandLevel
        ' 
        lblExpandLevel.Font = New Font("微软雅黑", 9F)
        lblExpandLevel.Location = New System.Drawing.Point(14, 60)
        lblExpandLevel.Name = "lblExpandLevel"
        lblExpandLevel.Size = New Size(104, 20)
        lblExpandLevel.TabIndex = 4
        lblExpandLevel.Text = "BOM 展开层级:"
        lblExpandLevel.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbExpandLevel
        ' 
        cmbExpandLevel.Font = New Font("微软雅黑", 9F)
        cmbExpandLevel.Items.AddRange(New Object() {"展开所有子级 (多级结构)", "仅展开第一级", "展开到指定层级"})
        cmbExpandLevel.Location = New System.Drawing.Point(120, 57)
        cmbExpandLevel.Name = "cmbExpandLevel"
        cmbExpandLevel.Size = New Size(198, 32)
        cmbExpandLevel.TabIndex = 4
        ' 
        ' lblLevelSep
        ' 
        lblLevelSep.Font = New Font("微软雅黑", 9F)
        lblLevelSep.Location = New System.Drawing.Point(14, 92)
        lblLevelSep.Name = "lblLevelSep"
        lblLevelSep.Size = New Size(104, 20)
        lblLevelSep.TabIndex = 5
        lblLevelSep.Text = "层级编号分隔符:"
        lblLevelSep.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtLevelSep
        ' 
        txtLevelSep.Font = New Font("微软雅黑", 9F)
        txtLevelSep.Location = New System.Drawing.Point(120, 89)
        txtLevelSep.Name = "txtLevelSep"
        txtLevelSep.Size = New Size(62, 31)
        txtLevelSep.TabIndex = 5
        txtLevelSep.Text = "."
        ' 
        ' lblLevelSepHint
        ' 
        lblLevelSepHint.Font = New Font("微软雅黑", 8F)
        lblLevelSepHint.ForeColor = Drawing.Color.FromArgb(CByte(120), CByte(130), CByte(145))
        lblLevelSepHint.Location = New System.Drawing.Point(188, 92)
        lblLevelSepHint.Name = "lblLevelSepHint"
        lblLevelSepHint.Size = New Size(142, 20)
        lblLevelSepHint.TabIndex = 6
        lblLevelSepHint.Text = "(如 1.2 或 1-1-2)"
        ' 
        ' lblSortRule
        ' 
        lblSortRule.Font = New Font("微软雅黑", 9F)
        lblSortRule.Location = New System.Drawing.Point(14, 124)
        lblSortRule.Name = "lblSortRule"
        lblSortRule.Size = New Size(104, 20)
        lblSortRule.TabIndex = 7
        lblSortRule.Text = "多级排序规则:"
        lblSortRule.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbSortRule
        ' 
        cmbSortRule.Font = New Font("微软雅黑", 9F)
        cmbSortRule.Items.AddRange(New Object() {"智能权重排序 (普通件 → GB标准件 → 无代号)", "按代号排序", "按名称排序"})
        cmbSortRule.Location = New System.Drawing.Point(120, 121)
        cmbSortRule.Name = "cmbSortRule"
        cmbSortRule.Size = New Size(198, 32)
        cmbSortRule.TabIndex = 6
        ' 
        ' lblWeightDigits
        ' 
        lblWeightDigits.Font = New Font("微软雅黑", 9F)
        lblWeightDigits.Location = New System.Drawing.Point(14, 156)
        lblWeightDigits.Name = "lblWeightDigits"
        lblWeightDigits.Size = New Size(104, 20)
        lblWeightDigits.TabIndex = 8
        lblWeightDigits.Text = "质量保留小数位:"
        lblWeightDigits.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numWeightDigits
        ' 
        numWeightDigits.Font = New Font("微软雅黑", 9F)
        numWeightDigits.Location = New System.Drawing.Point(120, 153)
        numWeightDigits.Maximum = New Decimal(New Integer() {6, 0, 0, 0})
        numWeightDigits.Name = "numWeightDigits"
        numWeightDigits.Size = New Size(62, 31)
        numWeightDigits.TabIndex = 7
        numWeightDigits.Value = New Decimal(New Integer() {2, 0, 0, 0})
        ' 
        ' lblWeightHint
        ' 
        lblWeightHint.Font = New Font("微软雅黑", 8F)
        lblWeightHint.ForeColor = Drawing.Color.FromArgb(CByte(120), CByte(130), CByte(145))
        lblWeightHint.Location = New System.Drawing.Point(188, 156)
        lblWeightHint.Name = "lblWeightHint"
        lblWeightHint.Size = New Size(142, 20)
        lblWeightHint.TabIndex = 9
        lblWeightHint.Text = "位 (如 0.000 kg)"
        ' 
        ' chkSkipRef
        ' 
        chkSkipRef.Font = New Font("微软雅黑", 9F)
        chkSkipRef.Location = New System.Drawing.Point(14, 188)
        chkSkipRef.Name = "chkSkipRef"
        chkSkipRef.Size = New Size(314, 20)
        chkSkipRef.TabIndex = 8
        chkSkipRef.Text = "自动跳过 BOM 结构为【参考件】的组件"
        chkSkipRef.UseVisualStyleBackColor = True
        ' 
        ' chkSkipCC
        ' 
        chkSkipCC.Font = New Font("微软雅黑", 9F)
        chkSkipCC.Location = New System.Drawing.Point(14, 212)
        chkSkipCC.Name = "chkSkipCC"
        chkSkipCC.Size = New Size(314, 20)
        chkSkipCC.TabIndex = 9
        chkSkipCC.Text = "自动跳过【资源中心标准件 (Content Center)】"
        chkSkipCC.UseVisualStyleBackColor = True
        ' 
        ' lblExcelFormat
        ' 
        lblExcelFormat.Font = New Font("微软雅黑", 9F)
        lblExcelFormat.Location = New System.Drawing.Point(14, 242)
        lblExcelFormat.Name = "lblExcelFormat"
        lblExcelFormat.Size = New Size(104, 20)
        lblExcelFormat.TabIndex = 10
        lblExcelFormat.Text = "Excel 导出格式:"
        ' 
        ' rdoXls
        ' 
        rdoXls.Font = New Font("微软雅黑", 9F)
        rdoXls.Location = New System.Drawing.Point(16, 264)
        rdoXls.Name = "rdoXls"
        rdoXls.Size = New Size(140, 20)
        rdoXls.TabIndex = 10
        rdoXls.Text = "经典 .xls (原版兼容)"
        rdoXls.UseVisualStyleBackColor = True
        ' 
        ' rdoXlsx
        ' 
        rdoXlsx.Checked = True
        rdoXlsx.Font = New Font("微软雅黑", 9F)
        rdoXlsx.Location = New System.Drawing.Point(162, 264)
        rdoXlsx.Name = "rdoXlsx"
        rdoXlsx.Size = New Size(150, 20)
        rdoXlsx.TabIndex = 11
        rdoXlsx.TabStop = True
        rdoXlsx.Text = "现代 .xlsx (推荐)"
        rdoXlsx.UseVisualStyleBackColor = True
        ' 
        ' chkBeautify
        ' 
        chkBeautify.Checked = True
        chkBeautify.CheckState = CheckState.Checked
        chkBeautify.Font = New Font("微软雅黑", 9F)
        chkBeautify.Location = New System.Drawing.Point(14, 292)
        chkBeautify.Name = "chkBeautify"
        chkBeautify.Size = New Size(314, 20)
        chkBeautify.TabIndex = 12
        chkBeautify.Text = "自动美化 Excel (含滤镜、自动换行与网格边框)"
        chkBeautify.UseVisualStyleBackColor = True
        ' 
        ' chkAutoOpen
        ' 
        chkAutoOpen.Checked = True
        chkAutoOpen.CheckState = CheckState.Checked
        chkAutoOpen.Font = New Font("微软雅黑", 9F)
        chkAutoOpen.Location = New System.Drawing.Point(14, 316)
        chkAutoOpen.Name = "chkAutoOpen"
        chkAutoOpen.Size = New Size(314, 20)
        chkAutoOpen.TabIndex = 13
        chkAutoOpen.Text = "导出完成后立即自动打开该 Excel 文件"
        chkAutoOpen.UseVisualStyleBackColor = True
        ' 
        ' lblSavePath
        ' 
        lblSavePath.Font = New Font("微软雅黑", 9F)
        lblSavePath.Location = New System.Drawing.Point(14, 346)
        lblSavePath.Name = "lblSavePath"
        lblSavePath.Size = New Size(104, 20)
        lblSavePath.TabIndex = 14
        lblSavePath.Text = "导出保存路径:"
        ' 
        ' txtSavePath
        ' 
        txtSavePath.Font = New Font("微软雅黑", 9F)
        txtSavePath.Location = New System.Drawing.Point(14, 368)
        txtSavePath.Name = "txtSavePath"
        txtSavePath.Size = New Size(248, 31)
        txtSavePath.TabIndex = 14
        txtSavePath.Text = "D:\inventor工作空间\RD00025.02.01.01 物料柜"
        ' 
        ' btnBrowse
        ' 
        btnBrowse.BackColor = Drawing.Color.FromArgb(CByte(226), CByte(232), CByte(240))
        btnBrowse.Cursor = Cursors.Hand
        btnBrowse.FlatStyle = FlatStyle.Flat
        btnBrowse.Font = New Font("微软雅黑", 9F)
        btnBrowse.Location = New System.Drawing.Point(268, 367)
        btnBrowse.Name = "btnBrowse"
        btnBrowse.Size = New Size(60, 26)
        btnBrowse.TabIndex = 15
        btnBrowse.Text = "浏览..."
        btnBrowse.UseVisualStyleBackColor = False
        ' 
        ' grpSigners
        ' 
        grpSigners.Controls.Add(lblDesigner)
        grpSigners.Controls.Add(txtDesigner)
        grpSigners.Controls.Add(lblReviewer)
        grpSigners.Controls.Add(txtReviewer)
        grpSigners.Controls.Add(lblApprover)
        grpSigners.Controls.Add(txtApprover)
        grpSigners.Font = New Font("微软雅黑", 8.5F, FontStyle.Bold)
        grpSigners.ForeColor = Drawing.Color.FromArgb(CByte(37), CByte(99), CByte(235))
        grpSigners.Location = New System.Drawing.Point(12, 404)
        grpSigners.Name = "grpSigners"
        grpSigners.Size = New Size(318, 104)
        grpSigners.TabIndex = 16
        grpSigners.TabStop = False
        grpSigners.Text = "📋 项目明细表签署人 (自动保存记忆):"
        ' 
        ' lblDesigner
        ' 
        lblDesigner.Font = New Font("微软雅黑", 9F)
        lblDesigner.Location = New System.Drawing.Point(12, 26)
        lblDesigner.Name = "lblDesigner"
        lblDesigner.Size = New Size(48, 20)
        lblDesigner.TabIndex = 0
        lblDesigner.Text = "设计师:"
        lblDesigner.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtDesigner
        ' 
        txtDesigner.Font = New Font("微软雅黑", 9F)
        txtDesigner.Location = New System.Drawing.Point(62, 24)
        txtDesigner.Name = "txtDesigner"
        txtDesigner.Size = New Size(242, 31)
        txtDesigner.TabIndex = 17
        ' 
        ' lblReviewer
        ' 
        lblReviewer.Font = New Font("微软雅黑", 9F)
        lblReviewer.Location = New System.Drawing.Point(12, 52)
        lblReviewer.Name = "lblReviewer"
        lblReviewer.Size = New Size(48, 20)
        lblReviewer.TabIndex = 18
        lblReviewer.Text = "审核人:"
        lblReviewer.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtReviewer
        ' 
        txtReviewer.Font = New Font("微软雅黑", 9F)
        txtReviewer.Location = New System.Drawing.Point(62, 50)
        txtReviewer.Name = "txtReviewer"
        txtReviewer.Size = New Size(242, 31)
        txtReviewer.TabIndex = 18
        ' 
        ' lblApprover
        ' 
        lblApprover.Font = New Font("微软雅黑", 9F)
        lblApprover.Location = New System.Drawing.Point(12, 78)
        lblApprover.Name = "lblApprover"
        lblApprover.Size = New Size(48, 20)
        lblApprover.TabIndex = 19
        lblApprover.Text = "批准人:"
        lblApprover.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtApprover
        ' 
        txtApprover.Font = New Font("微软雅黑", 9F)
        txtApprover.Location = New System.Drawing.Point(62, 76)
        txtApprover.Name = "txtApprover"
        txtApprover.Size = New Size(242, 31)
        txtApprover.TabIndex = 19
        ' 
        ' grpPrint
        ' 
        grpPrint.Controls.Add(chkPrintPortrait)
        grpPrint.Controls.Add(chkPrintLandscape)
        grpPrint.Font = New Font("微软雅黑", 8.5F, FontStyle.Bold)
        grpPrint.ForeColor = Drawing.Color.FromArgb(CByte(37), CByte(99), CByte(235))
        grpPrint.Location = New System.Drawing.Point(12, 516)
        grpPrint.Name = "grpPrint"
        grpPrint.Size = New Size(318, 50)
        grpPrint.TabIndex = 20
        grpPrint.TabStop = False
        grpPrint.Text = "打印形式:"
        ' 
        ' chkPrintPortrait
        ' 
        chkPrintPortrait.Checked = True
        chkPrintPortrait.CheckState = CheckState.Checked
        chkPrintPortrait.Font = New Font("微软雅黑", 9F)
        chkPrintPortrait.ForeColor = Drawing.Color.FromArgb(CByte(30), CByte(41), CByte(59))
        chkPrintPortrait.Location = New System.Drawing.Point(14, 22)
        chkPrintPortrait.Name = "chkPrintPortrait"
        chkPrintPortrait.Size = New Size(144, 28)
        chkPrintPortrait.TabIndex = 21
        chkPrintPortrait.Text = "A4竖版打印"
        chkPrintPortrait.UseVisualStyleBackColor = True
        ' 
        ' chkPrintLandscape
        ' 
        chkPrintLandscape.Font = New Font("微软雅黑", 9F)
        chkPrintLandscape.ForeColor = Drawing.Color.FromArgb(CByte(30), CByte(41), CByte(59))
        chkPrintLandscape.Location = New System.Drawing.Point(164, 22)
        chkPrintLandscape.Name = "chkPrintLandscape"
        chkPrintLandscape.Size = New Size(140, 28)
        chkPrintLandscape.TabIndex = 22
        chkPrintLandscape.Text = "A4横版打印"
        chkPrintLandscape.UseVisualStyleBackColor = True
        ' 
        ' pnlStep2
        ' 
        pnlStep2.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlStep2.BackColor = Drawing.Color.White
        pnlStep2.BorderStyle = BorderStyle.FixedSingle
        pnlStep2.Controls.Add(lblStep2Title)
        pnlStep2.Controls.Add(dgvColumns)
        pnlStep2.Controls.Add(btnMoveUp)
        pnlStep2.Controls.Add(btnMoveDown)
        pnlStep2.Controls.Add(btnAddColumn)
        pnlStep2.Controls.Add(btnDeleteColumn)
        pnlStep2.Controls.Add(btnRestoreColumns)
        pnlStep2.Controls.Add(btnSelectAll)
        pnlStep2.Location = New System.Drawing.Point(364, 66)
        pnlStep2.Name = "pnlStep2"
        pnlStep2.Size = New Size(1030, 323)
        pnlStep2.TabIndex = 23
        ' 
        ' lblStep2Title
        ' 
        lblStep2Title.Font = New Font("微软雅黑", 8.5F, FontStyle.Bold)
        lblStep2Title.ForeColor = Drawing.Color.FromArgb(CByte(30), CByte(41), CByte(59))
        lblStep2Title.Location = New System.Drawing.Point(10, 6)
        lblStep2Title.Name = "lblStep2Title"
        lblStep2Title.Size = New Size(680, 20)
        lblStep2Title.TabIndex = 0
        lblStep2Title.Text = "◆ 第二步: 高自由度定制导出列 (勾选启停、双击修改列标题与 iProperty 属性名、上下移动列位置将实时同步预览)"
        ' 
        ' dgvColumns
        ' 
        dgvColumns.AllowUserToAddRows = False
        dgvColumns.AllowUserToDeleteRows = False
        dgvColumns.BackgroundColor = Drawing.Color.White
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Drawing.Color.FromArgb(CByte(30), CByte(41), CByte(59))
        DataGridViewCellStyle1.Font = New Font("微软雅黑", 8.5F, FontStyle.Bold)
        DataGridViewCellStyle1.ForeColor = Drawing.Color.White
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvColumns.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvColumns.ColumnHeadersHeight = 28
        dgvColumns.Columns.AddRange(New DataGridViewColumn() {colExport, colHeaderName, colFieldType, colPropName})
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("微软雅黑", 8.5F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvColumns.DefaultCellStyle = DataGridViewCellStyle2
        dgvColumns.Location = New System.Drawing.Point(10, 30)
        dgvColumns.Name = "dgvColumns"
        dgvColumns.ReadOnly = True
        dgvColumns.RowHeadersVisible = False
        dgvColumns.RowHeadersWidth = 62
        dgvColumns.RowTemplate.Height = 21
        dgvColumns.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvColumns.Size = New Size(578, 281)
        dgvColumns.TabIndex = 24
        ' 
        ' colExport
        ' 
        colExport.FalseValue = False
        colExport.HeaderText = "导出"
        colExport.MinimumWidth = 8
        colExport.Name = "colExport"
        colExport.ReadOnly = True
        colExport.TrueValue = True
        colExport.Width = 44
        ' 
        ' colHeaderName
        ' 
        colHeaderName.HeaderText = "Excel 表头名称 (可改)"
        colHeaderName.MinimumWidth = 8
        colHeaderName.Name = "colHeaderName"
        colHeaderName.ReadOnly = True
        colHeaderName.Width = 142
        ' 
        ' colFieldType
        ' 
        colFieldType.HeaderText = "字段类型"
        colFieldType.MinimumWidth = 8
        colFieldType.Name = "colFieldType"
        colFieldType.ReadOnly = True
        colFieldType.Width = 178
        ' 
        ' colPropName
        ' 
        colPropName.HeaderText = "读取 iProperty 属性名 (支持多级回退)"
        colPropName.MinimumWidth = 8
        colPropName.Name = "colPropName"
        colPropName.ReadOnly = True
        colPropName.Width = 210
        ' 
        ' btnMoveUp
        ' 
        btnMoveUp.BackColor = Drawing.Color.FromArgb(CByte(33), CByte(150), CByte(243))
        btnMoveUp.Cursor = Cursors.Hand
        btnMoveUp.FlatAppearance.BorderSize = 0
        btnMoveUp.FlatStyle = FlatStyle.Flat
        btnMoveUp.Font = New Font("微软雅黑", 9F, FontStyle.Bold)
        btnMoveUp.ForeColor = Drawing.Color.White
        btnMoveUp.Location = New System.Drawing.Point(598, 30)
        btnMoveUp.Name = "btnMoveUp"
        btnMoveUp.Size = New Size(94, 28)
        btnMoveUp.TabIndex = 25
        btnMoveUp.Text = "▲ 上移此列"
        btnMoveUp.UseVisualStyleBackColor = False
        ' 
        ' btnMoveDown
        ' 
        btnMoveDown.BackColor = Drawing.Color.FromArgb(CByte(33), CByte(150), CByte(243))
        btnMoveDown.Cursor = Cursors.Hand
        btnMoveDown.FlatAppearance.BorderSize = 0
        btnMoveDown.FlatStyle = FlatStyle.Flat
        btnMoveDown.Font = New Font("微软雅黑", 9F, FontStyle.Bold)
        btnMoveDown.ForeColor = Drawing.Color.White
        btnMoveDown.Location = New System.Drawing.Point(598, 64)
        btnMoveDown.Name = "btnMoveDown"
        btnMoveDown.Size = New Size(94, 28)
        btnMoveDown.TabIndex = 26
        btnMoveDown.Text = "▼ 下移此列"
        btnMoveDown.UseVisualStyleBackColor = False
        ' 
        ' btnAddColumn
        ' 
        btnAddColumn.BackColor = Drawing.Color.FromArgb(CByte(76), CByte(175), CByte(80))
        btnAddColumn.Cursor = Cursors.Hand
        btnAddColumn.FlatAppearance.BorderSize = 0
        btnAddColumn.FlatStyle = FlatStyle.Flat
        btnAddColumn.Font = New Font("微软雅黑", 9F, FontStyle.Bold)
        btnAddColumn.ForeColor = Drawing.Color.White
        btnAddColumn.Location = New System.Drawing.Point(598, 98)
        btnAddColumn.Name = "btnAddColumn"
        btnAddColumn.Size = New Size(94, 28)
        btnAddColumn.TabIndex = 27
        btnAddColumn.Text = "+ 新增属性列"
        btnAddColumn.UseVisualStyleBackColor = False
        ' 
        ' btnDeleteColumn
        ' 
        btnDeleteColumn.BackColor = Drawing.Color.FromArgb(CByte(244), CByte(67), CByte(54))
        btnDeleteColumn.Cursor = Cursors.Hand
        btnDeleteColumn.FlatAppearance.BorderSize = 0
        btnDeleteColumn.FlatStyle = FlatStyle.Flat
        btnDeleteColumn.Font = New Font("微软雅黑", 9F, FontStyle.Bold)
        btnDeleteColumn.ForeColor = Drawing.Color.White
        btnDeleteColumn.Location = New System.Drawing.Point(598, 132)
        btnDeleteColumn.Name = "btnDeleteColumn"
        btnDeleteColumn.Size = New Size(94, 28)
        btnDeleteColumn.TabIndex = 28
        btnDeleteColumn.Text = "- 删除选中列"
        btnDeleteColumn.UseVisualStyleBackColor = False
        ' 
        ' btnRestoreColumns
        ' 
        btnRestoreColumns.BackColor = Drawing.Color.FromArgb(CByte(96), CByte(125), CByte(139))
        btnRestoreColumns.Cursor = Cursors.Hand
        btnRestoreColumns.FlatAppearance.BorderSize = 0
        btnRestoreColumns.FlatStyle = FlatStyle.Flat
        btnRestoreColumns.Font = New Font("微软雅黑", 9F, FontStyle.Bold)
        btnRestoreColumns.ForeColor = Drawing.Color.White
        btnRestoreColumns.Location = New System.Drawing.Point(598, 166)
        btnRestoreColumns.Name = "btnRestoreColumns"
        btnRestoreColumns.Size = New Size(94, 28)
        btnRestoreColumns.TabIndex = 29
        btnRestoreColumns.Text = "↺ 恢复默认列"
        btnRestoreColumns.UseVisualStyleBackColor = False
        ' 
        ' btnSelectAll
        ' 
        btnSelectAll.BackColor = Drawing.Color.FromArgb(CByte(96), CByte(125), CByte(139))
        btnSelectAll.Cursor = Cursors.Hand
        btnSelectAll.FlatAppearance.BorderSize = 0
        btnSelectAll.FlatStyle = FlatStyle.Flat
        btnSelectAll.Font = New Font("微软雅黑", 9F, FontStyle.Bold)
        btnSelectAll.ForeColor = Drawing.Color.White
        btnSelectAll.Location = New System.Drawing.Point(598, 200)
        btnSelectAll.Name = "btnSelectAll"
        btnSelectAll.Size = New Size(94, 28)
        btnSelectAll.TabIndex = 30
        btnSelectAll.Text = "☑ 全选/反选"
        btnSelectAll.UseVisualStyleBackColor = False
        ' 
        ' pnlStep3
        ' 
        pnlStep3.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        pnlStep3.BackColor = Drawing.Color.White
        pnlStep3.BorderStyle = BorderStyle.FixedSingle
        pnlStep3.Controls.Add(lblStep3Title)
        pnlStep3.Controls.Add(btnRefreshPreview)
        pnlStep3.Controls.Add(lblProjectInfo)
        pnlStep3.Controls.Add(lblStats)
        pnlStep3.Controls.Add(dgvPreview)
        pnlStep3.Location = New System.Drawing.Point(364, 407)
        pnlStep3.Name = "pnlStep3"
        pnlStep3.Size = New Size(1030, 596)
        pnlStep3.TabIndex = 31
        ' 
        ' lblStep3Title
        ' 
        lblStep3Title.Font = New Font("微软雅黑", 8.5F, FontStyle.Bold)
        lblStep3Title.ForeColor = Drawing.Color.FromArgb(CByte(30), CByte(41), CByte(59))
        lblStep3Title.Location = New System.Drawing.Point(10, 6)
        lblStep3Title.Name = "lblStep3Title"
        lblStep3Title.Size = New Size(680, 20)
        lblStep3Title.TabIndex = 0
        lblStep3Title.Text = "◆ 第三步: BOM 导出效果实时预览 (第1行固定为当前总装, 与上方列顺序 100% 实时同步)"
        ' 
        ' btnRefreshPreview
        ' 
        btnRefreshPreview.BackColor = Drawing.Color.FromArgb(CByte(25), CByte(118), CByte(210))
        btnRefreshPreview.Cursor = Cursors.Hand
        btnRefreshPreview.FlatAppearance.BorderSize = 0
        btnRefreshPreview.FlatStyle = FlatStyle.Flat
        btnRefreshPreview.Font = New Font("微软雅黑", 9F, FontStyle.Bold)
        btnRefreshPreview.ForeColor = Drawing.Color.White
        btnRefreshPreview.Location = New System.Drawing.Point(10, 30)
        btnRefreshPreview.Name = "btnRefreshPreview"
        btnRefreshPreview.Size = New Size(130, 28)
        btnRefreshPreview.TabIndex = 32
        btnRefreshPreview.Text = "↻ 刷新 BOM 预览"
        btnRefreshPreview.UseVisualStyleBackColor = False
        ' 
        ' lblProjectInfo
        ' 
        lblProjectInfo.Font = New Font("微软雅黑", 9F, FontStyle.Bold)
        lblProjectInfo.ForeColor = Drawing.Color.FromArgb(CByte(37), CByte(99), CByte(235))
        lblProjectInfo.Location = New System.Drawing.Point(148, 32)
        lblProjectInfo.Name = "lblProjectInfo"
        lblProjectInfo.Size = New Size(250, 24)
        lblProjectInfo.TabIndex = 33
        lblProjectInfo.Text = "项目编号: RD00025.02.01.01 | 项目名称: 物料柜"
        lblProjectInfo.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStats
        ' 
        lblStats.Font = New Font("微软雅黑", 8.5F)
        lblStats.ForeColor = Drawing.Color.FromArgb(CByte(71), CByte(85), CByte(105))
        lblStats.Location = New System.Drawing.Point(404, 32)
        lblStats.Name = "lblStats"
        lblStats.Size = New Size(288, 24)
        lblStats.TabIndex = 34
        lblStats.Text = "共 78 行 (含顶层总装) | 加工款数: 2 套 | 预估总重: 213.55 kg"
        lblStats.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' dgvPreview
        ' 
        dgvPreview.AllowUserToAddRows = False
        dgvPreview.AllowUserToDeleteRows = False
        dgvPreview.BackgroundColor = Drawing.Color.White
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Drawing.Color.FromArgb(CByte(30), CByte(41), CByte(59))
        DataGridViewCellStyle3.Font = New Font("微软雅黑", 8.5F, FontStyle.Bold)
        DataGridViewCellStyle3.ForeColor = Drawing.Color.White
        DataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.True
        dgvPreview.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle3
        dgvPreview.ColumnHeadersHeight = 28
        dgvPreview.Columns.AddRange(New DataGridViewColumn() {dgvColIdx, dgvColLevel, dgvColCode, dgvColName, dgvColSpec, dgvColMat, dgvColQty})
        DataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = SystemColors.Window
        DataGridViewCellStyle4.Font = New Font("微软雅黑", 8.5F)
        DataGridViewCellStyle4.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = DataGridViewTriState.False
        dgvPreview.DefaultCellStyle = DataGridViewCellStyle4
        dgvPreview.Location = New System.Drawing.Point(10, 62)
        dgvPreview.Name = "dgvPreview"
        dgvPreview.ReadOnly = True
        dgvPreview.RowHeadersVisible = False
        dgvPreview.RowHeadersWidth = 62
        dgvPreview.RowTemplate.Height = 21
        dgvPreview.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPreview.Size = New Size(1015, 596)
        dgvPreview.TabIndex = 33
        ' 
        ' dgvColIdx
        ' 
        dgvColIdx.HeaderText = "序号"
        dgvColIdx.MinimumWidth = 8
        dgvColIdx.Name = "dgvColIdx"
        dgvColIdx.ReadOnly = True
        dgvColIdx.Width = 44
        ' 
        ' dgvColLevel
        ' 
        dgvColLevel.HeaderText = "层级号"
        dgvColLevel.MinimumWidth = 8
        dgvColLevel.Name = "dgvColLevel"
        dgvColLevel.ReadOnly = True
        dgvColLevel.Width = 58
        ' 
        ' dgvColCode
        ' 
        dgvColCode.HeaderText = "代号"
        dgvColCode.MinimumWidth = 8
        dgvColCode.Name = "dgvColCode"
        dgvColCode.ReadOnly = True
        dgvColCode.Width = 140
        ' 
        ' dgvColName
        ' 
        dgvColName.HeaderText = "名称"
        dgvColName.MinimumWidth = 8
        dgvColName.Name = "dgvColName"
        dgvColName.ReadOnly = True
        dgvColName.Width = 132
        ' 
        ' dgvColSpec
        ' 
        dgvColSpec.HeaderText = "规格"
        dgvColSpec.MinimumWidth = 8
        dgvColSpec.Name = "dgvColSpec"
        dgvColSpec.ReadOnly = True
        dgvColSpec.Width = 148
        ' 
        ' dgvColMat
        ' 
        dgvColMat.HeaderText = "材质"
        dgvColMat.MinimumWidth = 8
        dgvColMat.Name = "dgvColMat"
        dgvColMat.ReadOnly = True
        dgvColMat.Width = 78
        ' 
        ' dgvColQty
        ' 
        dgvColQty.HeaderText = "单套数量"
        dgvColQty.MinimumWidth = 8
        dgvColQty.Name = "dgvColQty"
        dgvColQty.ReadOnly = True
        dgvColQty.Width = 68
        ' 
        ' lblStatus
        ' 
        lblStatus.Font = New Font("微软雅黑", 9F)
        lblStatus.ForeColor = Drawing.Color.FromArgb(CByte(22), CByte(163), CByte(74))
        lblStatus.Location = New System.Drawing.Point(20, 1035)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(430, 26)
        lblStatus.TabIndex = 0
        lblStatus.Text = "✓ BOM 实时预览 (含第1行顶层总装) 与列顺序已同步更新。"
        lblStatus.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnSaveConfig
        ' 
        btnSaveConfig.BackColor = Drawing.Color.FromArgb(CByte(69), CByte(90), CByte(100))
        btnSaveConfig.Cursor = Cursors.Hand
        btnSaveConfig.FlatAppearance.BorderSize = 0
        btnSaveConfig.FlatStyle = FlatStyle.Flat
        btnSaveConfig.Font = New Font("微软雅黑", 10F, FontStyle.Bold)
        btnSaveConfig.ForeColor = Drawing.Color.White
        btnSaveConfig.Location = New System.Drawing.Point(799, 1035)
        btnSaveConfig.Name = "btnSaveConfig"
        btnSaveConfig.Size = New Size(263, 38)
        btnSaveConfig.TabIndex = 34
        btnSaveConfig.Text = "✓ 保存当前习惯为默认配置"
        btnSaveConfig.UseVisualStyleBackColor = False
        ' 
        ' btnExport
        ' 
        btnExport.BackColor = Drawing.Color.FromArgb(CByte(22), CByte(163), CByte(74))
        btnExport.Cursor = Cursors.Hand
        btnExport.FlatAppearance.BorderSize = 0
        btnExport.FlatStyle = FlatStyle.Flat
        btnExport.Font = New Font("微软雅黑", 11F, FontStyle.Bold)
        btnExport.ForeColor = Drawing.Color.White
        btnExport.Location = New System.Drawing.Point(1090, 1035)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(304, 38)
        btnExport.TabIndex = 35
        btnExport.Text = "▶ 一键导出 Excel BOM 表"
        btnExport.UseVisualStyleBackColor = False
        ' 
        ' FormBomTools
        ' 
        AutoScaleDimensions = New SizeF(144F, 144F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Drawing.Color.FromArgb(CByte(241), CByte(245), CByte(249))
        ClientSize = New Size(1406, 1085)
        Controls.Add(lblStatus)
        Controls.Add(btnSaveConfig)
        Controls.Add(btnExport)
        Controls.Add(pnlStep3)
        Controls.Add(pnlStep2)
        Controls.Add(grpStep1)
        Controls.Add(pnlBanner)
        Font = New Font("微软雅黑", 9F)
        Name = "FormBomTools"
        StartPosition = FormStartPosition.CenterScreen
        Text = "一键导出bom表 — 高自由度多级 BOM 导出系统 "
        pnlBanner.ResumeLayout(False)
        pnlBanner.PerformLayout()
        grpStep1.ResumeLayout(False)
        grpStep1.PerformLayout()
        CType(numMachining, ComponentModel.ISupportInitialize).EndInit()
        CType(numWeightDigits, ComponentModel.ISupportInitialize).EndInit()
        grpSigners.ResumeLayout(False)
        grpSigners.PerformLayout()
        grpPrint.ResumeLayout(False)
        pnlStep2.ResumeLayout(False)
        CType(dgvColumns, ComponentModel.ISupportInitialize).EndInit()
        pnlStep3.ResumeLayout(False)
        CType(dgvPreview, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
End Class
