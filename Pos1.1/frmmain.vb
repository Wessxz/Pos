Imports MySql.Data.MySqlClient

Public Class frmmain

    ' Function to open any child form inside PanelMain
    Private Sub OpenChildForm(childForm As Form)
        ' Clear PanelMain para walang lumang form
        PanelMain.Controls.Clear()

        ' Setup child form
        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill

        ' Add to panel
        PanelMain.Controls.Add(childForm)
        childForm.Show()
    End Sub
    ' In frmmain
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        LogoutCurrentUser()
        Me.Close()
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


    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        OpenChildForm(New frmdashboard())
    End Sub

    Private Sub btnProducts_Click(sender As Object, e As EventArgs) Handles btnProducts.Click
        OpenChildForm(New frmProducts())
    End Sub

    Private Sub btnSales_Click(sender As Object, e As EventArgs) Handles btnSales.Click
        OpenChildForm(New frmSales())
    End Sub




    Private Sub PanelTop_Paint(sender As Object, e As PaintEventArgs) Handles PanelTop.Paint

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnUser.Click
        OpenChildForm(New FrmUserManagement())
    End Sub

    Private Sub PanelSidebar_Paint(sender As Object, e As PaintEventArgs) Handles PanelSidebar.Paint

    End Sub

    Private Sub PanelMain_Paint(sender As Object, e As PaintEventArgs) Handles PanelMain.Paint

    End Sub
End Class
