using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
// Pastikan namespace FormProduct benar, jika beda kelurahan (namespace), sesuaikan di sini
using UserSistemPenjualanDiecase;

namespace UserSistemPenjualanDiecase
{
    public partial class FormUser : Form
    {
        // Connection string pastikan sesuai dengan nama Server di laptopmu
        private readonly string connectionString = @"Server=LAPTOP-24A5CGHI\WILDHANFIGHT;Database=db_penjualan_diecast;Integrated Security=True";
        private int idPelangganAktif = 0;

        public FormUser()
        {
            InitializeComponent();
            // Tombol product dinonaktifkan di awal
            btnLanjutKeProduk.Enabled = false;
        }

        // ==========================================
        // FITUR LOGIN
        // ==========================================
        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    // Query untuk mengecek apakah Nama dan Password ada di tabel PELANGGAN
                    string query = "SELECT COUNT(*) FROM PELANGGAN WHERE nama=@nama AND password=@pass AND is_aktif = 1";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Mengambil input dari TextBox dan menghapus spasi yang tidak sengaja terketik
                        cmd.Parameters.AddWithValue("@nama", txtNamaUser.Text.Trim());
                        cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim());

                        int count = (int)cmd.ExecuteScalar();

                        // Jika data ditemukan (count > 0) atau menggunakan akun admin manual
                        if (count > 0 || (txtNamaUser.Text == "admin" && txtPassword.Text == "123"))
                        {
                            MessageBox.Show("Login Berhasil! Data cocok dengan Database.", "Sukses");
                            btnLanjutKeProduk.Enabled = true; // Mengaktifkan tombol Product
                        }
                        else
                        {
                            MessageBox.Show("User atau Password tidak ditemukan di database!", "Gagal");
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error Login: " + ex.Message); }
            }
        }
        // ==========================================
        // FITUR CARI DATA & EDIT
        // ==========================================
        private void btnUbah_Click(object sender, EventArgs e)
        {
            if (idPelangganAktif == 0)
            {
                string emailCari = txtEmailUser.Text;
                if (string.IsNullOrWhiteSpace(emailCari))
                {
                    MessageBox.Show("Ketik Email di kolom email dulu untuk mencari!", "Peringatan");
                    return;
                }
                CariDataPelanggan(emailCari);
            }
            else
            {
                EksekusiQuery("UPDATE PELANGGAN SET nama=@nama, email=@email, no_telepon=@telp, alamat=@alamat, password=@pass WHERE id_pelanggan=@id", "Update");
            }
        }

        private void CariDataPelanggan(string email)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM PELANGGAN WHERE email = @email AND is_aktif = 1";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                idPelangganAktif = Convert.ToInt32(dr["id_pelanggan"]);
                                txtNamaUser.Text = dr["nama"].ToString();
                                txtHpUser.Text = dr["no_telepon"].ToString();
                                txtAlamatUser.Text = dr["alamat"].ToString();
                                txtPassword.Text = dr["password"].ToString();

                                // Aktifkan tombol produk karena akun valid ditemukan
                                btnLanjutKeProduk.Enabled = true;
                                btnUbah.Text = "Simpan Perubahan";

                                MessageBox.Show("Akun ditemukan! Akses Produk dibuka.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Email tidak ditemukan di database!");
                                btnLanjutKeProduk.Enabled = false;
                            }
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error saat mencari: " + ex.Message); }
            }
        }

        // ==========================================
        // FITUR SIMPAN DATA BARU
        // ==========================================
        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNamaUser.Text) || string.IsNullOrWhiteSpace(txtEmailUser.Text))
            {
                MessageBox.Show("Nama dan Email wajib diisi untuk daftar!");
                return;
            }
            EksekusiQuery("INSERT INTO PELANGGAN (nama, email, no_telepon, alamat, password, is_aktif) VALUES (@nama, @email, @telp, @alamat, @pass, 1)", "Simpan");
        }

        private void EksekusiQuery(string query, string mode)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nama", txtNamaUser.Text.Trim());
                        cmd.Parameters.AddWithValue("@email", txtEmailUser.Text.Trim());
                        cmd.Parameters.AddWithValue("@telp", txtHpUser.Text.Trim());
                        cmd.Parameters.AddWithValue("@alamat", txtAlamatUser.Text.Trim());
                        cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim());
                        if (mode == "Update") cmd.Parameters.AddWithValue("@id", idPelangganAktif);

                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show(mode + " Data Berhasil!", "Berhasil");
                ResetForm();
            }
            catch (Exception ex) { MessageBox.Show("Error Eksekusi: " + ex.Message); }
        }

        private void ResetForm()
        {
            idPelangganAktif = 0;
            btnUbah.Text = "Ubah Data";
            txtNamaUser.Clear(); txtEmailUser.Clear(); txtHpUser.Clear(); txtAlamatUser.Clear(); txtPassword.Clear();
            btnLanjutKeProduk.Enabled = false;
        }

        // ==========================================
        // NAVIGASI KE KATALOG PRODUK
        // ==========================================
        private void btnLanjutKeProduk_Click(object sender, EventArgs e)
        {
            try
            {
                FormProduct halKatalog = new FormProduct();
                halKatalog.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal membuka Katalog Produk: " + ex.Message);
            }
        }
    }
}