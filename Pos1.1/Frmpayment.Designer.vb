<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPayment
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lvPayment = New System.Windows.Forms.ListView()
        Me.colItemCode = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colDescription = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colQuantity = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colPrice = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colSubtotal = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.cmbPaymentMethod = New System.Windows.Forms.ComboBox()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.lblChange = New System.Windows.Forms.Label()
        Me.btnPay = New System.Windows.Forms.Button()
        Me.rtbReceipt = New System.Windows.Forms.RichTextBox()
        Me.pnlTop.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlTop
        '
        Me.pnlTop.BackColor = System.Drawing.Color.SlateGray
        Me.pnlTop.Controls.Add(Me.lblTitle)
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Location = New System.Drawing.Point(0, 0)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Size = New System.Drawing.Size(960, 50)
        Me.pnlTop.TabIndex = 0
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(15, 10)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(154, 32)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "💰 Payment"
        '
        'lvPayment
        '
        Me.lvPayment.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colItemCode, Me.colDescription, Me.colQuantity, Me.colPrice, Me.colSubtotal})
        Me.lvPayment.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lvPayment.FullRowSelect = True
        Me.lvPayment.GridLines = True
        Me.lvPayment.HideSelection = False
        Me.lvPayment.Location = New System.Drawing.Point(20, 70)
        Me.lvPayment.Name = "lvPayment"
        Me.lvPayment.Size = New System.Drawing.Size(600, 350)
        Me.lvPayment.TabIndex = 1
        Me.lvPayment.UseCompatibleStateImageBehavior = False
        Me.lvPayment.View = System.Windows.Forms.View.Details
        '
        'colItemCode
        '
        Me.colItemCode.Text = "Item Code"
        Me.colItemCode.Width = 100
        '
        'colDescription
        '
        Me.colDescription.Text = "Description"
        Me.colDescription.Width = 200
        '
        'colQuantity
        '
        Me.colQuantity.Text = "Qty"
        '
        'colPrice
        '
        Me.colPrice.Text = "Price"
        Me.colPrice.Width = 100
        '
        'colSubtotal
        '
        Me.colSubtotal.Text = "Subtotal"
        Me.colSubtotal.Width = 100
        '
        'lblTotal
        '
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotal.Location = New System.Drawing.Point(234, 432)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(134, 25)
        Me.lblTotal.TabIndex = 5
        Me.lblTotal.Text = "Total: ₱0.00"
        Me.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'cmbPaymentMethod
        '
        Me.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPaymentMethod.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.cmbPaymentMethod.Items.AddRange(New Object() {"Cash", "GCash", "Credit Card"})
        Me.cmbPaymentMethod.Location = New System.Drawing.Point(20, 465)
        Me.cmbPaymentMethod.Name = "cmbPaymentMethod"
        Me.cmbPaymentMethod.Size = New System.Drawing.Size(180, 33)
        Me.cmbPaymentMethod.TabIndex = 2
        '
        'txtCash
        '
        Me.txtCash.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtCash.Location = New System.Drawing.Point(20, 427)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(180, 32)
        Me.txtCash.TabIndex = 3
        '
        'lblChange
        '
        Me.lblChange.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblChange.Location = New System.Drawing.Point(244, 465)
        Me.lblChange.Name = "lblChange"
        Me.lblChange.Size = New System.Drawing.Size(209, 36)
        Me.lblChange.TabIndex = 6
        Me.lblChange.Text = "Change: ₱0.00"
        '
        'btnPay
        '
        Me.btnPay.BackColor = System.Drawing.Color.SeaGreen
        Me.btnPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPay.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnPay.ForeColor = System.Drawing.Color.White
        Me.btnPay.Location = New System.Drawing.Point(449, 430)
        Me.btnPay.Name = "btnPay"
        Me.btnPay.Size = New System.Drawing.Size(171, 60)
        Me.btnPay.TabIndex = 4
        Me.btnPay.Text = "💵 Pay"
        Me.btnPay.UseVisualStyleBackColor = False
        '
        'rtbReceipt
        '
        Me.rtbReceipt.Font = New System.Drawing.Font("Consolas", 10.0!)
        Me.rtbReceipt.Location = New System.Drawing.Point(640, 70)
        Me.rtbReceipt.Name = "rtbReceipt"
        Me.rtbReceipt.ReadOnly = True
        Me.rtbReceipt.Size = New System.Drawing.Size(300, 420)
        Me.rtbReceipt.TabIndex = 7
        Me.rtbReceipt.Text = ""
        '
        'frmPayment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(960, 510)
        Me.Controls.Add(Me.rtbReceipt)
        Me.Controls.Add(Me.btnPay)
        Me.Controls.Add(Me.lblChange)
        Me.Controls.Add(Me.txtCash)
        Me.Controls.Add(Me.cmbPaymentMethod)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.lvPayment)
        Me.Controls.Add(Me.pnlTop)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "frmPayment"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Payment"
        Me.pnlTop.ResumeLayout(False)
        Me.pnlTop.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlTop As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lvPayment As ListView
    Friend WithEvents colItemCode As ColumnHeader
    Friend WithEvents colDescription As ColumnHeader
    Friend WithEvents colQuantity As ColumnHeader
    Friend WithEvents colPrice As ColumnHeader
    Friend WithEvents colSubtotal As ColumnHeader
    Friend WithEvents lblTotal As Label
    Friend WithEvents cmbPaymentMethod As ComboBox
    Friend WithEvents txtCash As TextBox
    Friend WithEvents lblChange As Label
    Friend WithEvents btnPay As Button
    Friend WithEvents rtbReceipt As RichTextBox
End Class
