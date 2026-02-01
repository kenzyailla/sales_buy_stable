using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;
using System.Net.Http;
using System.Xml;
using Newtonsoft.Json;

namespace sales_buy
{
     class database
    {
        SqlConnection conn = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=kenzy_system;Integrated Security=True");
        SqlCommand cmd = new SqlCommand();
        SqlTransaction transaction; // تم تعريف المتغير هنا كعضو في الكلاس
        public DataTable readData(string stmt, string message)
        {

            DataTable tbl = new DataTable();
            try
            {
                cmd.Connection = conn;
                cmd.CommandText = stmt;
                conn.Open();

                tbl.Load(cmd.ExecuteReader());
                conn.Close();
                if (message != "")
                {

                    MessageBox.Show(message, "تاكيد", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return tbl;


        }
        public bool excutData(string stmt, string message)
        {
            try
            {
                cmd.Connection = conn;
                cmd.CommandText = stmt;

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                if (message != "")
                {

                    MessageBox.Show(message, "تاكيد", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                // Ensure the connection is closed
                if (conn != null && conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
            }

        }
        public SqlTransaction BeginTransaction()
        {
            if (conn.State != ConnectionState.Open)
                conn.Open();

            transaction = conn.BeginTransaction();
            return transaction;
        }

        public DataTable readDataWithTransaction(string stmt, string message, SqlTransaction trans)
        {
            DataTable tbl = new DataTable();
            try
            {
                cmd.Connection = conn;
                cmd.CommandText = stmt;
                cmd.Transaction = trans;

                tbl.Load(cmd.ExecuteReader());

                if (message != "")
                {
                    MessageBox.Show(message, "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }

            return tbl;
        }

        public bool excutDataWithTransaction(string stmt, string message, SqlTransaction trans)
        {
            try
            {
                cmd.Connection = conn;
                cmd.CommandText = stmt;
                cmd.Transaction = trans;

                cmd.ExecuteNonQuery();

                if (message != "")
                {
                    MessageBox.Show(message, "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public string GetNextInvoiceSequence()
        {
            // يمكن تعديل الرقم حسب منطقك الحالي في التسلسل
            DataTable tbl = readData("SELECT MAX(CAST(SUBSTRING(InvoiceReference, 4, LEN(InvoiceReference)-3) AS INT)) AS MaxRef FROM Sales", "");
            int nextNumber = 1;

            if (tbl.Rows.Count > 0 && tbl.Rows[0]["MaxRef"] != DBNull.Value)
            {
                nextNumber = Convert.ToInt32(tbl.Rows[0]["MaxRef"]) + 1;
            }

            return $"EIN{nextNumber:D5}";
        }
        public string ConnectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=kenzy_system;Integrated Security=True";

        // دالة ExecuteScalar عامة لإرجاع قيمة واحدة من أي استعلام
        public object ExecuteScalar(string query, List<SqlParameter> parameters = null)
        {
            object result = null;
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters.ToArray());

                    conn.Open();
                    result = cmd.ExecuteScalar();
                }
            }
            return result;
        }

        public DataTable ReadDataSafe(string query, List<SqlParameter> parameters)
        {
            DataTable tbl = new DataTable();
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddRange(parameters.ToArray());
                con.Open();
                tbl.Load(cmd.ExecuteReader());
            }
            return tbl;
        }

        public int ExecuteSafe(string query, List<SqlParameter> parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddRange(parameters.ToArray());
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
        public int ExecuteSafe(
    string query,
    List<SqlParameter> parameters,
    SqlConnection con,
    SqlTransaction trans
)
        {
            using (SqlCommand cmd = new SqlCommand(query, con, trans))
            {
                cmd.Parameters.AddRange(parameters.ToArray());
                return cmd.ExecuteNonQuery();
            }
        }
        public DataTable ReadDataSafe(
    string query,
    List<SqlParameter> parameters,
    SqlConnection con,
    SqlTransaction trans
)
        {
            DataTable tbl = new DataTable();

            using (SqlCommand cmd = new SqlCommand(query, con, trans))
            {
                cmd.Parameters.AddRange(parameters.ToArray());
                tbl.Load(cmd.ExecuteReader());
            }

            return tbl;
        }


    }
}





