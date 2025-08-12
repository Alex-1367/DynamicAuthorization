Imports System.Linq
Imports System.Windows.Forms

Public Class MainForm
    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.WindowState = FormWindowState.Maximized
        Me.IsMdiContainer = True
        Me.Icon = My.Resources.Logo2
        'Me.Opacity = 0
        Me.ShowInTaskbar = False
        ShowLoginForm()
    End Sub

    Private Sub ShowLoginForm()
        Dim loginForm As New LoginForm()
        loginForm.MdiParent = Me
        loginForm.StartPosition = FormStartPosition.CenterScreen
        loginForm.FormBorderStyle = FormBorderStyle.FixedDialog
        loginForm.ControlBox = False
        loginForm.MaximizeBox = False
        loginForm.MinimizeBox = False

        AddHandler loginForm.FormClosed, AddressOf LoginForm_Closed
        loginForm.Show()
    End Sub

    Private Sub LoginForm_Closed(sender As Object, e As FormClosedEventArgs)
        Dim loginForm = DirectCast(sender, LoginForm)

        If loginForm.DialogResult = DialogResult.OK Then
            ' Successful login - show main form
            Me.Opacity = 1
            Me.ShowInTaskbar = True

            ' Initialize main form UI
            InitializeMainUI()
        ElseIf loginForm.ShowDialog() <> DialogResult.OK Then
            ' Close application if login failed
            Starter.ForceShutdown()
        End If
    End Sub

    Private Sub InitializeMainUI()
        ' Add your main form initialization code here
        ' Build the menu based on user role
        BuildAuthorizedMenu()
    End Sub

    Private Sub BuildAuthorizedMenu()
        ' Clear existing menu items
        TopMenu.Items.Clear()

        ' Always add File->Exit menu (no authorization needed)
        Dim fileMenu As New ToolStripMenuItem("&File")
        Dim exitItem As New ToolStripMenuItem("E&xit", Nothing, AddressOf mnuExit_Click)
        fileMenu.DropDownItems.Add(exitItem)
        TopMenu.Items.Add(fileMenu)

        ' Get menu items for current user's role
        Dim authorizedMenus = MenuRepository.GetAll().
            Where(Function(m) m.ToLogin = CurrentUser.Loginid AndAlso m.Isactive = True).
            GroupBy(Function(m) m.Menuitem).
            ToList()

        ' Build dynamic menu structure
        For Each menuGroup In authorizedMenus
            Dim mainMenuItem As New ToolStripMenuItem(menuGroup.Key)

            ' Check if this is a menu with subitems
            If menuGroup.Any(Function(m) Not String.IsNullOrEmpty(m.Submenuitem)) Then
                ' Add submenu items
                For Each subItem In menuGroup.Where(Function(m) Not String.IsNullOrEmpty(m.Submenuitem))
                    Dim subMenuItem As New ToolStripMenuItem(subItem.Submenuitem, Nothing, AddressOf DynamicMenuItem_Click)
                    subMenuItem.Tag = subItem.Submenuitem ' Store identifier
                    mainMenuItem.DropDownItems.Add(subMenuItem)
                Next
            Else
                ' Single menu item with no subitems
                mainMenuItem.Tag = menuGroup.Key ' Store identifier
                AddHandler mainMenuItem.Click, AddressOf DynamicMenuItem_Click
            End If

            TopMenu.Items.Add(mainMenuItem)
        Next
    End Sub

    Private Sub DynamicMenuItem_Click(sender As Object, e As EventArgs)
        Dim menuItem = DirectCast(sender, ToolStripMenuItem)
        Dim itemName = menuItem.Tag.ToString()

        ' Handle menu item clicks based on their Tag
        Select Case itemName
            Case "Users"
                Dim usersFrm As New UsersForm()
                usersFrm.MdiParent = Me
                usersFrm.Show()

            Case "City"
                Dim townFrm As New TownForm()
                townFrm.MdiParent = Me
                townFrm.Show()


            Case "Restaurant"
                Dim restaurantFrm As New RestaurantForm()
                restaurantFrm.MdiParent = Me
                restaurantFrm.Show()

                ' Add cases for other menu items...

            Case Else
                MessageBox.Show($"Action for {itemName} not implemented")
        End Select
    End Sub

    Private Sub mnuExit_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub MainForm_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        Starter.ForceShutdown()
    End Sub


End Class