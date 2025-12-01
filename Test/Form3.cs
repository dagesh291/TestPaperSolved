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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=110.227.194.109,2739;Initial Catalog=Test;Persist Security Info=True;User ID=appadm;Password=ad@0808;";
            SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();
            string query1 = "SELECT * FROM Emp_Details";
 
            SqlCommand cmd1 = new SqlCommand(query1, connection);
             var reader = cmd1.ExecuteReader();
 
            DataTable dt = new DataTable();
            dt.Load(reader);
         

            dataGridView1.DataSource = dt;
             connection.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=110.227.194.109,2739;Initial Catalog=Test;Persist Security Info=True;User ID=appadm;Password=ad@0808;";
            SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();
             string query2 = "SELECT * FROM Work_Details";

             SqlCommand cmd2 = new SqlCommand(query2, connection);
             var reader2 = cmd2.ExecuteReader();

            
            DataTable dt2 = new DataTable();
            dt2.Load(reader2);

             dataGridView2.DataSource = dt2;
            connection.Close();
        }
    }
}
