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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace aa
{
    public partial class Sales : Form
    {
        public Sales()
        {
            InitializeComponent();
            DisplaySales();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-CC55MDR\SQLEXPRESS02;Initial Catalog=master;Integrated Security=True;");
        private void DisplaySales()
        {
            Con.Open();
            string Query = "Select * from BillTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder Builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            dgvTransactions.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void Sales_Load(object sender, EventArgs e)
        {
            DisplaySales();

            
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Dash obj = new Dash();
            obj.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Admin obj = new Admin();
            obj.Show();
            this.Hide();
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

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
            Dash obj = new Dash();
            obj.Show();
            this.Hide();
        }
    }
}
