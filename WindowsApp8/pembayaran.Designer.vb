<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class pembayaran
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.txtIdPesanan = New System.Windows.Forms.TextBox()
        Me.txtIdPembayaran = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lbltotal = New System.Windows.Forms.Label()
        Me.dgvPembayaran = New System.Windows.Forms.DataGridView()
        Me.id_pembayaran = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.id_pesanan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.total_bayar = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.grpPembayaran = New System.Windows.Forms.GroupBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.rbtransfer = New System.Windows.Forms.RadioButton()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.rdoTunai = New System.Windows.Forms.RadioButton()
        Me.PictureBox5 = New System.Windows.Forms.PictureBox()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.rdoOvo = New System.Windows.Forms.RadioButton()
        Me.PictureBox9 = New System.Windows.Forms.PictureBox()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.rdoGopay = New System.Windows.Forms.RadioButton()
        Me.PictureBox7 = New System.Windows.Forms.PictureBox()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.rdoDana = New System.Windows.Forms.RadioButton()
        Me.PictureBox8 = New System.Windows.Forms.PictureBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.rdoQris = New System.Windows.Forms.RadioButton()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnBayar = New System.Windows.Forms.Button()
        CType(Me.dgvPembayaran, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpPembayaran.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        CType(Me.PictureBox9, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel5.SuspendLayout()
        CType(Me.PictureBox7, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel6.SuspendLayout()
        CType(Me.PictureBox8, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtIdPesanan
        '
        Me.txtIdPesanan.Location = New System.Drawing.Point(145, 144)
        Me.txtIdPesanan.Name = "txtIdPesanan"
        Me.txtIdPesanan.Size = New System.Drawing.Size(128, 20)
        Me.txtIdPesanan.TabIndex = 41
        '
        'txtIdPembayaran
        '
        Me.txtIdPembayaran.Location = New System.Drawing.Point(145, 96)
        Me.txtIdPembayaran.Name = "txtIdPembayaran"
        Me.txtIdPembayaran.Size = New System.Drawing.Size(128, 20)
        Me.txtIdPembayaran.TabIndex = 42
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(168, 66)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(76, 13)
        Me.Label1.TabIndex = 43
        Me.Label1.Text = "id pembayaran"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(182, 128)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(62, 13)
        Me.Label2.TabIndex = 44
        Me.Label2.Text = "id_pesanan"
        '
        'lbltotal
        '
        Me.lbltotal.AutoSize = True
        Me.lbltotal.Location = New System.Drawing.Point(182, 193)
        Me.lbltotal.Name = "lbltotal"
        Me.lbltotal.Size = New System.Drawing.Size(30, 13)
        Me.lbltotal.TabIndex = 45
        Me.lbltotal.Text = "total:"
        '
        'dgvPembayaran
        '
        Me.dgvPembayaran.AllowUserToAddRows = False
        Me.dgvPembayaran.AllowUserToDeleteRows = False
        Me.dgvPembayaran.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPembayaran.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPembayaran.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.id_pembayaran, Me.id_pesanan, Me.total_bayar, Me.Column1})
        Me.dgvPembayaran.Location = New System.Drawing.Point(274, 356)
        Me.dgvPembayaran.MultiSelect = False
        Me.dgvPembayaran.Name = "dgvPembayaran"
        Me.dgvPembayaran.ReadOnly = True
        Me.dgvPembayaran.RowHeadersVisible = False
        Me.dgvPembayaran.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPembayaran.Size = New System.Drawing.Size(598, 227)
        Me.dgvPembayaran.TabIndex = 47
        '
        'id_pembayaran
        '
        Me.id_pembayaran.DataPropertyName = "id_pembayaran"
        Me.id_pembayaran.HeaderText = "id pembayaran"
        Me.id_pembayaran.Name = "id_pembayaran"
        Me.id_pembayaran.ReadOnly = True
        '
        'id_pesanan
        '
        Me.id_pesanan.DataPropertyName = "id_pesanan"
        Me.id_pesanan.HeaderText = "id pesanan"
        Me.id_pesanan.Name = "id_pesanan"
        Me.id_pesanan.ReadOnly = True
        '
        'total_bayar
        '
        Me.total_bayar.DataPropertyName = "total_bayar"
        Me.total_bayar.HeaderText = "total bayar"
        Me.total_bayar.Name = "total_bayar"
        Me.total_bayar.ReadOnly = True
        '
        'Column1
        '
        Me.Column1.DataPropertyName = "METODE"
        Me.Column1.HeaderText = "METODE"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        '
        'grpPembayaran
        '
        Me.grpPembayaran.Controls.Add(Me.Panel2)
        Me.grpPembayaran.Controls.Add(Me.Panel3)
        Me.grpPembayaran.Controls.Add(Me.Panel4)
        Me.grpPembayaran.Controls.Add(Me.Panel5)
        Me.grpPembayaran.Controls.Add(Me.Panel6)
        Me.grpPembayaran.Controls.Add(Me.Panel1)
        Me.grpPembayaran.Location = New System.Drawing.Point(279, 66)
        Me.grpPembayaran.Name = "grpPembayaran"
        Me.grpPembayaran.Size = New System.Drawing.Size(604, 228)
        Me.grpPembayaran.TabIndex = 48
        Me.grpPembayaran.TabStop = False
        Me.grpPembayaran.Text = "Metode Pembayaran"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.rbtransfer)
        Me.Panel2.Controls.Add(Me.PictureBox4)
        Me.Panel2.Location = New System.Drawing.Point(424, 121)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(164, 69)
        Me.Panel2.TabIndex = 2
        '
        'rbtransfer
        '
        Me.rbtransfer.AutoSize = True
        Me.rbtransfer.Location = New System.Drawing.Point(61, 42)
        Me.rbtransfer.Name = "rbtransfer"
        Me.rbtransfer.Size = New System.Drawing.Size(92, 17)
        Me.rbtransfer.TabIndex = 49
        Me.rbtransfer.TabStop = True
        Me.rbtransfer.Text = "Transfer Bank"
        Me.rbtransfer.UseVisualStyleBackColor = True
        '
        'PictureBox4
        '
        Me.PictureBox4.Image = Global.WindowsApp8.My.Resources.Resources.bank_building1
        Me.PictureBox4.Location = New System.Drawing.Point(61, 6)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(100, 36)
        Me.PictureBox4.TabIndex = 0
        Me.PictureBox4.TabStop = False
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.rdoTunai)
        Me.Panel3.Controls.Add(Me.PictureBox5)
        Me.Panel3.Location = New System.Drawing.Point(214, 115)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(164, 69)
        Me.Panel3.TabIndex = 2
        '
        'rdoTunai
        '
        Me.rdoTunai.AutoSize = True
        Me.rdoTunai.Location = New System.Drawing.Point(54, 48)
        Me.rdoTunai.Name = "rdoTunai"
        Me.rdoTunai.Size = New System.Drawing.Size(52, 17)
        Me.rdoTunai.TabIndex = 4
        Me.rdoTunai.TabStop = True
        Me.rdoTunai.Text = "Tunai"
        Me.rdoTunai.UseVisualStyleBackColor = True
        '
        'PictureBox5
        '
        Me.PictureBox5.Image = Global.WindowsApp8.My.Resources.Resources.save_money
        Me.PictureBox5.Location = New System.Drawing.Point(61, 6)
        Me.PictureBox5.Name = "PictureBox5"
        Me.PictureBox5.Size = New System.Drawing.Size(100, 36)
        Me.PictureBox5.TabIndex = 0
        Me.PictureBox5.TabStop = False
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.rdoOvo)
        Me.Panel4.Controls.Add(Me.PictureBox9)
        Me.Panel4.Location = New System.Drawing.Point(6, 115)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(164, 69)
        Me.Panel4.TabIndex = 2
        '
        'rdoOvo
        '
        Me.rdoOvo.AutoSize = True
        Me.rdoOvo.Location = New System.Drawing.Point(54, 48)
        Me.rdoOvo.Name = "rdoOvo"
        Me.rdoOvo.Size = New System.Drawing.Size(45, 17)
        Me.rdoOvo.TabIndex = 3
        Me.rdoOvo.TabStop = True
        Me.rdoOvo.Text = "Ovo"
        Me.rdoOvo.UseVisualStyleBackColor = True
        '
        'PictureBox9
        '
        Me.PictureBox9.Image = Global.WindowsApp8.My.Resources.Resources.technology
        Me.PictureBox9.Location = New System.Drawing.Point(61, 12)
        Me.PictureBox9.Name = "PictureBox9"
        Me.PictureBox9.Size = New System.Drawing.Size(100, 36)
        Me.PictureBox9.TabIndex = 2
        Me.PictureBox9.TabStop = False
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.rdoGopay)
        Me.Panel5.Controls.Add(Me.PictureBox7)
        Me.Panel5.Location = New System.Drawing.Point(424, 24)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(164, 69)
        Me.Panel5.TabIndex = 2
        '
        'rdoGopay
        '
        Me.rdoGopay.AutoSize = True
        Me.rdoGopay.Location = New System.Drawing.Point(49, 36)
        Me.rdoGopay.Name = "rdoGopay"
        Me.rdoGopay.Size = New System.Drawing.Size(54, 17)
        Me.rdoGopay.TabIndex = 5
        Me.rdoGopay.TabStop = True
        Me.rdoGopay.Text = "gopay"
        Me.rdoGopay.UseVisualStyleBackColor = True
        '
        'PictureBox7
        '
        Me.PictureBox7.Image = Global.WindowsApp8.My.Resources.Resources.technology
        Me.PictureBox7.Location = New System.Drawing.Point(61, 6)
        Me.PictureBox7.Name = "PictureBox7"
        Me.PictureBox7.Size = New System.Drawing.Size(100, 36)
        Me.PictureBox7.TabIndex = 0
        Me.PictureBox7.TabStop = False
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.rdoDana)
        Me.Panel6.Controls.Add(Me.PictureBox8)
        Me.Panel6.Location = New System.Drawing.Point(214, 24)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(164, 69)
        Me.Panel6.TabIndex = 2
        '
        'rdoDana
        '
        Me.rdoDana.AutoSize = True
        Me.rdoDana.Location = New System.Drawing.Point(54, 45)
        Me.rdoDana.Name = "rdoDana"
        Me.rdoDana.Size = New System.Drawing.Size(51, 17)
        Me.rdoDana.TabIndex = 49
        Me.rdoDana.TabStop = True
        Me.rdoDana.Text = "Dana"
        Me.rdoDana.UseVisualStyleBackColor = True
        '
        'PictureBox8
        '
        Me.PictureBox8.Image = Global.WindowsApp8.My.Resources.Resources.wallet__1_
        Me.PictureBox8.Location = New System.Drawing.Point(61, 6)
        Me.PictureBox8.Name = "PictureBox8"
        Me.PictureBox8.Size = New System.Drawing.Size(100, 36)
        Me.PictureBox8.TabIndex = 0
        Me.PictureBox8.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.rdoQris)
        Me.Panel1.Controls.Add(Me.PictureBox3)
        Me.Panel1.Location = New System.Drawing.Point(6, 24)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(164, 69)
        Me.Panel1.TabIndex = 0
        '
        'rdoQris
        '
        Me.rdoQris.AutoSize = True
        Me.rdoQris.Location = New System.Drawing.Point(54, 45)
        Me.rdoQris.Name = "rdoQris"
        Me.rdoQris.Size = New System.Drawing.Size(43, 17)
        Me.rdoQris.TabIndex = 1
        Me.rdoQris.TabStop = True
        Me.rdoQris.Text = "Qris"
        Me.rdoQris.UseVisualStyleBackColor = True
        '
        'PictureBox3
        '
        Me.PictureBox3.Image = Global.WindowsApp8.My.Resources.Resources.qr_code
        Me.PictureBox3.Location = New System.Drawing.Point(61, 6)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(100, 36)
        Me.PictureBox3.TabIndex = 0
        Me.PictureBox3.TabStop = False
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.Color.Red
        Me.btnReset.Image = Global.WindowsApp8.My.Resources.Resources.circular
        Me.btnReset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReset.Location = New System.Drawing.Point(693, 309)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(113, 41)
        Me.btnReset.TabIndex = 27
        Me.btnReset.Text = "reset"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'btnBayar
        '
        Me.btnBayar.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnBayar.Image = Global.WindowsApp8.My.Resources.Resources.bookmark
        Me.btnBayar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBayar.Location = New System.Drawing.Point(302, 309)
        Me.btnBayar.Name = "btnBayar"
        Me.btnBayar.Size = New System.Drawing.Size(113, 41)
        Me.btnBayar.TabIndex = 25
        Me.btnBayar.Text = "Bayar"
        Me.btnBayar.UseVisualStyleBackColor = False
        '
        'pembayaran
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(884, 749)
        Me.Controls.Add(Me.grpPembayaran)
        Me.Controls.Add(Me.dgvPembayaran)
        Me.Controls.Add(Me.lbltotal)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtIdPesanan)
        Me.Controls.Add(Me.txtIdPembayaran)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.btnBayar)
        Me.Name = "pembayaran"
        Me.Text = "pembayaran"
        CType(Me.dgvPembayaran, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpPembayaran.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        CType(Me.PictureBox9, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        CType(Me.PictureBox7, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel6.ResumeLayout(False)
        Me.Panel6.PerformLayout()
        CType(Me.PictureBox8, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtIdPesanan As TextBox
    Friend WithEvents txtIdPembayaran As TextBox
    Friend WithEvents btnReset As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lbltotal As Label
    Friend WithEvents dgvPembayaran As DataGridView
    Friend WithEvents btnBayar As Button
    Friend WithEvents grpPembayaran As GroupBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents Panel5 As Panel
    Friend WithEvents PictureBox7 As PictureBox
    Friend WithEvents Panel6 As Panel
    Friend WithEvents PictureBox8 As PictureBox
    Friend WithEvents id_pembayaran As DataGridViewTextBoxColumn
    Friend WithEvents id_pesanan As DataGridViewTextBoxColumn
    Friend WithEvents total_bayar As DataGridViewTextBoxColumn
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents rdoDana As RadioButton
    Friend WithEvents rdoQris As RadioButton
    Friend WithEvents rbtransfer As RadioButton
    Friend WithEvents rdoTunai As RadioButton
    Friend WithEvents Panel4 As Panel
    Friend WithEvents rdoOvo As RadioButton
    Friend WithEvents PictureBox9 As PictureBox
    Friend WithEvents rdoGopay As RadioButton
End Class
