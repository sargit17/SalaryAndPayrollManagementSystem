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
    public partial class Attendance : Form
    {
        public Attendance()
        {
            InitializeComponent();
            dbconnect();
            displaydata();
            getemployee();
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
                string sql = "select * from attandance";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                attdgv.DataSource = dt;
                con.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private void clearall()
        {
            empnm.Clear();
            present.Clear();
            absent.Clear();
            excuse.Clear();


         //   key = 0;

           
        }

        private void getemployee()
        {
            try
            {
                con.Open();

                string sql = "select * from employee";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                MySqlDataReader Rdr;
                Rdr = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Columns.Add("emp_id", typeof(string));
                dt.Load(Rdr);

                empid.ValueMember = "emp_id";
                empid.DataSource = dt;


                con.Close();
            }
            catch (Exception mx)
            {
                MessageBox.Show(mx.Message);
            }

        }

        private void getemployeename()
        {
            try
            {
                con.Open();
                string query = "select * from employee where emp_id='" + empid.SelectedValue.ToString() + "'";

                MySqlCommand cmd = new MySqlCommand(query, con);
                DataTable dt = new DataTable();

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dr in dt.Rows)
                {
                    empnm.Text = dr["empnm"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            con.Close();
            autoid();

        }

       

        int id = 100;
        private void autoid()
        {
            try
            {

                con.Open();
                MySqlCommand cmd = new MySqlCommand("select count(attnum) from attandance", con);

                int i = Convert.ToInt32(cmd.ExecuteScalar());
                i++;
                txtattnum.Text = id + i.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }

        }


        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        int key = 0;
        private void attdgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void empid_SelectionChangeCommitted(object sender, EventArgs e)
        {
            getemployeename();
        }

        private void btsave_Click(object sender, EventArgs e)
        {
            if (empnm.Text == "" || present.Text == "" || excuse.Text == "" || absent.Text == "" )
            {
                MessageBox.Show("Missing Information!... Please fill it!");
            }
            else
            {
                try
                {
                    string period = attdate.Value.Month + "-" + attdate.Value.Year;
                    con.Open();
                    string sql = "insert into attandance (emp_id,empnm,attnum,daypresent,dayabsent,dayexcused,period) values (@ei,@en,@an,@dp,@da,@de,@per)";

                    MySqlCommand cmd = new MySqlCommand(sql, con);

                    cmd.Parameters.AddWithValue("@ei", empid.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@en", empnm.Text);
                    cmd.Parameters.AddWithValue("@an", txtattnum.Text);
                    cmd.Parameters.AddWithValue("@dp", present.Text);
                    cmd.Parameters.AddWithValue("@da", absent.Text);
                    cmd.Parameters.AddWithValue("@de", excuse.Text);
                    cmd.Parameters.AddWithValue("@per", period);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Employee Attendance Successfully Saved!");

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

        private void btedit_Click(object sender, EventArgs e)
        {
            if (empnm.Text == "" || present.Text == "" || excuse.Text == "" || absent.Text == "" )
            {
                MessageBox.Show("Missing Information!... Please fill it!");
            }
            else
            {
                try
                {
                    string period = attdate.Value.Month + "-" + attdate.Value.Year;
                    con.Open();
                    string sql = "update attandance set emp_id=@ei,empnm=@en,daypresent=@dp,dayabsent=@da,dayexcused=@de,period=@per where attnum=@attkey";

                    MySqlCommand cmd = new MySqlCommand(sql, con);

                    cmd.Parameters.AddWithValue("@ei", empid.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@en", empnm.Text);
                    cmd.Parameters.AddWithValue("@dp", present.Text);
                    cmd.Parameters.AddWithValue("@da", absent.Text);
                    cmd.Parameters.AddWithValue("@de", excuse.Text);
                    cmd.Parameters.AddWithValue("@per", period);
                    cmd.Parameters.AddWithValue("@attkey", txtattnum.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Employee Attendance Successfully Updated!");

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

        private void attdgv_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            empnm.Text = attdgv.Rows[e.RowIndex].Cells[2].Value.ToString();
            empid.SelectedItem = attdgv.Rows[e.RowIndex].Cells[1].Value.ToString();
            present.Text = attdgv.Rows[e.RowIndex].Cells[3].Value.ToString();
            absent.Text = attdgv.Rows[e.RowIndex].Cells[4].Value.ToString();
            excuse.Text = attdgv.Rows[e.RowIndex].Cells[5].Value.ToString();
           attdate.Text= attdgv.Rows[e.RowIndex].Cells[6].Value.ToString();
            

           // if (empnm.Text == "")
           // {
            //    key = 0;
           // }
          //  else
           // {
            //    key = Convert.ToInt32(attdgv.Rows[e.RowIndex].Cells[0].Value.ToString());
           // }
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            Application.Exit();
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

        private void label3_Click(object sender, EventArgs e)
        {
            Advance ad = new Advance();
            this.Hide();
            ad.Show();
        }

        private void label12_Click(object sender, EventArgs e)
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

        private void empnm_TextChanged(object sender, EventArgs e)
        {
           // autoid();
        }

        private void Attendance_Load(object sender, EventArgs e)
        {
            this.ActiveControl = label1;
        }
    }
}
