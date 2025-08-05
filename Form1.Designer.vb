<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        NameLabel = New Label()
        NumberOfPiecesLabel = New Label()
        NameTextBox = New TextBox()
        NumberOfPiecesTextBox = New TextBox()
        CalculateButton = New Button()
        SummaryButton = New Button()
        ClearButton = New Button()
        CloseButton = New Button()
        SuspendLayout()
        ' 
        ' NameLabel
        ' 
        NameLabel.AutoSize = True
        NameLabel.Location = New Point(13, 16)
        NameLabel.Name = "NameLabel"
        NameLabel.Size = New Size(74, 30)
        NameLabel.TabIndex = 0
        NameLabel.Text = "Name:"
        ' 
        ' NumberOfPiecesLabel
        ' 
        NumberOfPiecesLabel.AutoSize = True
        NumberOfPiecesLabel.Location = New Point(8, 64)
        NumberOfPiecesLabel.Name = "NumberOfPiecesLabel"
        NumberOfPiecesLabel.Size = New Size(187, 30)
        NumberOfPiecesLabel.TabIndex = 1
        NumberOfPiecesLabel.Text = "Number Of Pieces:"
        ' 
        ' NameTextBox
        ' 
        NameTextBox.Location = New Point(200, 19)
        NameTextBox.Name = "NameTextBox"
        NameTextBox.Size = New Size(226, 35)
        NameTextBox.TabIndex = 2
        ' 
        ' NumberOfPiecesTextBox
        ' 
        NumberOfPiecesTextBox.Location = New Point(200, 61)
        NumberOfPiecesTextBox.Name = "NumberOfPiecesTextBox"
        NumberOfPiecesTextBox.Size = New Size(226, 35)
        NumberOfPiecesTextBox.TabIndex = 3
        ' 
        ' CalculateButton
        ' 
        CalculateButton.Location = New Point(8, 151)
        CalculateButton.Name = "CalculateButton"
        CalculateButton.Size = New Size(131, 40)
        CalculateButton.TabIndex = 4
        CalculateButton.Text = "Calculate"
        CalculateButton.UseVisualStyleBackColor = True
        ' 
        ' SummaryButton
        ' 
        SummaryButton.Location = New Point(159, 151)
        SummaryButton.Name = "SummaryButton"
        SummaryButton.Size = New Size(131, 40)
        SummaryButton.TabIndex = 5
        SummaryButton.Text = "Summary"
        SummaryButton.UseVisualStyleBackColor = True
        ' 
        ' ClearButton
        ' 
        ClearButton.Location = New Point(306, 154)
        ClearButton.Name = "ClearButton"
        ClearButton.Size = New Size(131, 40)
        ClearButton.TabIndex = 6
        ClearButton.Text = "Clear"
        ClearButton.UseVisualStyleBackColor = True
        ' 
        ' CloseButton
        ' 
        CloseButton.Location = New Point(458, 154)
        CloseButton.Name = "CloseButton"
        CloseButton.Size = New Size(131, 40)
        CloseButton.TabIndex = 7
        CloseButton.Text = "Close"
        CloseButton.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(12F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(CloseButton)
        Controls.Add(ClearButton)
        Controls.Add(SummaryButton)
        Controls.Add(CalculateButton)
        Controls.Add(NumberOfPiecesTextBox)
        Controls.Add(NameTextBox)
        Controls.Add(NumberOfPiecesLabel)
        Controls.Add(NameLabel)
        Name = "Form1"
        Text = "Pieceworkers form"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents NameLabel As Label
    Friend WithEvents NumberOfPiecesLabel As Label
    Friend WithEvents NameTextBox As TextBox
    Friend WithEvents NumberOfPiecesTextBox As TextBox
    Friend WithEvents CalculateButton As Button
    Friend WithEvents SummaryButton As Button
    Friend WithEvents ClearButton As Button
    Friend WithEvents CloseButton As Button

End Class
