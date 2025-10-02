using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Salary_And_Payroll_Management_System
{
    class dbconnection
    {
        MySqlConnection con;

        public void dbconnect()
        {

            con = new MySqlConnection("server=localhost; user=root; pwd=; database=pay_roll");


        }

        // create a function to open the connection
        public void openConnection()
        {
            if (con.State == System.Data.ConnectionState.Closed)
            {
                con.Open();
            }
        }


        // create a function to close the connection
        public void closeConnection()
        {
            if (con.State == System.Data.ConnectionState.Open)
            {
                con.Close();
            }
        }

        //create a function to return the connection
        public MySqlConnection getConnection()
        {
            return con;
        }
    }
}
