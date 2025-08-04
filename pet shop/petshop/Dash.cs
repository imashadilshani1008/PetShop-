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
    public partial class Dash : Form
    {
        public Dash()
        {
            InitializeComponent();
            CountFoods();
            CountToys();
            CountAccessories();
            CountMedicines();
            Finance();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-CC55MDR\SQLEXPRESS02;Initial Catalog=master;Integrated Security=True;");
        private void CountFoods()
        {
            string Medicines = "Foods";
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select count(*) from ProductTbl where ProCat='" + Medicines + "'", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            lblFoods.Text = dt.Rows[0][0].ToString();
            Con.Close();
        }
        private void CountToys()
        {
            string Medicines = "Toys";
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select count(*) from ProductTbl where ProCat='" + Medicines + "'", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            lblToys.Text = dt.Rows[0][0].ToString();
            Con.Close();
        }

        private void CountAccessories()
        {
            string Medicines = "Accessories";
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select count(*) from ProductTbl where ProCat='" + Medicines + "'", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            lblAccessories.Text = dt.Rows[0][0].ToString();
            Con.Close();

        }
        private void CountMedicines()
        {
            string Medicines = "Medicines";
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select count(*) from ProductTbl where ProCat='" + Medicines + "'", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            lblMedicines.Text = dt.Rows[0][0].ToString();
            Con.Close();

        }
        private void Finance()
        {

            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select Sum(Amt) from BillTbl ", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            lblFinance.Text = dt.Rows[0][0].ToString();
            Con.Close();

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

        private void label5_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            obj.Show();
            this.Hide();
        }

        private void lblFoods_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {
            Sales obj = new Sales();
            obj.Show();
            this.Hide();
        }

        private void Dash_Load(object sender, EventArgs e)
        {

        }
    }
}
