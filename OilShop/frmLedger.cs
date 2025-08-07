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
    public partial class frmLedger : Form
    {

        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
        Form1 f1;

        public frmLedger(Form1 ff)
        {
            InitializeComponent();

            cn = new SqlConnection(dbcon.MyConnection());
            f1 = ff;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void date1_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                date2.Focus();
            }

        }

        private void date2_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                cname.Focus();
            }
        }

        public void getcustomer()
        {
            cn.Open();
            cm = new SqlCommand("select cname from tblCustomer order by cname", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cm.ExecuteNonQuery();
            cn.Close();
            cname.ValueMember = "cname";
            cname.DisplayMember = "cname";
            cname.DataSource = ds.Tables[0];
            cname.SelectedIndex = -1;


           // ds.Tables[0].Rows.Add("ALL");
         }


        public void getcustomerForList()
        {
            cn.Open();
            cm = new SqlCommand("select cname from tblCustomer order by cname", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cm.ExecuteNonQuery();
            cn.Close();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                checkedListBox1.Items.Add(dt.Rows[i][0].ToString());

            }

        }
        public void loadreportallledger()
        {
            try
            {
                cn.Open();
                cm = new SqlCommand("Delete from tblLedger", cn);
                cm.ExecuteNonQuery();
                cn.Close();

                for(int j = 0; j < cname.Items.Count; j++)
                { 
                cn.Open();
                cm = new SqlCommand("Select sum(amount) from tblPayment where cname = '" + cname.GetItemText(cname.Items[j]) + "' ", cn);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cn.Close();

                cn.Open();
                    cm = new SqlCommand("Select sum(amount) from tblRecipt where cname = '" + cname.GetItemText(cname.Items[j]) + "' ", cn);
                SqlDataAdapter da1 = new SqlDataAdapter(cm);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);
                cn.Close();

                    Double t;
                    Double d,c;
                    if (dt.Rows[0][0] != DBNull.Value)
                    {
                        d = Double.Parse(dt.Rows[0][0].ToString());
                    }
                    else
                    {
                        d = 0;
                    }
                    if (dt1.Rows[0][0] != DBNull.Value)
                    {
                        c = Double.Parse(dt1.Rows[0][0].ToString());
                    }
                    else
                    {
                        c = 0;
                    }
                    t = d - c;

                    if (t != 0)
                    {
                        cn.Open();
                        cm = new SqlCommand("insert into tblLedger(cname,credit,debit)values(@cname,@credit,@debit)", cn);

                        cm.Parameters.AddWithValue("@cname", cname.GetItemText(cname.Items[j]));
                        if (t > 0)
                        {
                            cm.Parameters.AddWithValue("@credit", "0");
                            cm.Parameters.AddWithValue("@debit", t);
                        }
                        else
                        {
                            cm.Parameters.AddWithValue("@credit", t);
                            cm.Parameters.AddWithValue("@debit", "0");
                        }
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


        public void LoadAllDebitAndCredit()
        {
            try
            {
                cn.Open();
                cm = new SqlCommand("Delete from tblLedger", cn);
                cm.ExecuteNonQuery();
                cn.Close();

                cn.Open();
                cm = new SqlCommand("Select sum(amount) from tblPayment where Date Between '"+date1.Value+ "' and '" + date2.Value + "'", cn);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cn.Close();

                cn.Open();
                cm = new SqlCommand("Select sum(amount) from tblRecipt where Date Between '" + date1.Value + "' and '" + date2.Value + "' ", cn);
                SqlDataAdapter da1 = new SqlDataAdapter(cm);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);
                cn.Close();

                Double d, c;
                if (dt.Rows[0][0] != DBNull.Value)
                {
                    d = Double.Parse(dt.Rows[0][0].ToString());
                }
                else
                {
                    d = 0;
                }
                if (dt1.Rows[0][0] != DBNull.Value)
                {
                    c = Double.Parse(dt1.Rows[0][0].ToString());
                }
                else
                {
                    c = 0;
                }

                    cn.Open();
                    cm = new SqlCommand("insert into tblLedger(cname,credit,debit)values(@cname,@credit,@debit)", cn);
                    cm.Parameters.AddWithValue("@cname", "Debit");
                    cm.Parameters.AddWithValue("@credit", "0");
                    cm.Parameters.AddWithValue("@debit", d);
                    cm.ExecuteNonQuery();
                    cn.Close();

                cn.Open();
                cm = new SqlCommand("insert into tblLedger(cname,credit,debit)values(@cname,@credit,@debit)", cn);
                cm.Parameters.AddWithValue("@cname", "Credit");
                cm.Parameters.AddWithValue("@credit", c);
                cm.Parameters.AddWithValue("@debit", "0");
                cm.ExecuteNonQuery();
                cn.Close();


            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        public void loadreportallledgerWithCheckbox()
        {
            try
            {
                cn.Open();
                cm = new SqlCommand("Delete from tblLedger", cn);
                cm.ExecuteNonQuery();
                cn.Close();

                for (int j = 0; j < checkedListBox1.Items.Count; j++)
                {

                    if (checkedListBox1.GetItemChecked(j))
                    {
                        cn.Open();
                        cm = new SqlCommand("Select sum(amount) from tblPayment where cname = '" + (string)checkedListBox1.Items[j] + "' ", cn);
                        SqlDataAdapter da = new SqlDataAdapter(cm);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cn.Close();

                        cn.Open();
                        cm = new SqlCommand("Select sum(amount) from tblRecipt where cname = '" + (string)checkedListBox1.Items[j] + "' ", cn);
                        SqlDataAdapter da1 = new SqlDataAdapter(cm);
                        DataTable dt1 = new DataTable();
                        da1.Fill(dt1);
                        cn.Close();

                        Double t;
                        Double d, c;
                        if (dt.Rows[0][0] != DBNull.Value)
                        {
                            d = Double.Parse(dt.Rows[0][0].ToString());
                        }
                        else
                        {
                            d = 0;
                        }
                        if (dt1.Rows[0][0] != DBNull.Value)
                        {
                            c = Double.Parse(dt1.Rows[0][0].ToString());
                        }
                        else
                        {
                            c = 0;
                        }
                        t = d - c;

                        if (t != 0)
                        {
                            cn.Open();
                            cm = new SqlCommand("insert into tblLedger(cname,credit,debit)values(@cname,@credit,@debit)", cn);

                            cm.Parameters.AddWithValue("@cname", (string)checkedListBox1.Items[j]);
                            if (t > 0)
                            {
                                cm.Parameters.AddWithValue("@credit", "0");
                                cm.Parameters.AddWithValue("@debit", t);
                            }
                            else
                            {
                                cm.Parameters.AddWithValue("@credit", t);
                                cm.Parameters.AddWithValue("@debit", "0");
                            }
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
        public void loadreportcredit()
        {
            try
            {
                cn.Open();
                cm = new SqlCommand("Delete from tblLedger", cn);
                cm.ExecuteNonQuery();
                cn.Close();

                for (int j = 0; j < cname.Items.Count; j++)
                {
                    cn.Open();
                    cm = new SqlCommand("Select sum(amount) from tblPayment where cname = '" + cname.GetItemText(cname.Items[j]) + "' ", cn);
                    SqlDataAdapter da = new SqlDataAdapter(cm);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Select sum(amount) from tblRecipt where cname = '" + cname.GetItemText(cname.Items[j]) + "' ", cn);
                    SqlDataAdapter da1 = new SqlDataAdapter(cm);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    cn.Close();

                    Double t;
                    Double d, c;
                    if (dt.Rows[0][0] != DBNull.Value)
                    {
                        d = Double.Parse(dt.Rows[0][0].ToString());
                    }
                    else
                    {
                        d = 0;
                    }
                    if (dt1.Rows[0][0] != DBNull.Value)
                    {
                        c = Double.Parse(dt1.Rows[0][0].ToString());
                    }
                    else
                    {
                        c = 0;
                    }
                    t = d - c;

                    if (t != 0)
                    {
                        cn.Open();
                        cm = new SqlCommand("insert into tblLedger(cname,credit)values(@cname,@credit)", cn);

                        cm.Parameters.AddWithValue("@cname", cname.GetItemText(cname.Items[j]));
                        if (t < 0)
                        {
                            cm.Parameters.AddWithValue("@credit", t);
                        }
                        else
                        {
                            cm.Parameters.AddWithValue("@credit", "0");
                        }
                     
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
        public void loadreportdebit()
        {
            try
            {
                cn.Open();
                cm = new SqlCommand("Delete from tblLedger", cn);
                cm.ExecuteNonQuery();
                cn.Close();

                for (int j = 0; j < cname.Items.Count; j++)
                {
                    cn.Open();
                    cm = new SqlCommand("Select sum(amount) from tblPayment where cname = '" + cname.GetItemText(cname.Items[j]) + "' ", cn);
                    SqlDataAdapter da = new SqlDataAdapter(cm);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Select sum(amount) from tblRecipt where cname = '" + cname.GetItemText(cname.Items[j]) + "' ", cn);
                    SqlDataAdapter da1 = new SqlDataAdapter(cm);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    cn.Close();

                    Double t;
                    Double d, c;
                    if (dt.Rows[0][0] != DBNull.Value)
                    {
                        d = Double.Parse(dt.Rows[0][0].ToString());
                    }
                    else
                    {
                        d = 0;
                    }
                    if (dt1.Rows[0][0] != DBNull.Value)
                    {
                        c = Double.Parse(dt1.Rows[0][0].ToString());
                    }
                    else
                    {
                        c = 0;
                    }
                    t = d - c;

                    if (t != 0)
                    {
                        cn.Open();
                        cm = new SqlCommand("insert into tblLedger(cname,debit)values(@cname,@debit)", cn);

                        cm.Parameters.AddWithValue("@cname", cname.GetItemText(cname.Items[j]));
                        if (t > 0)
                        {                    
                            cm.Parameters.AddWithValue("@debit", t);
                        }
                        else
                        {
                            cm.Parameters.AddWithValue("@debit", "0");
                        }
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
        private void frmLedger_Load(object sender, EventArgs e)
        {
            DateTime selectedDate = DateTime.Now;

            date1.Value = new DateTime(selectedDate.Year, selectedDate.Month, 1);
            date2.Value = date1.Value.AddMonths(1).AddDays(-1);
            date1.Focus();
            getcustomer();
            getcustomerForList();
        }

        public void displayLedger()
        {
            try
            {
                cn.Open();
                cm = new SqlCommand("Delete from tblLedger", cn);
                cm.ExecuteNonQuery();
                cn.Close();

                cn.Open();
                cm = new SqlCommand("Select * from tblPayment where cname = '" + cname.Text + "' order by vno ", cn);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cn.Close();

               for (int i = 0; i < dt.Rows.Count; i++)
                {
                    cn.Open();
                    cm = new SqlCommand("insert into tblLedger(Date,chequedate,updatedate,cname,vno,debit,balance,netbalance,despr,status,warning,paymentdate,discount)values(@Date,@chequedate,@updatedate,@cname,@vno,@debit,@balance,@netbalance,@despr,@status,@warning,@paymentdate,@discount)", cn);
                    cm.Parameters.AddWithValue("@Date", dt.Rows[i]["Date"].ToString());
                    if (dt.Rows[i]["chequedate"].ToString() == string.Empty)
                    {

                        cm.Parameters.AddWithValue("@chequedate", DBNull.Value);
                        cm.Parameters.AddWithValue("@status", "Pass");
                    }
                    else
                    {
                        cm.Parameters.AddWithValue("@chequedate", dt.Rows[i]["chequedate"].ToString());
                        DateTime dileverydate = DateTime.Now;
                        var todaysDate = DateTime.Parse(dt.Rows[i]["chequedate"].ToString());
                        int result = DateTime.Compare(dileverydate, todaysDate);
                        if (result == 1)
                        {
                            cm.Parameters.AddWithValue("@status", "Pass");
                        }
                        else
                        {
                            cm.Parameters.AddWithValue("@status", "Pending");
                        }
                   
                    }

                    cm.Parameters.AddWithValue("@updatedate", dt.Rows[i]["updatedate"].ToString());
                    cm.Parameters.AddWithValue("@cname", dt.Rows[i]["cname"].ToString());
                    cm.Parameters.AddWithValue("@vno", dt.Rows[i]["vno"].ToString() + "-" + dt.Rows[i]["vtype"].ToString());
                    cm.Parameters.AddWithValue("@debit", dt.Rows[i]["amount"].ToString());
                    cm.Parameters.AddWithValue("@balance", dt.Rows[i]["amount"].ToString());
                    cm.Parameters.AddWithValue("@netbalance", dt.Rows[i]["amount"].ToString());
                    cm.Parameters.AddWithValue("@despr", dt.Rows[i]["despr"].ToString());
                    cm.Parameters.AddWithValue("@warning", dt.Rows[i]["warning"].ToString());
                    cm.Parameters.AddWithValue("@discount", dt.Rows[i]["discount"].ToString());
                    if (dt.Rows[i]["paymentdate"].ToString() == string.Empty)
                    {
                        cm.Parameters.AddWithValue("@paymentdate", DBNull.Value);
                    }
                    else
                    {
                        cm.Parameters.AddWithValue("@paymentdate", dt.Rows[i]["paymentdate"].ToString());
                    }
                    cm.ExecuteNonQuery();
                    cn.Close();

                }

                cn.Open();
                cm = new SqlCommand("Select * from tblRecipt where cname = '" + cname.Text + "' order by vno ", cn);
                SqlDataAdapter da1 = new SqlDataAdapter(cm);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);
                cn.Close();

                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    cn.Open();
                    cm = new SqlCommand("insert into tblLedger(Date,chequedate,updatedate,cname,vno,credit,balance,netbalance,despr,status,warning,paymentdate,discount)values(@Date,@chequedate,@updatedate,@cname,@vno,@credit,@balance,@netbalance,@despr,@status,@warning,@paymentdate,@discount)", cn);
                    cm.Parameters.AddWithValue("@Date", dt1.Rows[i]["Date"].ToString());
                    if (dt1.Rows[i]["chequedate"].ToString() == string.Empty)
                    {

                        cm.Parameters.AddWithValue("@chequedate", DBNull.Value);
                        cm.Parameters.AddWithValue("@status", "Pass");
                    }
                    else
                    {
                        cm.Parameters.AddWithValue("@chequedate", dt1.Rows[i]["chequedate"].ToString());
                        DateTime dileverydate = DateTime.Now;
                        var todaysDate = DateTime.Parse(dt1.Rows[i]["chequedate"].ToString());
                        int result = DateTime.Compare(dileverydate, todaysDate);
                        if (result == 1)
                        {
                            cm.Parameters.AddWithValue("@status", "Pass");
                        }
                        else
                        {
                            cm.Parameters.AddWithValue("@status", "Pending");
                        }

                    }
                    cm.Parameters.AddWithValue("@updatedate", dt1.Rows[i]["updatedate"].ToString());
                    cm.Parameters.AddWithValue("@cname", dt1.Rows[i]["cname"].ToString());
                    cm.Parameters.AddWithValue("@vno", dt1.Rows[i]["vno"].ToString() + "-" + dt1.Rows[i]["vtype"].ToString());
                    cm.Parameters.AddWithValue("@credit", dt1.Rows[i]["amount"].ToString());
                    cm.Parameters.AddWithValue("@balance", "-" + (dt1.Rows[i]["amount"].ToString()));
                    cm.Parameters.AddWithValue("@netbalance", "-" + (dt1.Rows[i]["amount"].ToString()));
                    cm.Parameters.AddWithValue("@despr", dt1.Rows[i]["despr"].ToString());
                    cm.Parameters.AddWithValue("@warning", dt1.Rows[i]["warning"].ToString());
                    cm.Parameters.AddWithValue("@discount", dt1.Rows[i]["discount"].ToString());
                    if (dt1.Rows[i]["paymentdate"].ToString() == string.Empty)
                    {
                        cm.Parameters.AddWithValue("@paymentdate", DBNull.Value);
                    }
                    else
                    {
                        cm.Parameters.AddWithValue("@paymentdate", dt1.Rows[i]["paymentdate"].ToString());
                    }
                    cm.ExecuteNonQuery();
                    cn.Close();

                }

            }
            catch(Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void cname_SelectedIndexChanged(object sender, EventArgs e)
        {
            displayLedger();
            showledger();
            name.Text = cname.Text;
        }

        public void showledger()
        {
            try
            {
                dataGridView1.Rows.Clear();
                drt.Text = "0";
                crt.Text = "0";
                opnbal.Text = "0";
                netbal.Text = "0";

                updatesWarningforPayment();
                updatesWarningforrecipt();

                cn.Open();
                cm = new SqlCommand("Select id,debit,credit,netbalance from tblLedger order by Date,id", cn);
                SqlDataAdapter da2 = new SqlDataAdapter(cm);
                DataTable dt2 = new DataTable();
                da2.Fill(dt2);
                cn.Close();
                for (int j = 1; j < dt2.Rows.Count; j++)
                {
                    cn.Open();
                    Double t = 0;
                    if (dt2.Rows[j]["credit"].ToString() != "0")
                    {
                        Double c = Double.Parse(dt2.Rows[j - 1]["netbalance"].ToString());
                        Double d = Double.Parse(dt2.Rows[j]["credit"].ToString());
                        t = c - d;
                    }
                    else if (dt2.Rows[j]["credit"].ToString() == "0")
                    {
                        Double c = Double.Parse(dt2.Rows[j - 1]["netbalance"].ToString());
                        Double d = Double.Parse(dt2.Rows[j]["debit"].ToString());
                        t = c + d;
                    }
                    cm = new SqlCommand("Update tblLedger set netbalance = '" + t + "' where id = '" + dt2.Rows[j]["id"] + "' ", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    dt2.Rows.Clear();
                    da2.Fill(dt2);
                }

                cn.Open();
                cm = new SqlCommand("Select id,debit,credit,balance from tblLedger order by Date,id", cn);
                SqlDataAdapter da3 = new SqlDataAdapter(cm);
                DataTable dt3 = new DataTable();
                da3.Fill(dt3);
                cn.Close();
                for (int j = 1; j < dt3.Rows.Count; j++)
                {
                    cn.Open();
                    Double t = 0;
                    if (dt3.Rows[j]["credit"].ToString() != "0")
                    {
                        Double c = Double.Parse(dt3.Rows[j - 1]["balance"].ToString());
                        Double d = Double.Parse(dt3.Rows[j]["credit"].ToString());
                        t = c - d;
                    }
                    else if (dt3.Rows[j]["credit"].ToString() == "0")
                    {
                        Double c = Double.Parse(dt3.Rows[j - 1]["balance"].ToString());
                        Double d = Double.Parse(dt3.Rows[j]["debit"].ToString());
                        t = c + d;
                    }
                    cm = new SqlCommand("Update tblLedger set balance = '" + t + "' where id = '" + dt3.Rows[j]["id"] + "' ", cn);
                    
                    cm.ExecuteNonQuery();
                    cn.Close();
                    dt3.Rows.Clear();
                    da3.Fill(dt3);
                }


                cn.Open();
                cm = new SqlCommand("Select id,debit,credit,balance from tblLedger where status = 'Pending' order by Date,id", cn);
                SqlDataAdapter da4 = new SqlDataAdapter(cm);
                DataTable dt4 = new DataTable();
                da4.Fill(dt4);
                cn.Close();
                for (int j = 0; j < dt4.Rows.Count; j++)
                {
                    cn.Open();
                    Double t = 0;
                    if (dt4.Rows[j]["credit"].ToString() != "0")
                    {
                        Double c = Double.Parse(dt4.Rows[j]["balance"].ToString());
                        Double d = Double.Parse(dt4.Rows[j]["credit"].ToString());
                        t = c + d;
                    }
                    else if (dt4.Rows[j]["credit"].ToString() == "0")
                    {
                        Double c = Double.Parse(dt4.Rows[j]["balance"].ToString());
                        Double d = Double.Parse(dt4.Rows[j]["debit"].ToString());
                        t = c - d;
                    }
                    cm = new SqlCommand("Update tblLedger set balance = '" + t + "' where id = '" + dt4.Rows[j]["id"] + "' ", cn);

                    cm.ExecuteNonQuery();
                    cn.Close();
                    dt4.Rows.Clear();
                    da4.Fill(dt4);
                }

                cn.Open();
                cm = new SqlCommand("Select id,debit,credit,balance from tblLedger where status = 'Pass' order by Date,id", cn);
                SqlDataAdapter da5 = new SqlDataAdapter(cm);
                DataTable dt5 = new DataTable();
                da5.Fill(dt5);
                cn.Close();
                for (int j = 1; j < dt5.Rows.Count; j++)
                {
                    cn.Open();
                    Double t = 0;
                    if (dt5.Rows[j]["credit"].ToString() != "0")
                    {
                        Double c = Double.Parse(dt5.Rows[j - 1]["balance"].ToString());
                        Double d = Double.Parse(dt5.Rows[j]["credit"].ToString());
                        t = c - d;
                    }
                    else if (dt5.Rows[j]["credit"].ToString() == "0")
                    {
                        Double c = Double.Parse(dt5.Rows[j - 1]["balance"].ToString());
                        Double d = Double.Parse(dt5.Rows[j]["debit"].ToString());
                        t = c + d;
                    }
                    cm = new SqlCommand("Update tblLedger set balance = '" + t + "' where id = '" + dt5.Rows[j]["id"] + "' ", cn);

                    cm.ExecuteNonQuery();
                    cn.Close();
                    dt5.Rows.Clear();
                    da5.Fill(dt5);
                }




                int i = 0;
                cn.Open();
                cm = new SqlCommand("select Date,chequedate,updatedate,paymentdate,vno,despr,debit,credit,balance,netbalance,warning,discount from tblLedger where cname = '" + cname.Text + "' and Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)  ORDER BY Date,id", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    if (dr[1].ToString() == "")
                    {
                        if (dr[3].ToString() == "")
                        {
                            i++;
                            dataGridView1.Rows.Add(i, DateTime.Parse(dr[0].ToString()).ToString("dd/MM/yyyy"), dr[1].ToString(), DateTime.Parse(dr[2].ToString()).ToString("dd/MM/yyyy"), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString());
                        }
                        else
                        {
                            i++;
                            dataGridView1.Rows.Add(i, DateTime.Parse(dr[0].ToString()).ToString("dd/MM/yyyy"), dr[1].ToString(), DateTime.Parse(dr[2].ToString()).ToString("dd/MM/yyyy"), DateTime.Parse(dr[3].ToString()).ToString("dd/MM/yyyy"), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString());
                        }
                    }
                    else
                    {
                        if (dr[3].ToString() == "")
                        {
                            i++;
                            dataGridView1.Rows.Add(i, DateTime.Parse(dr[0].ToString()).ToString("dd/MM/yyyy"), DateTime.Parse(dr[1].ToString()).ToString("dd/MM/yyyy"), DateTime.Parse(dr[2].ToString()).ToString("dd/MM/yyyy"), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString());
                        }
                        else
                        {
                            i++;
                            dataGridView1.Rows.Add(i, DateTime.Parse(dr[0].ToString()).ToString("dd/MM/yyyy"), DateTime.Parse(dr[1].ToString()).ToString("dd/MM/yyyy"), DateTime.Parse(dr[2].ToString()).ToString("dd/MM/yyyy"), DateTime.Parse(dr[3].ToString()).ToString("dd/MM/yyyy"), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString());
                        }
                    }


                }
                dr.Close();
                cn.Close();

                cn.Open();
                if (dataGridView1.Rows.Count > 0)
                {
                    cm = new SqlCommand("select sum(debit) as dr ,sum(credit) as cr from tblLedger where Date between  convert(date,'" + date1.Text + "',105) and  convert(date,'" + date2.Text + "',105)  ", cn);
                    SqlDataAdapter da1 = new SqlDataAdapter(cm);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    drt.Text = dt1.Rows[0]["dr"].ToString();
                    crt.Text = dt1.Rows[0]["cr"].ToString();
                }
                cn.Close();

                if (dataGridView1.Rows.Count > 0)
                {
                    if (int.Parse(dataGridView1.Rows[0].Cells[7].Value.ToString()) != 0)
                    {
                        Double ff = Double.Parse(dataGridView1.Rows[0].Cells[9].Value.ToString()) - Double.Parse(dataGridView1.Rows[0].Cells[7].Value.ToString());
                        opnbal.Text = ff.ToString();
                    }
                    else
                    {
                        Double ff = Double.Parse(dataGridView1.Rows[0].Cells[9].Value.ToString()) + Double.Parse(dataGridView1.Rows[0].Cells[8].Value.ToString());
                        opnbal.Text = ff.ToString();
                    }
                }
                else
                {
                    cn.Open();
                    cm = new SqlCommand("select netbalance from tblLedger where cname = '" + cname.Text + "' and Date <  convert(date,'" + date1.Text + "',105) ORDER BY Date,id", cn);
                    SqlDataAdapter sdap = new SqlDataAdapter(cm);
                    DataTable dt = new DataTable();
                    sdap.Fill(dt);
                    cn.Close();

                    if(dt.Rows.Count > 0)
                    {
                        opnbal.Text = dt.Rows[dt.Rows.Count - 1][0].ToString();
                        netbal.Text = dt.Rows[dt.Rows.Count - 1][0].ToString();
                    }
                }
                for (int ig = 0; ig < dataGridView1.RowCount; ig++)
                {
                    netbal.Text = dataGridView1.Rows[ig].Cells[10].Value.ToString();
                }
                
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
           

        }

        private void date1_ValueChanged(object sender, EventArgs e)
        {
            displayLedger();
            showledger();
        }

        private void date2_ValueChanged(object sender, EventArgs e)
        {
            displayLedger();
            showledger();
        }

        private void cname_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            LedgerReport bp = new LedgerReport(this);
            bp.loadReportLedger();
            bp.ShowDialog();
        }

        private void cashbook_Click(object sender, EventArgs e)
        {
            this.Close();
            frmCashBook fcb = new frmCashBook(f1);
            fcb.Hide();
            fcb.TopLevel = false;
            f1.panel2.Controls.Add(fcb);
            fcb.BringToFront();
            fcb.Show();
        }

        private void billbook_Click(object sender, EventArgs e)
        {

            this.Close();
            frmBillBook fcb = new frmBillBook(f1);
            fcb.Hide();
            fcb.TopLevel = false;
            f1.panel2.Controls.Add(fcb);
            fcb.BringToFront();
            fcb.Show();
        }

        private void FullList_Click(object sender, EventArgs e)
        {
           // loadreportallledger();
            loadreportallledgerWithCheckbox();
            LedgerReport bp = new LedgerReport(this);
            bp.loadReportLedgerall();
            bp.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btndebit_Click(object sender, EventArgs e)
        {
            //loadreportdebit();
            loadreportallledgerWithCheckbox();
            LedgerReport bp = new LedgerReport(this);
            bp.loadReportLedgerDEBIT();
            bp.ShowDialog();
        }

        private void btncredit_Click(object sender, EventArgs e)
        {
            //loadreportcredit();
            loadreportallledgerWithCheckbox();
            LedgerReport bp = new LedgerReport(this);
            bp.loadReportLedgerCredit();
            bp.ShowDialog();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
          
        }

        private void dataGridView1_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            if (Convert.ToString(row.Cells["warning"].Value) == "RED1")
            {
                checkBox1.Show();
                row.DefaultCellStyle.BackColor = Color.Red;
                row.DefaultCellStyle.ForeColor = Color.White;
                
            }

            //if (Convert.ToString(row.Cells["warning"].Value) == "RED1")
            //{
            //    row.DefaultCellStyle.BackColor = Color.LightGreen;
            //    row.DefaultCellStyle.ForeColor = Color.White;

            //}



        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked == true)
            {
                cn.Open();
                cm = new SqlCommand("update tblPayment set warning=@warning where cname = '"+cname.Text+"' and warning = 'RED1' ", cn);
                cm.Parameters.AddWithValue("@warning", "CHECKED");
                cm.ExecuteNonQuery();
                cn.Close();

                cn.Open();
                cm = new SqlCommand("update tblRecipt set warning=@warning where cname = '" + cname.Text + "' and warning = 'RED1' ", cn);
                cm.Parameters.AddWithValue("@warning", "CHECKED");
                cm.ExecuteNonQuery();
                cn.Close();
                
                checkBox1.Hide();
              
                displayLedger();
                showledger();
            }
            else
            {

            }
        }

        public void updatesWarningforrecipt()
        {
            cn.Open();
            cm = new SqlCommand("Select id,paymentdate from tblRecipt where warning is null ", cn);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cm);
            da.Fill(dt);
            cn.Close();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i][1] != DBNull.Value)
                {
                    DateTime dileverydate = DateTime.Now;
                    var todaysDate = DateTime.Parse(dt.Rows[i]["paymentdate"].ToString());
                    int result = DateTime.Compare(dileverydate, todaysDate);
                    if (result == 1)
                    {
                        cn.Open();
                        cm = new SqlCommand("Update tblRecipt set warning=@warning where id = '" + dt.Rows[i]["id"].ToString() + "' ", cn);
                        cm.Parameters.AddWithValue("@warning", "RED1");
                        cm.ExecuteNonQuery();
                        cn.Close();
                    }
                }
            
            }
        }

        public void updatesWarningforPayment()
        {
            cn.Open();
            cm = new SqlCommand("Select id,paymentdate from tblPayment where warning is null ", cn);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cm);
            da.Fill(dt);
            cn.Close();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i][1] != DBNull.Value)
                {
                    DateTime dileverydate = DateTime.Now;
                    var todaysDate = DateTime.Parse(dt.Rows[i]["paymentdate"].ToString());
                    int result = DateTime.Compare(dileverydate, todaysDate);
                    if (result == 1)
                    {
                        cn.Open();
                        cm = new SqlCommand("Update tblPayment set warning=@warning where id = '" + dt.Rows[i]["id"].ToString() + "' ", cn);
                        cm.Parameters.AddWithValue("@warning", "RED1");
                        cm.ExecuteNonQuery();
                        cn.Close();
                    }
                }

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            string billnofull = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
            billnofull = billnofull.Split('&')[0];
            string Total = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
            string discount = dataGridView1.Rows[e.RowIndex].Cells[12].Value.ToString();
            if(discount == string.Empty)
            {
                discount = "0";
            }
            string billno = new String(billnofull.Where(Char.IsDigit).ToArray());
            if (colName == "Bill")
            {
                if (billno != " ")
                {
                    frmPos ps = new frmPos(f1);
                    frmPosReport fm = new frmPosReport(ps);
                    fm.loadReportfromledger2(billno, cname.Text, Total,discount);
                    fm.BringToFront();

                    fm.ShowDialog();
                }
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox2.Checked == true)
            {
                for (int i = 0; i < checkedListBox1.Items.Count; i++)
                {
                    checkedListBox1.SetItemChecked(i, true);
                }
            }
            else
            {
                for (int i = 0; i < checkedListBox1.Items.Count; i++)
                {
                    checkedListBox1.SetItemChecked(i, false);
                }
            }
        }

        private void txtCustomer_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtCustomer.Text; // Get the text from the textbox

            int index = checkedListBox1.FindString(searchText);

            if (index != ListBox.NoMatches)
            {
                checkedListBox1.SelectedIndex = index; // Select the item
                checkedListBox1.TopIndex = index; // Scroll to the selected item
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadAllDebitAndCredit();
            LedgerReport bp = new LedgerReport(this);
            bp.loadReportLedgerall();
            bp.ShowDialog();
        }
    }
}
