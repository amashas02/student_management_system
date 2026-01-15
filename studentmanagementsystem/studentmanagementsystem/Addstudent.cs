using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace studentmanagementsystem
{
    public partial class Addstudent : Form
    {
        public Addstudent()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-T8BBUC8;Initial Catalog=StudentMdb;Integrated Security=True;";
            string query = "INSERT INTO Student (FirstName, LastName, ContactNumber, Address, DateOfBirth, Gender, AcademicYear, CourseName, EnrollmentStatus) " +
                           "VALUES (@FirstName, @LastName, @ContactNumber, @Address, @DateOfBirth, @Gender, @AcademicYear, @CourseName, @EnrollmentStatus)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FirstName", txtFN.Text);
                        command.Parameters.AddWithValue("@LastName", txtLN.Text);
                        command.Parameters.AddWithValue("@ContactNumber", txtContactN.Text);
                        command.Parameters.AddWithValue("@Address", txtA.Text);
                        command.Parameters.AddWithValue("@DateOfBirth", date.Value);
                        string gender = radioButton1.Checked ? "Male" : "Female";
                        command.Parameters.AddWithValue("@Gender", gender);
                        command.Parameters.AddWithValue("@AcademicYear", txtAY.Text);
                        command.Parameters.AddWithValue("@CourseName", txtCourseN.Text);
                        command.Parameters.AddWithValue("@EnrollmentStatus", txtES.Text);

                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Student added successfully!");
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
            
            
                string connectionString = @"Data Source=DESKTOP-T8BBUC8;Initial Catalog=StudentMdb;Integrated Security=True;";
                string query = "UPDATE Student SET FirstName = @FirstName, LastName = @LastName, ContactNumber = @ContactNumber, " +
                               "Address = @Address, DateOfBirth = @DateOfBirth, Gender = @Gender, AcademicYear = @AcademicYear, " +
                               "CourseName = @CourseName, EnrollmentStatus = @EnrollmentStatus WHERE StudentID = @StudentID";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    try
                    {
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            // Validate that StudentID is entered (if necessary)
                            if (string.IsNullOrEmpty(txtStudentID.Text))
                            {
                                MessageBox.Show("Please enter a valid Student ID to update.");
                                return;
                            }

                            command.Parameters.AddWithValue("@StudentID", txtStudentID.Text);
                            command.Parameters.AddWithValue("@FirstName", txtFN.Text);
                            command.Parameters.AddWithValue("@LastName", txtLN.Text);
                            command.Parameters.AddWithValue("@ContactNumber", txtContactN.Text);
                            command.Parameters.AddWithValue("@Address", txtA.Text);
                            command.Parameters.AddWithValue("@DateOfBirth", date.Value);
                            string gender = radioButton1.Checked ? "Male" : "Female";
                            command.Parameters.AddWithValue("@Gender", gender);
                            command.Parameters.AddWithValue("@AcademicYear", txtAY.Text);
                            command.Parameters.AddWithValue("@CourseName", txtCourseN.Text);
                            command.Parameters.AddWithValue("@EnrollmentStatus", txtES.Text);

                            connection.Open();
                            int rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Student details updated successfully!");
                            }
                            else
                            {
                                MessageBox.Show("No matching Student ID found. Update failed.");
                            }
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

        
    

