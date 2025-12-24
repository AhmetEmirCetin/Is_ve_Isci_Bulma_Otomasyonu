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
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=EMIR\SQLEXPRESS;Initial Catalog=İşVeİşçiBulmaOtamasyonu;Integrated Security=True";

            // Kullanıcıdan alınan bilgiler
            string saatlikucretStr = txt_Saatlikucret.Text;
            string konum = txt_Konum.Text;
            string aciklama = txt_Acıklama.Text;
            string isStr = txt_Is.Text;

            // Tür dönüşümleri
            decimal saatlikucret;

            if (!decimal.TryParse(saatlikucretStr, out saatlikucret))
            {
                MessageBox.Show("Saatlik ücret geçerli bir sayı olmalıdır.");
                return;
            }

            // SQL sorgusu
            string query = "INSERT INTO İnsaat (SaatlikUcret, Konum, Acıklama, [is]) VALUES (@SaatlikUcret, @Konum, @Acıklama, @is)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Parametreleri ekle
                        command.Parameters.AddWithValue("@SaatlikUcret", saatlikucret);
                        command.Parameters.AddWithValue("@Konum", konum);
                        command.Parameters.AddWithValue("@Acıklama", aciklama);
                        command.Parameters.AddWithValue("@is", isStr);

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
