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
using System.Globalization;

namespace OilShop
{
    public partial class frmBank : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;

        string namee , amountt;
        Form1 f1;
        public frmBank(Form1 ff)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            f1 = ff;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void frmBank_Load(object sender, EventArgs e)
        {
            if (f1.txtrole1.Text == "Sales Counter")
            {
                btnUpdate.Visible = false;
                this.dataGridView1.Columns["DELETE"].Visible = false;
            }
     
            
            loadRecord();
            getRVno();
            updatestatus();
            getcustomer();
            getcustomer1();
            chequeno.Focus();
        }

        public void getRVno()
        {
            try
            {

                cn.Open();
                cm = new SqlCommand("Select top 1  vno  from tblBank order by vno desc  ", cn);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count < 1)
                {
                    rvno.Text = "1";

                }
                else
                {

                    rvno.Text = (int.Parse(dt.Rows[0]["vno"].ToString()) + 1).ToString();

                }

                cn.Close();
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }

        }
        public void getcustomer()
        {
            cn.Open();
            cm = new SqlCommand("select cname from tblCustomer order by cname", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cnamelist.ValueMember = "cname";
            cnamelist.DisplayMember = "cname";
            cnamelist.DataSource = ds.Tables[0];
            cnamelist.SelectedIndex = -1;
            //cnamelist1.ValueMember = "cname";
            //cnamelist1.DisplayMember = "cname";
            //cnamelist1.DataSource = ds.Tables[0];
            //cnamelist1.SelectedIndex = 0;
            cname.ValueMember = "cname";
            cname.DisplayMember = "cname";
            cname.DataSource = ds.Tables[0];
            cname.SelectedIndex = -1;
            //cname1.ValueMember = "cname";
            //cname1.DisplayMember = "cname";
            //cname1.DataSource = ds.Tables[0];
            //cname1.SelectedIndex = -1;
            cm.ExecuteNonQuery();
            cn.Close();
        }

        public void getcustomer1()
        {
            cn.Open();
            cm = new SqlCommand("select cname from tblCustomer order by cname", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cnamelist1.ValueMember = "cname";
            cnamelist1.DisplayMember = "cname";
            cnamelist1.DataSource = ds.Tables[0];
            cnamelist1.SelectedIndex = -1;
            //cnamelist1.ValueMember = "cname";
            //cnamelist1.DisplayMember = "cname";
            //cnamelist1.DataSource = ds.Tables[0];
            //cnamelist1.SelectedIndex = 0;
            cname1.ValueMember = "cname";
            cname1.DisplayMember = "cname";
            cname1.DataSource = ds.Tables[0];
            cname1.SelectedIndex = -1;
            //cname1.ValueMember = "cname";
            //cname1.DisplayMember = "cname";
            //cname1.DataSource = ds.Tables[0];
            //cname1.SelectedIndex = -1;
            cm.ExecuteNonQuery();
            cn.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cname.Text != string.Empty && cname1.Text != string.Empty && chequeno.Text != string.Empty && amount.Text != string.Empty)
            {
                if (MessageBox.Show("Are you sure you want to add?", "Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    cn.Open();
                    cm = new SqlCommand("INSERT INTO tblBank(vno,chequeno,date,chequedate,cname,cname1,despr,amount,status) VALUES (@vno,@chequeno,@date,@chequedate,@cname,@cname1,@despr,@amount,@status)", cn);
                    cm.Parameters.AddWithValue("@vno", rvno.Text);
                    cm.Parameters.AddWithValue("@chequeno", chequeno.Text);
                    cm.Parameters.AddWithValue("@date", date1.Value);
                    cm.Parameters.AddWithValue("@chequedate", chequedate.Value);
                    cm.Parameters.AddWithValue("@cname", cnamelist.Text);
                    cm.Parameters.AddWithValue("@cname1", cnamelist1.Text);
                    cm.Parameters.AddWithValue("@despr", despc.Text);
                    cm.Parameters.AddWithValue("@amount", amount.Text);
                    cm.Parameters.AddWithValue("@status", "Pending");
                    cm.ExecuteNonQuery();
                    cn.Close();
                    
                    cn.Open();
                    cm = new SqlCommand("INSERT INTO tblRecipt(Date,vno,cname,despr,amount,vtype,chequedate,updatedate) VALUES (@Date,@vno,@cname,@despr,@amount,@vtype,@chequedate,@updatedate)", cn);
                    cm.Parameters.AddWithValue("@date", date1.Value);
                    cm.Parameters.AddWithValue("@vno", rvno.Text);
                    cm.Parameters.AddWithValue("@cname", cnamelist.Text);
                    cm.Parameters.AddWithValue("@despr", despc.Text +" Cheque No : "+ chequeno.Text );
                    cm.Parameters.AddWithValue("@amount", amount.Text);
                    cm.Parameters.AddWithValue("@vtype", "BK");
                    cm.Parameters.AddWithValue("@chequedate", chequedate.Value);
                    cm.Parameters.AddWithValue("@updatedate", date1.Value);
                    cm.ExecuteNonQuery();
                    cn.Close();


                    cn.Open();
                    cm = new SqlCommand("INSERT INTO tblPayment(Date,vno,cname,despr,amount,vtype,chequedate,updatedate) VALUES (@Date,@vno,@cname,@despr,@amount,@vtype,@chequedate,@updatedate)", cn);
                    cm.Parameters.AddWithValue("@date", date1.Value);
                    cm.Parameters.AddWithValue("@vno", rvno.Text);
                    cm.Parameters.AddWithValue("@cname", cnamelist1.Text);
                    cm.Parameters.AddWithValue("@despr", despc.Text + "  Cheque No : " + chequeno.Text);
                    cm.Parameters.AddWithValue("@amount", amount.Text);
                    cm.Parameters.AddWithValue("@vtype", "BK");
                    cm.Parameters.AddWithValue("@chequedate", chequedate.Value);
                    cm.Parameters.AddWithValue("@updatedate", date1.Value);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("select id,amount from tblPayment where amount = '" + amount.Text + "' and cname= '" + cnamelist.Text + "' and (warning is null or warning = 'RED1') ", cn);
                    SqlDataAdapter da = new SqlDataAdapter(cm);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cn.Close();
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0][0] != DBNull.Value)
                        {
                            cn.Open();
                            cm = new SqlCommand("Update tblPayment set warning = 'CHECKED' where id = '" + dt.Rows[0][0] + "' ", cn);
                            cm.ExecuteNonQuery();
                            cn.Close();
                        }
                    }

                    cn.Open();
                    cm = new SqlCommand("select id,amount from tblRecipt where amount = '" + amount.Text + "' and cname= '" + cnamelist1.Text + "' and (warning is null or warning = 'RED1')  ", cn);
                    SqlDataAdapter da1 = new SqlDataAdapter(cm);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    cn.Close();
                    if (dt1.Rows.Count > 0)
                    {
                        if (dt1.Rows[0][0] != DBNull.Value)
                        {
                            cn.Open();
                            cm = new SqlCommand("Update tblRecipt set warning = 'CHECKED' where id = '" + dt1.Rows[0][0] + "' ", cn);
                            cm.ExecuteNonQuery();
                            cn.Close();
                        }
                    }

                    loadRecord();
                    clear();

                    updatestatus();
                    getRVno();
                    chequeno.Focus();

                }
            }
            else
            {
                MessageBox.Show("PLEASE FILL ALL BLANKS");
            }
        }

        private void cname_SelectedIndexChanged(object sender, EventArgs e)
        {

            cnamelist.Text = cname.Text;
        }

        private void cname1_SelectedIndexChanged(object sender, EventArgs e)
        {

            cnamelist1.Text = cname1.Text;
        }

        public void loadRecord()
        {
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("Select * from tblBank where date = '"+dateTimePicker1.Value+"'", cn);
            dr = cm.ExecuteReader();

    
            while (dr.Read())
            {
                dataGridView1.Rows.Add(dr[0].ToString(), dr[1].ToString(),  DateTime.Parse(dr[3].ToString()).ToString("dd/MM/yyyy"), dr[2].ToString(), DateTime.Parse(dr[4].ToString()).ToString("dd/MM/yyyy"), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString());
            }
            if (dr.HasRows)
            {
                dataGridView1.FirstDisplayedScrollingRowIndex = dataGridView1.RowCount - 1;
            };
            cn.Close();

        }

        public void updatestatus()
        {
            cn.Open();
            cm = new SqlCommand("Select id,chequedate from tblBank",cn);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cm);
            da.Fill(dt);
            cn.Close();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DateTime dileverydate = DateTime.Now;
                var todaysDate = DateTime.Parse(dt.Rows[i]["chequedate"].ToString());
                int result = DateTime.Compare(dileverydate, todaysDate);
                if (result == 1)
                {
                    cn.Open();
                    cm = new SqlCommand("Update tblBank set status=@status where id = '"+ dt.Rows[i]["id"].ToString() + "' ", cn);
                    cm.Parameters.AddWithValue("@status", "Pass");
                    cm.ExecuteNonQuery();
                    cn.Close();
                }
                else
                {
                    cn.Open();
                    cm = new SqlCommand("Update tblBank set status=@status where id = '" + dt.Rows[i]["id"].ToString() + "' ", cn);
                    cm.Parameters.AddWithValue("@status", "Pending");
                    cm.ExecuteNonQuery();
                    cn.Close();
                }
            }
        }
        public void clear()
        {

            getRVno();
            chequeno.Clear();
            chequedate.Value = DateTime.Now;
            date1.Value = DateTime.Now;
            btnSave.Enabled = true;
            cname.Text = " ";
            cname1.Text = " ";
            despc.Text = " ";
            amount.Clear();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (colName == "DELETE")
            {
                if (MessageBox.Show("Remove this Row?", "Remove?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    cm = new SqlCommand("delete from tblBank where id = '" + dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString() + "'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("delete from tblRecipt where vno = '" + dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString() + "' and vtype = 'BK' ", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                  

                    cn.Open();
                    cm = new SqlCommand("delete from tblPayment where vno = '" + dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString() + "' and vtype = 'BK'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("select id,amount from tblRecipt where amount = '" + dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString() + "' and cname= '" + dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString() + "' and warning = 'CHECKED'  ", cn);
                    SqlDataAdapter da = new SqlDataAdapter(cm);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cn.Close();
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0][0] != DBNull.Value)
                        {
                            cn.Open();
                            cm = new SqlCommand("Update tblRecipt set warning = null where id = '" + dt.Rows[0][0] + "' ", cn);
                            cm.ExecuteNonQuery();
                            cn.Close();
                        }
                    }

                    cn.Open();
                    cm = new SqlCommand("select id,amount from tblPayment where amount = '" + dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString() + "' and cname= '" + dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString() + "' and warning = 'CHECKED'  ", cn);
                    SqlDataAdapter da1 = new SqlDataAdapter(cm);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    cn.Close();
                    if (dt1.Rows.Count > 0)
                    {
                        if (dt1.Rows[0][0] != DBNull.Value)
                        {
                            cn.Open();
                            cm = new SqlCommand("Update tblPayment set warning = null where id = '" + dt1.Rows[0][0] + "' ", cn);
                            cm.ExecuteNonQuery();
                            cn.Close();
                        }
                    }


                    MessageBox.Show("Records has been Successfully Removed.", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadRecord();
                    clear();

                    updatestatus();
                }

            }
            else
            {
                id.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                rvno.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                 
                string date = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                CultureInfo culture = new CultureInfo("pt-PT");
                date1.Value = DateTime.ParseExact(date, "dd/MM/yyyy",
                                        culture, System.Globalization.DateTimeStyles.None);

                chequeno.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                

                string date11 = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                CultureInfo culture1 = new CultureInfo("pt-PT");
                chequedate.Value = DateTime.ParseExact(date11, "dd/MM/yyyy",
                                        culture, System.Globalization.DateTimeStyles.None);

                cname.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                cname1.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
                despc.Text = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
                amount.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
                chequeno.Focus();
                btnSave.Enabled = false;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (cname.Text != string.Empty && cname1.Text != string.Empty && chequeno.Text != string.Empty && amount.Text != string.Empty)
            {
                if (MessageBox.Show("Are you sure you want to update?", "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    cn.Open();
                    cm = new SqlCommand("Update tblBank set vno=@vno , chequeno=@chequeno,date=@date,chequedate=@chequedate,cname=@cname,cname1=@cname1,despr=@despr,amount=@amount,status=@status where id = '"+id.Text+"'", cn);
                    cm.Parameters.AddWithValue("@vno", rvno.Text);
                    cm.Parameters.AddWithValue("@chequeno", chequeno.Text);
                    cm.Parameters.AddWithValue("@date", date1.Value);
                    cm.Parameters.AddWithValue("@chequedate", chequedate.Value);
                    cm.Parameters.AddWithValue("@cname", cnamelist.Text);
                    cm.Parameters.AddWithValue("@cname1", cnamelist1.Text);
                    cm.Parameters.AddWithValue("@despr", despc.Text);
                    cm.Parameters.AddWithValue("@amount", amount.Text);
                    cm.Parameters.AddWithValue("@status", "Pending");
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("UPDATE tblRecipt Set Date = @Date, vno = @vno, cname = @cname, despr = @despr, amount = @amount, vtype = @vtype,chequedate=@chequedate,updatedate=@updatedate,warning=@warning where vno like @vno and vtype = @vtype ", cn);
                    cm.Parameters.AddWithValue("@date", date1.Value);
                    cm.Parameters.AddWithValue("@vno", rvno.Text);
                    cm.Parameters.AddWithValue("@cname", cnamelist.Text);
                    cm.Parameters.AddWithValue("@despr", despc.Text +" chequeno : " + chequeno.Text);
                    cm.Parameters.AddWithValue("@amount", amount.Text);
                    cm.Parameters.AddWithValue("@vtype", "BK");
                    cm.Parameters.AddWithValue("@chequedate", chequedate.Value);
                    cm.Parameters.AddWithValue("@updatedate", DateTime.Now);
                    cm.Parameters.AddWithValue("@warning", "RED");
                    cm.ExecuteNonQuery();
                    cn.Close();


                    cn.Open();
                    cm = new SqlCommand("UPDATE tblPayment Set Date = @Date, vno = @vno, cname = @cname, despr = @despr, amount = @amount, vtype = @vtype,chequedate=@chequedate,updatedate=@updatedate,warning=@warning where vno like @vno and vtype = @vtype ", cn);
                    cm.Parameters.AddWithValue("@date", date1.Value);
                    cm.Parameters.AddWithValue("@vno", rvno.Text);
                    cm.Parameters.AddWithValue("@cname", cnamelist1.Text);
                    cm.Parameters.AddWithValue("@despr", despc.Text + " chequeno : " + chequeno.Text);
                    cm.Parameters.AddWithValue("@amount", amount.Text);
                    cm.Parameters.AddWithValue("@vtype", "BK");
                    cm.Parameters.AddWithValue("@chequedate", chequedate.Value);
                    cm.Parameters.AddWithValue("@updatedate", DateTime.Now);
                    cm.Parameters.AddWithValue("@warning", "RED");
                    cm.ExecuteNonQuery();
                    cn.Close();


                    loadRecord();
                    clear();

                    updatestatus();
                    getRVno();
                    chequeno.Focus();

                }
            }
            else
            {
                MessageBox.Show("PLEASE FILL ALL BLANKS");
            }

        }

        private void chequeno_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                date1.Focus();
            }
        }

        private void date1_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                chequedate.Focus();
            }
        }

        private void chequedate_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
               cname.Focus();
            }
        }

        private void cname_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
               cname1.Focus();
            }
        }

        private void cname1_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                despc.Focus();
            }
        }

        private void despc_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
               amount.Focus();
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            loadRecord();
        }

        private void amount_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                btnSave.Focus();
            }
        }
    }
}
