'This is the Vauhlt program's "Internal Core and Component Communication Centre (ICCCC)"
Imports System.ComponentModel
Imports System.IO
Imports System.Security.Cryptography
Imports Ionic.Zip
Imports Microsoft.Win32

Module VauhltInternalCore
    Public metadata_create As String
    Public WithEvents backgroundworkerFilesControl As New BackgroundWorker
    Public ReadOnly path As String = AppDomain.CurrentDomain.BaseDirectory & "\"
    Public ReadOnly vaultpath As String = AppDomain.CurrentDomain.BaseDirectory & "\vault\"
    Public ReadOnly tempvaultpath As String = AppDomain.CurrentDomain.BaseDirectory & "\vault\temp\"
    'Public ReadOnly temp_usrdatapath As String = tempvaultpath + ".usr.vauhltusr"
    Public islocked = True
    Dim MasterData(3) As String '{"filename", "password", "passkey", "datecreated"}
    Dim file As IO.StreamReader
    Public hardcodedpassword As String = "thesewordsguardedhelpprotectyourfilesfromtheft(c)byvauhlt" 'Hsz/k8mHhZyXkq1Dv3+P/1pVQkk=
    Private list1 As List

    'https://stackoverflow.com/questions/7982933/simple-encrypting-decrypting-in-vb-net
    Dim KEY_128 As Byte() = {42, 1, 52, 67, 231, 13, 94, 101, 123, 6, 0, 12, 32, 91, 4, 111, 31, 70, 21, 141, 123, 142, 234, 82, 95, 129, 187, 162, 12, 55, 98, 23}
    Dim IV_128 As Byte() = {234, 12, 52, 44, 214, 222, 200, 109, 2, 98, 45, 76, 88, 53, 23, 78}
    Dim symmetricKey As RijndaelManaged = New RijndaelManaged
    Public Sub procedureAttachMetadataToZip()
        Try
            Using attachmetatozip As New ZipFile
                attachmetatozip.UseZip64WhenSaving = Zip64Option.AsNecessary
                attachmetatozip.Password = functionMD5Encrypter(hardcodedpassword)
                attachmetatozip.Encryption = EncryptionAlgorithm.WinZipAes256
                attachmetatozip.Comment = metadata_create
                'attachmetatozip.Comment = "VAUHLT SECURITY BREACH NOTICE" + vbNewLine + vbNewLine + "If you are seeing this message that means YOU HAVE TRIED to open this Vauhlt file on a Zip/Unzip tool." + vbNewLine + "The files inside this file cannot be unlocked using your password or pass-key in this zip/unzip tool." + vbNewLine + "The files inside can only be unlocked using the Vauhlt app." + vbNewLine + vbNewLine + "(c) ""Vauhlt"" by Shannon Software"
                attachmetatozip.Save(vaultpath + "my_vauhlt.vauhlt")
                attachmetatozip.Dispose()
            End Using
            MainWindow.communicator.Close()
            WindowMain.communicator.ribbonHeader.SelectedTabIndex = 1
            procedureRefreshVauhltFileToList()
            'procedureUnlockUI()
        Catch ex1 As Exception
            MsgBox(ex1.Message)
        End Try
    End Sub
    Public Sub procedureRefreshVauhltFileToList()
        ''extract the zipfile and get metadata
        'Try
        '    Using zipmetaextract As ZipFile = ZipFile.Read(vaultpath + "my_vauhlt.vauhlt")
        '        Dim s1 As String
        '        For Each s1 In zipmetaextract.EntryFileNames
        '            If s1.Equals(".usr.vauhltusr") Then
        '                zipmetaextract(s1).ExtractWithPassword(tempvaultpath, functionMD5Encrypter(hardcodedpassword))
        '            End If
        '        Next
        '        zipmetaextract.Dispose()
        '    End Using
        'Catch ex1 As Exception
        '    End
        '    MsgBox(ex1.Message.ToString)
        'End Try
        'assign meta data to masterdata
        Try
            Dim metadatafromcomment As ZipFile = ZipFile.Read(vaultpath + "my_vauhlt.vauhlt")
            MasterData = metadatafromcomment.Comment()
            'MasterData(0) = file.ReadLine 'filename
            'MasterData(1) = file.ReadLine 'password
            'MasterData(2) = file.ReadLine 'passkey
            'MasterData(3) = file.ReadLine 'datemodif

        Catch ex1 As Exception
            End
            MsgBox(ex1.Message.ToString)
        End Try
        procedureListTheFilesOnList()
    End Sub
    Public Sub procedureListTheFilesOnList()
        Dim showlistfromziptolist As Ionic.Zip.ZipFile
        'show list to windowmain
        Try
            showlistfromziptolist = ZipFile.Read(vaultpath + "my_vauhlt.vauhlt")

            WindowMain.communicator.lstviewFilesList.Items.Clear()
            WindowMain.communicator.lstbxFilesList.Items.Clear()

            For Each e As ZipEntry In showlistfromziptolist
                If Not e.FileName.Contains(".usr.vauhltusr") Then
                    WindowMain.communicator.lstbxFilesList.Items.Add(e.FileName)
                    WindowMain.communicator.lstviewFilesList.Items.Add(New With {Key .Filename = e.FileName, Key .Datemodif = e.ModifiedTime, Key .Size = functionConvertBytesToSize(e.UncompressedSize)})
                End If
            Next
            WindowMain.communicator.lblName.Content = functionDecryptText(MasterData(0))
            WindowMain.communicator.lblOtherInfo.Content = WindowMain.communicator.lstviewFilesList.Items.Count.ToString + " items"
            Try
                WindowMain.communicator.lstviewFilesList.SelectedIndex = 0
                WindowMain.communicator.lstbxFilesList.SelectedIndex = 0
            Catch ex As Exception

            End Try
            showlistfromziptolist.Dispose()
        Catch ex1 As Exception
            '' eg, file does not exist, or access denied, etc
            End
            MsgBox(ex1.Message)
        End Try
    End Sub
    Function functionConvertBytesToSize(SizeInBytes As Long) As String
        Dim x As Integer : x = 0
        Dim sizeSuffix As String
        Dim sizeResult As Single : sizeResult = SizeInBytes
        Do Until Int(sizeResult) < 1000
            x += 1
            sizeResult /= 1024
        Loop
        sizeResult = Math.Round(sizeResult, 2)
        Select Case x
            Case 0
                sizeSuffix = "Bytes"
            Case 1 'KiloBytes
                sizeSuffix = "KB"
            Case 2 'MegaBytes
                sizeSuffix = "MB"
            Case 3 'GigaBytes
                sizeSuffix = "GB"
            Case 4 'TeraBytes
                sizeSuffix = "TB"
            Case 5 'PetaBytes
                sizeSuffix = "PB"
            Case 6 'ExaBytes
                sizeSuffix = "EB"
            Case 7 'ZettaBytes
                sizeSuffix = "ZB"
            Case 8 'YottaBytes
                sizeSuffix = "YB"
            Case Else
                sizeSuffix = "Too big to compute :)"
        End Select
        Return Format(sizeResult, "#,##0.00") & " " & sizeSuffix
    End Function
    Public Sub procedureCheckAuth(reasontype As String, password As String)
        procedureRefreshVauhltFileToList()
        If reasontype = "unlock" Then
            If functionMD5Encrypter(password) = MasterData(1) Then
                islocked = False
                'WindowMain.communicator.ribbonHeader.SelectedTabIndex = 1
                WindowAuthenticate.communicator.Close()
                procedureUnlockUI()
            Else
                MsgBox("Password is incorrect")
                WindowAuthenticate.communicator.passboxUnmasked.Password = ""
                islocked = True
            End If
        End If
    End Sub
    Public Sub procedureShowAuth(reason As String)
        WindowMain.communicator.effectBlur.Radius = 8
        Dim auth As New WindowAuthenticate
        auth.lblReason.Content = reason
        If reason = "unlock" Then
            auth.txtbxPassKey.Visibility = Visibility.Hidden
            auth.lblPasskey.Visibility = Visibility.Hidden
        End If
        auth.passboxUnmasked.Focus()
        auth.ShowDialog()
        WindowMain.communicator.effectBlur.Radius = 0
    End Sub

    Public Sub procedureLockUI()
        procedureRefreshVauhltFileToList()
        WindowMain.communicator.btnAddFiles.IsEnabled = False
        WindowMain.communicator.btnBackup.IsEnabled = False
        WindowMain.communicator.btnChangeName.IsEnabled = False
        WindowMain.communicator.btnChangePassword.IsEnabled = False
        WindowMain.communicator.btnDeleteFile.IsEnabled = False
        WindowMain.communicator.btnDeleteVault.IsEnabled = False
        WindowMain.communicator.btnExtendTime.IsEnabled = False
        WindowMain.communicator.btnExtractFile.IsEnabled = False
        WindowMain.communicator.btnInfo.IsEnabled = False
        WindowMain.communicator.btnSearchFile.IsEnabled = False
        WindowMain.communicator.btnView.IsEnabled = False
        WindowMain.communicator.btnViewPassKey.IsEnabled = False
        WindowMain.communicator.lstviewFilesList.Visibility = Visibility.Collapsed
        WindowMain.communicator.stackpanelInfo.Visibility = Visibility.Visible
        WindowMain.communicator.btnLockUnlock.LargeIcon = "lock.png"
        WindowMain.communicator.btnLockUnlock.Header = "Click to Unlock"
        WindowMain.communicator.lblLockUnlockStatus.Content = "Locked"
        WindowMain.communicator.lblOtherInfo.Visibility = Visibility.Collapsed
        WindowMain.communicator.lblName.Visibility = Visibility.Collapsed
        WindowMain.communicator.lblTimeRemaining.Visibility = Visibility.Collapsed
        'WindowMain.communicator.lblLockUnlockStatus.Visibility = Visibility.Collapsed
        WindowMain.communicator.lstviewFilesList.Items.Clear()
        WindowMain.communicator.lstbxFilesList.Items.Clear()
        islocked = True
    End Sub
    Public Sub procedureUnlockUI()
        procedureRefreshVauhltFileToList()
        WindowMain.communicator.ribbonHeader.SelectedTabIndex = 1
        WindowMain.communicator.btnAddFiles.IsEnabled = True
        WindowMain.communicator.btnBackup.IsEnabled = True
        WindowMain.communicator.btnChangeName.IsEnabled = True
        WindowMain.communicator.btnChangePassword.IsEnabled = True
        WindowMain.communicator.btnDeleteFile.IsEnabled = True
        WindowMain.communicator.btnDeleteVault.IsEnabled = True
        WindowMain.communicator.btnExtendTime.IsEnabled = True
        WindowMain.communicator.btnExtractFile.IsEnabled = True
        WindowMain.communicator.btnInfo.IsEnabled = True
        WindowMain.communicator.btnSearchFile.IsEnabled = True
        WindowMain.communicator.btnView.IsEnabled = True
        WindowMain.communicator.btnViewPassKey.IsEnabled = True
        WindowMain.communicator.lstviewFilesList.Visibility = Visibility.Visible
        WindowMain.communicator.stackpanelInfo.Visibility = Visibility.Collapsed
        WindowMain.communicator.btnLockUnlock.LargeIcon = "unlock.png"
        WindowMain.communicator.btnLockUnlock.Header = "Click to Lock"
        WindowMain.communicator.lblLockUnlockStatus.Content = "Unlocked"
        WindowMain.communicator.lblOtherInfo.Visibility = Visibility.Visible
        WindowMain.communicator.lblName.Visibility = Visibility.Visible
        WindowMain.communicator.lblTimeRemaining.Visibility = Visibility.Visible
        islocked = False
    End Sub
    Function functionMD5Encrypter(ByVal strPass As String) As String
        'Credit goes to dreamincode.net
        Dim Hasher As New MD5CryptoServiceProvider
        Dim PasswordBytes As Byte() = New Byte(strPass.Length + 3) {}
        Dim HashBytes As Byte()
        For i As Integer = 0 To strPass.Length - 1
            PasswordBytes(i) = CByte(Asc(strPass(i)))
        Next
        PasswordBytes(strPass.Length) = CByte(90)
        PasswordBytes(strPass.Length + 1) = CByte(85)
        PasswordBytes(strPass.Length + 2) = CByte(66)
        PasswordBytes(strPass.Length + 3) = CByte(73)
        HashBytes = Hasher.ComputeHash(PasswordBytes)
        Dim NewHashBytes As Byte() = New Byte(HashBytes.Length + 3) {}
        For j As Integer = 0 To HashBytes.Length - 1
            NewHashBytes(j) = HashBytes(j)
        Next
        NewHashBytes(HashBytes.Length) = CByte(90)
        NewHashBytes(HashBytes.Length + 1) = CByte(85)
        NewHashBytes(HashBytes.Length + 2) = CByte(66)
        NewHashBytes(HashBytes.Length + 3) = CByte(73)

        strPass = Convert.ToBase64String(NewHashBytes)
        Return strPass
    End Function

    'https://stackoverflow.com/questions/7982933/simple-encrypting-decrypting-in-vb-net
    Private enc As System.Text.UTF8Encoding
    Private encryptor As ICryptoTransform
    Private decryptor As ICryptoTransform

    Function functionEncryptText(sPlainText As String) As String
        InitailizeEncryptionDecryption()
        Dim memoryStream As MemoryStream = New MemoryStream()
        Dim cryptoStream As CryptoStream = New CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write)
        If Not String.IsNullOrEmpty(sPlainText) Then
            cryptoStream.Write(enc.GetBytes(sPlainText), 0, sPlainText.Length)
            cryptoStream.FlushFinalBlock()
            'MemoryStream.Close()
            'CryptoStream.Close()
        End If
        Return Convert.ToBase64String(memoryStream.ToArray())
    End Function

    Function functionDecryptText(EncryptedText As String) As String
        InitailizeEncryptionDecryption()
        Dim cypherTextBytes As Byte() = Convert.FromBase64String(EncryptedText)
        Dim memoryStream As MemoryStream = New MemoryStream(cypherTextBytes)
        Dim cryptoStream As CryptoStream = New CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read)
        Dim plainTextBytes(cypherTextBytes.Length) As Byte
        Dim decryptedByteCount As Integer = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length)
        memoryStream.Close()
        cryptoStream.Close()
        Return enc.GetString(plainTextBytes, 0, decryptedByteCount)
    End Function

    Private Sub InitailizeEncryptionDecryption()
        symmetricKey.Mode = CipherMode.CBC
        enc = New System.Text.UTF8Encoding
        encryptor = symmetricKey.CreateEncryptor(KEY_128, IV_128)
        decryptor = symmetricKey.CreateDecryptor(KEY_128, IV_128)
    End Sub

    Public Sub procedureAddFilestoVault()
        Dim openFileDialog1 As New OpenFileDialog With {
            .InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            .Filter = "All your files|*.*",
            .FilterIndex = 1,
            .RestoreDirectory = True,
            .Title = "Select one or more files to add to the Vauhlt",
            .Multiselect = True
        }
        Dim result As Boolean? = openFileDialog1.ShowDialog()
        If result = True Then
            Dim itempaths As String() = openFileDialog1.FileNames
            Try
                Using addzip As New ZipFile(vaultpath + "my_vauhlt.vauhlt")
                    Dim i As Integer
                    For i = 0 To itempaths.Length - 1
                        addzip.CompressionLevel = Ionic.Zlib.CompressionLevel.BestCompression
                        addzip.UseZip64WhenSaving = Zip64Option.AsNecessary
                        addzip.Encryption = EncryptionAlgorithm.WinZipAes256
                        If openFileDialog1.FileNames.Count = 1 Then
                            addzip.Password = functionMD5Encrypter(hardcodedpassword)
                            addzip.UpdateFile(itempaths(i), "")
                        Else
                            ' will add Files or Dirs, recursing and flattening subdirectories.
                            addzip.Password = functionMD5Encrypter(hardcodedpassword)
                            addzip.UpdateItem(itempaths(i), "")
                        End If
                    Next i
                    addzip.Save()
                    addzip.Dispose()
                End Using
            Catch ex1 As Exception
                MsgBox(ex1.Message)
            End Try
            procedureRefreshVauhltFileToList()
        Else
            procedureRefreshVauhltFileToList()
        End If
    End Sub
    Public Sub procedureDeleteFilefromVault()
        Dim zipFileToRead As String = vaultpath + "my_vauhlt.vauhlt"
        Dim candidate As String = WindowMain.communicator.lstbxFilesList.SelectedItem
        If candidate <> "" Then
            Using zip As ZipFile = ZipFile.Read(zipFileToRead)
                If zip.EntryFileNames.Contains(candidate) Then
                    zip.RemoveEntry(candidate)
                    zip.Save()
                    zip.Dispose()
                    procedureRefreshVauhltFileToList()
                End If
            End Using
        Else
            MsgBox("There are no files to delete.")
        End If
    End Sub
    Public Sub Run()
        Try
            Using s1 As Stream = ZipIntoMemory("c:\temp\dir1")
                Using s2 As Stream = ZipIntoMemory("c:\temp\dir2")
                    Using zip1 As New ZipFile
                        zip1.AddEntry("test1.zip", s1)
                        zip1.Password = "blah"
                        zip1.AddEntry("test2.zip", s2)
                        ' save to a file.  Could also save to a stream here
                        zip1.Save(AppDomain.CurrentDomain.BaseDirectory + "Tescher.zip")
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message.ToString)
        End Try
    End Sub

    Public Function ZipIntoMemory(ByVal path As String) As Stream
        Dim ms As New MemoryStream
        Using zip1 As New ZipFile
            zip1.AddDirectory(path, "Result")
            zip1.Save(ms)
        End Using
        ' move the stream position to the beginning
        ms.Seek(0, SeekOrigin.Begin)
        Return ms
    End Function
    'Public Sub New()        

    'End Sub

    Public Sub backgroundworkerFilesControl_DoWork(ByVal sender As Object, ByVal e As DoWorkEventArgs)
        Dim max As Integer = CInt(e.Argument)
        Dim result As Integer = 0

        For i As Integer = 0 To max - 1
            Dim progressPercentage As Integer = Convert.ToInt32(i / max * 100)

            If i Mod 42 = 0 Then
                result += 1
                TryCast(sender, BackgroundWorker).ReportProgress(progressPercentage, i)
            Else
                TryCast(sender, BackgroundWorker).ReportProgress(progressPercentage)
            End If

            Threading.Thread.Sleep(1)
        Next

        e.Result = result
    End Sub

    Public Sub backgroundworkerFilesControl_ProgressChanged(ByVal sender As Object, ByVal e As ProgressChangedEventArgs)
        WindowProgress.communicator.prgrssbrProgress.Value = e.ProgressPercentage + 1
        WindowProgress.communicator.lblOperationProgress.Text = "Operation Progress: " + (e.ProgressPercentage + 1).ToString + "%"
        'If e.UserState IsNot Nothing Then lbResults.Items.Add(e.UserState)
    End Sub

    Public Sub backgroundworkerFilesControl_RunWorkerCompleted(ByVal sender As Object, ByVal e As RunWorkerCompletedEventArgs)
        'MessageBox.Show("Numbers between 0 and 10000 divisible by 7: " & e.Result)
    End Sub
End Module
