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
    public partial class Bonus : Form
    {
        public Bonus()
        {
            InitializeComponent();
            dbconnect();
            displaydata();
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

        void displaydata()
        {
            try
            {
                con.Open();
                string sql = "select * from bonus";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                bonusdgv.DataSource = dt;
                con.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private void clearall()
        {
            bonusnm.Clear();
            bonusamount.Clear();
            
           // key = 0;

            bonusnm.Focus();
        }

        private void btsave_Click(object sender, EventArgs e)
        {
            if (bonusnm.Text == "" || bonusamount.Text == "")
            {
                MessageBox.Show("Missing Information!... Please fill it!");
            }
            else
            {
                try
                {
                    con.Open();
                    string sql = "insert into bonus (bname,bamt) values (@bn,@ba)";

                    MySqlCommand cmd = new MySqlCommand(sql, con);

                    cmd.Parameters.AddWithValue("@bn", bonusnm.Text);
                    cmd.Parameters.AddWithValue("@ba", bonusamount.Text);
                    

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Bonus Detail is Saved!");

                    con.Close();

                    displaydata();
                    clearall();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        int key = 0;
        private void bonusdgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           

        }

        private void bonusdgv_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            bonusnm.Text = bonusdgv.Rows[e.RowIndex].Cells[1].Value.ToString();
            bonusamount.Text = bonusdgv.Rows[e.RowIndex].Cells[2].Value.ToString();

          //  if (bonusnm.Text == "")
           // {
           //     key = 0;
            //}
           // else
           // {
           //     key = Convert.ToInt32(bonusdgv.Rows[e.RowIndex].Cells[0].Value.ToString());
           // }
        }

        private void btedit_Click(object sender, EventArgs e)
        {
            if (bonusnm.Text == "" || bonusamount.Text == "")
            {
                MessageBox.Show("Select the Bonus Details!");
            }
            else
            {
                try
                {
                    con.Open();
                    string sql = "update bonus set bname=@bn,bamt=@ba where bid=@bkey";

                    MySqlCommand cmd = new MySqlCommand(sql, con);

                    cmd.Parameters.AddWithValue("@bn", bonusnm.Text);
                    cmd.Parameters.AddWithValue("@ba", bonusamount.Text);
                    cmd.Parameters.AddWithValue("@bkey", key);


                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Bonus Detail is Updated!");

                    con.Close();

                    displaydata();
                    clearall();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btremove_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("Select the Bonus Details!");
            }
            else
            {
                try
                {
                    con.Open();
                    string sql = "Delete from bonus where bid=@bkey";

                    MySqlCommand cmd = new MySqlCommand(sql, con);

                   // cmd.Parameters.AddWithValue("@bkey", key);


                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Bonus Details Successfully Removed!");

                    con.Close();

                    displaydata();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Employees emp = new Employees();
            this.Hide();
            emp.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Advance ad = new Advance();
            this.Hide();
            ad.Show();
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

        private void label1_Click(object sender, EventArgs e)
        {
            Home hm = new Home();

            this.Hide();
            hm.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
