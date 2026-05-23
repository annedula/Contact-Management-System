<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        txtName = New TextBox()
        txtEmail = New TextBox()
        txtPhone = New TextBox()
        btnAdd_Click = New Button()
        btnView_Click = New Button()
        btnUpdate_Click = New Button()
        btnDel_Click = New Button()
        btnClear_Click = New Button()
        DataGridView1 = New DataGridView()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Variable Text", 11.25F)
        Label1.Location = New Point(53, 18)
        Label1.Name = "Label1"
        Label1.Size = New Size(52, 20)
        Label1.TabIndex = 0
        Label1.Text = "Name:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Variable Text", 11.25F)
        Label2.Location = New Point(56, 58)
        Label2.Name = "Label2"
        Label2.Size = New Size(49, 20)
        Label2.TabIndex = 1
        Label2.Text = "Email:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Variable Text", 11.25F)
        Label3.Location = New Point(52, 96)
        Label3.Name = "Label3"
        Label3.Size = New Size(53, 20)
        Label3.TabIndex = 2
        Label3.Text = "Phone:"
        ' 
        ' txtName
        ' 
        txtName.BorderStyle = BorderStyle.FixedSingle
        txtName.Font = New Font("Segoe UI Variable Text", 11.25F)
        txtName.Location = New Point(111, 18)
        txtName.Name = "txtName"
        txtName.Size = New Size(369, 27)
        txtName.TabIndex = 3
        ' 
        ' txtEmail
        ' 
        txtEmail.BorderStyle = BorderStyle.FixedSingle
        txtEmail.Font = New Font("Segoe UI Variable Text", 11.25F)
        txtEmail.Location = New Point(111, 58)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(369, 27)
        txtEmail.TabIndex = 4
        ' 
        ' txtPhone
        ' 
        txtPhone.BorderStyle = BorderStyle.FixedSingle
        txtPhone.Font = New Font("Segoe UI Variable Text", 11.25F)
        txtPhone.Location = New Point(112, 96)
        txtPhone.Name = "txtPhone"
        txtPhone.Size = New Size(368, 27)
        txtPhone.TabIndex = 5
        ' 
        ' btnAdd_Click
        ' 
        btnAdd_Click.BackColor = Color.SteelBlue
        btnAdd_Click.Font = New Font("Segoe MDL2 Assets", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAdd_Click.ForeColor = Color.White
        btnAdd_Click.Location = New Point(12, 393)
        btnAdd_Click.Name = "btnAdd_Click"
        btnAdd_Click.Size = New Size(93, 34)
        btnAdd_Click.TabIndex = 6
        btnAdd_Click.Text = "Add Contact"
        btnAdd_Click.UseVisualStyleBackColor = False
        ' 
        ' btnView_Click
        ' 
        btnView_Click.BackColor = Color.MediumBlue
        btnView_Click.Font = New Font("Segoe MDL2 Assets", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnView_Click.ForeColor = Color.White
        btnView_Click.Location = New Point(111, 393)
        btnView_Click.Name = "btnView_Click"
        btnView_Click.Size = New Size(106, 34)
        btnView_Click.TabIndex = 7
        btnView_Click.Text = "View Contacts"
        btnView_Click.UseVisualStyleBackColor = False
        ' 
        ' btnUpdate_Click
        ' 
        btnUpdate_Click.BackColor = Color.Sienna
        btnUpdate_Click.Font = New Font("Segoe MDL2 Assets", 11.25F, FontStyle.Bold)
        btnUpdate_Click.ForeColor = Color.White
        btnUpdate_Click.Location = New Point(223, 393)
        btnUpdate_Click.Name = "btnUpdate_Click"
        btnUpdate_Click.Size = New Size(106, 34)
        btnUpdate_Click.TabIndex = 8
        btnUpdate_Click.Text = "Update"
        btnUpdate_Click.UseVisualStyleBackColor = False
        ' 
        ' btnDel_Click
        ' 
        btnDel_Click.BackColor = Color.Red
        btnDel_Click.Font = New Font("Segoe MDL2 Assets", 11.25F, FontStyle.Bold)
        btnDel_Click.ForeColor = Color.White
        btnDel_Click.Location = New Point(446, 393)
        btnDel_Click.Name = "btnDel_Click"
        btnDel_Click.Size = New Size(78, 34)
        btnDel_Click.TabIndex = 9
        btnDel_Click.Text = "Delete"
        btnDel_Click.UseVisualStyleBackColor = False
        ' 
        ' btnClear_Click
        ' 
        btnClear_Click.BackColor = SystemColors.GrayText
        btnClear_Click.Font = New Font("Segoe MDL2 Assets", 11.25F, FontStyle.Bold)
        btnClear_Click.ForeColor = Color.White
        btnClear_Click.Location = New Point(335, 393)
        btnClear_Click.Name = "btnClear_Click"
        btnClear_Click.Size = New Size(106, 34)
        btnClear_Click.TabIndex = 10
        btnClear_Click.Text = "Clear"
        btnClear_Click.UseVisualStyleBackColor = False
        ' 
        ' DataGridView1
        ' 
        DataGridView1.BackgroundColor = SystemColors.ButtonFace
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(12, 156)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(512, 207)
        DataGridView1.TabIndex = 13
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.InactiveBorder
        ClientSize = New Size(550, 436)
        Controls.Add(DataGridView1)
        Controls.Add(btnClear_Click)
        Controls.Add(btnDel_Click)
        Controls.Add(btnUpdate_Click)
        Controls.Add(btnView_Click)
        Controls.Add(btnAdd_Click)
        Controls.Add(txtPhone)
        Controls.Add(txtEmail)
        Controls.Add(txtName)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Contact Management System | Dula, Jenny Anne"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents btnAdd_Click As Button
    Friend WithEvents btnView_Click As Button
    Friend WithEvents btnUpdate_Click As Button
    Friend WithEvents btnDel_Click As Button
    Friend WithEvents btnClear_Click As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents MySqlConnection1 As MySql.Data.MySqlClient.MySqlConnection

End Class
