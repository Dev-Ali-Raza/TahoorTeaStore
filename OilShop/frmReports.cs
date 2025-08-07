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
    public partial class frmReports : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
        public frmReports()
        {
            InitializeComponent();

            cn = new SqlConnection(dbcon.MyConnection());
        }
        public void InActiveOldPurchase()
        {
            try
            {
                cn.Open();
                cm = new SqlCommand("SELECT pname from tblProduct order by pname asc ", cn);
                SqlDataAdapter das = new SqlDataAdapter(cm);
                DataTable ds = new DataTable();
                das.Fill(ds);
                cn.Close();

                for (int j = 0; j < ds.Rows.Count; j++)
                {

                    cn.Open();
                    cm = new SqlCommand("Select sum(kg) from tblSale where pname = '" + ds.Rows[j][0].ToString() + "'  and active is null ", cn);
                    SqlDataAdapter da = new SqlDataAdapter(cm);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Select sum(kg) from tblPurchase where pname = '" + ds.Rows[j][0].ToString() + "' and active is null  ", cn);
                    SqlDataAdapter da1 = new SqlDataAdapter(cm);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    cn.Close();

                    Double t;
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
                    t = p - s;

                    if (t == 0)
                    {
                        cn.Open();
                        cm = new SqlCommand("Update tblPurchase set active = 0  where pname = '" + ds.Rows[j][0].ToString() + "'", cn);
                        cm.ExecuteNonQuery();
                        cn.Close();


                        cn.Open();
                        cm = new SqlCommand("Update tblSale set active = 0  where pname = '" + ds.Rows[j][0].ToString() + "'", cn);
                        cm.ExecuteNonQuery();
                        cn.Close();
                    }

                }



            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void frmReports_Load(object sender, EventArgs e)
        {
            DateTime selectedDate = DateTime.Now;
            date1.Value = new DateTime(selectedDate.Year, selectedDate.Month, 1);
            date2.Value = date1.Value.AddMonths(1).AddDays(-1);
            //date1.Text = DateTime.Now.AddDays(-180).ToString();
            //date2.Text = DateTime.Now.AddDays(+180).ToString();
            getcustomer();
            getproductname();
            gettypedata();
            getWarehousename();
            InActiveOldPurchase();
        }


        private void getWarehousename()
        {
            cn.Open();
            cm = new SqlCommand("SELECT wname from tblWarehouse order by wname asc", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            wname.ValueMember = "wname";
            wname.DisplayMember = "wname";
            cn.Close();

            wname.DataSource = ds.Tables[0];
            wname.Enabled = true;
            this.wname.SelectedIndex = -1;
            cn.Open();
            cm.ExecuteNonQuery();
            cn.Close();
        }
        public void gettypedata()
        {
            cn.Open();
            cm = new SqlCommand("select * from tblProductType", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            producttype.ValueMember = "ptype";
            producttype.DisplayMember = "ptype";
            producttype.DataSource = ds.Tables[0];
            producttype.Enabled = true;
            this.producttype.SelectedIndex = -1;
            cm.ExecuteNonQuery();
            cn.Close();

        }

        public void getcustomer()
        {
            cn.Open();
            cm = new SqlCommand("select cname from tblCustomer where cname like '%" + txtCustomer.Text + "%'  order by cname", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            customerbox.ValueMember = "cname";
            customerbox.DisplayMember = "cname";
            customerbox.DataSource = ds.Tables[0];
            customerbox.Enabled = true;
            this.customerbox.SelectedIndex = -1;
            cm.ExecuteNonQuery();
            cn.Close();
        }
        private void getproductname()
        {
            cn.Open();
            cm = new SqlCommand("SELECT pname from tblProduct where pname like '%"+txtProduct.Text+"%' order by pname asc ", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            productbox.ValueMember = "pname";
            productbox.DisplayMember = "pname";
            cn.Close();
            productbox.DataSource = ds.Tables[0];

            productbox.Enabled = true;
            this.productbox.SelectedIndex = -1;
            cn.Open();
            cm.ExecuteNonQuery();
            cn.Close();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadDailySale();
            bp.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (productbox.SelectedValue != null)
            {
                frmReportViewer bp = new frmReportViewer(this);
                bp.loadSaleProductWise();
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY PRODUCT");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (customerbox.SelectedItem != null)
            { 

                frmReportViewer bp = new frmReportViewer(this);
                bp.loadSaleCustomerWise();
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY CUSTOMER");
            }
}

        private void dailypurchase_Click(object sender, EventArgs e)
        {
            
                frmReportViewer bp = new frmReportViewer(this);
                bp.loadDailyPurchase();
                bp.ShowDialog();
           
        }

        private void purchaseproduct_Click(object sender, EventArgs e)
        {
            if (productbox.SelectedValue != null)
            {
                frmReportViewer bp = new frmReportViewer(this);
                bp.loadPurchaseProductWise();
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY PRODUCT");
            }
        }

        private void purchasecustomer_Click(object sender, EventArgs e)
        {
            if (customerbox.SelectedValue != null)
            {
                frmReportViewer bp = new frmReportViewer(this);
                bp.loadPurchaseCustomerWise();
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY CUSTOMER");
            }
        }

        private void productwisestock_Click(object sender, EventArgs e)
        {
            if (productbox.SelectedValue != null)
            {
                frmReportViewer bp = new frmReportViewer(this);
                Stocking();
                AvgPrice();
                bp.loadstockwithproduct();
                bp.ShowDialog();

                //if (wname.SelectedValue != null)
                //{
                //    frmReportViewer bp = new frmReportViewer(this);
                //    Stocking();
                //    AvgPrice();
                //    bp.loadstockwithproduct(wname.SelectedValue.ToString());
                //    bp.ShowDialog();
                //}
                //else
                //{
                //    MessageBox.Show("Please Select Any Warehouse.");
                //}
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY PRODUCT");
            }
        }

        private void productswise_Click(object sender, EventArgs e)
        {
            frmReportViewer bp = new frmReportViewer(this);
            Stocking();
            AvgPrice();
            bp.loadstockwithproducts();
            bp.ShowDialog();

            //if (wname.SelectedValue != null)
            //{
            //    frmReportViewer bp = new frmReportViewer(this);
            //    Stocking();
            //    AvgPrice();
            //    bp.loadstockwithproducts(wname.SelectedValue.ToString());
            //    bp.ShowDialog();

            //}
            //else
            //{
            //    MessageBox.Show("Please Select Any Warehouse.");
            //}

}
        public DataTable StockingwithDate()
        {

            cn.Open();
            cm = new SqlCommand("Select sum(kg) from tblSale where pname = '" + productbox.SelectedValue + "' AND Date < '" + date1.Value.ToShortDateString() + "' ", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cn.Close();

            cn.Open();
            cm = new SqlCommand("Select sum(kg) from tblPurchase where pname = '" + productbox.SelectedValue + "'  AND Date < '" + date1.Value.ToShortDateString() + "' ", cn);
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
                command.Parameters.AddWithValue("@pname ", productbox.SelectedValue);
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
                row["RemainingBalance"] =  remainingBalance;
                opnBal = Convert.ToDouble(row["RemainingBalance"]);
            }

            return dataTable;
        }

        public void Stocking()
        {
            try
            {
              

                for (int j = 0; j < productbox.Items.Count; j++)
                {

                    cn.Open();
                    cm = new SqlCommand("Select sum(kg) from tblSale where pname = '" + productbox.GetItemText(productbox.Items[j]) + "' ", cn);
                    SqlDataAdapter da = new SqlDataAdapter(cm);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Select sum(kg) from tblPurchase where pname = '" + productbox.GetItemText(productbox.Items[j]) + "' ", cn);
                    SqlDataAdapter da1 = new SqlDataAdapter(cm);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    cn.Close();

                    Double t;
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
                    t = p - s ;

                   
                        cn.Open();
                        cm = new SqlCommand("Update tblProduct set kg = @kg  where pname = '" + productbox.GetItemText(productbox.Items[j]) + "'", cn);
                        cm.Parameters.AddWithValue("@kg", t);
                        cm.ExecuteNonQuery();
                        cn.Close();

                     cn.Open();
                    cm = new SqlCommand("Select wtype from tblProduct where pname = '" + productbox.GetItemText(productbox.Items[j]) + "'", cn);
                    SqlDataAdapter sa = new SqlDataAdapter(cm);
                    DataTable dt10 = new DataTable();
                    sa.Fill(dt10);
                    cn.Close();

                    if (dt10.Rows.Count > 0)
                    {
                        if (dt10.Rows[0][0].ToString() == "25KG")
                        {
                            cn.Open();
                            cm = new SqlCommand("Update tblProduct set qty = @qty  where pname = '" + productbox.GetItemText(productbox.Items[j]) + "'", cn);
                            cm.Parameters.AddWithValue("@qty", (double.Parse(t.ToString()) / 25).ToString());
                            cm.ExecuteNonQuery();
                            cn.Close();
                            
                        }
                        else if (dt10.Rows[0][0].ToString() == "50KG")
                        {

                            cn.Open();
                            cm = new SqlCommand("Update tblProduct set qty = @qty  where pname = '" + productbox.GetItemText(productbox.Items[j]) + "'", cn);
                            cm.Parameters.AddWithValue("@qty", (double.Parse(t.ToString()) / 50).ToString());
                            cm.ExecuteNonQuery();
                            cn.Close();
                        }
                        else
                        {

                            cn.Open();
                            cm = new SqlCommand("Update tblProduct set qty = @qty  where pname = '" + productbox.GetItemText(productbox.Items[j]) + "'", cn);
                            cm.Parameters.AddWithValue("@qty", t.ToString());
                            cm.ExecuteNonQuery();
                            cn.Close();
                        }

                    }



                }

            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        public void AvgPrice()
        {
            try
            {


                for (int j = 0; j < productbox.Items.Count; j++)
                {

                    cn.Open();
                    cm = new SqlCommand("Select SUM(Total),Sum(kg) from tblPurchase where pname = '" + productbox.GetItemText(productbox.Items[j]) + "' and active is null ", cn);
                    SqlDataAdapter da1 = new SqlDataAdapter(cm);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    cn.Close();
                    double p;
                    if (dt1.Rows.Count > 0 && dt1.Rows[0][0] != DBNull.Value && dt1.Rows[0][1] != DBNull.Value)
                    {
                        p = Double.Parse(dt1.Rows[0][0].ToString())/Double.Parse(dt1.Rows[0][1].ToString());
                    }
                    else
                    {
                        p = 0;
                    }
                    cn.Open();
                    cm = new SqlCommand("Update tblProduct set cprice = @cprice  where pname = '" + productbox.GetItemText(productbox.Items[j]) + "'", cn);
                    cm.Parameters.AddWithValue("@cprice", p);
                    cm.ExecuteNonQuery();
                    cn.Close();

                }

            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void profitratoio_Click(object sender, EventArgs e)
        {
            if (wname.SelectedValue != null)
            {
                DataTable dt4 = new DataTable();
                cn.Open();
                cm = new SqlCommand("select sum(amount) from tblPayment where cname = 'Expense' and Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)  ", cn);
                SqlDataAdapter da4 = new SqlDataAdapter(cm);
                da4.Fill(dt4);
                cn.Close();
                
                profit();
                frmReportViewer bp = new frmReportViewer(this);
                if (dt4.Rows[0][0] != DBNull.Value)
                {
                    bp.loadProfit();
                }
                else
                {

                    bp.loadProfit();
                }
                    bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please Select Any Warehouse.");
            }
        }

        public void profit()
        {
            cn.Open();
            cm = new SqlCommand("delete from tblProfit", cn);
            cm.ExecuteNonQuery();
            cn.Close();

            cn.Open();
            cm = new SqlCommand("select pname from tblProduct order by pname asc", cn);
            SqlDataAdapter da1 = new SqlDataAdapter(cm);
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            DataTable dt4 = new DataTable();
            DataTable dt5 = new DataTable();
            da1.Fill(dt1);
            cn.Close();


            for (int j = 0; j < dt1.Rows.Count; j++)
            {

                cn.Open();
                cm = new SqlCommand("select Sum(c.Total), Sum(c.kg) from tblSale as c inner join tblProduct as p on c.pcode = p.pcode where p.pname like '" + dt1.Rows[j][0] + "' and c.Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)  ", cn);
                SqlDataAdapter da2 = new SqlDataAdapter(cm);

                da2.Fill(dt2);
                if (dt2.Rows.Count <= j)
                {
                    dt2.Rows.Add("0");
                }
                cn.Close();

                cn.Open();
                cm = new SqlCommand("select sum(c.kg),Sum(c.Total) from tblSale as c inner join tblProduct as p on c.pcode = p.pcode where p.pname like '" + dt1.Rows[j][0] + "' and c.Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)  ", cn);
                SqlDataAdapter da4 = new SqlDataAdapter(cm);

                da4.Fill(dt4);
                if (dt4.Rows.Count <= j)
                {
                    dt4.Rows.Add("0");
                }
                cn.Close();


            }

            for (int j = 0; j < dt1.Rows.Count; j++)
            {

                cn.Open();
                cm = new SqlCommand("select Sum(c.Total), Sum(c.kg) from tblPurchase as c inner join tblProduct as p on c.pcode = p.pcode where p.pname like '" + dt1.Rows[j][0] + "' ", cn);
                SqlDataAdapter da3 = new SqlDataAdapter(cm);

                da3.Fill(dt3);
                if (dt3.Rows.Count <= j)
                {
                    dt3.Rows.Add("0");
                }
                cn.Close();

            }

            for (int k = 0; k < dt1.Rows.Count; k++)
            {

                double purchaseAverage, saleAverage, purchase, sale, profit;

                if (dt3.Rows.Count > 0 && dt3.Rows[k][0] != DBNull.Value && dt3.Rows[k][1] != DBNull.Value)
                {
                    purchaseAverage = Double.Parse(dt3.Rows[k][0].ToString()) / Double.Parse(dt3.Rows[k][1].ToString());
                }
                else
                {
                    purchaseAverage = 0;
                }

                if (dt2.Rows.Count > 0 && dt2.Rows[k][0] != DBNull.Value && dt2.Rows[k][1] != DBNull.Value)
                {
                    saleAverage = Double.Parse(dt2.Rows[k][0].ToString()) / Double.Parse(dt2.Rows[k][1].ToString());
                }
                else
                {
                    saleAverage = 0;
                }


                if (dt4.Rows.Count > 0 && dt4.Rows[k][0] != DBNull.Value)
                {
                    purchase = purchaseAverage * Double.Parse(dt4.Rows[k][0].ToString());
                    sale = saleAverage * Double.Parse(dt4.Rows[k][0].ToString());
                    profit = sale - purchase;
                }
                else
                {
                    purchase = 0;
                    sale = 0;
                    profit = 0;
                }

                cn.Open();
                cm = new SqlCommand("insert into tblProfit (pname,purchase,sale,profit) values (@pname,@purchase,@sale,@profit)", cn);
                cm.Parameters.AddWithValue("@pname", dt1.Rows[k][0]);
                cm.Parameters.AddWithValue("@purchase", purchase);
                cm.Parameters.AddWithValue("@sale", sale);
                cm.Parameters.AddWithValue("@profit", profit);
                cm.ExecuteNonQuery();
                cn.Close();


                //if (dt2.Rows[k][0] != DBNull.Value && dt3.Rows[k][0] != DBNull.Value)
                //{
                //    cm.Parameters.AddWithValue("@profit", float.Parse(dt2.Rows[k][0].ToString()) - float.Parse(dt3.Rows[k][0].ToString()));
                //}
                //else if (dt2.Rows[k][0] != DBNull.Value)
                //{
                //    cm.Parameters.AddWithValue("@profit", "-" +  dt2.Rows[k][0].ToString());
                //}
                //else if (dt3.Rows[k][0] != DBNull.Value)
                //{
                //    cm.Parameters.AddWithValue("@profit", dt3.Rows[k][0]);
                //}
                //else 
                //{
                //    cm.Parameters.AddWithValue("@profit", "0");
                //}

            }

        }

        public void profitwithclientwise()
        {
            cn.Open();
            cm = new SqlCommand("delete from tblProfit", cn);
            cm.ExecuteNonQuery();
            cn.Close();

            cn.Open();
            cm = new SqlCommand("select Distinct pname from tblSale Where cname = '" + customerbox.SelectedValue + "' and Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)    order by pname asc", cn);
            SqlDataAdapter da1 = new SqlDataAdapter(cm);
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            DataTable dt4 = new DataTable();
            DataTable dt5 = new DataTable();
            da1.Fill(dt1);
            cn.Close();


            for (int j = 0; j < dt1.Rows.Count; j++)
            {

                cn.Open();
                cm = new SqlCommand("select Sum(c.Total), Sum(c.kg) from tblSale as c inner join tblProduct as p on c.pcode = p.pcode where p.pname like '" + dt1.Rows[j][0] + "' and cname = '" + customerbox.SelectedValue + "' and c.Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)  ", cn);
                SqlDataAdapter da2 = new SqlDataAdapter(cm);

                da2.Fill(dt2);
                if (dt2.Rows.Count <= j)
                {
                    dt2.Rows.Add("0");
                }
                cn.Close();

                cn.Open();
                cm = new SqlCommand("select sum(c.kg),Sum(c.Total) from tblSale as c inner join tblProduct as p on c.pcode = p.pcode where p.pname like '" + dt1.Rows[j][0] + "' and cname = '" + customerbox.SelectedValue + "' and c.Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)  ", cn);
                SqlDataAdapter da4 = new SqlDataAdapter(cm);

                da4.Fill(dt4);
                if (dt4.Rows.Count <= j)
                {
                    dt4.Rows.Add("0");
                }
                cn.Close();


            }

            for (int j = 0; j < dt1.Rows.Count; j++)
            {

                cn.Open();
                cm = new SqlCommand("select Sum(c.Total), Sum(c.kg) from tblPurchase as c inner join tblProduct as p on c.pcode = p.pcode where p.pname like '" + dt1.Rows[j][0] + "' ", cn);
                SqlDataAdapter da3 = new SqlDataAdapter(cm);

                da3.Fill(dt3);
                if (dt3.Rows.Count <= j)
                {
                    dt3.Rows.Add("0");
                }
                cn.Close();

            }

            for (int k = 0; k < dt1.Rows.Count; k++)
            {

                double purchaseAverage, saleAverage, purchase, sale, profit;

                if (dt3.Rows.Count > 0 && dt3.Rows[k][0] != DBNull.Value && dt3.Rows[k][1] != DBNull.Value)
                {
                    purchaseAverage = Double.Parse(dt3.Rows[k][0].ToString()) / Double.Parse(dt3.Rows[k][1].ToString());
                }
                else
                {
                    purchaseAverage = 0;
                }

                if (dt2.Rows.Count > 0 && dt2.Rows[k][0] != DBNull.Value && dt2.Rows[k][1] != DBNull.Value)
                {
                    saleAverage = Double.Parse(dt2.Rows[k][0].ToString()) / Double.Parse(dt2.Rows[k][1].ToString());
                }
                else
                {
                    saleAverage = 0;
                }


                if (dt4.Rows.Count > 0 && dt4.Rows[k][0] != DBNull.Value)
                {
                    purchase = purchaseAverage * Double.Parse(dt4.Rows[k][0].ToString());
                    sale = saleAverage * Double.Parse(dt4.Rows[k][0].ToString());
                    profit = sale - purchase;
                }
                else
                {
                    purchase = 0;
                    sale = 0;
                    profit = 0;
                }

                cn.Open();
                cm = new SqlCommand("insert into tblProfit (pname,wname,purchase,sale,profit) values (@pname,@wname,@purchase,@sale,@profit)", cn);
                cm.Parameters.AddWithValue("@pname", dt1.Rows[k][0]);
                cm.Parameters.AddWithValue("@wname", customerbox.SelectedValue.ToString());
                cm.Parameters.AddWithValue("@purchase", purchase);
                cm.Parameters.AddWithValue("@sale", sale);
                cm.Parameters.AddWithValue("@profit", profit);
                cm.ExecuteNonQuery();
                cn.Close();


                //if (dt2.Rows[k][0] != DBNull.Value && dt3.Rows[k][0] != DBNull.Value)
                //{
                //    cm.Parameters.AddWithValue("@profit", float.Parse(dt2.Rows[k][0].ToString()) - float.Parse(dt3.Rows[k][0].ToString()));
                //}
                //else if (dt2.Rows[k][0] != DBNull.Value)
                //{
                //    cm.Parameters.AddWithValue("@profit", "-" +  dt2.Rows[k][0].ToString());
                //}
                //else if (dt3.Rows[k][0] != DBNull.Value)
                //{
                //    cm.Parameters.AddWithValue("@profit", dt3.Rows[k][0]);
                //}
                //else 
                //{
                //    cm.Parameters.AddWithValue("@profit", "0");
                //}

            }

        }

        public void profitMonthly()
        {
          
                cn.Open();
                cm = new SqlCommand("delete from tblProfit", cn);
                cm.ExecuteNonQuery();
                cn.Close();

                cn.Open();
                cm = new SqlCommand("select pname from tblProduct order by pname asc", cn);
                SqlDataAdapter da1 = new SqlDataAdapter(cm);
                DataTable dt1 = new DataTable();
                DataTable dt2 = new DataTable();
                DataTable dt3 = new DataTable();
                da1.Fill(dt1);
                cn.Close();



                cn.Open();
                cm = new SqlCommand("select AVG(price),sum(kg) from tblSale where wname like '" + wname.SelectedValue + "' and Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)  ", cn);
                SqlDataAdapter da2 = new SqlDataAdapter(cm);
                da2.Fill(dt2);
                cn.Close();





                cn.Open();
                cm = new SqlCommand("select AVG(c.price),sum(c.kg) from tblPurchase as c inner join tblProduct as p on c.pcode = p.pcode where c.wname like '" + wname.SelectedValue + "' and Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)  ", cn);
                SqlDataAdapter da3 = new SqlDataAdapter(cm);
                da3.Fill(dt3);
                cn.Close();


                cn.Open();
                cm = new SqlCommand("insert into tblProfit (pname,wname,purchase,sale,profit) values (@pname,@wname,@purchase,@sale,@profit)", cn);
                cm.Parameters.AddWithValue("@pname", "ALL PRODUCT");
                cm.Parameters.AddWithValue("@wname", wname.SelectedValue);
            if (dt2.Rows[0][1] != DBNull.Value)
            {
                cm.Parameters.AddWithValue("@purchase", (double.Parse(dt3.Rows[0][0].ToString()) * double.Parse(dt2.Rows[0][1].ToString())));
                cm.Parameters.AddWithValue("@sale", (double.Parse(dt2.Rows[0][0].ToString()) * double.Parse(dt2.Rows[0][1].ToString())));
                cm.Parameters.AddWithValue("@profit", (double.Parse(dt2.Rows[0][0].ToString()) * double.Parse(dt2.Rows[0][1].ToString())) - (double.Parse(dt3.Rows[0][0].ToString()) * double.Parse(dt2.Rows[0][1].ToString())));
                }
                else
                {

                cm.Parameters.AddWithValue("@purchase", "0");
                cm.Parameters.AddWithValue("@sale", "0");
                cm.Parameters.AddWithValue("@profit", "0");
                }
                cm.ExecuteNonQuery();
                cn.Close();
          


        }
        public void profitproductwise()
        {

            cn.Open();
            cm = new SqlCommand("delete from tblProfit", cn);
            cm.ExecuteNonQuery();
            cn.Close();

            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            DataTable dt4 = new DataTable();


            cn.Open();
            cm = new SqlCommand("select Sum(c.Total), Sum(c.qty) from tblSale as c inner join tblProduct as p on c.pcode = p.pcode where p.pname like '" + productbox.SelectedValue + "' and c.Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)   ", cn);
            SqlDataAdapter da2 = new SqlDataAdapter(cm);

            da2.Fill(dt2);
            cn.Close();

            cn.Open();
            cm = new SqlCommand("select sum(c.qty),Sum(c.Total) from tblSale as c inner join tblProduct as p on c.pcode = p.pcode where p.pname like '" + productbox.SelectedValue + "' and c.Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)  ", cn);
            SqlDataAdapter da4 = new SqlDataAdapter(cm);

            da4.Fill(dt4);
            cn.Close();




            cn.Open();
            cm = new SqlCommand("select Sum(c.Total), Sum(c.qty) from tblPurchase as c inner join tblProduct as p on c.pcode = p.pcode where p.pname like '" + productbox.SelectedValue + "' ", cn);
            SqlDataAdapter da3 = new SqlDataAdapter(cm);

            da3.Fill(dt3);
            cn.Close();





            double purchaseAverage, saleAverage, purchase, sale, profit;

            if (dt3.Rows.Count > 0 && dt3.Rows[0][0] != DBNull.Value && dt3.Rows[0][1] != DBNull.Value)
            {
                purchaseAverage = Double.Parse(dt3.Rows[0][0].ToString()) / Double.Parse(dt3.Rows[0][1].ToString());
            }
            else
            {
                purchaseAverage = 0;
            }

            if (dt2.Rows.Count > 0 && dt2.Rows[0][0] != DBNull.Value && dt2.Rows[0][1] != DBNull.Value)
            {
                saleAverage = Double.Parse(dt2.Rows[0][0].ToString()) / Double.Parse(dt2.Rows[0][1].ToString());
            }
            else
            {
                saleAverage = 0;
            }


            if (dt4.Rows.Count > 0 && dt4.Rows[0][0] != DBNull.Value)
            {
                purchase = purchaseAverage * Double.Parse(dt4.Rows[0][0].ToString());
                sale = saleAverage * Double.Parse(dt4.Rows[0][0].ToString());
                profit = sale - purchase;
            }
            else
            {
                purchase = 0;
                sale = 0;
                profit = 0;
            }

            cn.Open();
            cm = new SqlCommand("insert into tblProfit (pname,purchase,sale,profit) values (@pname,@purchase,@sale,@profit)", cn);
            cm.Parameters.AddWithValue("@pname", productbox.SelectedValue);
            cm.Parameters.AddWithValue("@purchase", purchase);
            cm.Parameters.AddWithValue("@sale", sale);
            cm.Parameters.AddWithValue("@profit", profit);
            cm.ExecuteNonQuery();
            cn.Close();




        }




        private void btnprofit_Click(object sender, EventArgs e)
        {
            profitproductwise();
            frmReportViewer bp = new frmReportViewer(this);
           // bp.loadProfit();
            bp.ShowDialog();
        }

        private void txtProduct_TextChanged(object sender, EventArgs e)
        {
            getproductname();
        }

        private void txtCustomer_TextChanged(object sender, EventArgs e)
        {
            getcustomer();
        }

        private void allproductsstock_Click(object sender, EventArgs e)
        {
            frmReportViewer bp = new frmReportViewer(this);
            Stocking();
            AvgPrice();
            bp.loadstockwithproductsall();
            bp.ShowDialog();

            //if (wname.SelectedValue != null)
            //{
            //    frmReportViewer bp = new frmReportViewer(this);
            //    Stocking();
            //    AvgPrice();
            //    bp.loadstockwithproductsall(wname.SelectedValue.ToString());
            //    bp.ShowDialog();
            //}
            //else
            //{
            //    MessageBox.Show("Please Select Any Warehouse.");
            //}
}

        private void btntypestock_Click(object sender, EventArgs e)
        {
            if (producttype.SelectedValue != null)
            {
                    frmReportViewer bp = new frmReportViewer(this);
                    Stocking();
                    AvgPrice();
                    bp.loadstockwithproducttype();
                    bp.ShowDialog();
                //if(wname.SelectedValue != null)
                //{
                //}
                //else
                //{
                //    MessageBox.Show("Please Select Any Warehouse.");
                //}
        }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY PRODUCT TYPE");
            }
        }

        private void btnprofitdate_Click(object sender, EventArgs e)
        {
            if (wname.SelectedValue != null)
            {

                DataTable dt4 = new DataTable();
                cn.Open();
                cm = new SqlCommand("select sum(amount) from tblPayment where cname = 'Expense' and Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)  ", cn);
                SqlDataAdapter da4 = new SqlDataAdapter(cm);
                da4.Fill(dt4);
                cn.Close();

                profitMonthly();
                frmReportViewer bp = new frmReportViewer(this);
                if (dt4.Rows.Count > 0)
                {
                    bp.loadProfit();
                }
                else
                {

                    bp.loadProfit();
                }
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please Select Any Warehouse.");
            }

        }

        public void compsode()
        {
            cn.Open();
            cm = new SqlCommand("update tblSodaReport set status = 'COMPLETED' where qty = '0' ",cn);
            cm.ExecuteNonQuery();
            cn.Close();


            cn.Open();
            cm = new SqlCommand("update tblSodaReport set status = 'REMAINING' where qty != '0' ", cn);
            cm.ExecuteNonQuery();
            cn.Close();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            compsode();
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadCompleteSodaReport();
            bp.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            compsode();
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadReamingSodaReport();
            bp.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            compsode();
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadProductWiseSodaReport();
            bp.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            compsode();
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadPartwiseSodaReport();
            bp.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            compsode();
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadProductWiseSodaReportcomp();
            bp.ShowDialog();

        }

        private void button7_Click(object sender, EventArgs e)
        {
            compsode();
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadPartwiseSodaReportcomp();
            bp.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if(wname.SelectedValue != null)
                {
                frmReportViewer bp = new frmReportViewer(this);
                bp.loadDailySalewarehouse(wname.SelectedValue.ToString());
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please Select Any Warehosue");
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (wname.SelectedValue != null)
            {
                frmReportViewer bp = new frmReportViewer(this);
                bp.loadDailyPurchasewarehouse(wname.SelectedValue.ToString());
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please Select Any Warehosue");
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (wname.SelectedValue != null && productbox.SelectedValue != null)
            {

                DataTable dt4 = new DataTable();
                cn.Open();
                cm = new SqlCommand("select sum(amount) from tblPayment where cname = 'Expense' and Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)  ", cn);
                SqlDataAdapter da4 = new SqlDataAdapter(cm);
                da4.Fill(dt4);
                cn.Close();

                profitproductwise();
                frmReportViewer bp = new frmReportViewer(this);
                if (dt4.Rows[0][0] != DBNull.Value)
                {
                    bp.loadProfit();
                }
                else
                {

                    bp.loadProfit();
                }
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please Select Any Product Or Warehouse.");
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            //if (wname.SelectedValue != null && productbox.SelectedValue != null && customerbox.SelectedValue != null)
            //{

            //    DataTable dt4 = new DataTable();
            //    cn.Open();
            //    cm = new SqlCommand("select sum(amount) from tblPayment where cname = 'Expense' and Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)  ", cn);
            //    SqlDataAdapter da4 = new SqlDataAdapter(cm);
            //    da4.Fill(dt4);
            //    cn.Close();

            //    profitclientwise();
            //    frmReportViewer bp = new frmReportViewer(this);
            //    if (dt4.Rows[0][0] != DBNull.Value)
            //    {
            //        bp.loadProfit();
            //    }
            //    else
            //    {

            //        bp.loadProfit();
            //    }
            //    bp.ShowDialog();
            //}
            //else
            //{
            //    MessageBox.Show("Please Select Any Product Or Warehouse Or Customer Name.");
            //}

            if(customerbox.SelectedValue != null)
            {
                profitwithclientwise();
                frmReportViewer bp = new frmReportViewer(this);
                bp.loadProfitwithclient();
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please Select Any Customer Name.");
            }
        }

        public void profitclientwise()
        {
            if (productbox.SelectedValue != null && wname.SelectedValue != null)
            {
                cn.Open();
                cm = new SqlCommand("delete from tblProfit", cn);
                cm.ExecuteNonQuery();
                cn.Close();

                DataTable dt2 = new DataTable();
                DataTable dt3 = new DataTable();
                DataTable dt4 = new DataTable();
                DataTable dt5 = new DataTable();


                cn.Open();
                cm = new SqlCommand("select Sum(Total),sum(kg) from tblSale where pname like '" + productbox.SelectedValue + "' and wname like '" + wname.SelectedValue + "' and cname = '"+customerbox.SelectedValue+"'", cn);
                SqlDataAdapter da2 = new SqlDataAdapter(cm);
                da2.Fill(dt2);
                cn.Close();


                cn.Open();
                cm = new SqlCommand("select sum(kg) from tblSale where pname like '" + productbox.SelectedValue + "' and wname like '" + wname.SelectedValue + "' and cname = '" + customerbox.SelectedValue + "' and Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)  ", cn);
                SqlDataAdapter da3 = new SqlDataAdapter(cm);
                da3.Fill(dt3);
                cn.Close();



                cn.Open();
                cm = new SqlCommand("select Sum(c.Total),sum(c.kg) from tblPurchase as c inner join tblProduct as p on c.pcode = p.pcode where p.pname like '" + productbox.SelectedValue + "' and c.wname like '" + wname.SelectedValue + "' and c.cname = '" + customerbox.SelectedValue + "' ", cn);
                SqlDataAdapter da4 = new SqlDataAdapter(cm);
                da4.Fill(dt4);
                cn.Close();


                cn.Open();
                cm = new SqlCommand("select sum(c.kg) from tblPurchase as c inner join tblProduct as p on c.pcode = p.pcode where p.pname like '" + productbox.SelectedValue + "' and c.wname like '" + wname.SelectedValue + "' and Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)  ", cn);
                SqlDataAdapter da5 = new SqlDataAdapter(cm);
                da5.Fill(dt5);
                cn.Close();

                cn.Open();
                cm = new SqlCommand("insert into tblProfit (pname,wname,purchase,sale,profit) values (@pname,@wname,@purchase,@sale,@profit)", cn);
                cm.Parameters.AddWithValue("@pname", productbox.SelectedValue);
                cm.Parameters.AddWithValue("@wname", wname.SelectedValue);
                if (dt2.Rows[0][0] != DBNull.Value && dt3.Rows[0][0] != DBNull.Value && dt4.Rows[0][0] != DBNull.Value)
                {
                    double purchase = (double.Parse(dt4.Rows[0][0].ToString()) / double.Parse(dt4.Rows[0][1].ToString())) * double.Parse(dt3.Rows[0][0].ToString());
                    double sale = (double.Parse(dt2.Rows[0][0].ToString()) / double.Parse(dt2.Rows[0][1].ToString())) * double.Parse(dt3.Rows[0][0].ToString());
                    double profit = sale - purchase;
                    cm.Parameters.AddWithValue("@purchase", purchase.ToString("#00.00"));
                    cm.Parameters.AddWithValue("@sale", sale.ToString("#00.00"));
                    cm.Parameters.AddWithValue("@profit", profit.ToString("#00.00"));
                }
                else
                {

                    cm.Parameters.AddWithValue("@purchase", "0");
                    cm.Parameters.AddWithValue("@sale", "0");
                    cm.Parameters.AddWithValue("@profit", "0");
                }
                cm.ExecuteNonQuery();
                cn.Close();
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY PRODUCT OR WAREHOUSE");
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            profit();
            frmReportViewer bp = new frmReportViewer(this);
            bp.loadProfit();
            bp.ShowDialog();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (productbox.SelectedValue != null)
            {
                profitproductwise();
                frmReportViewer bp = new frmReportViewer(this);
                bp.loadProfit();
                bp.ShowDialog();
            }

            else
            {
                MessageBox.Show("PLEASE SELECT ANY PRODUCT");
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (productbox.SelectedValue != null)
            {
                frmReportViewer bp = new frmReportViewer(this);
                DataTable dt =  StockingwithDate();
                bp.loadReportMonthlyStocklist(dt);
                bp.ShowDialog();
                
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY PRODUCT");
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            frmReportViewer bp = new frmReportViewer(this);
            Stocking();
            AvgPrice();
            bp.loadstockwithproductsallOnlyQty();
            bp.ShowDialog();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (productbox.SelectedValue != null)
            {
                frmReportViewer bp = new frmReportViewer(this);
                StockingForSale();
                AvgPriceSALE();
                bp.loadstockwithproduct();
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY PRODUCT");
            }
        }

        public void StockingForSale()
        {
            try
            {


                for (int j = 0; j < productbox.Items.Count; j++)
                {

                    cn.Open();
                    cm = new SqlCommand("Select sum(kg) from tblSale where pname = '" + productbox.GetItemText(productbox.Items[j]) + "' and active is null ", cn);
                    SqlDataAdapter da = new SqlDataAdapter(cm);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Select sum(kg) from tblPurchase where pname = '" + productbox.GetItemText(productbox.Items[j]) + "' and active is null ", cn);
                    SqlDataAdapter da1 = new SqlDataAdapter(cm);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    cn.Close();

                    Double t;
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
                    t = s;


                    cn.Open();
                    cm = new SqlCommand("Update tblProduct set kg = @kg  where pname = '" + productbox.GetItemText(productbox.Items[j]) + "'", cn);
                    cm.Parameters.AddWithValue("@kg", t);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Select wtype from tblProduct where pname = '" + productbox.GetItemText(productbox.Items[j]) + "'", cn);
                    SqlDataAdapter sa = new SqlDataAdapter(cm);
                    DataTable dt10 = new DataTable();
                    sa.Fill(dt10);
                    cn.Close();

                    if (dt10.Rows.Count > 0)
                    {
                        if (dt10.Rows[0][0].ToString() == "25KG")
                        {
                            cn.Open();
                            cm = new SqlCommand("Update tblProduct set qty = @qty  where pname = '" + productbox.GetItemText(productbox.Items[j]) + "'", cn);
                            cm.Parameters.AddWithValue("@qty", (double.Parse(t.ToString()) / 25).ToString());
                            cm.ExecuteNonQuery();
                            cn.Close();

                        }
                        else if (dt10.Rows[0][0].ToString() == "50KG")
                        {

                            cn.Open();
                            cm = new SqlCommand("Update tblProduct set qty = @qty  where pname = '" + productbox.GetItemText(productbox.Items[j]) + "'", cn);
                            cm.Parameters.AddWithValue("@qty", (double.Parse(t.ToString()) / 50).ToString());
                            cm.ExecuteNonQuery();
                            cn.Close();
                        }
                        else
                        {

                            cn.Open();
                            cm = new SqlCommand("Update tblProduct set qty = @qty  where pname = '" + productbox.GetItemText(productbox.Items[j]) + "'", cn);
                            cm.Parameters.AddWithValue("@qty", t.ToString());
                            cm.ExecuteNonQuery();
                            cn.Close();
                        }

                    }



                }

            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        public void AvgPriceSALE()
        {
            try
            {


                for (int j = 0; j < productbox.Items.Count; j++)
                {

                    cn.Open();
                    cm = new SqlCommand("Select SUM(Total),Sum(kg) from tblSale where pname = '" + productbox.GetItemText(productbox.Items[j]) + "' and active is null ", cn);
                    SqlDataAdapter da1 = new SqlDataAdapter(cm);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    cn.Close();
                    double p;
                    if (dt1.Rows.Count > 0 && dt1.Rows[0][0] != DBNull.Value && dt1.Rows[0][1] != DBNull.Value)
                    {
                        p = Double.Parse(dt1.Rows[0][0].ToString()) / Double.Parse(dt1.Rows[0][1].ToString());
                    }
                    else
                    {
                        p = 0;
                    }
                    cn.Open();
                    cm = new SqlCommand("Update tblProduct set cprice = @cprice  where pname = '" + productbox.GetItemText(productbox.Items[j]) + "'", cn);
                    cm.Parameters.AddWithValue("@cprice", p);
                    cm.ExecuteNonQuery();
                    cn.Close();

                }

            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            if (productbox.SelectedValue != null && customerbox.SelectedItem != null)
            {
                frmReportViewer bp = new frmReportViewer(this);
                bp.loadSaleProductAndCustomerWise();
                bp.ShowDialog();
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY PRODUCT AND ANY CUSTOMER");
            }
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (productbox.SelectedValue != null)
            {
                Stocking();
                cn.Open();
                cm = new SqlCommand("Select qty from tblProduct where pname = '" + productbox.SelectedValue + "' ", cn);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cn.Close();

                if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value && int.Parse(dt.Rows[0][0].ToString()) == 0)
                {
                    cn.Open();
                    cm = new SqlCommand("Update tblPurchase set active = 0  where pname = '" + productbox.SelectedValue + "'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();


                    cn.Open();
                    cm = new SqlCommand("Update tblSale set active = 0  where pname = '" + productbox.SelectedValue + "'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Successfully Updated");
                }
                else
                {
                    MessageBox.Show("Sorry you can't clear the price, Item Quantity is greater than 0");
                }
            }
            else
            {
                MessageBox.Show("PLEASE SELECT ANY PRODUCT");
            }
        }
    }
}
