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
        lblJudul = New Label()
        lblKode = New Label()
        txtKode = New TextBox()
        lblNama = New Label()
        txtNama = New TextBox()
        lblKategori = New Label()
        cmbKategori = New ComboBox()
        lblHarga = New Label()
        txtHarga = New TextBox()
        lblStok = New Label()
        btnTambah = New Button()
        btnEdit = New Button()
        btnHapus = New Button()
        dgvBarang = New DataGridView()
        colKode = New DataGridViewTextBoxColumn()
        colNama = New DataGridViewTextBoxColumn()
        colKategori = New DataGridViewTextBoxColumn()
        colHarga = New DataGridViewTextBoxColumn()
        colStok = New DataGridViewTextBoxColumn()
        nmuStok = New NumericUpDown()
        CType(dgvBarang, ComponentModel.ISupportInitialize).BeginInit()
        CType(nmuStok, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        lblJudul.ForeColor = Color.Black
        lblJudul.Location = New Point(20, 16)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(411, 38)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Manajemen Inventaris Barang"
        ' 
        ' lblKode
        ' 
        lblKode.AutoSize = True
        lblKode.Location = New Point(20, 68)
        lblKode.Name = "lblKode"
        lblKode.Size = New Size(120, 25)
        lblKode.TabIndex = 1
        lblKode.Text = "Kode Barang"
        ' 
        ' txtKode
        ' 
        txtKode.Location = New Point(146, 69)
        txtKode.Name = "txtKode"
        txtKode.Size = New Size(185, 33)
        txtKode.TabIndex = 2
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Location = New Point(20, 108)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(127, 25)
        lblNama.TabIndex = 3
        lblNama.Text = "Nama Barang"
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(146, 108)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(185, 33)
        txtNama.TabIndex = 4
        ' 
        ' lblKategori
        ' 
        lblKategori.AutoSize = True
        lblKategori.Location = New Point(20, 148)
        lblKategori.Name = "lblKategori"
        lblKategori.Size = New Size(83, 25)
        lblKategori.TabIndex = 5
        lblKategori.Text = "Kategori"
        ' 
        ' cmbKategori
        ' 
        cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKategori.FormattingEnabled = True
        cmbKategori.Items.AddRange(New Object() {"Elektronik", "ATK", "Minuman", "Makanan", "Lainnya"})
        cmbKategori.Location = New Point(146, 145)
        cmbKategori.Name = "cmbKategori"
        cmbKategori.Size = New Size(185, 33)
        cmbKategori.TabIndex = 6
        ' 
        ' lblHarga
        ' 
        lblHarga.AutoSize = True
        lblHarga.Location = New Point(20, 188)
        lblHarga.Name = "lblHarga"
        lblHarga.Size = New Size(102, 25)
        lblHarga.TabIndex = 7
        lblHarga.Text = "Harga (Rp)"
        ' 
        ' txtHarga
        ' 
        txtHarga.Location = New Point(146, 184)
        txtHarga.Name = "txtHarga"
        txtHarga.Size = New Size(185, 33)
        txtHarga.TabIndex = 8
        ' 
        ' lblStok
        ' 
        lblStok.AutoSize = True
        lblStok.Location = New Point(20, 228)
        lblStok.Name = "lblStok"
        lblStok.Size = New Size(47, 25)
        lblStok.TabIndex = 9
        lblStok.Text = "Stok"
        ' 
        ' btnTambah
        ' 
        btnTambah.BackColor = Color.FromArgb(CByte(37), CByte(99), CByte(235))
        btnTambah.FlatAppearance.BorderSize = 0
        btnTambah.FlatStyle = FlatStyle.Flat
        btnTambah.ForeColor = Color.White
        btnTambah.Location = New Point(359, 69)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(90, 34)
        btnTambah.TabIndex = 11
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = False
        ' 
        ' btnEdit
        ' 
        btnEdit.BackColor = Color.FromArgb(CByte(217), CByte(119), CByte(6))
        btnEdit.FlatAppearance.BorderSize = 0
        btnEdit.FlatStyle = FlatStyle.Flat
        btnEdit.ForeColor = Color.White
        btnEdit.Location = New Point(459, 69)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(90, 34)
        btnEdit.TabIndex = 12
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' btnHapus
        ' 
        btnHapus.BackColor = Color.FromArgb(CByte(220), CByte(38), CByte(38))
        btnHapus.FlatAppearance.BorderSize = 0
        btnHapus.FlatStyle = FlatStyle.Flat
        btnHapus.ForeColor = Color.White
        btnHapus.Location = New Point(559, 69)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(90, 34)
        btnHapus.TabIndex = 13
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = False
        ' 
        ' dgvBarang
        ' 
        dgvBarang.AllowUserToAddRows = False
        dgvBarang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBarang.BackgroundColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        dgvBarang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBarang.Columns.AddRange(New DataGridViewColumn() {colKode, colNama, colKategori, colHarga, colStok})
        dgvBarang.Location = New Point(20, 294)
        dgvBarang.MultiSelect = False
        dgvBarang.Name = "dgvBarang"
        dgvBarang.ReadOnly = True
        dgvBarang.RowHeadersWidth = 62
        dgvBarang.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvBarang.Size = New Size(481, 295)
        dgvBarang.TabIndex = 14
        ' 
        ' colKode
        ' 
        colKode.HeaderText = "Kode Barang"
        colKode.MinimumWidth = 8
        colKode.Name = "colKode"
        colKode.ReadOnly = True
        ' 
        ' colNama
        ' 
        colNama.HeaderText = "Nama Barang"
        colNama.MinimumWidth = 8
        colNama.Name = "colNama"
        colNama.ReadOnly = True
        ' 
        ' colKategori
        ' 
        colKategori.HeaderText = "Kategori"
        colKategori.MinimumWidth = 8
        colKategori.Name = "colKategori"
        colKategori.ReadOnly = True
        ' 
        ' colHarga
        ' 
        colHarga.HeaderText = "Harga"
        colHarga.MinimumWidth = 8
        colHarga.Name = "colHarga"
        colHarga.ReadOnly = True
        ' 
        ' colStok
        ' 
        colStok.HeaderText = "Stok"
        colStok.MinimumWidth = 8
        colStok.Name = "colStok"
        colStok.ReadOnly = True
        ' 
        ' nmuStok
        ' 
        nmuStok.Location = New Point(146, 236)
        nmuStok.Name = "nmuStok"
        nmuStok.Size = New Size(180, 33)
        nmuStok.TabIndex = 15
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(11F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(661, 639)
        Controls.Add(nmuStok)
        Controls.Add(dgvBarang)
        Controls.Add(btnHapus)
        Controls.Add(btnEdit)
        Controls.Add(btnTambah)
        Controls.Add(lblStok)
        Controls.Add(txtHarga)
        Controls.Add(lblHarga)
        Controls.Add(cmbKategori)
        Controls.Add(lblKategori)
        Controls.Add(txtNama)
        Controls.Add(lblNama)
        Controls.Add(txtKode)
        Controls.Add(lblKode)
        Controls.Add(lblJudul)
        Font = New Font("Segoe UI", 9.5F)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Aplikasi Inventaris Barang"
        CType(dgvBarang, ComponentModel.ISupportInitialize).EndInit()
        CType(nmuStok, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblKode As System.Windows.Forms.Label
    Friend WithEvents txtKode As System.Windows.Forms.TextBox
    Friend WithEvents lblNama As System.Windows.Forms.Label
    Friend WithEvents txtNama As System.Windows.Forms.TextBox
    Friend WithEvents lblKategori As System.Windows.Forms.Label
    Friend WithEvents cmbKategori As System.Windows.Forms.ComboBox
    Friend WithEvents lblHarga As System.Windows.Forms.Label
    Friend WithEvents txtHarga As System.Windows.Forms.TextBox
    Friend WithEvents lblStok As System.Windows.Forms.Label
    Friend WithEvents btnTambah As System.Windows.Forms.Button
    Friend WithEvents btnEdit As System.Windows.Forms.Button
    Friend WithEvents btnHapus As System.Windows.Forms.Button
    Friend WithEvents dgvBarang As System.Windows.Forms.DataGridView
    Friend WithEvents colKode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colNama As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colKategori As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colHarga As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStok As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents nmuStok As NumericUpDown
End Class
