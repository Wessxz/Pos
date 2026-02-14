Imports MySql.Data.MySqlClient

Public Class FrmLogin

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' Validate input
        If String.IsNullOrWhiteSpace(txtuser.Text) Or String.IsNullOrWhiteSpace(txtpass.Text) Then
            MessageBox.Show("Please enter both username and password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            Using conn As MySqlConnection = dbconnection.GetConnection()
                conn.Open()

                ' Get user info including role and login status
                Dim sql As String = "
                    SELECT u.UserID, u.Username, r.RoleName, u.IsLoggedIn
                    FROM users u
                    INNER JOIN roles r ON u.RoleID = r.RoleID
                    WHERE u.Username=@username AND u.Password=@password
                "

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@username", txtuser.Text.Trim())
                    cmd.Parameters.AddWithValue("@password", txtpass.Text.Trim()) ' consider hashing

                    Using dr As MySqlDataReader = cmd.ExecuteReader()
                        If dr.Read() Then
                            Dim userID As Integer = Convert.ToInt32(dr("UserID"))
                            Dim roleName As String = dr("RoleName").ToString()
                            Dim isLoggedIn As Boolean = Convert.ToBoolean(dr("IsLoggedIn"))

                            ' Prevent multiple sessions
                            If isLoggedIn Then
                                MessageBox.Show(roleName & " account is already logged in.", "Login Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Return
                            End If

                            dr.Close() ' Close reader before updates

                            ' Set global current user info
                            dbconnection.currentUserID = userID
                            dbconnection.currentUserRole = roleName

                            ' Mark user as logged in
                            Using updateCmd As New MySqlCommand("UPDATE users SET IsLoggedIn=1 WHERE UserID=@uid", conn)
                                updateCmd.Parameters.AddWithValue("@uid", userID)
                                updateCmd.ExecuteNonQuery()
                            End Using

                            MessageBox.Show("Welcome " & txtuser.Text & "! Your role is " & roleName, "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                            ' Open corresponding form
                            Select Case roleName
                                Case "Admin"
                                    frmmain.Show()
                                    Me.Hide()
                                Case "Cashier"
                                    frmCashierPOS.Show()
                                    Me.Hide()
                                Case Else
                                    MessageBox.Show("No form assigned for this role.", "Role Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            End Select

                        Else
                            MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Database connection error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FrmLogin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' Mark user as logged out
        Try
            Using conn As MySqlConnection = dbconnection.GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand("UPDATE users SET IsLoggedIn=0 WHERE UserID=@uid", conn)
                    cmd.Parameters.AddWithValue("@uid", dbconnection.currentUserID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            ' Optional: log error
        End Try
    End Sub

End Class
