Public Class WindowProgress
    Public Shared communicator As Vauhlt.WindowProgress
    Private Sub Window_Loaded(sender As Object, e As RoutedEventArgs)
        InitializeComponent()
        communicator = Me
    End Sub
End Class
