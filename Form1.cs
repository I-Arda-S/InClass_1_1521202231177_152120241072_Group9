using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InClass_1_1521202231177_152120241072_Group9
{
    public partial class Form1:Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnAdd_Click(object sender,EventArgs e)
        {
            double a = double.Parse(txtBox.Text);
            double b = double.Parse(txtBox2.Text);
            double sonuc = a+b;
            
            lbl.Text = " " + sonuc;

            if(sonuc > 0)
                lbl.BackColor = Color.Blue;
            else
                lbl.BackColor = Color.Pink;
        }

        private void btnSub_Click(object sender,EventArgs e)
        {
            double a = double.Parse(txtBox.Text);
            double b = double.Parse(txtBox2.Text);
            double sonuc = a-b;

            lbl.Text = " " + sonuc;

            if(sonuc > 0)
                lbl.BackColor = Color.Blue;
            else
                lbl.BackColor = Color.Pink;

        }

        private void btnMul_Click(object sender,EventArgs e)
        {
            double a = double.Parse(txtBox.Text);
            double b = double.Parse(txtBox2.Text);
            double sonuc = a*b;

            lbl.Text = " " + sonuc;

            if(sonuc > 0)
                lbl.BackColor = Color.Blue;
            else
                lbl.BackColor = Color.Pink;

        }

        private void btnDiv_Click(object sender,EventArgs e)
        {
            double a = double.Parse(txtBox.Text);
            double b = double.Parse(txtBox2.Text);
            double sonuc = a/b;

            lbl.Text = " " + sonuc;

            if(sonuc > 0)
                lbl.BackColor = Color.Blue;
            else
                lbl.BackColor = Color.Pink;

        }

        private void txtBox_TextChanged(object sender,EventArgs e)
        {
            

            //lbl.Text = txtBox.Text;
        }

        private void btnAdd_MouseEnter(object sender,EventArgs e)
        {
            btnAdd.ForeColor = Color.Red;
        }

        private void btnSub_MouseEnter(object sender,EventArgs e)
        {
            btnSub.ForeColor = Color.Red;
        }

        private void btnMul_MouseEnter(object sender,EventArgs e)
        {
            btnMul.ForeColor = Color.Red;
        }

        private void btnDiv_MouseEnter(object sender,EventArgs e)
        {
            btnDiv.ForeColor = Color.Red;
        }

        private void btnDiv_MouseLeave(object sender,EventArgs e)
        {
            btnDiv.ForeColor = Color.Black;
        }

        private void btnMul_MouseLeave(object sender,EventArgs e)
        {
            btnMul.ForeColor = Color.Black;
        }

        private void btnSub_MouseLeave(object sender,EventArgs e)
        {
            btnSub.ForeColor = Color.Black;
        }

        private void btnAdd_MouseLeave(object sender,EventArgs e)
        {
            btnAdd.ForeColor = Color.Black;
        }
    }
}
