Imports MySql.Data.MySqlClient

Module dbconnection
    Public conn As MySqlConnection
    Public cmd As MySqlCommand
    Public da As MySqlDataAdapter
    Public ds As DataSet
    Public dr As MySqlDataReader
    Public sql As String

    ' Logged-in user info
    Public Property currentUserID As Integer
    Public Property currentUserRole As String ' Admin or Cashier

    ' Function to get a new connection
    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection("server=localhost;userid=root;password=;database=pos_grocery1")
    End Function
End Module
