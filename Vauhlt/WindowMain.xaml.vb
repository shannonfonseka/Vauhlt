Imports System.Windows.Forms

Public Class WindowMain
    Public Shared communicator As Vauhlt.WindowMain
    Private ReadOnly varInstanceExists = System.Diagnostics.Process.GetProcessesByName(System.IO.Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetEntryAssembly().Location)).Count() > 1
    Private Sub frmMainWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles frmMainWindow.Loaded
        communicator = Me
        WindowState = WindowState.Maximized
        If varInstanceExists = True Then
            Me.Hide()
            Dim instanceresult As DialogResult = MessageBox.Show("Another instance of Vauhlt is already running, check your taskbar. To prevent further errors, this instance will close the moment you press OK.",
            "Vauhlt multiple instance error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Exclamation,
            MessageBoxDefaultButton.Button1)
            If instanceresult = Forms.DialogResult.OK Then
                End
            End If
        Else
            If System.IO.File.Exists(vaultpath + "my_vauhlt.vauhlt") = False Then
                'Run()
                Hide()
                effectBlur.Radius = 8
                Dim createnewwindow As New MainWindow
                createnewwindow.ShowDialog()
                effectBlur.Radius = 0
                ribbonHeader.SelectedTabIndex = 1
                Show()
                procedureUnlockUI()
            Else
                'procedureRefreshVauhltFileToList()
            End If
        End If
    End Sub

    Private Sub btnLockUnlock_Click(sender As Object, e As RoutedEventArgs) Handles btnLockUnlock.Click
        If islocked = True Then
            procedureShowAuth("unlock")
        Else
            effectBlur.Radius = 0
            islocked = True
            procedureLockUI()
        End If
    End Sub

    Private Sub btnAddFiles_Click(sender As Object, e As RoutedEventArgs) Handles btnAddFiles.Click
        procedureAddFilestoVault()
    End Sub

    Private Sub btnDeleteFile_Click(sender As Object, e As RoutedEventArgs) Handles btnDeleteFile.Click
        procedureDeleteFilefromVault()
    End Sub

    Private Sub lstviewFilesList_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles lstviewFilesList.SelectionChanged
        lstbxFilesList.SelectedIndex = lstviewFilesList.SelectedIndex
    End Sub

    Private Sub btnExtendTime_Click(sender As Object, e As RoutedEventArgs) Handles btnExtendTime.Click
        effectBlur.Radius = 8
        backgroundworkerFilesControl.RunWorkerAsync(100)
        Dim progresswindow As New WindowProgress
        progresswindow.ShowDialog()
        effectBlur.Radius = 0
    End Sub
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        backgroundworkerFilesControl.WorkerReportsProgress = True
        AddHandler backgroundworkerFilesControl.DoWork, AddressOf backgroundworkerFilesControl_DoWork
        AddHandler backgroundworkerFilesControl.ProgressChanged, AddressOf backgroundworkerFilesControl_ProgressChanged
        AddHandler backgroundworkerFilesControl.RunWorkerCompleted, AddressOf backgroundworkerFilesControl_RunWorkerCompleted
    End Sub
End Class
