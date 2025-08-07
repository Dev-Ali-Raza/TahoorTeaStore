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
    public partial class frmWarehouse : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
        string warehousename;
        public frmWarehouse()
        {
            InitializeComponent();

            cn = new SqlConnection(dbcon.MyConnection());
        }

        private void frmWarehouse_Load(object sender, EventArgs e)
        {

            LoadRecordsWarehouse();
            LoadRecords();
            getWarehousename1();
            getWarehousename2();
            getproductname();
            date1.Focus();

        }

        private void getproductname()
        {
            cn.Open();
            cm = new SqlCommand("SELECT pname from tblProduct order by pname asc ", cn);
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
        private void getWarehousename1()
        {
            cn.Open();
            cm = new SqlCommand("SELECT wname from tblWarehouse order by wname asc", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            wname1.ValueMember = "wname";
            wname1.DisplayMember = "wname";
            cn.Close();

            wname1.DataSource = ds.Tables[0];
            wname1.Enabled = true;
            this.wname1.SelectedIndex = -1;
            cn.Open();
            cm.ExecuteNonQuery();
            cn.Close();
        }

        private void getWarehousename2()
        {
            cn.Open();
            cm = new SqlCommand("SELECT wname from tblWarehouse order by wname asc", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            wname2.ValueMember = "wname";
            wname2.DisplayMember = "wname";
            cn.Close();

            wname2.DataSource = ds.Tables[0];
            wname2.Enabled = true;
            this.wname2.SelectedIndex = -1;
            cn.Open();
            cm.ExecuteNonQuery();
            cn.Close();
        }

        public void AvgPrice()
        {
            try
            {


                cn.Open();
                cm = new SqlCommand("Select SUM(Total),Sum(kg)  from tblPurchase where pname = '" + pname.Text + "' and wname = '" + wname1.Text + "'  ", cn);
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

                price.Text = p.ToString();



            }

            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }


        public void Stocking()
        {
            try
            {


                cn.Open();
                cm = new SqlCommand("Select sum(kg) from tblSale where pname = '" + pname.Text + "' and wname= '" + wname1.Text + "' ", cn);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cn.Close();

                cn.Open();
                cm = new SqlCommand("Select sum(kg) from tblPurchase where pname = '" + pname.Text + "' and wname= '" + wname1.Text + "'  ", cn);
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
                cm = new SqlCommand("Select wtype from tblProduct where pname = '" + pname.Text + "' ", cn);
                SqlDataAdapter sa = new SqlDataAdapter(cm);
                DataTable dt5 = new DataTable();
                sa.Fill(dt5);
                cn.Close();
                if (dt5.Rows.Count > 0)
                {
                    if (dt5.Rows[0][0].ToString() == "25KG")
                    {

                        avaqty.Text = (double.Parse(t.ToString()) / 25).ToString();
                    }
                    else if (dt5.Rows[0][0].ToString() == "50KG")
                    {


                        avaqty.Text = (double.Parse(t.ToString()) / 50).ToString();
                    }
                    else
                    {

                        avaqty.Text = t.ToString();
                    }

                }
                avakg.Text = t.ToString();



            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (wname.Text != string.Empty)
                {
                    if (MessageBox.Show("Are you sure you want to add this Warehouse?", "Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        cn.Open();
                        cm = new SqlCommand("select wname from tblWarehouse where wname = '" + wname.Text + "'", cn);
                        DataTable dt = new DataTable();
                        SqlDataAdapter da = new SqlDataAdapter(cm);
                        da.Fill(dt);
                        cn.Close();
                        if (dt.Rows.Count == 0)
                        {
                            cn.Open();
                            cm = new SqlCommand("INSERT INTO tblWarehouse(wname) VALUES (@wname)", cn);
                            cm.Parameters.AddWithValue("@wname", wname.Text);
                            cm.ExecuteNonQuery();
                            cn.Close();
                            MessageBox.Show("Warehouse has been Successfully Saved. ");
                            wname.Clear();
                            LoadRecords();
                        }
                        else
                        {
                            MessageBox.Show("This Name is Already Registered.");
                        }

                    }
                }
                else
                {
                    MessageBox.Show("PLEASE FILL ALL BLANKS");
                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        public void LoadRecords()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select * from tblWarehouse where wname like '%" + txtSearch.Text + "%' order by wname ASC", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                dataGridView1.Rows.Add(i, dr[0].ToString(), dr[1].ToString());
            }
            cn.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            id.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            wname.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            warehousename = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure you want to Update?", "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {


                    cn.Open();
                    cm = new SqlCommand("UPDATE tblWarehouse SET wname=@wname where id = '" + id.Text + "'", cn);
                    cm.Parameters.AddWithValue("@wname", wname.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();


                    cn.Open();
                    cm = new SqlCommand("UPDATE tblSale SET wname=@wname where wname like '" + warehousename + "'", cn);
                    cm.Parameters.AddWithValue("@wname", wname.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();


                    cn.Open();
                    cm = new SqlCommand("UPDATE tblPurchase SET wname=@wname where wname like '" + warehousename + "'", cn);
                    cm.Parameters.AddWithValue("@wname", wname.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();


                    MessageBox.Show("Warehouse has been Successfully Update. ");
                    wname.Clear();
                    id.Clear();
                    LoadRecords();

                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            wname.Clear();
            id.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadRecords();
        }

        private void wname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSave.Focus();
            }
        }

        private void qty_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!Char.IsDigit(ch) && ch != 8 && ch != 46)
            {
                e.Handled = true;
            }
        }

        public void LoadRecordsWarehouse()
        {
            try
            {
                ledger.Rows.Clear();
                
                int i = 0;
                double total = 0;
                int item = 0;
                cn.Open();
                cm = new SqlCommand("select * from tblWarehouseDetail where Date like convert(date, '" + date1.Text + "', 105)  order by id", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    ledger.Rows.Add(dr["id"].ToString(),i,DateTime.Parse(dr["Date"].ToString()).ToString("dd/MM/yyyy"), dr["wname1"].ToString(), dr["wname2"].ToString(), dr["pname"].ToString(), dr["qty"].ToString(), dr["kg"].ToString());
                }
                if (dr.HasRows)
                {
                    ledger.FirstDisplayedScrollingRowIndex = ledger.RowCount - 1;
                };
                dr.Close();
                cn.Close();

                cn.Open();
                cm = new SqlCommand("select Sum(qty) as qty from tblWarehouseDetail where Date like convert(date, '" + date1.Text + "', 105)  group by Date", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    textBox1.Text = dr[0].ToString();
                }
                dr.Close();
                cn.Close();

            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }
        private void transfer_Click(object sender, EventArgs e)
        {
            try
            {
                if (wname1.Text != string.Empty && wname2.Text != string.Empty&& pname.Text != string.Empty && qty.Text != string.Empty)
                {
                    if (MessageBox.Show("Are you sure you want to TRANSFER?", "TRANSFER", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        Stocking();
                        AvgPrice();

                        double qty1 = double.Parse(qty.Text);

                        double kg1 = double.Parse(KG.Text);
                        double avaqty1 = double.Parse(avakg.Text);
                        double price1 = double.Parse(price.Text);
                        double total = qty1*price1;

                        cn.Open();
                        cm = new SqlCommand("Select pcode from tblProduct where pname = '" + pname.Text + "' ", cn);
                        SqlDataAdapter da = new SqlDataAdapter(cm);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cn.Close();

                        if (avaqty1 >= qty1)
                        {
                            cn.Open();
                            cm = new SqlCommand("insert into tblPurchase(Date,Billno,cname,pcode,pname,price,qty,kg,mode,Total,wname)values(@Date,@Billno,@cname,@pcode,@pname,@price,@qty,@kg,@mode,@Total,@wname)", cn);
                            cm.Parameters.AddWithValue("@Date", date1.Value);
                            cm.Parameters.AddWithValue("@Billno", "-1");
                            cm.Parameters.AddWithValue("@cname", "TRANSFER QUNATITY");
                            cm.Parameters.AddWithValue("@pcode", dt.Rows[0][0].ToString());
                            cm.Parameters.AddWithValue("@pname", pname.Text);
                            cm.Parameters.AddWithValue("@price", price1.ToString("#00.00"));
                            cm.Parameters.AddWithValue("@qty", qty1);
                            cm.Parameters.AddWithValue("@kg", kg1);
                            cm.Parameters.AddWithValue("@Total", total.ToString("#00.00"));
                            cm.Parameters.AddWithValue("@mode", "TRANSFER");
                            cm.Parameters.AddWithValue("@wname", wname2.Text);
                            cm.ExecuteNonQuery();
                            cn.Close();

                            cn.Open();
                            cm = new SqlCommand("insert into tblWarehouseDetail(Date,wname1,wname2,pname,qty,kg,price)values(@Date,@wname1,@wname2,@pname,@qty,@kg,@price)", cn);
                            cm.Parameters.AddWithValue("@Date", date1.Value);
                            cm.Parameters.AddWithValue("@wname1", wname1.Text);
                            cm.Parameters.AddWithValue("@wname2", wname2.Text);
                            cm.Parameters.AddWithValue("@pname", pname.Text);
                            cm.Parameters.AddWithValue("@qty", qty1);
                            cm.Parameters.AddWithValue("@kg", KG.Text);
                            cm.Parameters.AddWithValue("@price", price.Text);
                            cm.ExecuteNonQuery();
                            cn.Close();

                            cn.Open();
                            cm = new SqlCommand("insert into tblSale(Date,Billno,cname,pcode,pname,price,qty,kg,mode,Total,wname)values(@Date,@Billno,@cname,@pcode,@pname,@price,@qty,@kg,@mode,@Total,@wname)", cn);
                            cm.Parameters.AddWithValue("@Date", date1.Value);
                            cm.Parameters.AddWithValue("@Billno", "-1");
                            cm.Parameters.AddWithValue("@cname", "TRANSFER QUNATITY");
                            cm.Parameters.AddWithValue("@pcode", dt.Rows[0][0].ToString());
                            cm.Parameters.AddWithValue("@pname", pname.Text);
                            cm.Parameters.AddWithValue("@price", price1.ToString("#00.00"));
                            cm.Parameters.AddWithValue("@qty", qty1);
                            cm.Parameters.AddWithValue("@kg", kg1);
                            cm.Parameters.AddWithValue("@Total", total.ToString("#00.00"));
                            cm.Parameters.AddWithValue("@mode", "TRANSFER");
                            cm.Parameters.AddWithValue("@wname", wname1.Text);
                            cm.ExecuteNonQuery();
                            cn.Close();
                            
                            MessageBox.Show("SUCCESSFULLY TRANSFER");
                            clear();
                            LoadRecordsWarehouse();
                        }
                        else
                        {
                            MessageBox.Show("AVALAIBLE QUANTITY IS LESS.");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("PLEASE FILL ALL BLANKS");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void clear()
        {
            
            pname.SelectedIndex = -1;
            qty.Clear();
            KG.Clear();
            avakg.Text = "0";
            avaqty.Text = "0";
            price.Text = "0";
            pname.Focus();
        }
        private void wname1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Stocking();
            AvgPrice();
        }

        private void pname_SelectedIndexChanged(object sender, EventArgs e)
        {
            Stocking();
            AvgPrice();
        }

        private void wname1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                wname2.Focus();
            }
            else if (e.KeyCode == Keys.Up)
            {
                date1.Focus();
            }
        }

        private void wname2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                pname.Focus();
            }
            else if (e.KeyCode == Keys.Up)
            {
                wname1.Focus();
            }
        }

        private void pname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                qty.Focus();
            }
            else if (e.KeyCode == Keys.Up)
            {
                wname2.Focus();
            }
        }

        private void qty_KeyDown(object sender, KeyEventArgs e)
        {
             if (e.KeyCode == Keys.Enter)
            {
                cn.Open();
                cm = new SqlCommand("Select wtype from tblProduct where pname = '" + pname.Text + "' ", cn);
                SqlDataAdapter sa = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                sa.Fill(dt);
                cn.Close();
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0][0].ToString() == "25KG")
                    {
                        KG.Text = (double.Parse(qty.Text) * 25).ToString();
                    }
                    else if (dt.Rows[0][0].ToString() == "50KG")
                    {

                        KG.Text = (double.Parse(qty.Text) * 50).ToString();
                    }
                    else
                    {
                        KG.Text = qty.Text;
                    }
                }
                else
                {
                    MessageBox.Show("PLEASE SELECT PRODUCT NAME ");
                }
                KG.Focus();
            }
            else if (e.KeyCode == Keys.Up)
            {
                pname.Focus();
            }
        }

        private void date1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
               wname1.Focus();
            }
        }

        private void KG_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
               transfer.Focus();
            }
            else if (e.KeyCode == Keys.Up)
            {
                qty.Focus();
            }
        }

        private void date1_ValueChanged(object sender, EventArgs e)
        {

            LoadRecordsWarehouse();
        }

        private void ledger_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = this.ledger.Columns[e.ColumnIndex].Name;
            if (colName == "DELETE")
            {
                if (MessageBox.Show("Remove this Row?", "Remove?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    cm = new SqlCommand("delete from tblPurchase where mode = 'TRANSFER' and pname='" + this.ledger.Rows[e.RowIndex].Cells[5].Value.ToString() + "' and qty = '" + this.ledger.Rows[e.RowIndex].Cells[6].Value.ToString() + "' and kg = '" + this.ledger.Rows[e.RowIndex].Cells[7].Value.ToString() + "' and wname = '" + this.ledger.Rows[e.RowIndex].Cells[4].Value.ToString() + "' ", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("delete from tblSale where mode = 'TRANSFER' and pname='" + this.ledger.Rows[e.RowIndex].Cells[5].Value.ToString() + "' and qty = '" + this.ledger.Rows[e.RowIndex].Cells[6].Value.ToString() + "' and kg = '" + this.ledger.Rows[e.RowIndex].Cells[7].Value.ToString() + "' and wname = '" + this.ledger.Rows[e.RowIndex].Cells[3].Value.ToString() + "' ", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("delete from tblWarehouseDetail where id like '" + this.ledger.Rows[e.RowIndex].Cells[0].Value.ToString() + "' ", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    LoadRecordsWarehouse();
                    clear();
                }
            }
        }

        private void print_Click(object sender, EventArgs e)
        {
            frmReports fr = new frmReports();
            frmReportViewer bp = new frmReportViewer(fr);
            bp.loadWarehouseDetails(date1.Text);
            bp.ShowDialog();
        }

        private void frmWarehouse_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void frmWarehouse_KeyPress(object sender, KeyPressEventArgs e)
        {
           
        }

        private void frmWarehouse_KeyUp(object sender, KeyEventArgs e)
        {
            
        }
    }
}

