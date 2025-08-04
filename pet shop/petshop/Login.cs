using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aa
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            UidTb.Text = "";
            PassTb.Text = "";
        }

        
        private void Btnlogin_Click(object sender, EventArgs e)
        {
            string usernameInput = UidTb.Text;
            string passwordInput = PassTb.Text;
            if (UidTb.Text == "" && PassTb.Text == "")
            {
                MessageBox.Show("Please Enter username and password");
            }
            else if (UidTb.Text == "admin" && PassTb.Text == "admin123")
            {

                Dash obj = new Dash();
                obj.Show();
                this.Hide();
            }
            else if (UidTb.Text == "imasha" && PassTb.Text == "1008")
            {

                Dash obj = new Dash();
                obj.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or password.Please Enter Correct Username or password.");
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
                PassTb.PasswordChar = '\0';
            else
                PassTb.PasswordChar = '*';
        }
    }
}
