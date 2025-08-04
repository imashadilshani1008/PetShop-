using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aa
{
    public partial class Products : Form
    {
        public Products()
        {
            InitializeComponent();
            DisplayProduct();
        }


        SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-CC55MDR\SQLEXPRESS02;Initial Catalog=master;Integrated Security=True;");
        private void DisplayProduct()
        {
            Con.Open();
            string Query = "Select * from ProductTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder Builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            ProductDgv.DataSource = ds.Tables[0];
            Con.Close();
        }

        private void Clear()
        {
            PrNameTb.Text = "";
            PrSrNum.Text = "";
            QtyTb.Text = "";
            PriceTb.Text = "";
            DesTb.Text = "";
            CatCb.SelectedIndex = 0;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {

            if (PrNameTb.Text == "" || PrSrNum.Text == "" || CatCb.SelectedIndex == -1 || QtyTb.Text == "" || DesTb.Text == "" || PriceTb.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();


                    SqlCommand cmd = new SqlCommand("insert into ProductTbl (ProName,ProCat,ProQty,ProPrice,SerialNum,ProDes,ProMDF,ProEXP) values(@PN,@PC,@PQ,@PP,@SN,@DS,@MD,@EX)", Con);
                    cmd.Parameters.AddWithValue("@PN", PrNameTb.Text);
                    cmd.Parameters.AddWithValue("@PC", CatCb.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@PQ", QtyTb.Text);
                    cmd.Parameters.AddWithValue("@PP", PriceTb.Text);
                    cmd.Parameters.AddWithValue("@SN", PrSrNum.Text);
                    cmd.Parameters.AddWithValue("@DS", DesTb.Text);
                    cmd.Parameters.AddWithValue("@MD", mdf.Value.Date);
                    cmd.Parameters.AddWithValue("@EX", exp.Value.Date);


                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product Added");
                    Con.Close();
                    DisplayProduct();
                    Clear();

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        int Key = 0;
        private string connectionString;

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (PrNameTb.Text == "" || PrSrNum.Text == "" || CatCb.SelectedIndex == -1 || QtyTb.Text == "" || DesTb.Text == "" || PriceTb.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();


                    SqlCommand cmd = new SqlCommand("Update ProductTbl set ProName=@PN,ProCat=@PC,ProQty=@PQ,ProPrice=@PP,SerialNum=@SN,ProDes=@DS,ProMDF=@MD,ProEXP=@EX where ProId=@PKey", Con);
                    cmd.Parameters.AddWithValue("@PN", PrNameTb.Text);
                    cmd.Parameters.AddWithValue("@PC", CatCb.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@PQ", QtyTb.Text);
                    cmd.Parameters.AddWithValue("@PP", PriceTb.Text);
                    cmd.Parameters.AddWithValue("@SN", PrSrNum.Text);
                    cmd.Parameters.AddWithValue("@DS", DesTb.Text);
                    cmd.Parameters.AddWithValue("@MD", mdf.Value.Date);
                    cmd.Parameters.AddWithValue("@EX", exp.Value.Date);
                    cmd.Parameters.AddWithValue("@PKey", Key);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product Edited");
                    Con.Close();
                    DisplayProduct();
                    Clear();

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (Key == 0)
            {
                MessageBox.Show("Select a product");
            }
            else
            {
                try
                {
                    Con.Open();


                    SqlCommand cmd = new SqlCommand("Delete from ProductTbl where ProId=@PKey", Con);
                    cmd.Parameters.AddWithValue("@PKey", Key);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product Deleted");
                    Con.Close();
                    DisplayProduct();
                    Clear();

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void ProductDgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            PrSrNum.Text = ProductDgv.SelectedRows[0].Cells[1].Value.ToString();
            PrNameTb.Text = ProductDgv.SelectedRows[0].Cells[2].Value.ToString();
            CatCb.Text = ProductDgv.SelectedRows[0].Cells[3].Value.ToString();

            exp.Text = ProductDgv.SelectedRows[0].Cells[5].Value.ToString();
            DesTb.Text = ProductDgv.SelectedRows[0].Cells[6].Value.ToString();
            QtyTb.Text = ProductDgv.SelectedRows[0].Cells[7].Value.ToString();
            PriceTb.Text = ProductDgv.SelectedRows[0].Cells[8].Value.ToString();

            if (PrNameTb.Text == "")
            {
                Key = 0;
            }
            else
            {
                Key = Convert.ToInt32(ProductDgv.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            Admin obj = new Admin();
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

        private void CatCb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            Dash obj= new Dash();
            obj.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Dash obj = new Dash();
            obj.Show();
            this.Hide();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            /*  string query = txtSearch.Text.Trim();
              string sql = "SELECT*FROM ProductTbl_Table WhERE ProductTbl LIKE @Query";
              DataTable dataTable = new DataTable();

              using (SqlConnection connection = new SqlConnection
                  (connectionString)) {
                  SqlCommand command = new SqlCommand(sql, connection);
                  command.Parameters.AddWithValue("@Query","%"+query+"+");
                  SqlDataAdapter adapter = new SqlDataAdapter(command);

              }
              dataTable = new DataTable();
              //Searchproducts();
          }
          //private void Searchproducts()
         // {

              //String query=
              //try
              //{

                 // Con.Open();
                  //string Query = "Select ProName from ProductTbl"; ;
                 // SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
                  //SqlCommandBuilder Builder = new SqlCommandBuilder(sda);
                  //var ds = new DataSet();
                  //sda.Fill(ds);
                 // ProductDgv.DataSource = ds.Tables[0];
                  //Con.Close();
             // }
              //catch (Exception ex)
              //{
                 // MessageBox.Show("An error occured: " + ex.Message);
              //}
              //finally
              //{
                  ////Con.Close();
              //}*/


        }

        private void label16_Click(object sender, EventArgs e)
        {
            Sales obj = new Sales();
            obj.Show();
            this.Hide();
        }

        private void Products_Load(object sender, EventArgs e)
        {

        }
    }
}
