Imports MySql.Data.MySqlClient

Public Class frmdashboard

    Private Sub frmdashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDashboardData()
    End Sub

    Private Sub LoadDashboardData()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                ' ---- Inventory Value ----
                Dim sqlInventory As String = "SELECT IFNULL(SUM(Price*Stock),0) FROM products"
                Using cmd As New MySqlCommand(sqlInventory, conn)
                    lblInventoryValue.Text = "₱" & Convert.ToDecimal(cmd.ExecuteScalar()).ToString("N2")
                End Using

                ' ---- Low Stock Items (<=5) ----
                Dim sqlLowStock As String = "SELECT COUNT(*) FROM products WHERE Stock <=5"
                Using cmd As New MySqlCommand(sqlLowStock, conn)
                    lblLowStockValue.Text = cmd.ExecuteScalar().ToString() & " items"
                End Using

                ' ---- Total Products ----
                Dim sqlTotalProducts As String = "SELECT COUNT(*) FROM products"
                Using cmd As New MySqlCommand(sqlTotalProducts, conn)
                    lblTotalProductsValue.Text = cmd.ExecuteScalar().ToString() & " items"
                End Using

                ' ---- Sales Today ----
                Dim sqlSalesToday As String = "SELECT IFNULL(SUM(TotalAmount),0) FROM sales WHERE DATE(SaleDate)=CURDATE()"
                Using cmd As New MySqlCommand(sqlSalesToday, conn)
                    lblSalesTodayValue.Text = "₱" & Convert.ToDecimal(cmd.ExecuteScalar()).ToString("N2")
                End Using

                ' ---- Users Count ----
                Dim sqlUsers As String = "SELECT COUNT(*) FROM users"
                Using cmd As New MySqlCommand(sqlUsers, conn)
                    lblUsersValue.Text = cmd.ExecuteScalar().ToString() & " users"
                End Using

                ' ---- Top Selling Product ----
                Dim sqlTopSeller As String =
                    "SELECT p.ItemName, SUM(si.Quantity) AS TotalSold
                     FROM saleitems si
                     INNER JOIN products p ON si.ProductID=p.ProductID
                     GROUP BY p.ItemName
                     ORDER BY TotalSold DESC
                     LIMIT 1"
                Using cmd As New MySqlCommand(sqlTopSeller, conn)
                    Using dr As MySqlDataReader = cmd.ExecuteReader()
                        If dr.Read() Then
                            lblTopSellerValue.Text = dr("ItemName").ToString() & " (" & dr("TotalSold").ToString() & " sold)"
                        Else
                            lblTopSellerValue.Text = "No sales yet"
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading dashboard: " & ex.Message)
        End Try
    End Sub
End Class
