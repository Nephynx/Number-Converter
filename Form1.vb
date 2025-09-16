Public Class Form1
    Private Sub btnConvert_Click(sender As Object, e As EventArgs) Handles btnConvert.Click
        Dim userInput As String = txtInput.Text

        Try
            Dim number As Integer = Convert.ToInt32(userInput)
            lblResult.Text = "You entered: " & number.ToString()
        Catch ex As FormatException
            lblResult.Text = "Error: Invalid number format."
        End Try
    End Sub
End Class
