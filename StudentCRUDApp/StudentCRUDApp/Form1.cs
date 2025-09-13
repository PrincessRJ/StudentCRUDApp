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
using System.Xml.Linq;

namespace StudentCRUDApp
{
    public partial class Form1 : Form
    {
        private string connectionString = "Server = DESKTOP-R5SU7F6\\SQLEXPRESS;Initial Catalog=StudentDB;Integrated Security=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'studentDBDataSet.Students' table. You can move, or remove it, as needed.
            this.studentsTableAdapter.Fill(this.studentDBDataSet.Students);

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Students (FirstName, LastName, Age, Course) VALUES (@Fname, @Lname, @Age, @Course)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Fname", txtFname.Text.Trim());
                    cmd.Parameters.AddWithValue("@Lname", txtLname.Text.Trim());
                    cmd.Parameters.AddWithValue("@Age", int.Parse(txtAge.Text.Trim()));
                    cmd.Parameters.AddWithValue("@Course", txtCourse.Text.Trim());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    MessageBox.Show("Student added successfully.");
                    LoadStudents();
                }
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void LoadStudents()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Students SET FirstName=@Fname, LastName=@Lname, Age=@Age, Course=@Course";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Fname", txtFname.Text.Trim());
                    cmd.Parameters.AddWithValue("@Lname", txtLname.Text.Trim());
                    cmd.Parameters.AddWithValue("@Age", int.Parse(txtAge.Text.Trim()));
                    cmd.Parameters.AddWithValue("@Course", txtCourse.Text.Trim());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    MessageBox.Show("Student updated successfully.");
                    LoadStudents();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Students WHERE FirstName=@Fname AND LastName=@Lname AND Age=@Age AND Course=@Course";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Fname", txtFname.Text.Trim());
                    cmd.Parameters.AddWithValue("@Lname", txtLname.Text.Trim());
                    cmd.Parameters.AddWithValue("@Age", int.Parse(txtAge.Text.Trim()));
                    cmd.Parameters.AddWithValue("@Course", txtCourse.Text.Trim());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    MessageBox.Show("Student delete successfully.");
                    LoadStudents();
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
