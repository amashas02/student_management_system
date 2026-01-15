using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace studentmanagementsystem
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void addNewStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Addstudent addStudentForm = new Addstudent();
            addStudentForm.Show();
        }

        private void updateStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            
                
        }

        private void exitSystemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
                // Close the current form
                this.Hide();

                // Reopen the LoginForm
                Form1 loginForm = new Form1();
                loginForm.Show();           
        }

        private void searchStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StudentDetailsSearch searchStudentForm = new StudentDetailsSearch();
            searchStudentForm.ShowDialog();
        }

        private void studentAttendanceToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            markAttendance attendanceForm = new markAttendance();
            attendanceForm.Show();
        }

        private void addAttendanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            markAttendance attendanceForm = new markAttendance();
            attendanceForm.Show();
        }

        private void studentAttendanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fee feeform = new fee();
            feeform.Show();
        }

        private void studentDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Addstudent addStudentForm = new Addstudent();
            addStudentForm.Show();
        }

        private void studentFeesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
