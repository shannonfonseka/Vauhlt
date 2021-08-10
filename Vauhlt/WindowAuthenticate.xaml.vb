Public Class WindowAuthenticate
    Public Shared communicator As Vauhlt.WindowAuthenticate
    Private Sub Window_Loaded(sender As Object, e As RoutedEventArgs)
        InitializeComponent()
        communicator = Me
        'WindowMain.communicator.ShowInTaskbar = False
    End Sub

    Private Sub btnAuth_Click(sender As Object, e As RoutedEventArgs) Handles btnAuth.Click
        procedureCheckAuth(lblReason.Content, passboxUnmasked.Password)
    End Sub

    Private Sub Window_Closing(sender As Object, e As ComponentModel.CancelEventArgs)
        'WindowMain.communicator.ShowInTaskbar = True
    End Sub
End Class
