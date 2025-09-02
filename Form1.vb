Public Class Form1

    Private firstNumber As Double
    Private secondNumber As Double
    Private operation As String
    Private newNumber As Boolean = True

    Private Sub btnNumber_Click(sender As Object, e As EventArgs) Handles btn0.Click, btn1.Click, btn2.Click,
        btn3.Click, btn4.Click, btn5.Click, btn6.Click, btn7.Click, btn8.Click, btn9.Click

        Dim btn As Button = CType(sender, Button)

        If txtDisplay.Text = "0" Or newNumber Then
            txtDisplay.Text = btn.Text
            newNumber = False
        Else
            txtDisplay.Text &= btn.Text
        End If
    End Sub

    Private Sub btnDecimal_Click(sender As Object, e As EventArgs) Handles btnDecimal.Click
        If newNumber Then
            txtDisplay.Text = "0."
            newNumber = False
        ElseIf Not txtDisplay.Text.Contains(".") Then
            txtDisplay.Text &= "."
        End If
    End Sub

    Private Sub btnOperator_Click(sender As Object, e As EventArgs) Handles btnAdd.Click, btnSub.Click, btnMul.Click, btnDiv.Click
        firstNumber = Double.Parse(txtDisplay.Text)
        Dim btn As Button = CType(sender, Button)
        operation = btn.Text
        newNumber = True
    End Sub

    Private Sub btnEquals_Click(sender As Object, e As EventArgs) Handles btnEquals.Click
        secondNumber = Double.Parse(txtDisplay.Text)
        Dim result As Double

        Select Case operation
            Case "+"
                result = firstNumber + secondNumber
            Case "-"
                result = firstNumber - secondNumber
            Case "×", "*"
                result = firstNumber * secondNumber
            Case "÷", "/"
                If secondNumber <> 0 Then
                    result = firstNumber / secondNumber
                Else
                    MessageBox.Show("Cannot divide by zero!")
                    Exit Sub
                End If
            Case Else
                result = secondNumber
        End Select

        txtDisplay.Text = result.ToString()
        newNumber = True
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtDisplay.Text = "0"
        firstNumber = 0
        secondNumber = 0
        operation = ""
        newNumber = True
    End Sub

    Private Sub btnBackspace_Click(sender As Object, e As EventArgs) Handles btnBackspace.Click
        If txtDisplay.Text.Length > 1 Then
            txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1)
        Else
            txtDisplay.Text = "0"
        End If
    End Sub

    Private Sub btnPercent_Click(sender As Object, e As EventArgs) Handles btnPercent.Click
        Dim x As Double = Double.Parse(txtDisplay.Text)
        x = x / 100
        txtDisplay.Text = x.ToString()
        newNumber = True
    End Sub

End Class
