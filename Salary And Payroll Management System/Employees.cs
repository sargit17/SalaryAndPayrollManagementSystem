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
    public partial class Employees : Form
    {
        public Employees()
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
                string sql = "select * from employee";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                empdgv.DataSource = dt;
                con.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        string id = "EMP";

       private void autoid()
       {
            try
            {

                con.Open();
                MySqlCommand cmd = new MySqlCommand("select count(emp_id) from employee", con);

               int i = Convert.ToInt32(cmd.ExecuteScalar());
               i++;
               empid.Text = id + i.ToString();
                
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


        private void btsave_Click(object sender, EventArgs e)
        {
            if (empnm.Text == "" || empphone.Text == "" || empgen.SelectedIndex == -1 || empadd.Text == "" || empsal.Text == "" || empqual.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Information!... Please fill it!");
            }
            else
            {
                try
                {
                    con.Open();
                    string sql = "insert into employee (emp_id,empnm,empgen,empdob,empphone,empadd,empposi,joindate,empqual,empbassal) values (@ei,@en,@eg,@ed,@ep,@ea,@eposi,@jd,@eq,@ebs)";

                    MySqlCommand cmd = new MySqlCommand(sql, con);

                    cmd.Parameters.AddWithValue("@ei", empid.Text);
                    cmd.Parameters.AddWithValue("@en",empnm.Text);
                    cmd.Parameters.AddWithValue("@eg", empgen.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@ed", empdob.Value.Date);
                    cmd.Parameters.AddWithValue("@ep", empphone.Text);
                    cmd.Parameters.AddWithValue("@ea", empadd.Text);
                    cmd.Parameters.AddWithValue("@eposi", empposi.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@jd", jdate.Value.Date);
                    cmd.Parameters.AddWithValue("@eq", empqual.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@ebs", empsal.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Employee Details Successfully Saved!");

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
        private void empdgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            

        }

        private void empdgv_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            empid.Text = empdgv.Rows[e.RowIndex].Cells[0].Value.ToString();
            empnm.Text = empdgv.Rows[e.RowIndex].Cells[1].Value.ToString();
            empgen.SelectedItem = empdgv.Rows[e.RowIndex].Cells[2].Value.ToString();
            //empdob.Text = empdgv.Rows[e.RowIndex].Cells[3].Value.ToString();
            empphone.Text = empdgv.Rows[e.RowIndex].Cells[4].Value.ToString();
            empadd.Text = empdgv.Rows[e.RowIndex].Cells[5].Value.ToString();
            empposi.SelectedItem = empdgv.Rows[e.RowIndex].Cells[6].Value.ToString();
            //jdate.Text = empdgv.Rows[e.RowIndex].Cells[7].Value.ToString();
            empqual.SelectedItem = empdgv.Rows[e.RowIndex].Cells[8].Value.ToString();
            empsal.Text = empdgv.Rows[e.RowIndex].Cells[9].Value.ToString();

            this.ActiveControl = label1;
           // if (empnm.Text == "")
           // {
            //    key = 0;
           // }
           // else
           // {
           //     key = Convert.ToInt32(empdgv.Rows[e.RowIndex].Cells[0].Value.ToString());
           // }
        }

        private void btedit_Click(object sender, EventArgs e)
        {
            if (empnm.Text == "" || empphone.Text == "" || empgen.SelectedIndex == -1 || empadd.Text == "" || empsal.Text == "" || empqual.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Information!... Please fill it!");
            }
            else
            {
                try
                {
                    con.Open();
                  

                    string sql = "update employee set empnm='" + empnm.Text + "',empgen='" + empgen.SelectedItem.ToString() + "',empdob='" + empdob.Value.Date + "',empphone='" + empphone.Text + "',empadd='" + empadd.Text + "',empposi='" + empposi.SelectedItem.ToString() + "',joindate='" + empdob.Value.Date + "',empqual='"+empqual.SelectedItem.ToString()+"',empbassal='"+empsal.Text+"' where emp_id='" + empid.Text + "'";

                    MySqlCommand cmd = new MySqlCommand(sql, con);

                   

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Employee Details Successfully Updated!");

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

        private void clearall()
        {
            empnm.Clear();
            empadd.Clear();
            empphone.Clear();
            empsal.Clear();
            empgen.SelectedIndex = -1;
            empposi.SelectedIndex = -1;
            empqual.SelectedIndex = -1;
            empid.Clear();
            //empdob.Value.Add();
            
          //  key = 0;

            empnm.Focus();
        }

       // private void btremove_Click(object sender, EventArgs e)
       // {
         //   if (key == 0)
         //   {
              //  MessageBox.Show("Missing Information!... Please fill it!");
          //  }
          //  else
          //  {
              //  try
              //  {
                 //   con.Open();
                  //  string sql = "Delete from employee where empid=@empkey";

                  //  MySqlCommand cmd = new MySqlCommand(sql, con);

                  //  cmd.Parameters.AddWithValue("@empkey", key);
                    

                  //  cmd.ExecuteNonQuery();

                  //  MessageBox.Show("Employee Details Successfully Removed!");

                  //  con.Close();

                  //  displaydata();
              //  }
              //  catch (Exception ex)
               // {
                  //  MessageBox.Show(ex.Message);
              //  }
           // }
      //  }

        private void label6_Click(object sender, EventArgs e)
        {
            Bonus bn = new Bonus();
            this.Hide();
            bn.Show();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            Application.Exit();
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

        private void pictureBox12_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

        }

        private void empnm_TextChanged(object sender, EventArgs e)
        {
            autoid();
        }

        private void Employees_Load(object sender, EventArgs e)
        {
            this.ActiveControl = empnm;
        }
    }
}
