Public Class StudentLoanForm
    Private Sub txtStudentName_TextChanged(sender As Object, e As EventArgs) Handles txtStudentName.TextChanged
        txtStudentName.Text = txtStudentName.Text
    End Sub

    Private Sub txtGPA_TextChanged(sender As Object, e As EventArgs) Handles txtGPA.TextChanged
        txtGPA.Text = txtGPA.Text
    End Sub

    Private Sub txtIncome_TextChanged(sender As Object, e As EventArgs) Handles txtIncome.TextChanged
        txtIncome.Text = txtIncome.Text
    End Sub

    Private Sub txtAmount_TextChanged(sender As Object, e As EventArgs) Handles txtAmount.TextChanged
        txtAmount.Text = txtAmount.Text


    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        DashboardForm.Show()
        Me.Hide()

    End Sub

    Private Sub btnCheck_Click(sender As Object, e As EventArgs) Handles btnCheck.Click
        Dim gpa As Double = Val(txtGPA.Text)
        Dim income As Double = Val(txtIncome.Text)

        If gpa >= 2.5 And income < 40000 Then

            MessageBox.Show("Student Eligible")
            btnRepayment.Enabled = True

        Else

            MessageBox.Show("Loan Application Rejected")
            btnRepayment.Enabled = False

        End If

    End Sub

    Private Sub btnRepayment_Click(sender As Object, e As EventArgs) Handles btnRepayment.Click
        Dim P As Double = Val(txtAmount.Text)

        Dim r As Double = 0.08 / 12
        Dim n As Integer = 60

        Dim M As Double

        M = (P * r * Math.Pow((1 + r), n)) / (Math.Pow((1 + r), n) - 1)

        Dim total As Double = M * n

        lblResult.Text = "Monthly Payment: " & M & vbCrLf &
                     "Total Repayment: " & total

    End Sub

    Private Sub lblResult_Click(sender As Object, e As EventArgs) Handles lblResult.Click

    End Sub
End Class