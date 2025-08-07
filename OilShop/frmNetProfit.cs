using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace OilShop
{
    public partial class frmNetProfit : Form
    {

        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
        string namee;
        public frmNetProfit()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
        }

        private void frmProduct_Load(object sender, EventArgs e)
        {
            getproductname();
            getcustomer();
            Stocking();
            AvgPrice();
            TotalProductValue();
            profit();
        }

        private void getproductname()
        {
            cn.Open();
            cm = new SqlCommand("SELECT pname from tblProduct order by pname asc ", cn);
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

        public void TotalProductValue()
        {
            {
                double total=0;
                cn.Open();
                cm = new SqlCommand("Select kg,cprice from tblProduct where qty != '0'", cn);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cn.Close();

                for (int j = 0; j < dt.Rows.Count; j++)
                {

                    total += Double.Parse(dt.Rows[j][0].ToString()) * Double.Parse(dt.Rows[j][1].ToString());
                }


                tProductValue.Text = total.ToString("#,##00");
            }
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
                    t = p - s;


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
                    cm = new SqlCommand("Select SUM(Total),Sum(kg) from tblPurchase where pname = '" + productbox.GetItemText(productbox.Items[j]) + "' ", cn);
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

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        public void getcustomer()
        {
            cn.Open();
            cm = new SqlCommand("select cname from tblCustomer where cname != 'Shop Expenses'  and cname != 'Usama' AND cname != 'Opening Balance' order by cname", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cm.ExecuteNonQuery();
            cn.Close();
            cname.ValueMember = "cname";
            cname.DisplayMember = "cname";
            cname.DataSource = ds.Tables[0];
            cname.SelectedIndex = -1;
        }
        public void profit()
        {

            cn.Open();
            cm = new SqlCommand("Delete from tblLedger", cn);
            cm.ExecuteNonQuery();
            cn.Close();

           Double sumdebit = 0, sumCredit = 0, sumProduct=0, sumTotal = 0; ; 

            for (int j = 0; j < cname.Items.Count; j++)
            {
                cn.Open();
                cm = new SqlCommand("Select sum(amount) from tblPayment where cname = '" + cname.GetItemText(cname.Items[j]) + "' ", cn);
                SqlDataAdapter da11 = new SqlDataAdapter(cm);
                DataTable dt11 = new DataTable();
                da11.Fill(dt11);
                cn.Close();

                cn.Open();
                cm = new SqlCommand("Select sum(amount) from tblRecipt where cname = '" + cname.GetItemText(cname.Items[j]) + "' ", cn);
                SqlDataAdapter da22 = new SqlDataAdapter(cm);
                DataTable dt22 = new DataTable();
                da22.Fill(dt22);
                cn.Close();

                Double t;
                Double d, c;
                if (dt11.Rows[0][0] != DBNull.Value)
                {
                    d = Double.Parse(dt11.Rows[0][0].ToString());
                }
                else
                {
                    d = 0;
                }
                if (dt22.Rows[0][0] != DBNull.Value)
                {
                    c = Double.Parse(dt22.Rows[0][0].ToString());
                }
                else
                {
                    c = 0;
                }
                t = d - c;

                if (t != 0)
                {
                    if (t > 0)
                    {
                        sumdebit += t;
                    }
                    else
                    {
                        sumCredit += t;
                    }
                }
            }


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

            double totalprofit= 0;


            for (int j = 0; j < dt1.Rows.Count; j++)
            {

                cn.Open();
                cm = new SqlCommand("select Sum(c.Total), Sum(c.kg) from tblSale as c inner join tblProduct as p on c.pcode = p.pcode where p.pname like '" + dt1.Rows[j][0] + "' ", cn);
                SqlDataAdapter da2 = new SqlDataAdapter(cm);

                da2.Fill(dt2);
                if (dt2.Rows.Count <= j)
                {
                    dt2.Rows.Add("0");
                }
                cn.Close();

                cn.Open();
                cm = new SqlCommand("select sum(c.kg),Sum(c.Total) from tblSale as c inner join tblProduct as p on c.pcode = p.pcode where p.pname like '" + dt1.Rows[j][0] + "' AND c.Date BETWEEN '"+DateTime.Now.AddHours(-14) + "' AND '" + DateTime.Now + "'  ", cn);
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


                totalprofit = totalprofit + profit;

            }

            tprofit.Text = totalprofit.ToString("#,##00");
            sumTotal  = sumdebit - Math.Abs(sumCredit) + double.Parse(tProductValue.Text);
            tdebit.Text = sumdebit.ToString("#,##00");
            tcredit.Text = sumCredit.ToString("#,##00");
            nbalance.Text = sumTotal.ToString("#,##00");


            cn.Open();
            cm = new SqlCommand("select Sum(amount) from tblPayment where cname like 'Shop Expenses' AND Date BETWEEN '" + DateTime.Now.AddHours(-14) + "' AND '" + DateTime.Now + "'  ", cn);
            SqlDataAdapter da00 = new SqlDataAdapter(cm);
            DataTable dt00 = new DataTable();
            da00.Fill(dt00);
            cn.Close();

            if(dt00.Rows.Count > 0 && dt00.Rows[0][0] != DBNull.Value)
            {
                texpense.Text = (double.Parse(dt00.Rows[0][0].ToString())).ToString("#,##00");
            }
            else
            {
                texpense.Text = "0";
            }

            Nprofit.Text = ((double.Parse(nbalance.Text) + double.Parse(tprofit.Text)) - double.Parse(texpense.Text)).ToString("#,##00");
        }

        private void tProductValue_Click(object sender, EventArgs e)
        {

        }
    }
}
