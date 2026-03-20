Public Class HospitalBillingForm
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click

        Dim wardRate As Double
        Dim days As Integer = Val(txtDays.Text)

        If cmbWard.Text = "General Ward" Then
            wardRate = 200
        ElseIf cmbWard.Text = "Semi-Private" Then
            wardRate = 350
        ElseIf cmbWard.Text = "Private" Then
            wardRate = 500
        End If

        Dim wardCharges As Double = wardRate * days

        Dim treatmentCharges As Double = 0

        If chkLab.Checked Then
            treatmentCharges += 150
        End If

        If chkXray.Checked Then
            treatmentCharges += 100
        End If

        If chkSurgery.Checked Then
            treatmentCharges += 1000
        End If

        Dim subtotal As Double = wardCharges + treatmentCharges

        Dim vat As Double = subtotal * 0.12

        Dim finalBill As Double = subtotal + vat

        lblResult.Text = "Final Bill: " & finalBill

        If finalBill > 5000 Then
            MessageBox.Show("Premium Billing Category")
        End If

    End Sub

    Private Sub cmbWard_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbWard.SelectedIndexChanged
        cmbWard.Items.Add("General Ward")
        cmbWard.Items.Add("Semi-Private")
        cmbWard.Items.Add("Private")

    End Sub

    Private Sub txtPatientName_TextChanged(sender As Object, e As EventArgs) Handles txtPatientName.TextChanged
        txtPatientName.Text = txtPatientName.Text

    End Sub

    Private Sub txtDays_TextChanged(sender As Object, e As EventArgs) Handles txtDays.TextChanged
        txtDays.Text = txtDays.Text
    End Sub
End Class