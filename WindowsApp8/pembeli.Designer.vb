<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class pembeli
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
        Me.txtNamaPembeli = New System.Windows.Forms.TextBox()
        Me.nama_pembeli = New System.Windows.Forms.Label()
        Me.txtIdPembeli = New System.Windows.Forms.TextBox()
        Me.id_pembeli = New System.Windows.Forms.Label()
        Me.dgv_pembeli = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.btnbuang = New System.Windows.Forms.Button()
        Me.btnreset = New System.Windows.Forms.Button()
        Me.btnedit = New System.Windows.Forms.Button()
        Me.btnsimpan = New System.Windows.Forms.Button()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.dgv_pembeli, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtNamaPembeli
        '
        Me.txtNamaPembeli.Location = New System.Drawing.Point(250, 253)
        Me.txtNamaPembeli.Name = "txtNamaPembeli"
        Me.txtNamaPembeli.Size = New System.Drawing.Size(128, 20)
        Me.txtNamaPembeli.TabIndex = 58
        '
        'nama_pembeli
        '
        Me.nama_pembeli.AutoSize = True
        Me.nama_pembeli.Location = New System.Drawing.Point(283, 226)
        Me.nama_pembeli.Name = "nama_pembeli"
        Me.nama_pembeli.Size = New System.Drawing.Size(75, 13)
        Me.nama_pembeli.TabIndex = 53
        Me.nama_pembeli.Text = "nama_pembeli"
        '
        'txtIdPembeli
        '
        Me.txtIdPembeli.Location = New System.Drawing.Point(250, 186)
        Me.txtIdPembeli.Name = "txtIdPembeli"
        Me.txtIdPembeli.Size = New System.Drawing.Size(128, 20)
        Me.txtIdPembeli.TabIndex = 59
        '
        'id_pembeli
        '
        Me.id_pembeli.AutoSize = True
        Me.id_pembeli.Location = New System.Drawing.Point(283, 157)
        Me.id_pembeli.Name = "id_pembeli"
        Me.id_pembeli.Size = New System.Drawing.Size(57, 13)
        Me.id_pembeli.TabIndex = 54
        Me.id_pembeli.Text = "id_pembeli"
        '
        'dgv_pembeli
        '
        Me.dgv_pembeli.AllowUserToAddRows = False
        Me.dgv_pembeli.AllowUserToDeleteRows = False
        Me.dgv_pembeli.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgv_pembeli.BackgroundColor = System.Drawing.SystemColors.Menu
        Me.dgv_pembeli.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_pembeli.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column3})
        Me.dgv_pembeli.Location = New System.Drawing.Point(384, 136)
        Me.dgv_pembeli.MultiSelect = False
        Me.dgv_pembeli.Name = "dgv_pembeli"
        Me.dgv_pembeli.ReadOnly = True
        Me.dgv_pembeli.RowHeadersVisible = False
        Me.dgv_pembeli.Size = New System.Drawing.Size(500, 209)
        Me.dgv_pembeli.TabIndex = 49
        '
        'Column1
        '
        Me.Column1.DataPropertyName = "id_pembeli"
        Me.Column1.HeaderText = "id_pembeli"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        '
        'Column3
        '
        Me.Column3.DataPropertyName = "nama_pembeli"
        Me.Column3.HeaderText = "nama_pembeli"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Image = Global.WindowsApp8.My.Resources.Resources.b4359073fd138921c60591454f730f3f
        Me.PictureBox2.Location = New System.Drawing.Point(384, 10)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(322, 105)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 48
        Me.PictureBox2.TabStop = False
        '
        'btnbuang
        '
        Me.btnbuang.Image = Global.WindowsApp8.My.Resources.Resources.trash
        Me.btnbuang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnbuang.Location = New System.Drawing.Point(676, 399)
        Me.btnbuang.Name = "btnbuang"
        Me.btnbuang.Size = New System.Drawing.Size(113, 41)
        Me.btnbuang.TabIndex = 47
        Me.btnbuang.Text = "buang"
        Me.btnbuang.UseVisualStyleBackColor = True
        '
        'btnreset
        '
        Me.btnreset.BackColor = System.Drawing.Color.Red
        Me.btnreset.Image = Global.WindowsApp8.My.Resources.Resources.circular
        Me.btnreset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnreset.Location = New System.Drawing.Point(557, 399)
        Me.btnreset.Name = "btnreset"
        Me.btnreset.Size = New System.Drawing.Size(113, 41)
        Me.btnreset.TabIndex = 46
        Me.btnreset.Text = "reset"
        Me.btnreset.UseVisualStyleBackColor = False
        '
        'btnedit
        '
        Me.btnedit.BackColor = System.Drawing.Color.Gold
        Me.btnedit.Image = Global.WindowsApp8.My.Resources.Resources.edit__1_
        Me.btnedit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnedit.Location = New System.Drawing.Point(418, 399)
        Me.btnedit.Name = "btnedit"
        Me.btnedit.Size = New System.Drawing.Size(113, 41)
        Me.btnedit.TabIndex = 45
        Me.btnedit.Text = "edit"
        Me.btnedit.UseVisualStyleBackColor = False
        '
        'btnsimpan
        '
        Me.btnsimpan.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnsimpan.Image = Global.WindowsApp8.My.Resources.Resources.bookmark
        Me.btnsimpan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnsimpan.Location = New System.Drawing.Point(286, 399)
        Me.btnsimpan.Name = "btnsimpan"
        Me.btnsimpan.Size = New System.Drawing.Size(113, 41)
        Me.btnsimpan.TabIndex = 44
        Me.btnsimpan.Text = "simpan"
        Me.btnsimpan.UseVisualStyleBackColor = False
        '
        'btnRefresh
        '
        Me.btnRefresh.BackColor = System.Drawing.Color.Red
        Me.btnRefresh.Image = Global.WindowsApp8.My.Resources.Resources.circular
        Me.btnRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefresh.Location = New System.Drawing.Point(795, 399)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(113, 41)
        Me.btnRefresh.TabIndex = 60
        Me.btnRefresh.Text = "refresh"
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Image = Global.WindowsApp8.My.Resources.Resources.download__7_
        Me.PictureBox1.Location = New System.Drawing.Point(252, 32)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(147, 83)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 48
        Me.PictureBox1.TabStop = False
        '
        'pembeli
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.WindowsApp8.My.Resources.Resources.Gemini_Generated_Image_qqf9s1qqf9s1qqf9
        Me.ClientSize = New System.Drawing.Size(884, 749)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.txtNamaPembeli)
        Me.Controls.Add(Me.nama_pembeli)
        Me.Controls.Add(Me.txtIdPembeli)
        Me.Controls.Add(Me.id_pembeli)
        Me.Controls.Add(Me.dgv_pembeli)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.btnbuang)
        Me.Controls.Add(Me.btnreset)
        Me.Controls.Add(Me.btnedit)
        Me.Controls.Add(Me.btnsimpan)
        Me.Name = "pembeli"
        Me.Text = "pembeli"
        CType(Me.dgv_pembeli, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtNamaPembeli As TextBox
    Friend WithEvents nama_pembeli As Label
    Friend WithEvents txtIdPembeli As TextBox
    Friend WithEvents id_pembeli As Label
    Friend WithEvents dgv_pembeli As DataGridView
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents btnbuang As Button
    Friend WithEvents btnreset As Button
    Friend WithEvents btnedit As Button
    Friend WithEvents btnsimpan As Button
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents btnRefresh As Button
    Friend WithEvents PictureBox1 As PictureBox
End Class
