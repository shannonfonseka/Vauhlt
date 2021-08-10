Imports System.Collections.ObjectModel
Class MainWindow
    Public Shared communicator As Vauhlt.MainWindow
    'https://www.businessandprocess.com/2012/07/generating-serial-numbers-and-keys-in-c-and-vb-net/
    Public Function GeneratePassKey() As String
        Randomize()
        Dim random As New Random
        Dim minvalue As Integer = 1000
        Dim maxvalue As Integer = 9999
        Return random.Next(minvalue, maxvalue).ToString + "-" + random.Next(minvalue, maxvalue).ToString + "-" + random.Next(minvalue, maxvalue).ToString
    End Function

    Private Sub Window_Loaded(sender As Object, e As RoutedEventArgs)
        InitializeComponent()
        Randomize()
        communicator = Me
        lblPasskey.Content = Right(GeneratePassKey(), 15)
    End Sub

    Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
        chkbxShowPassword.IsChecked = True
        chkbxShowPassword.IsChecked = False
        If passboxMasked.Password = "" And passboxMaskedRepeat.Password = "" Then
            MsgBox("You can't leave the password field blank, you must enter a password. It is to prevent unauthorised access to your Vauhlt. Tell us, which physical vault doesn't have a combinational lock?", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Verification check")
        Else
            If passboxMasked.Password <> passboxMaskedRepeat.Password Then
                MsgBox("Both the passwords do not match.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Verification check")
            Else
                If passboxMasked.Password.Length <= 3 Then
                    MsgBox("Enter a strong password with 4 or more than 4 characters.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Verification check")
                Else
                    If txtbxPasskey.Text = String.Empty Then
                        MsgBox("You can't leave the re type pass-key field blank. As a security measure you will have to re type the pass-key. We need to make sure you have written down the pass-key properly, so type it down carefully.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Verification check")
                    Else
                        If txtbxPasskey.Text <> lblPasskey.Content Then
                            MsgBox("The pass-key entered is not correct as the one displayed. The displayed pass-key will be changed. Cut out the written pass-key and rewrite this new pass-key.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Verification check")
                            lblPasskey.Content = Right(GeneratePassKey(), 15)
                        Else
                            'MsgBox("Done!")
                            Dim filename = txtbxFileName.Text
                            Dim password = passboxMasked.Password
                            Dim passkey = txtbxPasskey.Text
                            metadata_create = functionEncryptText(filename)
                            metadata_create = vbNewLine
                            metadata_create = functionMD5Encrypter(password)
                            metadata_create = vbNewLine
                            metadata_create = functionEncryptText(passkey)
                            metadata_create = vbNewLine
                            metadata_create = functionEncryptText(Format(Now, "yyyy-MM-dd HH:mm:ss"))
                            procedureCreateMetadataConfigFile()
                        End If
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub Window_Closing(sender As Object, e As ComponentModel.CancelEventArgs)
        If System.IO.File.Exists(vaultpath + "my_vauhlt.vauhlt") = False Then
            End
        End If
    End Sub

    Private Sub chkbxShowPassword_Checked(sender As Object, e As RoutedEventArgs) Handles chkbxShowPassword.Checked
        txtbxUnmasked.Text = passboxMasked.Password
        txtbxUnmaskedRepeat.Text = passboxMaskedRepeat.Password
        passboxMasked.Visibility = Visibility.Collapsed
        passboxMaskedRepeat.Visibility = Visibility.Collapsed
        txtbxUnmasked.Visibility = Visibility.Visible
        txtbxUnmaskedRepeat.Visibility = Visibility.Visible
    End Sub

    Private Sub chkbxShowPassword_Unchecked(sender As Object, e As RoutedEventArgs) Handles chkbxShowPassword.Unchecked
        passboxMasked.Password = txtbxUnmasked.Text
        passboxMaskedRepeat.Password = txtbxUnmaskedRepeat.Text
        passboxMasked.Visibility = Visibility.Visible
        passboxMaskedRepeat.Visibility = Visibility.Visible
        txtbxUnmasked.Visibility = Visibility.Collapsed
        txtbxUnmaskedRepeat.Visibility = Visibility.Collapsed
    End Sub
End Class
