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
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
            db.dbconnect();
        }

        private void Register_Load(object sender, EventArgs e)
        {
            this.ActiveControl = txtfname;
        }

        dbconnection db = new dbconnection();

        private void labelclose_MouseEnter(object sender, EventArgs e)
        {
            labelclose.ForeColor = Color.Red;
        }

        private void labelclose_MouseLeave(object sender, EventArgs e)
        {
            labelclose.ForeColor = Color.Black;
        }

        private void pboxback_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            this.Hide();
            l.Show();
        }

        private void labelclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btcreate_Click(object sender, EventArgs e)
        {
            if (txtfname.Text == "" || txtlname.Text == "" || txtadd.Text == "" || email.Text == "" || usernm.Text == "" || passwd.Text == "" || txtphone.Text == "" || cpasswd.Text == "")
            {
                MessageBox.Show("Please enter Your full details!.. ThankYou!");
            }
            else
            {
                MySqlCommand cmd = new MySqlCommand("INSERT INTO `owner`(`owner_f_name`, `owner_l_name`, `owner_address`, `contact`, `gender`, `email`, `o_username`, `o_password`) VALUES (@ofn, @oln, @oad, @ocon, @ogen, @omail, @ousn, @opsw)", db.getConnection());

                cmd.Parameters.Add("@ofn", MySqlDbType.VarChar).Value = txtfname.Text;
                cmd.Parameters.Add("@oln", MySqlDbType.VarChar).Value = txtlname.Text;
                cmd.Parameters.Add("@oad", MySqlDbType.VarChar).Value = txtadd.Text;
                cmd.Parameters.Add("@ocon", MySqlDbType.VarChar).Value = txtphone.Text;
                if (male.Checked)
                {
                    cmd.Parameters.Add("@ogen", MySqlDbType.VarChar).Value = male.Text;
                }
                else if (female.Checked)
                {
                    cmd.Parameters.Add("@ogen", MySqlDbType.VarChar).Value = female.Text;
                }
                else
                {
                    cmd.Parameters.Add("@ogen", MySqlDbType.VarChar).Value = others.Text;
                }
                cmd.Parameters.Add("@omail", MySqlDbType.VarChar).Value = email.Text;
                cmd.Parameters.Add("@ousn", MySqlDbType.VarChar).Value = usernm.Text;
                cmd.Parameters.Add("@opsw", MySqlDbType.VarChar).Value = passwd.Text;
                

                // db connection open
                db.openConnection();

                if (checkusername())
                {
                    MessageBox.Show("This Username Already Exists!, Select a Different One!");
                }
                else
                {
                    //execute query
                    if (cmd.ExecuteNonQuery() == 1)
                    {
                        MessageBox.Show("ACCOUNT CREATED");
                       
                        clear();
                    }
                    else
                    {
                        MessageBox.Show("Please Try Again.... ThankYou!");
                        clear();
                    }
                }
            }






            // close connection
            db.closeConnection();

        }

        public Boolean checkusername()
        {

            String username = usernm.Text;


            DataTable dt1 = new DataTable();


            MySqlDataAdapter da1 = new MySqlDataAdapter();



            //Owner_login ol = new Owner_login();


            // to check owner login 




            MySqlCommand cmd1 = new MySqlCommand("SELECT * FROM `owner` WHERE `o_username` = @oun", db.getConnection());

            cmd1.Parameters.Add("@oun", MySqlDbType.VarChar).Value = username;


            da1.SelectCommand = cmd1;
            da1.Fill(dt1);





            if (username == "" || username == "enter your username")
            {
                MessageBox.Show("Please Enter Your UserName! Thank You! ");
            }

           // else if (dt2.Rows.Count > 0 && dt1.Rows.Count < 0)
            // {
            //   MessageBox.Show("Wrong Login! Please Check Your UserName! But Your Password is Correct! ");
            // }

           // else if (dt1.Rows.Count > 0 && dt2.Rows.Count < 0)
            // {
            //   MessageBox.Show("Wrong Login! Please Check Your Password! But Your UserName is Correct! ");
            // }

            else if (dt1.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

            return false;
        }

        public void clear()
        {
            txtfname.Clear();
            txtlname.Clear();
            txtadd.Clear();
            email.Clear();
            txtphone.Clear();
            usernm.Clear();
            male.Checked = false;
            female.Checked = false;
            others.Checked = false;
            passwd.Clear();
            cpasswd.Clear();

        }


    }
}
