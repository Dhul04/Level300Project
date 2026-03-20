<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HospitalBillingForm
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
        cmbWard = New ComboBox()
        Label1 = New Label()
        Label2 = New Label()
        txtPatientName = New TextBox()
        txtDays = New TextBox()
        Label3 = New Label()
        chkLab = New CheckBox()
        chkXray = New CheckBox()
        chkSurgery = New CheckBox()
        btnCalculate = New Button()
        lblResult = New Label()
        btnBack = New Button()
        SuspendLayout()
        ' 
        ' cmbWard
        ' 
        cmbWard.FormattingEnabled = True
        cmbWard.Location = New Point(167, 116)
        cmbWard.Name = "cmbWard"
        cmbWard.Size = New Size(182, 33)
        cmbWard.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(40, 39)
        Label1.Name = "Label1"
        Label1.Size = New Size(121, 25)
        Label1.TabIndex = 1
        Label1.Text = "Patient Name:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(103, 124)
        Label2.Name = "Label2"
        Label2.Size = New Size(58, 25)
        Label2.TabIndex = 2
        Label2.Text = "Ward:"
        ' 
        ' txtPatientName
        ' 
        txtPatientName.Location = New Point(167, 33)
        txtPatientName.Name = "txtPatientName"
        txtPatientName.Size = New Size(182, 31)
        txtPatientName.TabIndex = 3
        ' 
        ' txtDays
        ' 
        txtDays.Location = New Point(167, 191)
        txtDays.Name = "txtDays"
        txtDays.Size = New Size(182, 31)
        txtDays.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(106, 197)
        Label3.Name = "Label3"
        Label3.Size = New Size(55, 25)
        Label3.TabIndex = 5
        Label3.Text = "Days:"
        ' 
        ' chkLab
        ' 
        chkLab.AutoSize = True
        chkLab.Location = New Point(57, 254)
        chkLab.Name = "chkLab"
        chkLab.Size = New Size(167, 29)
        chkLab.TabIndex = 6
        chkLab.Text = "Laboratory Tests"
        chkLab.UseVisualStyleBackColor = True
        ' 
        ' chkXray
        ' 
        chkXray.AutoSize = True
        chkXray.Location = New Point(232, 254)
        chkXray.Name = "chkXray"
        chkXray.Size = New Size(85, 29)
        chkXray.TabIndex = 7
        chkXray.Text = "X-Ray"
        chkXray.UseVisualStyleBackColor = True
        ' 
        ' chkSurgery
        ' 
        chkSurgery.AutoSize = True
        chkSurgery.Location = New Point(358, 254)
        chkSurgery.Name = "chkSurgery"
        chkSurgery.Size = New Size(99, 29)
        chkSurgery.TabIndex = 8
        chkSurgery.Text = "Surgery"
        chkSurgery.UseVisualStyleBackColor = True
        ' 
        ' btnCalculate
        ' 
        btnCalculate.BackColor = SystemColors.Highlight
        btnCalculate.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCalculate.Location = New Point(167, 302)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(168, 61)
        btnCalculate.TabIndex = 9
        btnCalculate.Text = "Calculate Bill"
        btnCalculate.UseVisualStyleBackColor = False
        ' 
        ' lblResult
        ' 
        lblResult.AutoSize = True
        lblResult.Font = New Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblResult.Location = New Point(94, 395)
        lblResult.Name = "lblResult"
        lblResult.Size = New Size(68, 22)
        lblResult.TabIndex = 10
        lblResult.Text = "Results"
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.FromArgb(CByte(192), CByte(64), CByte(0))
        btnBack.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack.Location = New Point(392, 302)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(239, 61)
        btnBack.TabIndex = 11
        btnBack.Text = "Back To Dashboard"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' HospitalBillingForm
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        ClientSize = New Size(800, 450)
        Controls.Add(btnBack)
        Controls.Add(lblResult)
        Controls.Add(btnCalculate)
        Controls.Add(chkSurgery)
        Controls.Add(chkXray)
        Controls.Add(chkLab)
        Controls.Add(Label3)
        Controls.Add(txtDays)
        Controls.Add(txtPatientName)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(cmbWard)
        Name = "HospitalBillingForm"
        Text = "HospitalBillingForm"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents cmbWard As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtPatientName As TextBox
    Friend WithEvents txtDays As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents chkLab As CheckBox
    Friend WithEvents chkXray As CheckBox
    Friend WithEvents chkSurgery As CheckBox
    Friend WithEvents btnCalculate As Button
    Friend WithEvents lblResult As Label
    Friend WithEvents btnBack As Button
End Class
