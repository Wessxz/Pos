<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmmain
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.PanelSidebar = New System.Windows.Forms.Panel()
        Me.btnUser = New System.Windows.Forms.Button()
        Me.btnSales = New System.Windows.Forms.Button()
        Me.btnProducts = New System.Windows.Forms.Button()
        Me.btnDashboard = New System.Windows.Forms.Button()
        Me.PanelTop = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblRole = New System.Windows.Forms.Label()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.PanelMain = New System.Windows.Forms.Panel()
        Me.PanelSidebar.SuspendLayout()
        Me.PanelTop.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelSidebar
        '
        Me.PanelSidebar.BackColor = System.Drawing.Color.FromArgb(44, 62, 80) ' Dark Gray
        Me.PanelSidebar.Controls.Add(Me.btnUser)
        Me.PanelSidebar.Controls.Add(Me.btnSales)
        Me.PanelSidebar.Controls.Add(Me.btnProducts)
        Me.PanelSidebar.Controls.Add(Me.btnDashboard)
        Me.PanelSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.PanelSidebar.Location = New System.Drawing.Point(0, 0)
        Me.PanelSidebar.Name = "PanelSidebar"
        Me.PanelSidebar.Size = New System.Drawing.Size(200, 600)
        Me.PanelSidebar.TabIndex = 2
        '
        'btnUser
        '
        Me.btnUser.BackColor = Color.FromArgb(52, 73, 94) ' Slightly lighter gray
        Me.btnUser.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnUser.FlatStyle = FlatStyle.Flat
        Me.btnUser.FlatAppearance.BorderSize = 0
        Me.btnUser.ForeColor = Color.White
        Me.btnUser.Location = New System.Drawing.Point(0, 150)
        Me.btnUser.Name = "btnUser"
        Me.btnUser.Size = New System.Drawing.Size(200, 50)
        Me.btnUser.TabIndex = 0
        Me.btnUser.Text = "User Management"
        Me.btnUser.UseVisualStyleBackColor = False
        '
        'btnSales
        '
        Me.btnSales.BackColor = Color.FromArgb(52, 73, 94)
        Me.btnSales.Dock = DockStyle.Top
        Me.btnSales.FlatStyle = FlatStyle.Flat
        Me.btnSales.FlatAppearance.BorderSize = 0
        Me.btnSales.ForeColor = Color.White
        Me.btnSales.Location = New System.Drawing.Point(0, 100)
        Me.btnSales.Name = "btnSales"
        Me.btnSales.Size = New System.Drawing.Size(200, 50)
        Me.btnSales.TabIndex = 2
        Me.btnSales.Text = "Sales"
        Me.btnSales.UseVisualStyleBackColor = False
        '
        'btnProducts
        '
        Me.btnProducts.BackColor = Color.FromArgb(52, 73, 94)
        Me.btnProducts.Dock = DockStyle.Top
        Me.btnProducts.FlatStyle = FlatStyle.Flat
        Me.btnProducts.FlatAppearance.BorderSize = 0
        Me.btnProducts.ForeColor = Color.White
        Me.btnProducts.Location = New System.Drawing.Point(0, 50)
        Me.btnProducts.Name = "btnProducts"
        Me.btnProducts.Size = New System.Drawing.Size(200, 50)
        Me.btnProducts.TabIndex = 3
        Me.btnProducts.Text = "Products"
        Me.btnProducts.UseVisualStyleBackColor = False
        '
        'btnDashboard
        '
        Me.btnDashboard.BackColor = Color.FromArgb(52, 73, 94)
        Me.btnDashboard.Dock = DockStyle.Top
        Me.btnDashboard.FlatStyle = FlatStyle.Flat
        Me.btnDashboard.FlatAppearance.BorderSize = 0
        Me.btnDashboard.ForeColor = Color.White
        Me.btnDashboard.Location = New System.Drawing.Point(0, 0)
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Size = New System.Drawing.Size(200, 50)
        Me.btnDashboard.TabIndex = 4
        Me.btnDashboard.Text = "Dashboard"
        Me.btnDashboard.UseVisualStyleBackColor = False
        '
        'PanelTop
        '
        Me.PanelTop.BackColor = Color.FromArgb(189, 195, 199) ' Light gray top bar
        Me.PanelTop.Controls.Add(Me.lblTitle)
        Me.PanelTop.Controls.Add(Me.lblRole)
        Me.PanelTop.Controls.Add(Me.btnLogout)
        Me.PanelTop.Dock = DockStyle.Top
        Me.PanelTop.Location = New System.Drawing.Point(200, 0)
        Me.PanelTop.Name = "PanelTop"
        Me.PanelTop.Size = New System.Drawing.Size(1044, 60)
        Me.PanelTop.TabIndex = 1
        '
        'lblTitle
        '
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, FontStyle.Bold)
        Me.lblTitle.ForeColor = Color.FromArgb(44, 62, 80)
        Me.lblTitle.Location = New System.Drawing.Point(10, 15)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(137, 35)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Dashboard"
        '
        'lblRole
        '
        Me.lblRole.ForeColor = Color.FromArgb(44, 62, 80)
        Me.lblRole.Location = New System.Drawing.Point(800, 20)
        Me.lblRole.Name = "lblRole"
        Me.lblRole.Size = New System.Drawing.Size(100, 23)
        Me.lblRole.TabIndex = 1
        Me.lblRole.Text = "Role: Admin"
        '
        'btnLogout
        '
        Me.btnLogout.BackColor = Color.IndianRed
        Me.btnLogout.FlatStyle = FlatStyle.Flat
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.ForeColor = Color.White
        Me.btnLogout.Location = New System.Drawing.Point(900, 15)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(80, 30)
        Me.btnLogout.TabIndex = 2
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'PanelMain
        '
        Me.PanelMain.BackColor = Color.FromArgb(236, 240, 241) ' Very light gray main area
        Me.PanelMain.Dock = DockStyle.Fill
        Me.PanelMain.Location = New System.Drawing.Point(200, 60)
        Me.PanelMain.Name = "PanelMain"
        Me.PanelMain.Size = New System.Drawing.Size(1044, 540)
        Me.PanelMain.TabIndex = 0
        '
        'frmmain
        '
        Me.ClientSize = New System.Drawing.Size(1244, 600)
        Me.Controls.Add(Me.PanelMain)
        Me.Controls.Add(Me.PanelTop)
        Me.Controls.Add(Me.PanelSidebar)
        Me.Name = "frmmain"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "POS Main"
        Me.PanelSidebar.ResumeLayout(False)
        Me.PanelTop.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnProducts As Button
    Friend WithEvents btnSales As Button
    Friend WithEvents btnUser As Button
    Friend WithEvents PanelTop As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblRole As Label
    Friend WithEvents btnLogout As Button
    Friend WithEvents PanelMain As Panel
End Class
