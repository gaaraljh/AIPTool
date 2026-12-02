''' <summary>
''' 一键导出 BOM 表 — 高自由度参数配置与实时预览窗体。
''' 全部控件由 FormBomTools.Designer.vb 构建，本文件只处理事件与业务逻辑。
''' </summary>
Public Class FormBomTools

    Public Sub New()
        InitializeComponent()

        ' 逐行索引器赋值（如 Rows(0).Xxx = ...）设计器的 CodeDom 解析器不支持，
        ' 必须放在 InitializeComponent 之外的运行时代码中，否则设计器加载窗体时报错。
        dgvColumns.Rows(0).Selected = True
        dgvPreview.Rows(0).DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(33, 150, 243)
        dgvPreview.Rows(0).DefaultCellStyle.ForeColor = System.Drawing.Color.White
        dgvPreview.Rows(0).DefaultCellStyle.Font = New System.Drawing.Font("微软雅黑", 8.5F, System.Drawing.FontStyle.Bold)
    End Sub

End Class
