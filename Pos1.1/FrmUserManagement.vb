Imports MySql.Data.MySqlClient

Public Class FrmUserManagement

    Private Sub FrmUserManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUsers()

        ' Disable Delete button if current user is Cashier
        If dbconnection.currentUserRole = "Cashier" Then
            btnDelete.Enabled = False
        End If
    End Sub

    ' ------------------- Load Users -------------------
    Private Sub LoadUsers()
        Try
            Using conn = dbconnection.GetConnection()
                conn.Open()
                Dim query As String = "SELECT UserID, Username, Password, RoleID FROM users"
                Dim da As New MySqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                da.Fill(dt)

                dt.Columns.Add("RoleName", GetType(String))
                For Each row As DataRow In dt.Rows
                    row("RoleName") = If(Convert.ToInt32(row("RoleID")) = 1, "Admin", "Cashier")
                Next

                dgvUsers.DataSource = dt
                dgvUsers.Columns("RoleID").Visible = False
                dgvUsers.Columns("Password").Visible = False
                dgvUsers.Columns("RoleName").HeaderText = "Role"
                dgvUsers.ClearSelection()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading users: " & ex.Message)
        End Try
    End Sub

    ' ------------------- Add User -------------------
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If txtUsername.Text.Trim() = "" Or txtPassword.Text.Trim() = "" Then
            MessageBox.Show("Please fill in Username and Password!")
            Return
        End If
        If txtPassword.Text.Length < 4 Then
            MessageBox.Show("Password must be at least 4 characters!")
            Return
        End If
        If UserExists(txtUsername.Text.Trim()) Then
            MessageBox.Show("Username already exists!")
            Return
        End If

        Try
            Using conn = dbconnection.GetConnection()
                conn.Open()
                Dim query As String = "INSERT INTO users (Username, Password, RoleID) VALUES (@Username, @Password, 2)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim())
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Cashier account created successfully!")
            LoadUsers()
            ClearForm()
        Catch ex As Exception
            MessageBox.Show("Error adding user: " & ex.Message)
        End Try
    End Sub

    ' ------------------- Update User -------------------
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If Not IsNumeric(txtUserID.Text.Trim()) Then Return
        If txtUsername.Text.Trim() = "" Or txtPassword.Text.Trim() = "" Then Return
        If UserExists(txtUsername.Text.Trim(), txtUserID.Text.Trim()) Then Return

        Try
            Using conn = dbconnection.GetConnection()
                conn.Open()
                Dim query As String = "UPDATE users SET Username=@Username, Password=@Password WHERE UserID=@UserID"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim())
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim())
                    cmd.Parameters.AddWithValue("@UserID", txtUserID.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("User updated successfully!")
            LoadUsers()
            ClearForm()
        Catch ex As Exception
            MessageBox.Show("Error updating user: " & ex.Message)
        End Try
    End Sub

    ' ------------------- Delete User -------------------
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        ' 1. Cashiers cannot delete anyone
        If dbconnection.currentUserRole = "Cashier" Then
            MessageBox.Show("Cashiers are not allowed to delete users.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' 2. Check if a user is selected
        If Not IsNumeric(txtUserID.Text.Trim()) Then
            MessageBox.Show("Please select a user to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' 3. Prevent Admin from deleting self
        If txtUserID.Text.Trim() = dbconnection.currentUserID.ToString() Then
            MessageBox.Show("You cannot delete your own account.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn = dbconnection.GetConnection()
                conn.Open()

                ' Get the selected user's role and login status
                Dim queryCheck As String = "SELECT RoleID, IsLoggedIn FROM users WHERE UserID=@UserID"
                Using cmdCheck As New MySqlCommand(queryCheck, conn)
                    cmdCheck.Parameters.AddWithValue("@UserID", txtUserID.Text.Trim())
                    Using dr As MySqlDataReader = cmdCheck.ExecuteReader()
                        If dr.Read() Then
                            Dim roleID As Integer = Convert.ToInt32(dr("RoleID"))
                            Dim isLoggedIn As Boolean = Convert.ToBoolean(dr("IsLoggedIn"))

                            ' 4. Prevent deleting other Admins
                            If roleID = 1 Then
                                MessageBox.Show("You cannot delete another Admin account.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Return
                            End If

                            ' 5. Prevent deleting logged-in Cashiers
                            If roleID = 2 AndAlso isLoggedIn Then
                                MessageBox.Show("You cannot delete a Cashier who is currently logged in.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Return
                            End If
                        End If
                    End Using
                End Using

                ' Confirm deletion
                If MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    Dim queryDelete As String = "DELETE FROM users WHERE UserID=@UserID"
                    Using cmdDelete As New MySqlCommand(queryDelete, conn)
                        cmdDelete.Parameters.AddWithValue("@UserID", txtUserID.Text.Trim())
                        cmdDelete.ExecuteNonQuery()
                    End Using

                    MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LoadUsers()
                    ClearForm()
                End If

            End Using
        Catch ex As Exception
            MessageBox.Show("Error deleting user: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    ' ------------------- Check duplicate -------------------
    Private Function UserExists(username As String, Optional userID As String = "") As Boolean
        Try
            Using conn = dbconnection.GetConnection()
                conn.Open()
                Dim query As String = "SELECT COUNT(*) FROM users WHERE Username=@Username"
                If userID <> "" Then query &= " AND UserID<>@UserID"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Username", username.Trim())
                    If userID <> "" Then cmd.Parameters.AddWithValue("@UserID", userID.Trim())
                    Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
                End Using
            End Using
        Catch ex As Exception
            Return True
        End Try
    End Function

    Private Sub dgvUsers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsers.CellClick
        If e.RowIndex >= 0 Then
            Dim row = dgvUsers.Rows(e.RowIndex)
            txtUserID.Text = row.Cells("UserID").Value.ToString()
            txtUsername.Text = row.Cells("Username").Value.ToString()
            txtPassword.Text = row.Cells("Password").Value.ToString()
        End If
    End Sub

    Private Sub ClearForm()
        txtUserID.Clear()
        txtUsername.Clear()
        txtPassword.Clear()
        dgvUsers.ClearSelection()
    End Sub

End Class
