Imports MySql.Data.MySqlClient

Public Class frmProducts

    ' Connection string
    Private connStr As String = "server=localhost;userid=root;password=;database=pos_grocery1;"

    ' Form Load
    Private Sub frmProducts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        With lvProducts
            .View = View.Details
            .FullRowSelect = True
            .GridLines = True
            .Columns.Clear()
            .Columns.Add("ID", 80)
            .Columns.Add("Product Name", 200)
            .Columns.Add("Category", 150)
            .Columns.Add("Price", 100)
            .Columns.Add("Stock", 80)
        End With

        LoadItems()
    End Sub

    ' -----------------------
    ' Load products from database
    ' -----------------------
    Private Sub LoadItems()
        lvProducts.Items.Clear()
        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Dim query As String = "SELECT ProductID, ItemName, Category, Price, Stock FROM products"
                Using cmd As New MySqlCommand(query, conn)
                    Using dr As MySqlDataReader = cmd.ExecuteReader()
                        While dr.Read()
                            Dim item As New ListViewItem(dr("ProductID").ToString())
                            item.SubItems.Add(dr("ItemName").ToString())
                            item.SubItems.Add(dr("Category").ToString())
                            item.SubItems.Add(Convert.ToDecimal(dr("Price")).ToString("F2"))
                            item.SubItems.Add(Convert.ToInt32(dr("Stock")).ToString())
                            lvProducts.Items.Add(item)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading products: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -----------------------
    ' Populate fields when selecting a product
    ' -----------------------
    Private Sub lvProducts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvProducts.SelectedIndexChanged
        If lvProducts.SelectedItems.Count = 0 Then Exit Sub

        Dim selected As ListViewItem = lvProducts.SelectedItems(0)
        txtItemName.Text = selected.SubItems(1).Text
        cmbCategory.SelectedItem = selected.SubItems(2).Text
        txtPrice.Text = selected.SubItems(3).Text
        txtStock.Text = selected.SubItems(4).Text
    End Sub

    ' -----------------------
    ' Add new product
    ' -----------------------
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        ' Validation
        If String.IsNullOrWhiteSpace(txtItemName.Text) OrElse cmbCategory.SelectedIndex = -1 _
           OrElse String.IsNullOrWhiteSpace(txtPrice.Text) OrElse String.IsNullOrWhiteSpace(txtStock.Text) Then
            MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim price As Decimal
        Dim stock As Integer
        If Not Decimal.TryParse(txtPrice.Text, price) OrElse price < 0 Then
            MessageBox.Show("Please enter a valid price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPrice.Focus()
            Return
        End If

        If Not Integer.TryParse(txtStock.Text, stock) OrElse stock < 0 Then
            MessageBox.Show("Please enter a valid stock number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtStock.Focus()
            Return
        End If

        ' Insert into database
        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Dim insertSql As String = "INSERT INTO products (ItemName, Category, Price, Stock) VALUES (@ItemName, @Category, @Price, @Stock); SELECT LAST_INSERT_ID();"
                Using cmd As New MySqlCommand(insertSql, conn)
                    cmd.Parameters.AddWithValue("@ItemName", txtItemName.Text.Trim())
                    cmd.Parameters.AddWithValue("@Category", cmbCategory.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@Price", price)
                    cmd.Parameters.AddWithValue("@Stock", stock)
                    Dim newID As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                    ' Add to ListView
                    Dim lvItem As New ListViewItem(newID.ToString())
                    lvItem.SubItems.Add(txtItemName.Text.Trim())
                    lvItem.SubItems.Add(cmbCategory.SelectedItem.ToString())
                    lvItem.SubItems.Add(price.ToString("F2"))
                    lvItem.SubItems.Add(stock.ToString())
                    lvProducts.Items.Add(lvItem)

                    MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ClearInputs()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error adding product: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -----------------------
    ' Update selected product
    ' -----------------------
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If lvProducts.SelectedItems.Count = 0 Then
            MessageBox.Show("Please select a product to update.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Validation
        If String.IsNullOrWhiteSpace(txtItemName.Text) Or cmbCategory.SelectedIndex = -1 _
           OrElse String.IsNullOrWhiteSpace(txtPrice.Text) OrElse String.IsNullOrWhiteSpace(txtStock.Text) Then
            MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim price As Decimal
        Dim stock As Integer
        If Not Decimal.TryParse(txtPrice.Text, price) OrElse price < 0 Then
            MessageBox.Show("Please enter a valid price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPrice.Focus()
            Return
        End If

        If Not Integer.TryParse(txtStock.Text, stock) OrElse stock < 0 Then
            MessageBox.Show("Please enter a valid stock number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtStock.Focus()
            Return
        End If

        Dim productID As Integer = Convert.ToInt32(lvProducts.SelectedItems(0).Text)

        ' Update database
        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Dim sql As String = "UPDATE products SET ItemName=@ItemName, Category=@Category, Price=@Price, Stock=@Stock WHERE ProductID=@ProductID"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@ItemName", txtItemName.Text.Trim())
                    cmd.Parameters.AddWithValue("@Category", cmbCategory.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@Price", price)
                    cmd.Parameters.AddWithValue("@Stock", stock)
                    cmd.Parameters.AddWithValue("@ProductID", productID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' Update ListView
            Dim selected As ListViewItem = lvProducts.SelectedItems(0)
            selected.SubItems(1).Text = txtItemName.Text.Trim()
            selected.SubItems(2).Text = cmbCategory.SelectedItem.ToString()
            selected.SubItems(3).Text = price.ToString("F2")
            selected.SubItems(4).Text = stock.ToString()

            MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearInputs()
            lvProducts.SelectedItems.Clear()
        Catch ex As Exception
            MessageBox.Show("Error updating product: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -----------------------
    ' Remove selected product
    ' -----------------------
    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If lvProducts.SelectedItems.Count = 0 Then
            MessageBox.Show("Please select a product to remove.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim productID As Integer = Convert.ToInt32(lvProducts.SelectedItems(0).Text)

        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()

                ' Check for associated sales
                Dim checkSql As String = "SELECT COUNT(*) FROM saleitems WHERE ProductID=@ProductID"
                Using checkCmd As New MySqlCommand(checkSql, conn)
                    checkCmd.Parameters.AddWithValue("@ProductID", productID)
                    Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                    If count > 0 Then
                        MessageBox.Show("Cannot delete this product because it has associated sales.", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                ' Delete product
                Dim deleteSql As String = "DELETE FROM products WHERE ProductID=@ProductID"
                Using deleteCmd As New MySqlCommand(deleteSql, conn)
                    deleteCmd.Parameters.AddWithValue("@ProductID", productID)
                    deleteCmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                lvProducts.Items.Remove(lvProducts.SelectedItems(0))
                ClearInputs()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error deleting product: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -----------------------
    ' Clear inputs
    ' -----------------------
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearInputs()
    End Sub

    Private Sub ClearInputs()
        txtItemName.Clear()
        cmbCategory.SelectedIndex = -1
        txtPrice.Clear()
        txtStock.Clear()
        txtItemName.Focus()
    End Sub
End Class
