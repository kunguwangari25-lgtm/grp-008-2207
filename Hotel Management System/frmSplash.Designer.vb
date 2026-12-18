<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSplash
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        pnlTopAccent = New Panel()
        lblTitle = New Label()
        lblSubtitle = New Label()
        lblStatus = New Label()
        lblDots = New Label()
        picSpinner = New PictureBox()
        lblCheck = New Label()
        lblWelcome = New Label()
        lblVersion = New Label()
        lblCopyright = New Label()
        tmrAnimation = New Timer(components)
        CType(picSpinner, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlTopAccent
        ' 
        pnlTopAccent.BackColor = Color.Gold
        pnlTopAccent.Dock = DockStyle.Top
        pnlTopAccent.Location = New Point(0, 0)
        pnlTopAccent.Margin = New Padding(2, 2, 2, 2)
        pnlTopAccent.Name = "pnlTopAccent"
        pnlTopAccent.Size = New Size(640, 5)
        pnlTopAccent.TabIndex = 0
        ' 
        ' lblTitle
        ' 
        lblTitle.Font = New Font("Segoe UI", 26F)
        lblTitle.ForeColor = Color.Gold
        lblTitle.Location = New Point(38, 39)
        lblTitle.Margin = New Padding(2, 0, 2, 0)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(536, 39)
        lblTitle.TabIndex = 1
        lblTitle.Text = "HOTEL MANAGEMENT SYSTEM"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.Font = New Font("Segoe UI", 12F)
        lblSubtitle.ForeColor = Color.White
        lblSubtitle.Location = New Point(76, 86)
        lblSubtitle.Margin = New Padding(2, 0, 2, 0)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(383, 35)
        lblSubtitle.TabIndex = 2
        lblSubtitle.Text = "Comfort . Luxary . Excellence"
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblStatus
        ' 
        lblStatus.Font = New Font("Segoe UI", 10F)
        lblStatus.ForeColor = Color.White
        lblStatus.Location = New Point(163, 128)
        lblStatus.Margin = New Padding(2, 0, 2, 0)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(174, 23)
        lblStatus.TabIndex = 3
        lblStatus.Text = "Initializing System"
        lblStatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblDots
        ' 
        lblDots.AutoSize = True
        lblDots.Font = New Font("Segoe UI", 14F)
        lblDots.ForeColor = Color.Gold
        lblDots.Location = New Point(309, 126)
        lblDots.Margin = New Padding(2, 0, 2, 0)
        lblDots.Name = "lblDots"
        lblDots.Size = New Size(28, 25)
        lblDots.TabIndex = 4
        lblDots.Text = "...."
        ' 
        ' picSpinner
        ' 
        picSpinner.BackColor = Color.Transparent
        picSpinner.Location = New Point(192, 153)
        picSpinner.Margin = New Padding(2, 2, 2, 2)
        picSpinner.Name = "picSpinner"
        picSpinner.Size = New Size(60, 60)
        picSpinner.SizeMode = PictureBoxSizeMode.CenterImage
        picSpinner.TabIndex = 5
        picSpinner.TabStop = False
        ' 
        ' lblCheck
        ' 
        lblCheck.AutoSize = True
        lblCheck.Font = New Font("Segoe UI", 30F)
        lblCheck.ForeColor = Color.ForestGreen
        lblCheck.Location = New Point(256, 151)
        lblCheck.Margin = New Padding(2, 0, 2, 0)
        lblCheck.Name = "lblCheck"
        lblCheck.Size = New Size(78, 54)
        lblCheck.TabIndex = 6
        lblCheck.Text = "✅"
        lblCheck.Visible = False
        ' 
        ' lblWelcome
        ' 
        lblWelcome.Font = New Font("Segoe UI", 12F)
        lblWelcome.ForeColor = Color.Gold
        lblWelcome.Location = New Point(127, 226)
        lblWelcome.Margin = New Padding(2, 0, 2, 0)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(321, 23)
        lblWelcome.TabIndex = 7
        lblWelcome.Text = "Welcome to Hotel Management System"
        lblWelcome.TextAlign = ContentAlignment.MiddleCenter
        lblWelcome.Visible = False
        ' 
        ' lblVersion
        ' 
        lblVersion.AutoSize = True
        lblVersion.Font = New Font("Segoe UI", 10F)
        lblVersion.ForeColor = Color.White
        lblVersion.Location = New Point(522, 265)
        lblVersion.Margin = New Padding(2, 0, 2, 0)
        lblVersion.Name = "lblVersion"
        lblVersion.Size = New Size(77, 19)
        lblVersion.TabIndex = 8
        lblVersion.Text = "Version 1.0"
        ' 
        ' lblCopyright
        ' 
        lblCopyright.AutoSize = True
        lblCopyright.ForeColor = Color.DarkGreen
        lblCopyright.Location = New Point(309, 265)
        lblCopyright.Margin = New Padding(2, 0, 2, 0)
        lblCopyright.Name = "lblCopyright"
        lblCopyright.Size = New Size(189, 15)
        lblCopyright.TabIndex = 9
        lblCopyright.Text = "©2026 Hotel Management System"
        ' 
        ' tmrAnimation
        ' 
        tmrAnimation.Interval = 60
        ' 
        ' frmSplash
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.CadetBlue
        ClientSize = New Size(640, 288)
        Controls.Add(lblCopyright)
        Controls.Add(lblVersion)
        Controls.Add(lblWelcome)
        Controls.Add(lblCheck)
        Controls.Add(picSpinner)
        Controls.Add(lblDots)
        Controls.Add(lblStatus)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        Controls.Add(pnlTopAccent)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(2, 2, 2, 2)
        Name = "frmSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Hotel Management System"
        CType(picSpinner, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlTopAccent As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblDots As Label
    Friend WithEvents picSpinner As PictureBox
    Friend WithEvents lblCheck As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblVersion As Label
    Friend WithEvents lblCopyright As Label
    Friend WithEvents tmrAnimation As Timer
End Class
