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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // SQL bağlantı dizesi
            string connectionString = @"Server=EMIR\SQLEXPRESS;Database=İşveİşçiBulmaOtamasyonu;Trusted_Connection=True;";

            // SQL sorgusu
            string query = "SELECT * FROM Araba";

            // DataTable kullanarak verileri sakla
            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    // Bağlantıyı aç
                    connection.Open();

                    // SqlDataAdapter kullanarak verileri al
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                    // DataTable'a verileri doldur
                    adapter.Fill(dataTable);

                    // DataGridView'e verileri bağla
                    dataGridView1.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Bir hata oluştu: " + ex.Message);
                }
            }
        }
    }
}
