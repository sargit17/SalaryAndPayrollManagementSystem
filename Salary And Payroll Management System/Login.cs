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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            db.dbconnect();
        }

       // MySqlConnection con;


       // void dbconnect()
       // {
        //    try
         //   {
          //      con = new MySqlConnection("server=localhost; user=root; pwd=; database=pay_roll");

           // }
           // catch (Exception ex)
           // {
           //     MessageBox.Show(ex.Message);
           // }
       // }           

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {
            this.ActiveControl = label1;
        }

        private void labelclose_MouseEnter(object sender, EventArgs e)
        {
            labelclose.ForeColor = Color.Red;
        }

        private void labelclose_MouseLeave(object sender, EventArgs e)
        {
            labelclose.ForeColor = Color.Transparent;
        }

        private void btlogin_MouseEnter(object sender, EventArgs e)
        {
            btlogin.BackColor = Color.Red;
        }

        private void btlogin_MouseLeave(object sender, EventArgs e)
        {
            btlogin.BackColor = Color.Transparent;
        }

        private void labelclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        dbconnection db = new dbconnection();

        private void btlogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtun.Text.Trim()))
            {
                errorProvider1.SetError(txtun, "Username is Required");
                return;
            }
            else
            {
                errorProvider1.SetError(txtun, string.Empty);
            }

            if (string.IsNullOrEmpty(txtpw.Text.Trim()))
            {
                errorProvider2.SetError(txtpw, "Password is Required");
                return;
            }
            else
            {
                errorProvider2.SetError(txtpw, string.Empty);
            }

            String username = txtun.Text;
            String password = txtpw.Text;

            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();

            MySqlDataAdapter da1 = new MySqlDataAdapter();
            MySqlDataAdapter da2 = new MySqlDataAdapter();


            MySqlCommand cmd1 = new MySqlCommand("SELECT * FROM `owner` WHERE `o_username` = @un", db.getConnection());

            cmd1.Parameters.Add("@un", MySqlDbType.VarChar).Value = username;

            MySqlCommand cmd2 = new MySqlCommand("SELECT * FROM `owner` WHERE  `o_password` = @pw", db.getConnection());

            cmd2.Parameters.Add("@pw", MySqlDbType.VarChar).Value = password;

            da1.SelectCommand = cmd1;
            da1.Fill(dt1);

            da2.SelectCommand = cmd2;
            da2.Fill(dt2);


            if (username == "" && password == "" || username == "enter your username" && password == "enter your password")
            {
                MessageBox.Show("Please Enter Your UserName and Password! Thank You! ");
            }

            else if (username == "" || username == "enter your username")
            {
                MessageBox.Show("Please Enter Your UserName! Thank You! ");
            }
            else if (password == "" || password == "enter your password")
            {
                MessageBox.Show("Please Enter Your Password! Thank You! ");
            }

           // else if (dt2.Rows.Count > 0 && dt1.Rows.Count < 0)
            // {
            //   MessageBox.Show("Wrong Login! Please Check Your UserName! But Your Password is Correct! ");
            // }

           // else if (dt1.Rows.Count > 0 && dt2.Rows.Count < 0)
            // {
            //   MessageBox.Show("Wrong Login! Please Check Your Password! But Your UserName is Correct! ");
            // }

            else if (dt1.Rows.Count > 0 && dt2.Rows.Count > 0)
            {
                MessageBox.Show("Your Login Successfull! Thank You! ");
                Home hm = new Home();
                this.Hide();
                hm.Show();
                
            }
            else
            {
                MessageBox.Show("Wrong Login! Please Check Your UserName and Password! ");
                txtun.Text = "enter your username";
                txtun.ForeColor = Color.Gray;
                txtpw.Text = "enter your password";
                txtpw.ForeColor = Color.Gray;
            }

                
           

            
        }

        private void txtun_Leave(object sender, EventArgs e)
        {
            string username = txtun.Text;

            if (username.ToLower().Trim().Equals("enter your username") || username.Trim().Equals(""))
            {
                txtun.Text = "enter your username";
                txtun.ForeColor = Color.Gray;
            }
        }

        private void txtun_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtun_Enter(object sender, EventArgs e)
        {
            string username = txtun.Text;

            if (username.Trim().Equals("enter your username"))
            {
                txtun.Clear();
                txtun.ForeColor = Color.Black;
            }
        }

        private void txtpw_Enter(object sender, EventArgs e)
        {
            string password = txtpw.Text;

            if (password.Trim().Equals("enter your password"))
            {
                txtpw.Clear();
                txtpw.ForeColor = Color.Black;
            }
        }

        private void txtpw_Leave(object sender, EventArgs e)
        {
            string password = txtpw.Text;

            if (password.Trim().Equals("enter your password") || password.Trim().Equals(""))
            {
                txtpw.Text = "enter your password";
                txtpw.ForeColor = Color.Black;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Register re = new Register();
            this.Hide();
            re.Show();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (showpassword.Checked)
            {
                txtpw.UseSystemPasswordChar = false;
            }
            else
            {
                txtpw.UseSystemPasswordChar = true;
            }
        }

        private void txtpw_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
