<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class StudentLoanForm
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        txtLoanAmount = New Label()
        txtStudentName = New TextBox()
        txtGPA = New TextBox()
        txtIncome = New TextBox()
        txtAmount = New TextBox()
        btnCheck = New Button()
        btnRepayment = New Button()
        lblResult = New Label()
        btnBack = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AccessibleRole = AccessibleRole.None
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(56, 25)
        Label1.Name = "Label1"
        Label1.Size = New Size(125, 22)
        Label1.TabIndex = 0
        Label1.Text = "Student Name:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(131, 90)
        Label2.Name = "Label2"
        Label2.Size = New Size(47, 20)
        Label2.TabIndex = 1
        Label2.Text = "GPA:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(105, 146)
        Label3.Name = "Label3"
        Label3.Size = New Size(73, 22)
        Label3.TabIndex = 2
        Label3.Text = "Income:"
        ' 
        ' txtLoanAmount
        ' 
        txtLoanAmount.AutoSize = True
        txtLoanAmount.Font = New Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLoanAmount.Location = New Point(60, 200)
        txtLoanAmount.Name = "txtLoanAmount"
        txtLoanAmount.Size = New Size(120, 22)
        txtLoanAmount.TabIndex = 3
        txtLoanAmount.Text = "Loan Amount:"
        ' 
        ' txtStudentName
        ' 
        txtStudentName.Location = New Point(186, 22)
        txtStudentName.Name = "txtStudentName"
        txtStudentName.Size = New Size(254, 31)
        txtStudentName.TabIndex = 4
        ' 
        ' txtGPA
        ' 
        txtGPA.Location = New Point(186, 87)
        txtGPA.Name = "txtGPA"
        txtGPA.Size = New Size(254, 31)
        txtGPA.TabIndex = 5
        ' 
        ' txtIncome
        ' 
        txtIncome.Location = New Point(186, 143)
        txtIncome.Name = "txtIncome"
        txtIncome.Size = New Size(254, 31)
        txtIncome.TabIndex = 6
        ' 
        ' txtAmount
        ' 
        txtAmount.Location = New Point(186, 200)
        txtAmount.Name = "txtAmount"
        txtAmount.Size = New Size(254, 31)
        txtAmount.TabIndex = 7
        ' 
        ' btnCheck
        ' 
        btnCheck.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        btnCheck.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCheck.Location = New Point(56, 305)
        btnCheck.Name = "btnCheck"
        btnCheck.Size = New Size(268, 60)
        btnCheck.TabIndex = 8
        btnCheck.Text = "Check Eligibility"
        btnCheck.UseVisualStyleBackColor = False
        ' 
        ' btnRepayment
        ' 
        btnRepayment.BackColor = Color.Red
        btnRepayment.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRepayment.Location = New Point(370, 308)
        btnRepayment.Name = "btnRepayment"
        btnRepayment.Size = New Size(268, 57)
        btnRepayment.TabIndex = 9
        btnRepayment.Text = "Calculate Repayment"
        btnRepayment.UseVisualStyleBackColor = False
        ' 
        ' lblResult
        ' 
        lblResult.AutoSize = True
        lblResult.Font = New Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblResult.Location = New Point(115, 399)
        lblResult.Name = "lblResult"
        lblResult.Size = New Size(66, 22)
        lblResult.TabIndex = 10
        lblResult.Text = "Result:"
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.FromArgb(CByte(0), CByte(192), CByte(192))
        btnBack.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack.Location = New Point(307, 481)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(241, 55)
        btnBack.TabIndex = 11
        btnBack.Text = "Back To Dashboard"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' StudentLoanForm
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        ClientSize = New Size(800, 548)
        Controls.Add(btnBack)
        Controls.Add(lblResult)
        Controls.Add(btnRepayment)
        Controls.Add(btnCheck)
        Controls.Add(txtAmount)
        Controls.Add(txtIncome)
        Controls.Add(txtGPA)
        Controls.Add(txtStudentName)
        Controls.Add(txtLoanAmount)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "StudentLoanForm"
        Text = "StudentLoanForm"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtLoanAmount As Label
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents txtGPA As TextBox
    Friend WithEvents txtIncome As TextBox
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents btnCheck As Button
    Friend WithEvents btnRepayment As Button
    Friend WithEvents lblResult As Label
    Friend WithEvents btnBack As Button
End Class
