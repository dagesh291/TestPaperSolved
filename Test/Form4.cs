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

namespace Test
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(emid.Text == "" || emname.Text == "" || emdesignation.Text == "")
            {
                MessageBox.Show("Please enter all fields");
                return;
            }
            string connectionString = "Data Source=110.227.194.109,2739;Initial Catalog=Test;Persist Security Info=True;User ID=appadm;Password=ad@0808;";
            SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();
            string id = emid.Text;
            string name = emname.Text;  
            string designation = emdesignation.Text;
            string query1 = "SELECT * FROM Emp_Details WHERE Emp_Id = '"+ id + "' and Emp_Name = '"+ name + "' and Emp_Designation = '"+ designation + "'";

            SqlCommand cmd1 = new SqlCommand(query1, connection);
            var reader1 = cmd1.ExecuteReader();


            DataTable dt1 = new DataTable();
            dt1.Load(reader1);

            dataGridView1.DataSource = dt1;
            connection.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
