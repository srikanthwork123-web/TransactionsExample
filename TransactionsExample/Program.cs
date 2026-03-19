using System;
using System.Data.SqlClient;

namespace TransactionsExample
{
    class Program
    {
        static void Main()
        {

            //create objects
            SqlConnection cn = new SqlConnection();
            SqlCommand cmd1 = new SqlCommand();//each sqlcommand will store one query only.
            SqlCommand  cmd2 = new SqlCommand();

            //call properties
            cn.ConnectionString = "data source=DESKTOP-13B42NJ; integrated security=yes; initial catalog=transactionsdatabase";
            cmd1.CommandText = "update AccountsTable set Balance=Balance-1000 where AccountNo=101";
            cmd2.CommandText = "update AccountsTable set Balance=Balance+1000 were AccountNo=102";
            cmd1.Connection = cn;
            cmd2.Connection = cn;

            //call methods
            cn.Open();
            SqlTransaction transaction = cn.BeginTransaction();
            cmd1.Transaction = transaction;
            cmd2.Transaction = transaction;

            try
            {
                cmd1.ExecuteNonQuery();
                Console.WriteLine("First operation done.");

                cmd2.ExecuteNonQuery();
                Console.WriteLine("Second operation done.");
                transaction.Commit(); //save data perminently

                Console.WriteLine("Transaction Complete");
            }
            catch (Exception)
            {
                transaction.Rollback(); //first operation will be rollback
                Console.WriteLine("Rollback done!");
            }

            cn.Close();
            Console.ReadKey();
        }
    }
}


/*output:
 * =============
success case:
==================
First operation done.
Second operation done.
Transaction Complete


failure case:
===============
First operation done.
Rollback done!

*/
