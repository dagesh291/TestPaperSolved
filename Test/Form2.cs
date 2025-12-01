using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Test
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Submit_Click(object sender, EventArgs e)
        {
            if(dateTimePicker1.Text == "" || workStatus.Text == "" || assignedempid.Text == "")
            {
                MessageBox.Show("Please enter all fields");
                return;
            }
            string connectionString = "Data Source=110.227.194.109,2739;Initial Catalog=Test;Persist Security Info=True;User ID=appadm;Password=ad@0808;";
            SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();



            string Work_Date = dateTimePicker1.Text;
            string Work_Status = workStatus.Text;
            string Assigned_Emp_Id = assignedempid.Text;


            string query = "INSERT INTO Work_Details ( Work_Date, Work_Status, Assigned_Emp_Id) " +
                            "VALUES ( '"+ Work_Date + "', '" + Work_Status + "','" + Assigned_Emp_Id + "')";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Data has Been Saved Successful!");
        }
    }
}
