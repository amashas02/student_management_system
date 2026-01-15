using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace studentmanagementsystem
{
    public partial class fee : Form
    {
        private string connectionString = @"Data Source=DESKTOP-T8BBUC8;Initial Catalog=StudentMdb;Integrated Security=True;";

        public fee()
        {
            InitializeComponent();
            LoadFeesData();
        }
        private void LoadFeesData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT FeeID, StudentID, Amount, PaymentDate FROM Fees";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                dataGridView1.DataSource = dataTable; // Bind the data to the DataGridView
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            string query = "INSERT INTO Fees (StudentID, Amount, PaymentDate) VALUES (@StudentID, @Amount, @PaymentDate)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentID", cmbStudent.Text);
                    cmd.Parameters.AddWithValue("@Amount", Convert.ToDecimal(txtFeeAmount.Text)); // Ensure the amount is numeric
                    cmd.Parameters.AddWithValue("@PaymentDate", dateTimePicker1.Value); // Payment date from DateTimePicker

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Fee submitted successfully!");

                    LoadFeesData();// Refresh the DataGridView to show the new record
                }

                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }
    }
}


       

