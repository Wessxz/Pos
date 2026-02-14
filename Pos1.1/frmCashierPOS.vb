Imports MySql.Data.MySqlClient

Public Class frmCashierPOS

    Private dtCart As New DataTable()
    Private currentUserID As Integer = dbconnection.currentUserID ' use the module property

    ' ------------------- Form Load -------------------
    Private Sub frmCashierPOS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeCart()
        LoadCategories()
        LoadProducts()
        UpdateTotals()
    End Sub

    ' ------------------- Initialize Cart -------------------
    Private Sub InitializeCart()
        dtCart = New DataTable()
        dtCart.Columns.Add("ProductID", GetType(Integer))
        dtCart.Columns.Add("ItemName", GetType(String))
        dtCart.Columns.Add("Quantity", GetType(Integer))
        dtCart.Columns.Add("Price", GetType(Decimal))
        dtCart.Columns.Add("Subtotal", GetType(Decimal))
        dtCart.Columns.Add("Stock", GetType(Integer))

        dgvCart.DataSource = dtCart
        dgvCart.Columns("ProductID").Visible = False
        dgvCart.Columns("Stock").Visible = False
        dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' Clear TextBoxes
        txtItemName.Text = ""
        txtQuantity.Text = ""
        txtPrice.Text = ""
        txtSubtotal.Text = ""
    End Sub

    ' ------------------- Load Categories -------------------
    Private Sub LoadCategories()
        pnlCategories.Controls.Clear()
        Try
            Using conn As MySqlConnection = dbconnection.GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand("SELECT DISTINCT Category FROM products", conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim btn As New Button()
                            btn.Text = reader("Category").ToString()
                            btn.Tag = reader("Category")
                            btn.Width = 180
                            btn.Height = 60
                            btn.Font = New Font("Segoe UI", 12, FontStyle.Bold)
                            btn.BackColor = Color.LightGray
                            AddHandler btn.Click, AddressOf CategoryButton_Click
                            pnlCategories.Controls.Add(btn)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading categories: " & ex.Message)
        End Try
    End Sub

    ' ------------------- Load Products -------------------
    Private Sub LoadProducts(Optional category As String = "")
        pnlProducts.Controls.Clear()
        Try
            Using conn As MySqlConnection = dbconnection.GetConnection()
                conn.Open()
                Dim query As String = "SELECT ProductID, ItemName, Price, Stock FROM products"
                If category <> "" Then query &= " WHERE Category=@cat"

                Using cmd As New MySqlCommand(query, conn)
                    If category <> "" Then cmd.Parameters.AddWithValue("@cat", category)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim btn As New Button()
                            btn.Tag = New With {Key .ID = reader("ProductID"), Key .Stock = reader("Stock")}
                            btn.Text = reader("ItemName") & vbCrLf & "₱" & reader("Price") & vbCrLf & "Stock: " & reader("Stock")
                            btn.Width = 180
                            btn.Height = 80
                            btn.Font = New Font("Segoe UI", 10, FontStyle.Bold)
                            btn.BackColor = Color.LightBlue
                            AddHandler btn.Click, AddressOf ProductButton_Click
                            pnlProducts.Controls.Add(btn)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading products: " & ex.Message)
        End Try
    End Sub

    ' ------------------- Category Button Click -------------------
    Private Sub CategoryButton_Click(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        LoadProducts(btn.Tag.ToString())
    End Sub

    ' ------------------- Product Button Click -------------------
    Private Sub ProductButton_Click(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        Dim productData = btn.Tag
        Dim productID As Integer = productData.ID
        Dim stock As Integer = productData.Stock

        Dim inputQty As String = InputBox("Enter quantity for " & btn.Text.Split(vbCrLf)(0) & " (Stock: " & stock & ")", "Quantity", "0")
        Dim qty As Integer = 0
        If Not Integer.TryParse(inputQty, qty) Then qty = 0
        If qty < 0 Then qty = 0
        If qty > stock Then qty = stock
        If qty = 0 Then Exit Sub

        ' Check if already in cart
        Dim rows() As DataRow = dtCart.Select("ProductID=" & productID)
        If rows.Length > 0 Then
            Dim newQty As Integer = rows(0)("Quantity") + qty
            If newQty > stock Then newQty = stock
            rows(0)("Quantity") = newQty
            rows(0)("Subtotal") = newQty * rows(0)("Price")
        Else
            ' Get product info from DB
            Try
                Using conn As MySqlConnection = dbconnection.GetConnection()
                    conn.Open()
                    Using cmd As New MySqlCommand("SELECT ItemName, Price, Stock FROM products WHERE ProductID=@id", conn)
                        cmd.Parameters.AddWithValue("@id", productID)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            If reader.Read() Then
                                dtCart.Rows.Add(productID, reader("ItemName").ToString(), qty, Convert.ToDecimal(reader("Price")), qty * Convert.ToDecimal(reader("Price")), Convert.ToInt32(reader("Stock")))
                            End If
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try
        End If

        UpdateTotals()
    End Sub

    ' ------------------- Grid Row Click -------------------
    Private Sub dgvCart_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCart.CellClick
        If e.RowIndex < 0 Then Exit Sub
        Dim row As DataGridViewRow = dgvCart.Rows(e.RowIndex)

        txtItemName.Text = row.Cells("ItemName").Value.ToString()
        txtQuantity.Text = row.Cells("Quantity").Value.ToString()
        txtPrice.Text = Convert.ToDecimal(row.Cells("Price").Value).ToString("N2")
        txtSubtotal.Text = Convert.ToDecimal(row.Cells("Subtotal").Value).ToString("N2")
    End Sub

    ' ------------------- Update Selected -------------------
    Private Sub btnUpdateSelected_Click(sender As Object, e As EventArgs) Handles btnUpdateSelected.Click
        If dgvCart.CurrentRow Is Nothing Then Exit Sub
        Dim row As DataRow = dtCart.Rows(dgvCart.CurrentRow.Index)
        Dim stock As Integer = row("Stock")
        Dim qty As Integer
        Dim price As Decimal

        If Not Integer.TryParse(txtQuantity.Text, qty) Then
            MessageBox.Show("Invalid quantity!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        If qty < 0 Then qty = 0
        If qty > stock Then qty = stock

        If Not Decimal.TryParse(txtPrice.Text, price) Then
            MessageBox.Show("Invalid price!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If qty = 0 Then
            dtCart.Rows.RemoveAt(dgvCart.CurrentRow.Index)
        Else
            row("ItemName") = txtItemName.Text
            row("Quantity") = qty
            row("Price") = price
            row("Subtotal") = qty * price
        End If

        UpdateTotals()
        txtItemName.Text = ""
        txtQuantity.Text = ""
        txtPrice.Text = ""
        txtSubtotal.Text = ""
    End Sub

    ' ------------------- Delete Selected -------------------
    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If dgvCart.CurrentRow Is Nothing Then Exit Sub
        Dim row As DataRow = dtCart.Rows(dgvCart.CurrentRow.Index)
        If MessageBox.Show("Delete " & row("ItemName") & " from cart?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            dtCart.Rows.RemoveAt(dgvCart.CurrentRow.Index)
            txtItemName.Text = ""
            txtQuantity.Text = ""
            txtPrice.Text = ""
            txtSubtotal.Text = ""
            UpdateTotals()
        End If
    End Sub

    ' ------------------- Update Totals -------------------
    Private Sub UpdateTotals()
        Dim total As Decimal = 0
        For Each row As DataRow In dtCart.Rows
            total += Convert.ToDecimal(row("Subtotal"))
        Next
        lblTotal.Text = "Total: ₱" & total.ToString("N2")
        UpdateChange()
    End Sub

    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged
        UpdateChange()
    End Sub

    Private Sub UpdateChange()
        Dim total As Decimal = 0
        Decimal.TryParse(lblTotal.Text.Replace("Total: ₱", ""), total)
        Dim cash As Decimal = 0
        Decimal.TryParse(txtCash.Text, cash)
        Dim change As Decimal = cash - total
        lblChange.Text = "Change: ₱" & If(change >= 0, change.ToString("N2"), "0.00")
    End Sub

    ' ------------------- PAY -------------------
    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        If dtCart.Rows.Count = 0 Then
            MessageBox.Show("Cart is empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim total As Decimal = 0
        Decimal.TryParse(lblTotal.Text.Replace("Total: ₱", ""), total)
        Dim cash As Decimal = 0
        Decimal.TryParse(txtCash.Text, cash)
        If cash < total Then
            MessageBox.Show("Cash not enough!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = dbconnection.GetConnection()
                conn.Open()
                Using tran As MySqlTransaction = conn.BeginTransaction()
                    ' Insert sale
                    Using cmdSale As New MySqlCommand("INSERT INTO sales (SaleDate, TotalAmount, PaymentMethod, UserID) VALUES (NOW(), @Total, @PaymentMethod, @UserID)", conn, tran)
                        cmdSale.Parameters.AddWithValue("@Total", total)
                        cmdSale.Parameters.AddWithValue("@PaymentMethod", "Cash")
                        cmdSale.Parameters.AddWithValue("@UserID", currentUserID)
                        cmdSale.ExecuteNonQuery()
                        Dim saleID As Long = cmdSale.LastInsertedId

                        ' Insert sale items & update stock
                        For Each row As DataRow In dtCart.Rows
                            Using cmdItem As New MySqlCommand("INSERT INTO saleitems (SaleID, ProductID, Quantity, Subtotal) VALUES (@SaleID, @ProductID, @Quantity, @Subtotal)", conn, tran)
                                cmdItem.Parameters.AddWithValue("@SaleID", saleID)
                                cmdItem.Parameters.AddWithValue("@ProductID", row("ProductID"))
                                cmdItem.Parameters.AddWithValue("@Quantity", row("Quantity"))
                                cmdItem.Parameters.AddWithValue("@Subtotal", row("Subtotal"))
                                cmdItem.ExecuteNonQuery()
                            End Using

                            Using cmdStock As New MySqlCommand("UPDATE products SET Stock = Stock - @Qty WHERE ProductID=@PID", conn, tran)
                                cmdStock.Parameters.AddWithValue("@Qty", row("Quantity"))
                                cmdStock.Parameters.AddWithValue("@PID", row("ProductID"))
                                cmdStock.ExecuteNonQuery()
                            End Using
                        Next
                    End Using
                    tran.Commit()
                End Using
            End Using

            MessageBox.Show("Payment successful! Change: ₱" & lblChange.Text.Replace("Change: ₱", ""), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            InitializeCart()
            txtCash.Text = "0.00"
            lblChange.Text = "Change: ₱0.00"
            LoadProducts()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    ' ------------------- CLEAR -------------------
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        InitializeCart()
        txtCash.Text = "0.00"
        lblChange.Text = "Change: ₱0.00"
    End Sub

    ' ------------------- LOGOUT -------------------
    ' In frmCashierPOS
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnlogout.Click
        LogoutCurrentUser()
        Me.Close()
    End Sub


    ' ------------------- Auto-update Subtotal -------------------
    Private Sub txtQuantity_TextChanged(sender As Object, e As EventArgs) Handles txtQuantity.TextChanged
        Dim qty As Integer = 0
        Dim price As Decimal = 0
        Integer.TryParse(txtQuantity.Text, qty)
        Decimal.TryParse(txtPrice.Text, price)
        txtSubtotal.Text = (qty * price).ToString("N2")
    End Sub

    Private Sub txtPrice_TextChanged(sender As Object, e As EventArgs) Handles txtPrice.TextChanged
        Dim qty As Integer = 0
        Dim price As Decimal = 0
        Integer.TryParse(txtQuantity.Text, qty)
        Decimal.TryParse(txtPrice.Text, price)
        txtSubtotal.Text = (qty * price).ToString("N2")
    End Sub

    Public Sub LogoutCurrentUser()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand("UPDATE users SET IsLoggedIn=0 WHERE UserID=@uid", conn)
                    cmd.Parameters.AddWithValue("@uid", dbconnection.currentUserID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            ' Optional: log error
        End Try

        ' Reset global user ID
        dbconnection.currentUserID = 0

        ' Show login form again
        FrmLogin.Show()
    End Sub



End Class
