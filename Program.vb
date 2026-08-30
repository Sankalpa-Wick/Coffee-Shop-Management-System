Imports System.Windows.Forms

Namespace CoffeeShopManagementSystem
    Public Module Program
        <STAThread>
        Public Sub Main()
            Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)
            Try
                Db.EnsureDatabase()
            Catch ex As Exception
                MessageBox.Show("Database connection failed." & Environment.NewLine &
                                "Start WAMP and import database\coffee_shop_db.sql first." & Environment.NewLine &
                                "Details: " & ex.Message,
                                "Coffee Shop Management System", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            Application.Run(New LoginForm())
        End Sub
    End Module
End Namespace
