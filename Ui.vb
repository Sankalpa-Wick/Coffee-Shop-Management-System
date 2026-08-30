Imports System.Drawing
Imports System.Windows.Forms

Namespace CoffeeShopManagementSystem
    Public Module Ui
        Public ReadOnly Primary As Color = Color.FromArgb(93, 58, 26)
        Public ReadOnly Accent As Color = Color.FromArgb(196, 128, 55)
        Public ReadOnly Bg As Color = Color.FromArgb(255, 248, 239)

        Public Sub StyleForm(f As Form, title As String, Optional w As Integer = 1000, Optional h As Integer = 650)
            f.Text = title
            f.Size = New Size(w, h)
            f.StartPosition = FormStartPosition.CenterScreen
            f.BackColor = Bg
            f.Font = New Font("Segoe UI", 10.0F)
        End Sub

        Public Function Header(text As String) As Label
            Return New Label With {.Text = text, .Font = New Font("Segoe UI", 18.0F, FontStyle.Bold), .ForeColor = Primary, .AutoSize = True}
        End Function

        Public Function Button(text As String, x As Integer, y As Integer, w As Integer, h As Integer) As Button
            Return New Button With {.Text = text, .Location = New Point(x, y), .Size = New Size(w, h), .BackColor = Primary, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
        End Function

        Public Function Label(text As String, x As Integer, y As Integer, w As Integer) As Label
            Return New Label With {.Text = text, .Location = New Point(x, y), .Size = New Size(w, 25), .ForeColor = Color.FromArgb(60, 40, 25)}
        End Function

        Public Function TextBox(x As Integer, y As Integer, w As Integer, Optional password As Boolean = False) As TextBox
            Return New TextBox With {.Location = New Point(x, y), .Size = New Size(w, 27), .UseSystemPasswordChar = password}
        End Function

        Public Sub StyleGrid(g As DataGridView)
            g.BackgroundColor = Color.White
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            g.MultiSelect = False
            g.ReadOnly = True
            g.AllowUserToAddRows = False
            g.RowHeadersVisible = False
        End Sub
    End Module
End Namespace
