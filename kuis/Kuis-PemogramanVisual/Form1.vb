Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If cmbKategori.Items.Count > 0 Then
            cmbKategori.SelectedIndex = 0
        End If

        ' Contoh data awal agar tabel langsung terlihat saat dijalankan
        dgvBarang.Rows.Add("B001", "Mouse Wireless", "Elektronik", "75000", "12")
        dgvBarang.Rows.Add("B002", "Buku Tulis A5", "ATK", "15000", "30")
    End Sub

    Private Function ValidasiInput(ByRef harga As Integer, ByRef stok As Integer) As Boolean
        If String.IsNullOrWhiteSpace(txtKode.Text) OrElse String.IsNullOrWhiteSpace(txtNama.Text) Then
            MessageBox.Show("Kode Barang dan Nama Barang wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If cmbKategori.SelectedIndex < 0 Then
            MessageBox.Show("Pilih kategori barang terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If Not Integer.TryParse(txtHarga.Text, harga) OrElse harga <= 0 Then
            MessageBox.Show("Harga harus berupa angka lebih dari 0.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHarga.Focus()
            Return False
        End If

        If Not Integer.TryParse(nmuStok.Text, stok) OrElse stok < 0 Then
            MessageBox.Show("Stok harus berupa angka 0 atau lebih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            nmuStok.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub BersihkanInput()
        txtKode.Clear()
        txtNama.Clear()
        If cmbKategori.Items.Count > 0 Then
            cmbKategori.SelectedIndex = 0
        End If
        txtHarga.Clear()
        nmuStok.Value = 0
        txtKode.Focus()
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Dim harga As Integer
        Dim stok As Integer
        If Not ValidasiInput(harga, stok) Then Exit Sub

        dgvBarang.Rows.Add(txtKode.Text.Trim(), txtNama.Text.Trim(), cmbKategori.Text, harga.ToString(), stok.ToString())
        BersihkanInput()
        MessageBox.Show("Data barang berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If dgvBarang.CurrentRow Is Nothing Then
            MessageBox.Show("Pilih baris data pada tabel yang ingin diubah.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim harga As Integer
        Dim stok As Integer
        If Not ValidasiInput(harga, stok) Then Exit Sub

        Dim row As DataGridViewRow = dgvBarang.CurrentRow
        row.Cells(0).Value = txtKode.Text.Trim()
        row.Cells(1).Value = txtNama.Text.Trim()
        row.Cells(2).Value = cmbKategori.Text
        row.Cells(3).Value = harga.ToString()
        row.Cells(4).Value = stok.ToString()
        BersihkanInput()
        MessageBox.Show("Data barang berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If dgvBarang.CurrentRow Is Nothing Then
            MessageBox.Show("Pilih baris data pada tabel yang ingin dihapus.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin menghapus data terpilih?",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )
        If konfirmasi = DialogResult.Yes Then
            dgvBarang.Rows.Remove(dgvBarang.CurrentRow)
            BersihkanInput()
        End If
    End Sub

    Private Sub dgvBarang_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBarang.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvBarang.Rows(e.RowIndex)
            txtKode.Text = If(row.Cells(0).Value, "").ToString()
            txtNama.Text = If(row.Cells(1).Value, "").ToString()
            cmbKategori.Text = If(row.Cells(2).Value, "").ToString()
            txtHarga.Text = If(row.Cells(3).Value, "").ToString()
            nmuStok.Value = If(row.Cells(4).Value, 0)
        End If
    End Sub

    Private Sub dgvBarang_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBarang.CellContentClick

    End Sub
End Class
