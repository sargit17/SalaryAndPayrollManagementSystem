using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Salary_And_Payroll_Management_System
{
    public partial class Advance : Form
    {
        public Advance()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Home hm = new Home();

            this.Hide();
            hm.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Employees emp = new Employees();
            this.Hide();
            emp.Show();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Bonus bn = new Bonus();
            this.Hide();
            bn.Show();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Attendance att = new Attendance();
            this.Hide();
            att.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Salary sal = new Salary();
            this.Hide();
            sal.Show();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

        }
    }
}
