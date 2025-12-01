using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace Test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

      
        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Emp_Designation_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(name.Text == "" || designation.Text == "" || phone.Text == "" || dob.Text == "" || address.Text == "" || salary.Text == "")
            {
                MessageBox.Show("Please enter all fields");
                return;
            }
            string connectionString = "Data Source=110.227.194.109,2739;Initial Catalog=Test;Persist Security Info=True;User ID=appadm;Password=ad@0808;";
            SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();


            string Emp_Name = name.Text;
            string Emp_Designation = designation.Text;
            string Emp_Photo = empphoto.Name;
            string Emp_Mobile_No = phone.Text;
            string Emp_DOB = dob.Text;
            string Emp_Address = address.Text;
            string Emp_Salary = salary.Text;

            string query  = "INSERT INTO Emp_Details ( Emp_Name, Emp_Designation, Emp_Photo, Emp_Mobile_No, Emp_DOB, Emp_Address, Emp_Salary) " +
                            "VALUES ( '"+ Emp_Name + "', '"+ Emp_Designation + "','"+Emp_Photo+"','"+ Emp_Mobile_No + "', '"+ Emp_DOB + "', '"+ Emp_Address + "', '"+ Emp_Salary + "')";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Data has Been Saved Successful!");
            
           
            
        }

        private void propertyGrid1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }
        private void phone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow Backspace
            if (e.KeyChar == (char)Keys.Back)
                return;

            // Allow only digits
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;   // block non-numeric
                return;
            }

            // Allow only 10 digits total
            if (phone.Text.Length >= 10)
            {
                e.Handled = true;   // block extra digits
                return;
            }
        }

        private void phone_TextChanged(object sender, EventArgs e)
        {

        }
        
        private void address_TextChanged(object sender, EventArgs e)
        {

        }
        private void salary_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (salary.Text.Length >= 3)
            {
                e.Handled = true;  
                return;
            }
        }
        private void salary_TextChanged(object sender, EventArgs e)
        {
           
        }
    }
}
