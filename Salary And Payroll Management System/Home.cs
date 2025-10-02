using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Salary_And_Payroll_Management_System
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
            dbconnect();
            countemployees();
            countmanagers();
            totsalary();
            totbonus();

        }

        MySqlConnection con;


        void dbconnect()
        {
            try
            {
                con = new MySqlConnection("server=localhost; user=root; pwd=; database=pay_roll");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void countemployees()
        {
            con.Open();

            MySqlDataAdapter da = new MySqlDataAdapter("select count(*) from employee",con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            employee.Text = dt.Rows[0][0].ToString();

            con.Close();
        }

        private void countmanagers()
        {
            string pos = "manager";
            con.Open();

            MySqlDataAdapter da = new MySqlDataAdapter("select count(*) from employee where empposi='"+pos+"'", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            manager.Text = dt.Rows[0][0].ToString();

            con.Close();
        }

        private void totsalary()
        {
            
            con.Open();

            MySqlDataAdapter da = new MySqlDataAdapter("select sum(empbalance) from salary", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            salary.Text = "Rs. "+dt.Rows[0][0].ToString();

            con.Close();
        }

        private void totbonus()
        {

            con.Open();

            MySqlDataAdapter da = new MySqlDataAdapter("select sum(empbonus) from salary", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            bonus.Text = "Rs. "+dt.Rows[0][0].ToString();

            con.Close();
        }


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            Application.Exit();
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

        }

        private void label3_Click(object sender, EventArgs e)
        {
            Advance ad = new Advance();
            this.Hide();
            ad.Show();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            Employees emp = new Employees();
            this.Hide();
            emp.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_MouseEnter(object sender, EventArgs e)
        {
            pblgout.BackColor = Color.Red;
        }

        private void pictureBox3_MouseLeave(object sender, EventArgs e)
        {
            pblgout.BackColor = Color.Transparent;
        }

        private void label4_Click_1(object sender, EventArgs e)
        {
            Salary sal = new Salary();
            this.Hide();
            sal.Show();
        }
    }
}
