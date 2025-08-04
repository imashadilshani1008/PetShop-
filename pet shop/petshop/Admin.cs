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

namespace aa
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
            DisplayAdmins();
        }

        SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-CC55MDR\SQLEXPRESS02;Initial Catalog=master;Integrated Security=True;");
        private void DisplayAdmins()
        {
            Con.Open();
            string Query = "Select * from AdminTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder Builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            AdminDgv.DataSource = ds.Tables[0];
            Con.Close();
        }

        private void Clear()
        {
            AdminNameTb.Text = "";
            AdminAddTb.Text = "";
            AdminPhoneTb.Text = "";
            PasswordTb.Text = "";

        }

        int Key = 0;
        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (AdminNameTb.Text == "" || AdminAddTb.Text == "" || AdminPhoneTb.Text == "" || PasswordTb.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();


                    SqlCommand cmd = new SqlCommand("insert into AdminTbl (AdminName,AdminAdd,AdminDOB,AdminPhone,AdminPass) values(@AN,@AA,@AD,@AP,@APa)", Con);
                    cmd.Parameters.AddWithValue("@AN", AdminNameTb.Text);
                    cmd.Parameters.AddWithValue("@AA", AdminAddTb.Text);
                    cmd.Parameters.AddWithValue("@AD", AdminDOB.Value.Date);
                    cmd.Parameters.AddWithValue("@AP", AdminPhoneTb.Text);
                    cmd.Parameters.AddWithValue("@APa", PasswordTb.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Admin Added");
                    Con.Close();
                    DisplayAdmins();
                    Clear();

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            } 
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            if (AdminNameTb.Text == "" || AdminAddTb.Text == "" || PasswordTb.Text == "" || AdminPhoneTb.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {

                    Con.Open();


                    SqlCommand cmd = new SqlCommand("update AdminTbl set AdminName=@AN,AdminAdd=@AA,AdminDOB=@AD,AdminPhone=@AP,AdminPass=@APa where AdminId=@AKey", Con);
                    cmd.Parameters.AddWithValue("@AN", AdminNameTb.Text);
                    cmd.Parameters.AddWithValue("@AA", AdminAddTb.Text);
                    cmd.Parameters.AddWithValue("@AD", AdminDOB.Value.Date);
                    cmd.Parameters.AddWithValue("@AP", AdminPhoneTb.Text);
                    cmd.Parameters.AddWithValue("@APa", PasswordTb.Text);
                    cmd.Parameters.AddWithValue("@AKey", Key);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Admin Updated");
                    Con.Close();
                    DisplayAdmins();
                    Clear();

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (Key == 0)
            {
                MessageBox.Show("Select an admin");
            }
            else
            {
                try
                {
                    Con.Open();


                    SqlCommand cmd = new SqlCommand("Delete from AdminTbl where AdminId=@AKey", Con);
                    cmd.Parameters.AddWithValue("@AKey", Key);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Admin Deleted");
                    Con.Close();
                    DisplayAdmins();
                    Clear();

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void AdminDgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            AdminNameTb.Text = AdminDgv.SelectedRows[0].Cells[1].Value.ToString();
            AdminAddTb.Text = AdminDgv.SelectedRows[0].Cells[2].Value.ToString();
            AdminDOB.Text = AdminDgv.SelectedRows[0].Cells[3].Value.ToString();
            AdminPhoneTb.Text = AdminDgv.SelectedRows[0].Cells[4].Value.ToString();
            PasswordTb.Text = AdminDgv.SelectedRows[0].Cells[5].Value.ToString();
            if (AdminNameTb.Text == "")
            {
                Key = 0;
            }
            else
            {
                Key = Convert.ToInt32(AdminDgv.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void AdminNameTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            Products obj = new Products();
            obj.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Billing obj = new Billing();
            obj.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            obj.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Dash obj = new Dash();
            obj.Show();
            this.Hide();
        }

        private void Admin_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            Dash obj = new Dash();
            obj.Show();
            this.Hide();
        }

        private void label12_Click(object sender, EventArgs e)
        {
            Sales obj = new Sales();
            obj.Show();
            this.Hide();
        }
    }
}
