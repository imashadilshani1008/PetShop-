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
    public partial class frmTransactions : Form
    {
        public class transactionDAL
        {
            internal DataTable DisplayTransactions()
            {
                throw new NotImplementedException();
            }
            internal DataTable DisplayAllTransactions()
            {
                throw new NotImplementedException();
            }


        }
        public frmTransactions(transactionDAL tdal)
        {
            InitializeComponent();
            this.tdal = tdal;
        }
        transactionDAL tdal = new transactionDAL();
        private void btnPrint_Click(object sender, EventArgs e)
        {
            DataTable dt = tdal.DisplayTransactions();
            dgvTransactions.DataSource = dt;
        }

       
        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void frmTransactions_Load(object sender, EventArgs e)
        {
            DataTable dt = tdal.DisplayAllTransactions();
            dgvTransactions.DataSource = dt;

        }

        private void dgvTransactions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
