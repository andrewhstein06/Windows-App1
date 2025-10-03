'Andrew Stein
'2/10/2022
'This program adds together numbers the user enters until they enter a 0.
Option Strict On
Public Class Form1
    Private Sub btnGO_Click(sender As Object, e As EventArgs) Handles btnGO.Click
        Dim result As MsgBoxResult = Nothing
        Dim dbluserinput As Double = 1
        Dim dblaccumulator As Double
        Dim struserinput As String

        Do Until dbluserinput = 0
            struserinput = InputBox("Please enter a numeric value", "Numeric Value", "ex. 1,2,3,4")
            If struserinput = "" Then
                result = MsgBox("Did you mean to hit cancel?", MsgBoxStyle.YesNo, "Cancel")
                If result = MsgBoxResult.No Then
                    dbluserinput = 1
                ElseIf result = MsgBoxResult.Yes Then
                    dbluserinput = 0
                End If
            Else
                dbluserinput = Convert.ToDouble(struserinput)
                If dbluserinput <> 0 Then
                    dblaccumulator += dbluserinput
                    ListBox1.Items.Add(dbluserinput.ToString)
                End If
            End If
        Loop
        ListBox1.Items.Add(dblaccumulator.ToString)
    End Sub
End Class
