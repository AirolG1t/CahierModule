using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp3;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        private DiscountedItem ds;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            ds = new DiscountedItem(txtItemName.Text, double.Parse(txtPrice.Text), int.Parse(txtQty.Text), double.Parse(txtDiscount.Text));
            double totalPrice = ds.getTotalPrice();
            lblTotal.Text = totalPrice.ToString();
            lblTotal.Visible = true;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            double amount = Convert.ToDouble(txtPayment.Text);
            ds.setPayment(amount);
            lblChange.Text = ds.getChange().ToString();
            lblChange.Visible = true;   
        }

        private void exitApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
