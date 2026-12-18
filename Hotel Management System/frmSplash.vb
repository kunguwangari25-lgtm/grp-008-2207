Imports System.Drawing
Imports System.Drawing.Drawing2D

Public Class frmSplash

    ' Declare variables
    Private dots As Integer = 0
    Private spinnerAngle As Single = 0

    ' Timer animation
    Private Sub tmrAnimation_Tick(sender As Object, e As EventArgs) Handles tmrAnimation.Tick

        dots = (dots + 1) Mod 4
        lblDots.Text = New String("."c, dots)

        spinnerAngle = (spinnerAngle + 6) Mod 360
        picSpinner.Invalidate()

    End Sub

    ' Form loading
    Private Sub frmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lblCheck.Visible = False
        lblWelcome.Visible = False

        tmrAnimation.Start()

    End Sub

    Private Sub picSpinner_Paint(sender As Object, e As PaintEventArgs) Handles picSpinner.Paint

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim rect As New Rectangle(10, 10, picSpinner.Width - 20, picSpinner.Height - 20)

        ' Background circle
        Using trackPen As New Pen(Color.FromArgb(60, Color.White), 6)
            trackPen.StartCap = LineCap.Round
            trackPen.EndCap = LineCap.Round
            g.DrawEllipse(trackPen, rect)
        End Using

        ' Gold rotating section
        Using goldPen As New Pen(Color.Gold, 6)
            goldPen.StartCap = LineCap.Round
            goldPen.EndCap = LineCap.Round
            g.DrawArc(goldPen, rect, spinnerAngle, 100)
        End Using

    End Sub
End Class