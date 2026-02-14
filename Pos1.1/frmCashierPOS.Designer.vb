<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmCashierPOS
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer
    Friend WithEvents pnlCategories As FlowLayoutPanel
    Friend WithEvents pnlProducts As FlowLayoutPanel
    Friend WithEvents pnlCart As Panel
    Friend WithEvents dgvCart As DataGridView
    Friend WithEvents lblTotal As Label
    Friend WithEvents txtCash As TextBox
    Friend WithEvents lblChange As Label
    Friend WithEvents btnPay As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnlogout As Button
    Friend WithEvents btnUpdateSelected As Button
    Friend WithEvents txtItemName As TextBox
    Friend WithEvents txtQuantity As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents txtSubtotal As TextBox
    Friend WithEvents lblItemName As Label
    Friend WithEvents lblQuantity As Label
    Friend WithEvents lblPrice As Label
    Friend WithEvents lblSubtotal As Label

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlCategories = New System.Windows.Forms.FlowLayoutPanel()
        Me.pnlProducts = New System.Windows.Forms.FlowLayoutPanel()
        Me.pnlCart = New System.Windows.Forms.Panel()
        Me.btndelete = New System.Windows.Forms.Button()
        Me.lblItemName = New System.Windows.Forms.Label()
        Me.lblQuantity = New System.Windows.Forms.Label()
        Me.lblPrice = New System.Windows.Forms.Label()
        Me.lblSubtotal = New System.Windows.Forms.Label()
        Me.txtItemName = New System.Windows.Forms.TextBox()
        Me.txtQuantity = New System.Windows.Forms.TextBox()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.txtSubtotal = New System.Windows.Forms.TextBox()
        Me.btnUpdateSelected = New System.Windows.Forms.Button()
        Me.dgvCart = New System.Windows.Forms.DataGridView()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.lblChange = New System.Windows.Forms.Label()
        Me.btnPay = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnlogout = New System.Windows.Forms.Button()
        Me.pnlCart.SuspendLayout()
        CType(Me.dgvCart, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlCategories
        '
        Me.pnlCategories.AutoScroll = True
        Me.pnlCategories.BackColor = System.Drawing.Color.LightGray
        Me.pnlCategories.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlCategories.Location = New System.Drawing.Point(0, 0)
        Me.pnlCategories.Name = "pnlCategories"
        Me.pnlCategories.Size = New System.Drawing.Size(200, 700)
        Me.pnlCategories.TabIndex = 1
        '
        'pnlProducts
        '
        Me.pnlProducts.AutoScroll = True
        Me.pnlProducts.BackColor = System.Drawing.Color.WhiteSmoke
        Me.pnlProducts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlProducts.Location = New System.Drawing.Point(200, 0)
        Me.pnlProducts.Name = "pnlProducts"
        Me.pnlProducts.Size = New System.Drawing.Size(600, 700)
        Me.pnlProducts.TabIndex = 0
        '
        'pnlCart
        '
        Me.pnlCart.BackColor = System.Drawing.Color.DarkGray
        Me.pnlCart.Controls.Add(Me.btndelete)
        Me.pnlCart.Controls.Add(Me.lblItemName)
        Me.pnlCart.Controls.Add(Me.lblQuantity)
        Me.pnlCart.Controls.Add(Me.lblPrice)
        Me.pnlCart.Controls.Add(Me.lblSubtotal)
        Me.pnlCart.Controls.Add(Me.txtItemName)
        Me.pnlCart.Controls.Add(Me.txtQuantity)
        Me.pnlCart.Controls.Add(Me.txtPrice)
        Me.pnlCart.Controls.Add(Me.txtSubtotal)
        Me.pnlCart.Controls.Add(Me.btnUpdateSelected)
        Me.pnlCart.Controls.Add(Me.dgvCart)
        Me.pnlCart.Controls.Add(Me.lblTotal)
        Me.pnlCart.Controls.Add(Me.txtCash)
        Me.pnlCart.Controls.Add(Me.lblChange)
        Me.pnlCart.Controls.Add(Me.btnPay)
        Me.pnlCart.Controls.Add(Me.btnClear)
        Me.pnlCart.Controls.Add(Me.btnlogout)
        Me.pnlCart.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlCart.Location = New System.Drawing.Point(800, 0)
        Me.pnlCart.Name = "pnlCart"
        Me.pnlCart.Size = New System.Drawing.Size(400, 700)
        Me.pnlCart.TabIndex = 2
        '
        'btndelete
        '
        Me.btndelete.BackColor = System.Drawing.Color.Orange
        Me.btndelete.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btndelete.ForeColor = System.Drawing.Color.White
        Me.btndelete.Location = New System.Drawing.Point(200, 496)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(180, 46)
        Me.btndelete.TabIndex = 16
        Me.btndelete.Text = "Delete"
        Me.btndelete.UseVisualStyleBackColor = False
        '
        'lblItemName
        '
        Me.lblItemName.Location = New System.Drawing.Point(10, 220)
        Me.lblItemName.Name = "lblItemName"
        Me.lblItemName.Size = New System.Drawing.Size(80, 25)
        Me.lblItemName.TabIndex = 0
        Me.lblItemName.Text = "Item:"
        '
        'lblQuantity
        '
        Me.lblQuantity.Location = New System.Drawing.Point(10, 250)
        Me.lblQuantity.Name = "lblQuantity"
        Me.lblQuantity.Size = New System.Drawing.Size(80, 25)
        Me.lblQuantity.TabIndex = 1
        Me.lblQuantity.Text = "Quantity:"
        '
        'lblPrice
        '
        Me.lblPrice.Location = New System.Drawing.Point(10, 280)
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.Size = New System.Drawing.Size(80, 25)
        Me.lblPrice.TabIndex = 2
        Me.lblPrice.Text = "Price:"
        '
        'lblSubtotal
        '
        Me.lblSubtotal.Location = New System.Drawing.Point(200, 280)
        Me.lblSubtotal.Name = "lblSubtotal"
        Me.lblSubtotal.Size = New System.Drawing.Size(80, 25)
        Me.lblSubtotal.TabIndex = 3
        Me.lblSubtotal.Text = "Subtotal:"
        '
        'txtItemName
        '
        Me.txtItemName.Location = New System.Drawing.Point(100, 220)
        Me.txtItemName.Name = "txtItemName"
        Me.txtItemName.ReadOnly = True
        Me.txtItemName.Size = New System.Drawing.Size(280, 22)
        Me.txtItemName.TabIndex = 4
        '
        'txtQuantity
        '
        Me.txtQuantity.Location = New System.Drawing.Point(100, 250)
        Me.txtQuantity.Name = "txtQuantity"
        Me.txtQuantity.Size = New System.Drawing.Size(80, 22)
        Me.txtQuantity.TabIndex = 5
        '
        'txtPrice
        '
        Me.txtPrice.Location = New System.Drawing.Point(100, 280)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(80, 22)
        Me.txtPrice.TabIndex = 6
        '
        'txtSubtotal
        '
        Me.txtSubtotal.Location = New System.Drawing.Point(280, 280)
        Me.txtSubtotal.Name = "txtSubtotal"
        Me.txtSubtotal.ReadOnly = True
        Me.txtSubtotal.Size = New System.Drawing.Size(100, 22)
        Me.txtSubtotal.TabIndex = 7
        '
        'btnUpdateSelected
        '
        Me.btnUpdateSelected.BackColor = System.Drawing.Color.Orange
        Me.btnUpdateSelected.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnUpdateSelected.ForeColor = System.Drawing.Color.White
        Me.btnUpdateSelected.Location = New System.Drawing.Point(10, 496)
        Me.btnUpdateSelected.Name = "btnUpdateSelected"
        Me.btnUpdateSelected.Size = New System.Drawing.Size(180, 46)
        Me.btnUpdateSelected.TabIndex = 8
        Me.btnUpdateSelected.Text = "Update"
        Me.btnUpdateSelected.UseVisualStyleBackColor = False
        '
        'dgvCart
        '
        Me.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvCart.Location = New System.Drawing.Point(10, 10)
        Me.dgvCart.Name = "dgvCart"
        Me.dgvCart.RowHeadersWidth = 51
        Me.dgvCart.Size = New System.Drawing.Size(380, 200)
        Me.dgvCart.TabIndex = 9
        '
        'lblTotal
        '
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotal.Location = New System.Drawing.Point(10, 320)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(232, 37)
        Me.lblTotal.TabIndex = 10
        Me.lblTotal.Text = "Total: ₱0.00"
        '
        'txtCash
        '
        Me.txtCash.Font = New System.Drawing.Font("Segoe UI", 14.0!)
        Me.txtCash.Location = New System.Drawing.Point(10, 360)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(180, 39)
        Me.txtCash.TabIndex = 11
        Me.txtCash.Text = "0.00"
        '
        'lblChange
        '
        Me.lblChange.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblChange.Location = New System.Drawing.Point(10, 400)
        Me.lblChange.Name = "lblChange"
        Me.lblChange.Size = New System.Drawing.Size(232, 37)
        Me.lblChange.TabIndex = 12
        Me.lblChange.Text = "Change: ₱0.00"
        '
        'btnPay
        '
        Me.btnPay.BackColor = System.Drawing.Color.Green
        Me.btnPay.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.btnPay.ForeColor = System.Drawing.Color.White
        Me.btnPay.Location = New System.Drawing.Point(10, 440)
        Me.btnPay.Name = "btnPay"
        Me.btnPay.Size = New System.Drawing.Size(180, 50)
        Me.btnPay.TabIndex = 13
        Me.btnPay.Text = "PAY"
        Me.btnPay.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.Red
        Me.btnClear.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.btnClear.ForeColor = System.Drawing.Color.White
        Me.btnClear.Location = New System.Drawing.Point(200, 440)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(180, 50)
        Me.btnClear.TabIndex = 14
        Me.btnClear.Text = "CLEAR"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnlogout
        '
        Me.btnlogout.BackColor = System.Drawing.Color.DarkRed
        Me.btnlogout.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.btnlogout.ForeColor = System.Drawing.Color.White
        Me.btnlogout.Location = New System.Drawing.Point(10, 600)
        Me.btnlogout.Name = "btnlogout"
        Me.btnlogout.Size = New System.Drawing.Size(370, 50)
        Me.btnlogout.TabIndex = 15
        Me.btnlogout.Text = "LOGOUT"
        Me.btnlogout.UseVisualStyleBackColor = False
        '
        'frmCashierPOS
        '
        Me.ClientSize = New System.Drawing.Size(1200, 700)
        Me.Controls.Add(Me.pnlProducts)
        Me.Controls.Add(Me.pnlCategories)
        Me.Controls.Add(Me.pnlCart)
        Me.Name = "frmCashierPOS"
        Me.Text = "Modern Cashier POS"
        Me.pnlCart.ResumeLayout(False)
        Me.pnlCart.PerformLayout()
        CType(Me.dgvCart, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btndelete As Button
End Class
