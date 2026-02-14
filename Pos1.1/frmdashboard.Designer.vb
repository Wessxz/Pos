<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmdashboard
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.mainPanel = New System.Windows.Forms.Panel()
        Me.cardInventory = New System.Windows.Forms.Panel()
        Me.lblInventory = New System.Windows.Forms.Label()
        Me.lblInventoryValue = New System.Windows.Forms.Label()
        Me.cardLowStock = New System.Windows.Forms.Panel()
        Me.lblLowStock = New System.Windows.Forms.Label()
        Me.lblLowStockValue = New System.Windows.Forms.Label()
        Me.cardTotalProducts = New System.Windows.Forms.Panel()
        Me.lblTotalProducts = New System.Windows.Forms.Label()
        Me.lblTotalProductsValue = New System.Windows.Forms.Label()
        Me.cardSalesToday = New System.Windows.Forms.Panel()
        Me.lblSalesToday = New System.Windows.Forms.Label()
        Me.lblSalesTodayValue = New System.Windows.Forms.Label()
        Me.cardUsers = New System.Windows.Forms.Panel()
        Me.lblUsers = New System.Windows.Forms.Label()
        Me.lblUsersValue = New System.Windows.Forms.Label()
        Me.cardTopSeller = New System.Windows.Forms.Panel()
        Me.lblTopSeller = New System.Windows.Forms.Label()
        Me.lblTopSellerValue = New System.Windows.Forms.Label()
        Me.mainPanel.SuspendLayout()
        Me.cardInventory.SuspendLayout()
        Me.cardLowStock.SuspendLayout()
        Me.cardTotalProducts.SuspendLayout()
        Me.cardSalesToday.SuspendLayout()
        Me.cardUsers.SuspendLayout()
        Me.cardTopSeller.SuspendLayout()
        Me.SuspendLayout()
        '
        'mainPanel
        '
        Me.mainPanel.AutoScroll = True
        Me.mainPanel.BackColor = System.Drawing.Color.White
        Me.mainPanel.Controls.Add(Me.cardInventory)
        Me.mainPanel.Controls.Add(Me.cardLowStock)
        Me.mainPanel.Controls.Add(Me.cardTotalProducts)
        Me.mainPanel.Controls.Add(Me.cardSalesToday)
        Me.mainPanel.Controls.Add(Me.cardUsers)
        Me.mainPanel.Controls.Add(Me.cardTopSeller)
        Me.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.mainPanel.Location = New System.Drawing.Point(0, 0)
        Me.mainPanel.Name = "mainPanel"
        Me.mainPanel.Padding = New System.Windows.Forms.Padding(20)
        Me.mainPanel.Size = New System.Drawing.Size(1074, 594)
        Me.mainPanel.TabIndex = 0
        '
        'cardInventory
        '
        Me.cardInventory.BackColor = System.Drawing.Color.SlateGray
        Me.cardInventory.Controls.Add(Me.lblInventory)
        Me.cardInventory.Controls.Add(Me.lblInventoryValue)
        Me.cardInventory.Location = New System.Drawing.Point(86, 26)
        Me.cardInventory.Name = "cardInventory"
        Me.cardInventory.Size = New System.Drawing.Size(216, 116)
        Me.cardInventory.TabIndex = 0
        '
        'lblInventory
        '
        Me.lblInventory.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblInventory.ForeColor = System.Drawing.Color.White
        Me.lblInventory.Location = New System.Drawing.Point(0, 4)
        Me.lblInventory.Name = "lblInventory"
        Me.lblInventory.Size = New System.Drawing.Size(96, 19)
        Me.lblInventory.TabIndex = 0
        Me.lblInventory.Text = "Inventory Value"
        '
        'lblInventoryValue
        '
        Me.lblInventoryValue.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblInventoryValue.ForeColor = System.Drawing.Color.White
        Me.lblInventoryValue.Location = New System.Drawing.Point(10, 49)
        Me.lblInventoryValue.Name = "lblInventoryValue"
        Me.lblInventoryValue.Size = New System.Drawing.Size(180, 40)
        Me.lblInventoryValue.TabIndex = 1
        Me.lblInventoryValue.Text = "₱0.00"
        '
        'cardLowStock
        '
        Me.cardLowStock.BackColor = System.Drawing.Color.LightSlateGray
        Me.cardLowStock.Controls.Add(Me.lblLowStock)
        Me.cardLowStock.Controls.Add(Me.lblLowStockValue)
        Me.cardLowStock.Location = New System.Drawing.Point(326, 26)
        Me.cardLowStock.Name = "cardLowStock"
        Me.cardLowStock.Size = New System.Drawing.Size(216, 116)
        Me.cardLowStock.TabIndex = 1
        '
        'lblLowStock
        '
        Me.lblLowStock.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblLowStock.ForeColor = System.Drawing.Color.White
        Me.lblLowStock.Location = New System.Drawing.Point(0, 4)
        Me.lblLowStock.Name = "lblLowStock"
        Me.lblLowStock.Size = New System.Drawing.Size(96, 19)
        Me.lblLowStock.TabIndex = 0
        Me.lblLowStock.Text = "Low Stock Items"
        '
        'lblLowStockValue
        '
        Me.lblLowStockValue.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblLowStockValue.ForeColor = System.Drawing.Color.White
        Me.lblLowStockValue.Location = New System.Drawing.Point(10, 49)
        Me.lblLowStockValue.Name = "lblLowStockValue"
        Me.lblLowStockValue.Size = New System.Drawing.Size(147, 40)
        Me.lblLowStockValue.TabIndex = 1
        Me.lblLowStockValue.Text = "0 items"
        '
        'cardTotalProducts
        '
        Me.cardTotalProducts.BackColor = System.Drawing.Color.SlateGray
        Me.cardTotalProducts.Controls.Add(Me.lblTotalProducts)
        Me.cardTotalProducts.Controls.Add(Me.lblTotalProductsValue)
        Me.cardTotalProducts.Location = New System.Drawing.Point(566, 26)
        Me.cardTotalProducts.Name = "cardTotalProducts"
        Me.cardTotalProducts.Size = New System.Drawing.Size(216, 116)
        Me.cardTotalProducts.TabIndex = 2
        '
        'lblTotalProducts
        '
        Me.lblTotalProducts.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalProducts.ForeColor = System.Drawing.Color.White
        Me.lblTotalProducts.Location = New System.Drawing.Point(0, 4)
        Me.lblTotalProducts.Name = "lblTotalProducts"
        Me.lblTotalProducts.Size = New System.Drawing.Size(96, 19)
        Me.lblTotalProducts.TabIndex = 0
        Me.lblTotalProducts.Text = "Total Products"
        '
        'lblTotalProductsValue
        '
        Me.lblTotalProductsValue.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalProductsValue.ForeColor = System.Drawing.Color.White
        Me.lblTotalProductsValue.Location = New System.Drawing.Point(10, 49)
        Me.lblTotalProductsValue.Name = "lblTotalProductsValue"
        Me.lblTotalProductsValue.Size = New System.Drawing.Size(145, 40)
        Me.lblTotalProductsValue.TabIndex = 1
        Me.lblTotalProductsValue.Text = "0 items"
        '
        'cardSalesToday
        '
        Me.cardSalesToday.BackColor = System.Drawing.Color.LightSlateGray
        Me.cardSalesToday.Controls.Add(Me.lblSalesToday)
        Me.cardSalesToday.Controls.Add(Me.lblSalesTodayValue)
        Me.cardSalesToday.Location = New System.Drawing.Point(86, 166)
        Me.cardSalesToday.Name = "cardSalesToday"
        Me.cardSalesToday.Size = New System.Drawing.Size(216, 116)
        Me.cardSalesToday.TabIndex = 3
        '
        'lblSalesToday
        '
        Me.lblSalesToday.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblSalesToday.ForeColor = System.Drawing.Color.White
        Me.lblSalesToday.Location = New System.Drawing.Point(0, 4)
        Me.lblSalesToday.Name = "lblSalesToday"
        Me.lblSalesToday.Size = New System.Drawing.Size(96, 19)
        Me.lblSalesToday.TabIndex = 0
        Me.lblSalesToday.Text = "Sales Today"
        '
        'lblSalesTodayValue
        '
        Me.lblSalesTodayValue.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblSalesTodayValue.ForeColor = System.Drawing.Color.White
        Me.lblSalesTodayValue.Location = New System.Drawing.Point(10, 49)
        Me.lblSalesTodayValue.Name = "lblSalesTodayValue"
        Me.lblSalesTodayValue.Size = New System.Drawing.Size(180, 43)
        Me.lblSalesTodayValue.TabIndex = 1
        Me.lblSalesTodayValue.Text = "₱0.00"
        '
        'cardUsers
        '
        Me.cardUsers.BackColor = System.Drawing.Color.SlateGray
        Me.cardUsers.Controls.Add(Me.lblUsers)
        Me.cardUsers.Controls.Add(Me.lblUsersValue)
        Me.cardUsers.Location = New System.Drawing.Point(326, 166)
        Me.cardUsers.Name = "cardUsers"
        Me.cardUsers.Size = New System.Drawing.Size(216, 116)
        Me.cardUsers.TabIndex = 4
        '
        'lblUsers
        '
        Me.lblUsers.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblUsers.ForeColor = System.Drawing.Color.White
        Me.lblUsers.Location = New System.Drawing.Point(0, 4)
        Me.lblUsers.Name = "lblUsers"
        Me.lblUsers.Size = New System.Drawing.Size(96, 19)
        Me.lblUsers.TabIndex = 0
        Me.lblUsers.Text = "Users Count"
        '
        'lblUsersValue
        '
        Me.lblUsersValue.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblUsersValue.ForeColor = System.Drawing.Color.White
        Me.lblUsersValue.Location = New System.Drawing.Point(10, 49)
        Me.lblUsersValue.Name = "lblUsersValue"
        Me.lblUsersValue.Size = New System.Drawing.Size(147, 43)
        Me.lblUsersValue.TabIndex = 1
        Me.lblUsersValue.Text = "0 users"
        '
        'cardTopSeller
        '
        Me.cardTopSeller.BackColor = System.Drawing.Color.LightSlateGray
        Me.cardTopSeller.Controls.Add(Me.lblTopSeller)
        Me.cardTopSeller.Controls.Add(Me.lblTopSellerValue)
        Me.cardTopSeller.Location = New System.Drawing.Point(566, 166)
        Me.cardTopSeller.Name = "cardTopSeller"
        Me.cardTopSeller.Size = New System.Drawing.Size(216, 116)
        Me.cardTopSeller.TabIndex = 5
        '
        'lblTopSeller
        '
        Me.lblTopSeller.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblTopSeller.ForeColor = System.Drawing.Color.White
        Me.lblTopSeller.Location = New System.Drawing.Point(0, 4)
        Me.lblTopSeller.Name = "lblTopSeller"
        Me.lblTopSeller.Size = New System.Drawing.Size(96, 19)
        Me.lblTopSeller.TabIndex = 0
        Me.lblTopSeller.Text = "Top Selling Product"
        '
        'lblTopSellerValue
        '
        Me.lblTopSellerValue.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblTopSellerValue.ForeColor = System.Drawing.Color.White
        Me.lblTopSellerValue.Location = New System.Drawing.Point(10, 49)
        Me.lblTopSellerValue.Name = "lblTopSellerValue"
        Me.lblTopSellerValue.Size = New System.Drawing.Size(145, 43)
        Me.lblTopSellerValue.TabIndex = 1
        Me.lblTopSellerValue.Text = "-"
        '
        'frmdashboard
        '
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1074, 594)
        Me.Controls.Add(Me.mainPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmdashboard"
        Me.Text = "Dashboard"
        Me.mainPanel.ResumeLayout(False)
        Me.cardInventory.ResumeLayout(False)
        Me.cardLowStock.ResumeLayout(False)
        Me.cardTotalProducts.ResumeLayout(False)
        Me.cardSalesToday.ResumeLayout(False)
        Me.cardUsers.ResumeLayout(False)
        Me.cardTopSeller.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    ' --- Controls ---
    Friend WithEvents mainPanel As Panel

    Friend WithEvents cardInventory As Panel
    Friend WithEvents lblInventory As Label
    Friend WithEvents lblInventoryValue As Label

    Friend WithEvents cardLowStock As Panel
    Friend WithEvents lblLowStock As Label
    Friend WithEvents lblLowStockValue As Label

    Friend WithEvents cardTotalProducts As Panel
    Friend WithEvents lblTotalProducts As Label
    Friend WithEvents lblTotalProductsValue As Label

    Friend WithEvents cardSalesToday As Panel
    Friend WithEvents lblSalesToday As Label
    Friend WithEvents lblSalesTodayValue As Label

    Friend WithEvents cardUsers As Panel
    Friend WithEvents lblUsers As Label
    Friend WithEvents lblUsersValue As Label

    Friend WithEvents cardTopSeller As Panel
    Friend WithEvents lblTopSeller As Label
    Friend WithEvents lblTopSellerValue As Label
End Class
