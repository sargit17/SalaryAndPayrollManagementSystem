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
    public partial class Salary : Form
    {
        public Salary()
        {
            InitializeComponent();
            dbconnect();
            displaydata();
            getemployee();
            getattendance();
            getbonus();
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
                string sql = "select * from salary";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                saldgv.DataSource = dt;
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


           // key = 0;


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
            catch(Exception ge)
            {
                MessageBox.Show(ge.Message);
            }

        }

        private void getbonus()
        {
            con.Open();

            string sql = "select * from bonus";

            MySqlCommand cmd = new MySqlCommand(sql, con);

            MySqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Columns.Add("bname", typeof(string));
            dt.Load(Rdr);

            bonusid.ValueMember = "bname";
            bonusid.DataSource = dt;


            con.Close();
        }

        private void getbonusamt()
        {
            con.Open();
            string query = "select * from bonus where bname='" + bonusid.SelectedValue.ToString() + "'";

            MySqlCommand cmd = new MySqlCommand(query, con);
            DataTable dt = new DataTable();

            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            da.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                bonusnm.Text = dr["bamt"].ToString();
                //bonusnm.Text = dr["bamt"].ToString();
            }

            con.Close();

        }

        private void getattendance()
        {
            con.Open();

            string sql = "select * from attandance where emp_id='"+empid.SelectedValue.ToString()+"'";

            MySqlCommand cmd = new MySqlCommand(sql, con);

            MySqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Columns.Add("attnum", typeof(string));
            dt.Load(Rdr);

            attnum.ValueMember = "attnum";
            attnum.DataSource = dt;


            con.Close();

        }

        private void getattandancedata()
        {
            con.Open();
            string query = "select * from attandance where attnum='" + attnum.SelectedValue.ToString() + "'";

            MySqlCommand cmd = new MySqlCommand(query, con);
            DataTable dt = new DataTable();

            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            da.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                present.Text = dr["daypresent"].ToString();
                absent.Text = dr["dayabsent"].ToString();
                excuse.Text = dr["dayexcused"].ToString();
            }

            con.Close();

        }


        private void getemployeename()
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
                bassal.Text = dr["empbassal"].ToString();
            }

            con.Close();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (bassal.Text == "" || empnm.Text =="")
            {
                MessageBox.Show("Please Select the Employee");
            }
            
            else if (present.Text == "" || absent.Text == "" || excuse.Text == "")
            {
                MessageBox.Show("Please Give the Attendance!");
            }
           
            else
            {
                try
                {
                    string period = saldate.Value.Month + "-" + saldate.Value.Year;
                    con.Open();
                    string sql = "insert into salary (emp_id,empnm,empbassal,empbonus,empadvance,emptax,empbalance,salperiod) values (@ei,@enm,@ebs,@ebonus,@eadvance,@etax,@ebalance,@sper)";

                    MySqlCommand cmd = new MySqlCommand(sql, con);

                    cmd.Parameters.AddWithValue("@ei", empid.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@enm", empnm.Text);
                    cmd.Parameters.AddWithValue("@ebs", bassal.Text);
                    cmd.Parameters.AddWithValue("@ebonus", bonusnm.Text);
                    cmd.Parameters.AddWithValue("@eadvance", advance.Text);
                    cmd.Parameters.AddWithValue("@etax", tottax);
                    cmd.Parameters.AddWithValue("@ebalance", grndtot);
                    cmd.Parameters.AddWithValue("@sper", period);

                    

                    cmd.ExecuteNonQuery();

                    

                    MessageBox.Show("Salary Details Successfully Saved!");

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
        private void saldgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void empid_SelectionChangeCommitted(object sender, EventArgs e)
        {
            getemployeename();
            getattendance();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Salary_Load(object sender, EventArgs e)
        {
            this.ActiveControl = label7;
        }

        private void bonusid_SelectionChangeCommitted(object sender, EventArgs e)
        {
            getbonusamt();
        }

        private void attnum_SelectionChangeCommitted(object sender, EventArgs e)
        {
            getattandancedata();
        }

        int dailyb = 0, total=0, pres=0, abs=0, exc=0;
        double grndtot = 0, tottax = 0; 

        private void button3_Click(object sender, EventArgs e)
        {
            if (bassal.Text == "")
            {
                MessageBox.Show("Please Select the Employee");
            }
            else if (bonusnm.Text == "")
            {
                MessageBox.Show("Please Select the Bonus Name");
            }
          //  else if (advance.Text == "")
           // {
           //     MessageBox.Show("Do You have Advance! Please Input the Advance!");
           // }
            else
            {
                try
                {
                    pres = Convert.ToInt32(present.Text);
                    abs = Convert.ToInt32(absent.Text);
                    exc = Convert.ToInt32(excuse.Text);
                    dailyb = Convert.ToInt32(bassal.Text) / 28;
                    total = ((dailyb) * pres) + ((dailyb / 2) * exc);

                   // advance = pres - (abs - exc);

                    double tax = total * 0.16;
                    tottax = total - tax;
                    grndtot = tottax + Convert.ToInt32(bonusnm.Text);
                    balance.Text = "Rs." + grndtot;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }


            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString("VTA Srilanka", new Font("Averia", 12, FontStyle.Bold), Brushes.Red, new Point(160,25));
            e.Graphics.DrawString("Salary Payment Mangement System", new Font("Averia", 10, FontStyle.Bold), Brushes.Blue, new Point(125, 45));

            string SalNum = saldgv.SelectedRows[0].Cells[0].Value.ToString();
            string EmpId = saldgv.SelectedRows[0].Cells[1].Value.ToString();
            string EmpName = saldgv.SelectedRows[0].Cells[2].Value.ToString();
            string BasSal = saldgv.SelectedRows[0].Cells[3].Value.ToString();
            string Bonus = saldgv.SelectedRows[0].Cells[4].Value.ToString();
            string Advance = saldgv.SelectedRows[0].Cells[5].Value.ToString();
            string Tax = saldgv.SelectedRows[0].Cells[6].Value.ToString();
            string Balance = saldgv.SelectedRows[0].Cells[7].Value.ToString();
            string Period = saldgv.SelectedRows[0].Cells[8].Value.ToString();

            e.Graphics.DrawString("Salary Number: "+ SalNum, new Font("Bellota", 10, FontStyle.Bold), Brushes.Blue, new Point(50, 100));
            e.Graphics.DrawString("Employee Id: " + EmpId, new Font("Bellota", 10, FontStyle.Bold), Brushes.Blue, new Point(50, 150));
            e.Graphics.DrawString("Employee Name: " + EmpName, new Font("Bellota", 10, FontStyle.Bold), Brushes.Blue, new Point(250, 150));
            e.Graphics.DrawString("Basic Salary: Rs. " + BasSal, new Font("Bellota", 10, FontStyle.Bold), Brushes.Blue, new Point(50, 180));
            e.Graphics.DrawString("Bonus: Rs. " +Bonus, new Font("Bellota", 8, FontStyle.Bold), Brushes.Blue, new Point(50, 210));
            e.Graphics.DrawString("Advance on Salary: Rs. " + Advance, new Font("Bellota", 8, FontStyle.Bold), Brushes.Blue, new Point(50, 240));
            e.Graphics.DrawString("Tax: Rs. " + tottax, new Font("Bellota", 8, FontStyle.Bold), Brushes.Blue, new Point(50, 270));
            e.Graphics.DrawString("Total: Rs. " + grndtot, new Font("Bellota", 8, FontStyle.Bold), Brushes.Blue, new Point(50, 300));
            e.Graphics.DrawString("Period: " + Period, new Font("Bellota", 8, FontStyle.Bold), Brushes.Blue, new Point(50, 330));


            e.Graphics.DrawString("VTA Srilanka", new Font("Bellota", 12, FontStyle.Bold), Brushes.Crimson, new Point(150,420));
            e.Graphics.DrawString("***Prepared By: SA Rahman,VTA Vantharumoolai***", new Font("Bellota", 12, FontStyle.Bold), Brushes.Crimson, new Point(50, 435));

            
        }

        private void saldgv_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("pprnm", 500, 800);
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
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

        private void label5_Click(object sender, EventArgs e)
        {
            Attendance att = new Attendance();
            this.Hide();
            att.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            Home hm = new Home();

            this.Hide();
            hm.Show();
        }

        private void pictureBox9_MouseEnter(object sender, EventArgs e)
        {
           
            lbclose.ForeColor = Color.Blue;
        }

        private void close_MouseLeave(object sender, EventArgs e)
        {
            lbclose.ForeColor = Color.Black;
        }
    }
}
