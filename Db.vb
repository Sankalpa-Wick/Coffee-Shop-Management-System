Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Security.Cryptography
Imports System.Text

Namespace CoffeeShopManagementSystem
    Public Module Db
        Public Const Server As String = "localhost"
        Public Const Port As String = "3306"
        Public Const DatabaseName As String = "coffee_shop_db"
        Public Const UserId As String = "root"
        Public Const Password As String = "1234QW"

        Public ReadOnly Property ConnectionString As String
            Get
                Return "Server=" & Server & ";Port=" & Port & ";Database=" & DatabaseName & ";Uid=" & UserId & ";Pwd=" & Password & ";SslMode=None;Allow User Variables=True;"
            End Get
        End Property

        Public ReadOnly Property ServerConnectionString As String
            Get
                Return "Server=" & Server & ";Port=" & Port & ";Uid=" & UserId & ";Pwd=" & Password & ";SslMode=None;Allow User Variables=True;"
            End Get
        End Property

        Public Function GetConnection() As MySqlConnection
            Return New MySqlConnection(ConnectionString)
        End Function

        Public Function Query(sql As String, Optional params As Dictionary(Of String, Object) = Nothing) As DataTable
            Using con = GetConnection(), cmd As New MySqlCommand(sql, con)
                AddParams(cmd, params)
                Using da As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    Return dt
                End Using
            End Using
        End Function

        Public Function Execute(sql As String, Optional params As Dictionary(Of String, Object) = Nothing) As Integer
            Using con = GetConnection(), cmd As New MySqlCommand(sql, con)
                AddParams(cmd, params)
                con.Open()
                Return cmd.ExecuteNonQuery()
            End Using
        End Function

        Public Function Scalar(sql As String, Optional params As Dictionary(Of String, Object) = Nothing) As Object
            Using con = GetConnection(), cmd As New MySqlCommand(sql, con)
                AddParams(cmd, params)
                con.Open()
                Return cmd.ExecuteScalar()
            End Using
        End Function

        Private Sub AddParams(cmd As MySqlCommand, params As Dictionary(Of String, Object))
            If params Is Nothing Then Return
            For Each kvp In params
                cmd.Parameters.AddWithValue(kvp.Key, If(kvp.Value, DBNull.Value))
            Next
        End Sub

        Public Function Sha256(text As String) As String
            Using sha As SHA256 = System.Security.Cryptography.SHA256.Create()
                Dim bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(text))
                Dim sb As New StringBuilder()
                For Each b In bytes
                    sb.Append(b.ToString("x2"))
                Next
                Return sb.ToString()
            End Using
        End Function

        Public Sub EnsureDatabase()
            Using con As New MySqlConnection(ServerConnectionString)
                con.Open()
                Using cmd As New MySqlCommand("CREATE DATABASE IF NOT EXISTS coffee_shop_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;", con)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            Execute("CREATE TABLE IF NOT EXISTS menu_items (item_id INT AUTO_INCREMENT PRIMARY KEY, item_name VARCHAR(100) NOT NULL, category VARCHAR(50) NOT NULL, price DECIMAL(10,2) NOT NULL, is_active TINYINT(1) NOT NULL DEFAULT 1, created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP);")
            Execute("CREATE TABLE IF NOT EXISTS inventory (stock_id INT AUTO_INCREMENT PRIMARY KEY, item_name VARCHAR(100) NOT NULL, quantity DECIMAL(10,2) NOT NULL DEFAULT 0, unit VARCHAR(20) NOT NULL DEFAULT 'pcs', reorder_level DECIMAL(10,2) NOT NULL DEFAULT 0, updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP);")
            Execute("CREATE TABLE IF NOT EXISTS staff (staff_id INT AUTO_INCREMENT PRIMARY KEY, name VARCHAR(100) NOT NULL, position VARCHAR(50) NOT NULL, contact VARCHAR(30), username VARCHAR(50) UNIQUE, password_hash VARCHAR(64), role ENUM('Manager','Cashier') NOT NULL DEFAULT 'Cashier', is_active TINYINT(1) NOT NULL DEFAULT 1);")
            Execute("CREATE TABLE IF NOT EXISTS customers (customer_id INT AUTO_INCREMENT PRIMARY KEY, customer_name VARCHAR(100) NOT NULL DEFAULT 'Walk-in Customer', contact VARCHAR(30));")
            Execute("CREATE TABLE IF NOT EXISTS orders (order_id INT AUTO_INCREMENT PRIMARY KEY, customer_id INT NULL, staff_id INT NULL, order_date DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP, subtotal DECIMAL(10,2) NOT NULL, tax DECIMAL(10,2) NOT NULL, discount DECIMAL(10,2) NOT NULL DEFAULT 0, total DECIMAL(10,2) NOT NULL, payment_method VARCHAR(30) NOT NULL, status VARCHAR(20) NOT NULL DEFAULT 'Paid', FOREIGN KEY(customer_id) REFERENCES customers(customer_id), FOREIGN KEY(staff_id) REFERENCES staff(staff_id));")
            Execute("CREATE TABLE IF NOT EXISTS order_items (order_item_id INT AUTO_INCREMENT PRIMARY KEY, order_id INT NOT NULL, item_id INT NOT NULL, quantity INT NOT NULL, unit_price DECIMAL(10,2) NOT NULL, line_total DECIMAL(10,2) NOT NULL, FOREIGN KEY(order_id) REFERENCES orders(order_id) ON DELETE CASCADE, FOREIGN KEY(item_id) REFERENCES menu_items(item_id));")
            Execute("CREATE TABLE IF NOT EXISTS transactions (transaction_id INT AUTO_INCREMENT PRIMARY KEY, order_id INT NOT NULL, payment_method VARCHAR(30) NOT NULL, amount DECIMAL(10,2) NOT NULL, transaction_date DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP, FOREIGN KEY(order_id) REFERENCES orders(order_id) ON DELETE CASCADE);")
            Execute("INSERT IGNORE INTO staff(staff_id,name,position,contact,username,password_hash,role) VALUES (1,'System Administrator','Manager','0770000000','admin',@p,'Manager');", New Dictionary(Of String, Object) From {{"@p", Sha256("admin123")}})
            Execute("INSERT IGNORE INTO customers(customer_id, customer_name, contact) VALUES (1,'Walk-in Customer','');")
        End Sub
    End Module
End Namespace
