using RFIDAttendanceSystem.Database;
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

namespace RFIDAttendanceSystem.Dashboard
{
    public partial class AddUser : Form
    {
        public static DatabaseConnector Connector = new DatabaseConnector();
        public string ConnectionString = Connector.GetConnection();
        public AddUser()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = System.Drawing.Color.Red;
        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
            button2.BackColor = System.Drawing.Color.Lime;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("SaveUserRecords", conn))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("user_id", tbUserid.Text.ToString());
                    command.Parameters.AddWithValue("first_name", tbFirstname.Text.ToString());
                    command.Parameters.AddWithValue("middle_name", tbMiddlename.Text.ToString());
                    command.Parameters.AddWithValue("last_name", tbLastname.Text.ToString());

                    conn.Open();
                    command.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("User Record Saved Successfully!");
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}
