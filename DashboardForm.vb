Public Class DashboardForm
    Private Sub btnHospital_Click(sender As Object, e As EventArgs) Handles btnHospital.Click
        HospitalBillingForm.Show()
        Me.Hide()
    End Sub

    Private Sub btnLoan_Click(sender As Object, e As EventArgs) Handles btnLoan.Click
        StudentLoanForm.Show()
        Me.Hide()

    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        LoginPage.Show()
        Me.Hide()

    End Sub
End Class