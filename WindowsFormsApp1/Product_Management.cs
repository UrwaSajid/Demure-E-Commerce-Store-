using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Product_Management : Form
    {
        public Product_Management()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Manager form2 = new Manager();
            form2.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Add_Product form2 = new Add_Product();
            form2.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            Remove_Product form2 = new Remove_Product();
            form2.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Update_Product form2 = new Update_Product();
            form2.Show();
            this.Hide();
        }

        private void Product_Management_Load(object sender, EventArgs e)
        {

        }
    }
}
