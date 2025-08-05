Public Class Form1
    Dim totalpieces = 0
    Dim totalpay As Decimal = 0


    Private Sub CloseButton_Click(sender As Object, e As EventArgs) Handles CloseButton.Click
        Dim result As DialogResult = MessageBox.Show("Do you want to close?", "Confirm", MessageBoxButtons.YesNo)
        If result = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub

    Private Sub ClearButton_Click(sender As Object, e As EventArgs) Handles ClearButton.Click
        NameTextBox.Clear()
        NumberOfPiecesTextBox.Clear()
    End Sub

    Private Sub CalculateButton_Click(sender As Object, e As EventArgs) Handles CalculateButton.Click
        Dim name As String = NameTextBox.Text
        Dim pieces As Integer
        Dim rate As Decimal
        Dim pay As Decimal

        If String.IsNullOrWhiteSpace(name) Or Not Integer.TryParse(NumberOfPiecesTextBox.Text, pieces) Then
            MessageBox.Show("Please enter a valid data.")
        End If

        If pieces <= 200 Then
            rate = 80
        ElseIf pieces <= 400 Then
            rate = 85
        ElseIf pieces <= 600 Then
            rate = 90
        ElseIf pieces > 600 Then
            rate = 95
        End If

        pay = pieces * rate
        totalpay += pay
        totalpieces += pieces


        MessageBox.Show("Name: " & name & vbCrLf &
                        "Pieces: " & pieces & vbCrLf &
                        "Rate per piece: $" & rate & vbCrLf &
                         "Total Pay $:" & pay,
                         "Calculation Summary")

    End Sub

    Private Sub SummaryButton_Click(sender As Object, e As EventArgs) Handles SummaryButton.Click
        Dim AveragePay As Decimal = 0
        If totalpieces > 0 Then
            AveragePay = totalpay / totalpieces
        End If
        MessageBox.Show("Total pieces :" & totalpieces & vbCrLf &
                         "Total pay" & totalpay & vbCrLf &
                       "AveragePay: $" & AveragePay)
    End Sub
End Class
