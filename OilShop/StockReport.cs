using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OilShop
{
    public partial class StockReport : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
       
        public StockReport()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
        }

        private void StockReport_Load(object sender, EventArgs e)
        {
            DateTime selectedDate = DateTime.Now;
            date1.Value = new DateTime(selectedDate.Year, selectedDate.Month, 1);
            date2.Value = date1.Value.AddMonths(1).AddDays(-1);
            //date1.Text = DateTime.Now.AddDays(-180).ToString();
            //date2.Text = DateTime.Now.AddDays(+180).ToString();
            getproductname();
        }

        private void getproductname()
        {
            cn.Open();
            cm = new SqlCommand("SELECT pname from tblProduct order by pname asc", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            pname.ValueMember = "pname";
            pname.DisplayMember = "pname";
            cn.Close();

            pname.DataSource = ds.Tables[0];
            pname.Enabled = true;
            this.pname.SelectedIndex = -1;
            cn.Open();
            cm.ExecuteNonQuery();
            cn.Close();
        }

        private void pname_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (pname.IsHandleCreated && pname.Focused)
            {
                if (this.pname.SelectedIndex != -1)
                {
                    DataTable dt = StockingwithDate();
                    dataGridView1.DataSource = dt;

                    dataGridView1.AutoResizeColumns();
                    dataGridView1.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
        }


        public DataTable StockingwithDate()
        {

            cn.Open();
            cm = new SqlCommand("Select sum(kg) from tblSale where pname = '" + pname.SelectedValue + "' AND Date < '" + date1.Value.ToShortDateString() + "' ", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cn.Close();

            cn.Open();
            cm = new SqlCommand("Select sum(kg) from tblPurchase where pname = '" + pname.SelectedValue + "'  AND Date < '" + date1.Value.ToShortDateString() + "' ", cn);
            SqlDataAdapter da1 = new SqlDataAdapter(cm);
            DataTable dt1 = new DataTable();
            da1.Fill(dt1);
            cn.Close();

            Double opnBal;
            Double p, s;
            if (dt.Rows[0][0] != DBNull.Value)
            {
                s = Double.Parse(dt.Rows[0][0].ToString());
            }
            else
            {
                s = 0;
            }
            if (dt1.Rows[0][0] != DBNull.Value)
            {
                p = Double.Parse(dt1.Rows[0][0].ToString());
            }
            else
            {
                p = 0;
            }
            opnBal = p - s;

            DataTable dataTable = new DataTable();
            using (SqlCommand command = new SqlCommand("GETMONTHLYSTOCKLiST", cn))
            {
                // Specify that the command is a stored procedure
                command.CommandType = CommandType.StoredProcedure;

                // Add the parameter for the stored procedure
                command.Parameters.AddWithValue("@pname ", pname.SelectedValue);
                command.Parameters.AddWithValue("@StartDate", date1.Value);
                command.Parameters.AddWithValue("@EndDate", date2.Value);

                // Create a SqlDataAdapter to retrieve data
                SqlDataAdapter dataAdapter = new SqlDataAdapter(command);

                // Create a DataTable to store the data
                dataTable = new DataTable();

                // Fill the DataTable with the data from the stored procedure
                dataAdapter.Fill(dataTable);

                // Set DataSource to the DataTable
            }

            // Calculate remaining balance for each row
            foreach (DataRow row in dataTable.Rows)
            {
                double quantity = Convert.ToDouble(row["total_quantityPurchase"]) - Convert.ToDouble(row["total_quantitySale"]); // Replace with the actual column name from your stored procedure
                double remainingBalance = opnBal + quantity;
                row["RemainingBalance"] = remainingBalance;
                opnBal = Convert.ToDouble(row["RemainingBalance"]);
            }

            return dataTable;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
