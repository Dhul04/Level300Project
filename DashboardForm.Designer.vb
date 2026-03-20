<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DashboardForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        btnHospital = New Button()
        btnLoan = New Button()
        btnLogout = New Button()
        SuspendLayout()
        ' 
        ' btnHospital
        ' 
        btnHospital.BackColor = Color.Maroon
        btnHospital.FlatStyle = FlatStyle.Popup
        btnHospital.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnHospital.Location = New Point(39, 134)
        btnHospital.Name = "btnHospital"
        btnHospital.Size = New Size(186, 75)
        btnHospital.TabIndex = 0
        btnHospital.Text = "Hospital Billing"
        btnHospital.UseVisualStyleBackColor = False
        ' 
        ' btnLoan
        ' 
        btnLoan.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        btnLoan.FlatStyle = FlatStyle.Popup
        btnLoan.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLoan.Location = New Point(278, 134)
        btnLoan.Name = "btnLoan"
        btnLoan.Size = New Size(203, 75)
        btnLoan.TabIndex = 1
        btnLoan.Text = "Student Loan"
        btnLoan.UseVisualStyleBackColor = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Cyan
        btnLogout.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogout.Location = New Point(523, 134)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(198, 75)
        btnLogout.TabIndex = 2
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' DashboardForm
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        ClientSize = New Size(800, 450)
        Controls.Add(btnLogout)
        Controls.Add(btnLoan)
        Controls.Add(btnHospital)
        Name = "DashboardForm"
        Text = "DashboardForm"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnHospital As Button
    Friend WithEvents btnLoan As Button
    Friend WithEvents btnLogout As Button
End Class
