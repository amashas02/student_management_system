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
    public partial class markAttendance : Form
    {
        private string connectionString = @"Data Source=DESKTOP-T8BBUC8;Initial Catalog=StudentMdb;Integrated Security=True;";
        public markAttendance()
        {
            InitializeComponent();
            LoadAttendanceData();
        }
        private void LoadAttendanceData()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    string query = "SELECT AttendanceID, StudentID, Date, Status FROM Attendance";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable; // Display data in the grid
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    string status = rbtnPresent.Checked ? "Present" : "Absent";
                    string query = "INSERT INTO Attendance (StudentID, Date, Status) VALUES (@StudentID, @Date, @Status)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StudentID", txtStudentID.Text);
                        command.Parameters.AddWithValue("@Date", dateTimePicker1.Value.Date);
                        command.Parameters.AddWithValue("@Status", status);

                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Attendance added successfully!");
                        LoadAttendanceData(); // Refresh the grid
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }
       

        private void button2_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    if (dataGridView1.SelectedRows.Count > 0)
                    {
                        int attendanceID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["AttendanceID"].Value);
                        string query = "DELETE FROM Attendance WHERE AttendanceID = @AttendanceID";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@AttendanceID", attendanceID);

                            connection.Open();
                            command.ExecuteNonQuery();
                            MessageBox.Show("Attendance record deleted successfully!");
                            LoadAttendanceData(); // Refresh the grid
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please select a record to delete.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }
    }
}
       
