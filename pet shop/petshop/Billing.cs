using DGVPrinterHelper;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace aa
{
    public partial class Billing : Form

    {
       
        DGVPrinter printer = new DGVPrinter();
        public Billing()
        {
            InitializeComponent();
            

        }
        SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-CC55MDR\SQLEXPRESS02;Initial Catalog=master;Integrated Security=True;");
       
        private void populate()
        {
                Con.Open();
                string Query = "Select ProName,ProCat,ProPrice from ProductTbl";
                SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
                SqlCommandBuilder Builder = new SqlCommandBuilder(sda);
                var ds = new DataSet();
                sda.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
                Con.Close();
            
        }
        int Key = 0;
        private void sea()
        {
            Con.Open();
            SqlCommand cmd = Con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "Select ProName from ProductTbl";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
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

        }

        private void label5_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            obj.Show();
            this.Hide();
        }
        

        private void AddBtn_Click(object sender, EventArgs e)
        {
            
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Billing_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void label12_Click(object sender, EventArgs e)
        {
        }

        private void PrintBtn_Click(object sender, EventArgs e)
        {
            
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void btnbill_Click(object sender, EventArgs e)
        {
            
            
        }

        private void btncalculate_Click(object sender, EventArgs e)
        {
            
        }

        private void btnreset_Click(object sender, EventArgs e)
        { 
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            
        }

        private void btnremove_Click(object sender, EventArgs e)
        {
            
        }

        private void DataGridView_product_Click(object sender, EventArgs e)
        {
            
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtProduct.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString() + dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            txtPrice.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
        }
        //int uprice;
        int n = 0,Grandtotal=0;
        
        //int proid, proqty, proprice, total, pos = 60;

        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            Dash obj = new Dash();
            obj.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Dash obj = new Dash();
            obj.Show();
            this.Hide();
        }

        private void lblAmount_Click(object sender, EventArgs e)
        {

        }

        private void lblRs_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtdiscount.Text != String.Empty)
            {
                int discount = Convert.ToInt32(txtdiscount.Text);
                double discountTotal = Grandtotal - ((discount / 100.0) * Grandtotal);
                lblAmount.Text = discountTotal.ToString();
            }
        }

        private void txtdiscount_TextChanged(object sender, EventArgs e)
        {
            if(txtdiscount.Text == "")
            {
                lblAmount.Text =  Grandtotal.ToString();
            }
        }

        private void btncal_Click(object sender, EventArgs e)
        {
            //if (txtpayment.Text != String.Empty && lblAmount.Text !=String.Empty)
            
                int payment, balance,amount;
                payment = Convert.ToInt32(txtpayment.Text);
                amount = Convert.ToInt32(lblAmount.Text);
                balance = payment - amount ;
                lblbalance.Text = "Rs." + balance.ToString();
                
            
        }

        //string prodname;

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.PageSettings.PaperSize = new System.Drawing.Printing.PaperSize("Receipt", 450, 600);
            //e.PageSettings.PaperSize = new PaperSize("Receipt", 10, 10);
            int startX = 10;
            int startY = 10;
            int pos=startY;
            e.Graphics.DrawString("Date : " + "" + dateTimePicker1.Value.Date, new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Black, new Point(startX, pos));
            pos += 20;
            e.Graphics.DrawString("Pet Care",new Font("Century Gothic",12,FontStyle.Bold),Brushes.Black,new Point(startX,pos));
            pos += 30;
            

            e.Graphics.DrawString("ID", new Font("Arial", 7, FontStyle.Bold), Brushes.Black, new Point(startX, pos));
            e.Graphics.DrawString("Product", new Font("Arial", 7, FontStyle.Bold), Brushes.Black, new Point(startX + 50, pos));
            e.Graphics.DrawString("Price", new Font("Arial", 7, FontStyle.Bold), Brushes.Black, new Point(startX + 150, pos));
            e.Graphics.DrawString("Quantity", new Font("Arial", 7, FontStyle.Bold), Brushes.Black, new Point(startX + 200, pos));
            e.Graphics.DrawString("Total", new Font("Arial", 7, FontStyle.Bold), Brushes.Black, new Point(startX + 250, pos));
            pos +=32;
             e.Graphics.DrawLine(new Pen(Color.Black), startX, pos, startX + 280, pos);
            pos += 31;
            

            //e.Graphics.DrawString("ID  PRODUCT  PRICE  QUANTITY  TOTAL", new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Black, new Point(26,40));


            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                int proid = Convert.ToInt32(row.Cells[0].Value);
                String prodname = "" + row.Cells[1].Value;
                int proprice= Convert.ToInt32(row.Cells[2].Value);
                int proqty = Convert.ToInt32(row.Cells[3].Value);
                int total = Convert.ToInt32(row.Cells[4].Value) ;
                

                e.Graphics.DrawString("" + proid, new Font("Century Gothic", 7, FontStyle.Bold), Brushes.Black, new Point(startX,pos));
                e.Graphics.DrawString("" + prodname, new Font("Century Gothic", 7, FontStyle.Bold), Brushes.Black, new Point(startX +50, pos));
                e.Graphics.DrawString("" + proprice, new Font("Century Gothic", 7, FontStyle.Bold), Brushes.Black, new Point(startX + 150, pos));
                e.Graphics.DrawString("" + proqty, new Font("Century Gothic", 7, FontStyle.Bold), Brushes.Black, new Point(startX + 200, pos));
                e.Graphics.DrawString("" + total, new Font("Century Gothic", 7, FontStyle.Bold), Brushes.Black, new Point(startX +250, pos));
                pos +=35 ;

            }


            e.Graphics.DrawLine(new Pen(Color.Black), startX, pos, startX + 280, pos);
            pos +=36;

            e.Graphics.DrawString("Grand Total : Rs " + "" + lblAmount.Text, new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Black, new Point(startX,pos));
            pos +=45;
            e.Graphics.DrawString("Discount : " + "" + txtdiscount.Text+"%",new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Black, new Point(startX, pos));
            pos += 50;
            e.Graphics.DrawString("Payment : Rs " + "" + txtpayment.Text, new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Black, new Point(startX, pos));
            pos += 53;
            e.Graphics.DrawString("Balance : Rs " + "" + lblbalance.Text, new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Black, new Point(startX, pos));
            pos += 56;
            //e.Graphics.DrawLine(new Pen(Color.Black), startX, pos, startX+280, pos);
            //pos +=41;
            e.Graphics.DrawString("Thank You! Come Again...", new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Black, new Point(startX, pos));
            pos += 59;
            e.Graphics.DrawString("*********************PetCare*********************", new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Black, new Point(startX,pos));
            

            //e.Graphics.DrawString("Thank You! Come Again...", new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Crimson, new Point(startX, pos));
            
           dataGridView2.Rows.Clear();
            dataGridView2.Refresh();
            //pos = 100;
            //Grandtotal = 0;
            n = 0;

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (txtProduct.Text == "" || txtPrice.Text == ""  || txtQty.Text == "" || lblAmount.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();


                    SqlCommand cmd = new SqlCommand("insert into BillTbl (ProName,ProQty,ProPrice,ProDiscount,BDate,Amt) values(@PN,@PQ,@PP,@PD,@BD,@AM)", Con);
                    cmd.Parameters.AddWithValue("@PN", txtProduct.Text);
                    cmd.Parameters.AddWithValue("@PQ", txtQty.Text);
                    cmd.Parameters.AddWithValue("@PP", txtPrice.Text);
                    cmd.Parameters.AddWithValue("@PD", txtdiscount.Text);
                    cmd.Parameters.AddWithValue("@BD", dateTimePicker1.Value.Date);
                    cmd.Parameters.AddWithValue("@AM", lblAmount.Text);



                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Bill Saved.");
                    Con.Close();
                    
                    

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
            printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("pprnm", 285, 600);
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click_1(object sender, EventArgs e)
        {
            
           

        }

        private void lblbalance_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click_1(object sender, EventArgs e)
        {
            Sales obj = new Sales();
            obj.Show();
            this.Hide();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int a = Convert.ToInt32(txtQty.Text);

            if (txtQty.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Enter The Quantity");

            }
            else if ( a>3 )
            {
                MessageBox.Show("Stocks are not available");
            }
            else
            {
                int total = Convert.ToInt32(txtQty.Text) * Convert.ToInt32(txtPrice.Text);

                DataGridViewRow newRow = new DataGridViewRow();
                newRow.CreateCells(dataGridView2);
                newRow.Cells[0].Value = n + 1;
                newRow.Cells[1].Value = txtProduct.Text;
                newRow.Cells[2].Value = txtPrice.Text;
                newRow.Cells[3].Value = txtQty.Text;
                newRow.Cells[4].Value = total;
                dataGridView2.Rows.Add(newRow);
                n++;
                Grandtotal = Grandtotal + total;
                lblAmount.Text = "" + Grandtotal;


            }
            
        }
    }
}
