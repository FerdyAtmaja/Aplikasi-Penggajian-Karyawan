Imports System.Data.SqlClient
Module Module1
    Public Function Koneksi() As SqlConnection
        Dim Conn As New SqlConnection
        Conn = New SqlConnection("data source=DESKTOP-OEKRCUO\SQLEXPRESS; database=db_penggajian; integrated security=true;")
        Conn.Open()
        Return Conn
    End Function
End Module

