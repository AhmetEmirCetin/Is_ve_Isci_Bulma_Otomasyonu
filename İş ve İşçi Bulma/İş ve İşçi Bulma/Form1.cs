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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private static string connectionString = @"Server=EMIR\SQLEXPRESS;Database=İşveİşçiBulmaOtamasyonu;Trusted_Connection=True;";

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txt_kullaniciAd.Text;
            string sifre = txt_sifre.Text;

            // SQL bağlantı dizesi
            string connectionString = @"Server=EMIR\SQLEXPRESS;Database=İşveİşçiBulmaOtamasyonu;Trusted_Connection=True;";

            // SQL sorgusu
            string query = "SELECT COUNT(*) FROM KayitEkrani WHERE user_name = @1 AND password = @2";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Parametreleri ekliyoruz
                        command.Parameters.AddWithValue("@1", txt_kullaniciAd.Text);
                        command.Parameters.AddWithValue("@2", txt_sifre.Text);

                        // Sorguyu çalıştır ve sonuç al
                        int userCount = Convert.ToInt32(command.ExecuteScalar());

                        if (userCount > 0)
                        {
                            MessageBox.Show("Giriş başarılı!");
                            Form2 nesne = new Form2();
                            nesne.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı adı veya şifre hatalı.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Bir hata oluştu: " + ex.Message);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
