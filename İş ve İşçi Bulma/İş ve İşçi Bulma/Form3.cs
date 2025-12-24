using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace İş_ve_İşçi_Bulma
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=EMIR\SQLEXPRESS;Initial Catalog=İşVeİşçiBulmaOtamasyonu;Integrated Security=True";

            // Kullanıcıdan alınan bilgiler
            string adSoyad = txt_AdSoyad.Text;
            string kullaniciAdi = txt_KullaniciAdi.Text;
            string eposta = txt_Eposta.Text;
            string sifre = txt_Sifre.Text;
            string sehir = cmb_Sehir.Text;

            // SQL sorgusu
            string query = "INSERT INTO KayitEkrani (User_Name, Password, [E-mail], Name, City) VALUES (@UserName, @Password, @Email, @Name, @City)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Parametreleri ekle
                        command.Parameters.AddWithValue("@UserName", kullaniciAdi);
                        command.Parameters.AddWithValue("@Password", sifre);
                        command.Parameters.AddWithValue("@Email", eposta);
                        command.Parameters.AddWithValue("@Name", adSoyad);
                        command.Parameters.AddWithValue("@City", sehir);

                        // Sorguyu çalıştır
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Kayıt başarıyla eklendi!");
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Kayıt eklenemedi.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }
    }
}

