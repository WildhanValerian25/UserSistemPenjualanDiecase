using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace UserSistemPenjualanDiecase
{
    public partial class FormProduct : Form
    {
        private readonly string connectionString =
            @"Server=LAPTOP-24A5CGHI\WILDHANFIGHT;Database=db_penjualan_diecast;Integrated Security=True";

        // ✅ Simpan ID pelanggan di sini (dikirim dari FormUser saat login)
        public static int currentUserId = 0;

        public FormProduct()
        {
            InitializeComponent();
            dgvKatalog.Visible = false; // Kunci di awal
        }

        private void FormProduct_Load(object sender, EventArgs e)
        {
             // ✅ Langsung tampilkan semua produk saat form dibuka
        }

        private void MuatKatalog(string kataKunci)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT id_produk, nama_produk, merek, harga, stok 
                             FROM PRODUK 
                             WHERE is_aktif = 1 
                             AND (nama_produk LIKE @cari OR merek LIKE @cari)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@cari", "%" + kataKunci + "%");
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // ✅ 1. Masukkan data ke sumber tabel
                        dgvKatalog.DataSource = dt;

                        // ✅ 2. LOGIKA KRUSIAL: Munculkan jika ada data
                        if (dt.Rows.Count > 0)
                        {
                            dgvKatalog.Visible = true; // Munculkan dari persembunyian
                            dgvKatalog.BringToFront(); // Pastikan tidak tertutup objek lain
                        }
                        else
                        {
                            dgvKatalog.Visible = false; // Tetap sembunyi jika tidak ketemu
                            if (!string.IsNullOrEmpty(kataKunci))
                                MessageBox.Show("Barang nggak ada blay!");
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error Database: " + ex.Message); }
        }

        private void btnCariProduct_Click(object sender, EventArgs e)
        {
            string inputUser = txtCari.Text.Trim();

            if (string.IsNullOrEmpty(inputUser))
            {
                // Jika kotak pencarian kosong, sembunyikan tabel
                dgvKatalog.Visible = false;
                MessageBox.Show("Silakan ketik nama produk yang dicari blay!", "Peringatan");
            }
            else
            {
                // Jalankan fungsi pencarian
                MuatKatalog(inputUser);
            }
        }

        private void btnPesan_Click(object sender, EventArgs e)
        {
            if (dgvKatalog.CurrentRow == null)
            {
                MessageBox.Show("Pilih produk di tabel dulu!", "Peringatan");
                return;
            }

            string idProduk = dgvKatalog.CurrentRow.Cells["id_produk"].Value.ToString();
            string namaModel = dgvKatalog.CurrentRow.Cells["nama_produk"].Value.ToString();
            string hargaMentah = dgvKatalog.CurrentRow.Cells["harga"].Value.ToString();

            string hargaBersih = Regex.Replace(hargaMentah, @"[^\d.]", "");
            if (!decimal.TryParse(hargaBersih, out decimal hargaFinal))
            {
                MessageBox.Show("Format harga tidak valid!", "Error");
                return;
            }

            string info = $"Konfirmasi Pesanan:\nModel: {namaModel}\nHarga: Rp {hargaFinal:N0}\n\nLanjutkan pesan?";

            if (MessageBox.Show(info, "Konfirmasi", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = @"INSERT INTO PESANAN 
                                        (id_pelanggan, id_produk, jumlah, total_harga, 
                                         tanggal_pesan, alamat_kirim, status_pesanan) 
                                        VALUES (@idPel, @idProd, @qty, @total, 
                                                GETDATE(), @alamat, @status)";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@idPel", currentUserId); // ✅ pakai field lokal
                            cmd.Parameters.AddWithValue("@idProd", idProduk);
                            cmd.Parameters.AddWithValue("@qty", 1);
                            cmd.Parameters.AddWithValue("@total", hargaFinal);
                            cmd.Parameters.AddWithValue("@alamat", "Bawen, Kab. Semarang");
                            cmd.Parameters.AddWithValue("@status", "Diproses");
                            
                            int rows = cmd.ExecuteNonQuery();
                            if (rows > 0)
                                MessageBox.Show($"Pesanan {namaModel} Berhasil!", "Sukses",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Gagal simpan: " + ex.Message, "Error");
                    }
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            currentUserId = 0;
            MessageBox.Show("Anda telah logout.");
            FormUser formUser = new FormUser(); // ✅ Kembali ke FormUser, bukan Form1
            formUser.Show();
            this.Close();
        }
    }
}