using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OilShop
{
    public partial class frmPos : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;
        Form1 f1;
        private PictureBox pic;
        private Label price;
        private Label productname;
        private Button button;
        public frmPos(Form1 ff)
        {
            InitializeComponent();

            cn = new SqlConnection(dbcon.MyConnection());
            f1 = ff;





        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void frmPos_Load(object sender, EventArgs e)
        {
            checkBox1.Enabled = false;
            checkBox2.Enabled = false;
            txtcash.Enabled = false;
            getdata();
            getproductname();
            getcustomer();
            getbillnosale();
            txtproductname.Focus();
            txtchange.Hide();
            label6.Hide();
            InActiveOldPurchase();

        }
        private void getproductname()
        {
            cn.Open();
            cm = new SqlCommand("SELECT pname from tblProduct order by pname asc", cn);
            dr = cm.ExecuteReader();
            AutoCompleteStringCollection MyCollection = new AutoCompleteStringCollection();
            while (dr.Read())
            {
                MyCollection.Add(dr.GetString(0));
            }
            txtproductname.AutoCompleteCustomSource = MyCollection;
            cn.Close();
        }
        public void getcustomer()
        {
            cn.Open();
            cm = new SqlCommand("select cname from tblCustomer order by cname", cn);
            SqlDataAdapter da = new SqlDataAdapter(cm);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cname.ValueMember = "cname";
            cname.DisplayMember = "cname";
            cname.DataSource = ds.Tables[0];
            cname.Enabled = true;
            cname.Text = "Cash Counter Sale";
            cm.ExecuteNonQuery();
            cn.Close();
        }
        public void getbillnosale()
        {
            try
            {

                cn.Open();
                cm = new SqlCommand("Select top 1  Billno  from tblSale order by Billno desc  ", cn);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cn.Close();
                if (dt.Rows.Count < 1)
                {
                    txtInvoiceNo.Text = "1";


                }
                else
                {

                    txtInvoiceNo.Text = (int.Parse(dt.Rows[0]["Billno"].ToString()) + 1).ToString();


                }


            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }

        }


        private void getdata()
        {
            cn.Open();
            cm = new SqlCommand("select pname,pcode from tblProduct order by pname", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                pic = new PictureBox();
                pic.Width = 150;
                pic.Height = 150;
                pic.BackgroundImageLayout = ImageLayout.Stretch;
                pic.BorderStyle = BorderStyle.FixedSingle;
                pic.Tag = dr["pcode"].ToString();

                //  price = new Label();
                //  price.Text = dr["sellprice"].ToString();
                //  price.Width = 50;
                //  price.BackColor = Color.FromArgb(255, 121, 121);
                //  price.TextAlign = ContentAlignment.MiddleCenter;


                productname = new Label();
                productname.Text = dr["pname"].ToString();
                productname.BackColor = Color.FromArgb(46, 134, 222);
                productname.ForeColor = Color.White;
                productname.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                productname.Width = 600;
                productname.Height = 40;
                productname.Dock = DockStyle.Bottom;
                productname.TextAlign = ContentAlignment.MiddleCenter;

                // MemoryStream ms = new MemoryStream(array);
                // Bitmap bitmap = new Bitmap(ms);
                // pic.BackgroundImage = bitmap;

                pic.Controls.Add(productname);
                pic.Controls.Add(price);
                flowLayoutPanel1.Controls.Add(pic);

                pic.Cursor = Cursors.Hand;
                pic.Click += new EventHandler(onclick);

            }
            dr.Close();
            cn.Close();
        }

        public void onclick(object sender, EventArgs e)
        {
            String tag = ((PictureBox)sender).Tag.ToString();
            cn.Open();
            cm = new SqlCommand("SELECT pcode,pname,ptype,wtype from tblProduct where pcode like '" + tag + "'", cn);
            dr = cm.ExecuteReader();
            dr.Read();
            if (dr.HasRows)
            {

                string code = dr["pcode"].ToString();
                string name = dr["pname"].ToString();
                string type = dr["ptype"].ToString();
                string wtype = dr["wtype"].ToString();
                double kg = 0;
                dr.Close();
                cn.Close();

                frmqty fq = new frmqty();
                    fq.ShowDialog();


                    frmprice fp = new frmprice();
                    fp.ShowDialog();
                    
                if(fq.quantity == 0 || fp.price1 == 0)
                {
                    return;
                }

                    if (fq.quantity.ToString() != string.Empty)
                    {

                        if (wtype == "25KG")
                        {
                            kg = fq.quantity * 25;
                        }
                        else if (wtype == "50KG")
                        {

                            kg = fq.quantity * 50;
                        }
                        else
                        {
                            kg = fq.quantity;
                        }
                    }

                    double Totall = fp.price1 * kg;
                    cn.Open();
                    cm = new SqlCommand("insert into tblSale(Date,Billno,cname,pcode,pname,price,qty,kg,type,mode,Total,pdes)values(@Date,@Billno,@cname,@pcode,@pname,@price,@qty,@kg,@type,@mode,@Total,@pdes)", cn);
                    cm.Parameters.AddWithValue("@Date", txtdate.Value);
                    cm.Parameters.AddWithValue("@Billno", txtInvoiceNo.Text);
                    cm.Parameters.AddWithValue("@cname", cname.Text);
                    cm.Parameters.AddWithValue("@pcode", code);
                    cm.Parameters.AddWithValue("@pname", name);
                    cm.Parameters.AddWithValue("@price", fp.price1);
                    cm.Parameters.AddWithValue("@qty", fq.quantity);
                    cm.Parameters.AddWithValue("@kg", kg);
                    cm.Parameters.AddWithValue("@type", "0");
                    cm.Parameters.AddWithValue("@mode", "Credit");
                    cm.Parameters.AddWithValue("@Total", Totall);
                    cm.Parameters.AddWithValue("@pdes", type);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Delete from tblPayment where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Delete from tblRecipt where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    LoadRecordsSale();

                    cn.Open();
                    cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr) values (@Date,@vno,@cname,@amount,@vtype,@despr)", cn);
                    cm.Parameters.AddWithValue("@Date", txtdate.Value);
                    cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                    cm.Parameters.AddWithValue("@cname", cname.Text);
                    cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text));
                    cm.Parameters.AddWithValue("@vtype", "SIV");
                    cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    if (cname.Text != "Cash Counter Sale")
                    {
                        cn.Open();
                        cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr) values (@Date,@vno,@cname,@amount,@vtype,@despr)", cn);
                        cm.Parameters.AddWithValue("@Date", txtdate.Value);
                        cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                        cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                        cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text));
                        cm.Parameters.AddWithValue("@vtype", "SIV");
                        cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                        cm.ExecuteNonQuery();
                        cn.Close();
                    }

                    cn.Open();
                    cm = new SqlCommand("insert into tblRecipt(Date,vno,cname,amount,vtype) values (@Date,@vno,@cname,@amount,@vtype)", cn);
                    cm.Parameters.AddWithValue("@Date", txtdate.Value);
                    cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                    cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                    cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text));
                    cm.Parameters.AddWithValue("@vtype", "SIV");
                    cm.ExecuteNonQuery();
                    cn.Close();



                    txtproductname.Clear();
                    txtproductname.Focus();
                   
            }
            else
            {
                dr.Close();
                cn.Close();
            }



        }

        private void txtproductname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (txtproductname.Text == string.Empty)
                    {
                        btnprint.Focus();
                    }
                    else
                    {
                        cn.Open();
                        cm = new SqlCommand("SELECT pcode,pname,ptype from tblProduct where pname like '" + txtproductname.Text + "'", cn);
                        dr = cm.ExecuteReader();
                        dr.Read();
                        if (dr.HasRows)
                        {
                            // txtcash.Text = "0";

                            frmqty fq = new frmqty();
                            fq.ShowDialog();


                            frmprice fp = new frmprice();
                            fp.ShowDialog();
                            string code = dr["pcode"].ToString();
                            string name = dr["pname"].ToString();
                            string type = dr["ptype"].ToString();
                            dr.Close();
                            cn.Close();
                            double Totall = fp.price1 * fq.quantity;
                            cn.Open();
                            cm = new SqlCommand("insert into tblSale(Date,Billno,cname,pcode,pname,price,qty,type,mode,Total,pdes)values(@Date,@Billno,@cname,@pcode,@pname,@price,@qty,@type,@mode,@Total,@pdes)", cn);
                            cm.Parameters.AddWithValue("@Date", txtdate.Value);
                            cm.Parameters.AddWithValue("@Billno", txtInvoiceNo.Text);
                            cm.Parameters.AddWithValue("@cname", cname.Text);
                            cm.Parameters.AddWithValue("@pcode", code);
                            cm.Parameters.AddWithValue("@pname", name);
                            cm.Parameters.AddWithValue("@price", fp.price1);
                            cm.Parameters.AddWithValue("@qty", fq.quantity);
                            cm.Parameters.AddWithValue("@type", "0");
                            cm.Parameters.AddWithValue("@mode", "Credit");
                            cm.Parameters.AddWithValue("@Total", Totall);
                            cm.Parameters.AddWithValue("@pdes", type);
                            cm.ExecuteNonQuery();
                            cn.Close();

                            cn.Open();
                            cm = new SqlCommand("Delete from tblPayment where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                            cm.ExecuteNonQuery();
                            cn.Close();

                            cn.Open();
                            cm = new SqlCommand("Delete from tblRecipt where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                            cm.ExecuteNonQuery();
                            cn.Close();

                            LoadRecordsSale();

                            cn.Open();
                            cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr) values (@Date,@vno,@cname,@amount,@vtype,@despr)", cn);
                            cm.Parameters.AddWithValue("@Date", txtdate.Value);
                            cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                            cm.Parameters.AddWithValue("@cname", cname.Text);
                            cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text));
                            cm.Parameters.AddWithValue("@vtype", "SIV");
                            cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                            cm.ExecuteNonQuery();
                            cn.Close();

                            if (cname.Text != "Cash Counter Sale")
                            {
                                cn.Open();
                                cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr) values (@Date,@vno,@cname,@amount,@vtype,@despr)", cn);
                                cm.Parameters.AddWithValue("@Date", txtdate.Value);
                                cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                                cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                                cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text));
                                cm.Parameters.AddWithValue("@vtype", "SIV");
                                cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                                cm.ExecuteNonQuery();
                                cn.Close();
                            }

                            cn.Open();
                            cm = new SqlCommand("insert into tblRecipt(Date,vno,cname,amount,vtype) values (@Date,@vno,@cname,@amount,@vtype)", cn);
                            cm.Parameters.AddWithValue("@Date", txtdate.Value);
                            cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                            cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                            cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text));
                            cm.Parameters.AddWithValue("@vtype", "SIV");
                            cm.ExecuteNonQuery();
                            cn.Close();


                            cn.Open();
                            cm = new SqlCommand("Update tblProduct set qty=qty -" + fq.quantity + "   where pcode = '" + code + "'", cn);
                            cm.ExecuteNonQuery();
                            cn.Close();






                            txtproductname.Clear();
                            txtproductname.Focus();


                        }
                        else
                        {
                            dr.Close();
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
        }
        public void LoadRecordsSale()
        {
            try
            {


                dataGridView1.Rows.Clear();
                int i = 0;
                double total = 0;
                int item = 0;
                cn.Open();
                cm = new SqlCommand("select c.Date,c.cname,c.despr,c.pdes,c.type,c.id,c.pcode,p.pname,c.price,c.qty,c.kg,c.total from tblSale  as c inner join tblProduct as p on c.pcode = p.pcode where Billno like '" + txtInvoiceNo.Text + "' order by c.id", cn);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    dataGridView1.Rows.Add(dr["id"].ToString(), dr["pcode"].ToString(), dr["pname"].ToString(), dr["price"].ToString(), dr["qty"].ToString(),dr["kg"].ToString(), dr["total"].ToString());
                    total += double.Parse(dr["total"].ToString());
                    //string day = DateTime.Parse(dr["Date"].ToString()).ToString("dd");
                    //string month = DateTime.Parse(dr["Date"].ToString()).ToString("MM");
                    //string year = DateTime.Parse(dr["Date"].ToString()).ToString("yyyy");
                    //string hours = DateTime.Parse(dr["Date"].ToString()).ToString("HH");
                    //string minutes = DateTime.Parse(dr["Date"].ToString()).ToString("mm");
                    //string second = DateTime.Parse(dr["Date"].ToString()).ToString("ss");

                    //DateTime date = new DateTime(int.Parse(year), int.Parse(month), int.Parse(day), int.Parse(hours), int.Parse(minutes), int.Parse(second));
                    txtdate.Value = Convert.ToDateTime(dr["Date"]);
                    cname.Text = dr["cname"].ToString();
                    //cname.Enabled = false;

                }
                txtiteam.Text = i.ToString();
                if (dr.HasRows == false)
                {
                    //cname.Enabled = true;
                    cname.Text = "Cash Counter Sale";


                }
                txttotal.Text = double.Parse(total.ToString()).ToString("#,#0.00");
                if (dr.HasRows)
                {
                    dataGridView1.FirstDisplayedScrollingRowIndex = dataGridView1.RowCount - 1;
                };
                //double total1 = double.Parse(txttotal.Text);
                // double cash = 0;
                // if (txtcash.Text != " ")
                // {
                //    cash = double.Parse(txtcash.Text);
                // }

                // double subtract = cash - total1;
                // txtchange.Text = subtract.ToString("#,##0.00");
                dr.Close();
                cn.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                cn.Close();
            }
        }

        private void txtInvoiceNo_TextChanged(object sender, EventArgs e)
        {
            LoadRecordsSale();
            labourCharges.Clear();
            discount.Text = "0";
            txtcash.Clear();
            txtcash.Enabled = false;
            checkBox1.Enabled = false;
            checkBox2.Enabled = false;
            txtchange.Hide();
            label6.Hide();
            checkBox1.Checked = false;
            checkBox2.Checked = false;


            if (cname.Text != "Cash Counter Sale")
            {
                txtcash.Enabled = true;
                checkBox1.Enabled = true;
                checkBox2.Enabled = true;
                txtchange.Show();
                label6.Show();

                checkBox1.Checked = true;
                checkBox2.Checked = true;
            }
            if (txtInvoiceNo.Text != string.Empty)
            {
                cn.Open();
                cm = new SqlCommand("select amount,discount from tblRecipt where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cm);
                da.Fill(dt);
                cn.Close();

                cn.Open();
                cm = new SqlCommand("select amount,discount from tblPayment where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                DataTable dt1 = new DataTable();
                SqlDataAdapter da1 = new SqlDataAdapter(cm);
                da1.Fill(dt1);
                cn.Close();

                double sum;
                if (dt.Rows.Count > 0 && dt1.Rows.Count > 0)
                {
                    //labourCharges.Text = (double.Parse(dt.Rows[0][0].ToString()) - double.Parse(txttotal.Text)).ToString();
                    discount.Text = double.Parse(dt.Rows[0][1].ToString()).ToString();
                    sum = double.Parse(dt.Rows[0][0].ToString()) - double.Parse(dt1.Rows[0][0].ToString());
                    txtcash.Text = sum.ToString();
                    txtchange.Text = (double.Parse(txttotal.Text) - double.Parse(txtcash.Text) - double.Parse(discount.Text)).ToString();
                    label5.Text = (double.Parse(txttotal.Text) - double.Parse(discount.Text)).ToString();

                }

            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {

                string colName = this.dataGridView1.Columns[e.ColumnIndex].Name;
                if (colName == "Delete")
                {
                    if (MessageBox.Show("Remove this Row?", "Remove?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                       

                        cn.Open();
                        if (this.dataGridView1.RowCount == 1)
                        {
                            cm = new SqlCommand("delete from tblPayment where vno = '" + txtInvoiceNo.Text + "' and vtype = 'SIV' ", cn);
                            cm.ExecuteNonQuery();
                            cname.Enabled = true;
                        }
                        else
                        {
                            cm = new SqlCommand("Update tblPayment set amount = amount - '" + this.dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString() + "' where vno = '" + txtInvoiceNo.Text + "' and vtype = 'SIV' ", cn);
                            cm.ExecuteNonQuery();
                        }
                        cn.Close();

                        cn.Open();
                        if (this.dataGridView1.RowCount == 1)
                        {
                            cm = new SqlCommand("delete from tblRecipt where vno = '" + txtInvoiceNo.Text + "' and vtype = 'SIV' ", cn);
                            cm.ExecuteNonQuery();

                        }
                        else
                        {
                            cm = new SqlCommand("Update tblRecipt set amount = amount - '" + this.dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString() + "' where vno = '" + txtInvoiceNo.Text + "' and vtype = 'SIV' ", cn);
                            cm.ExecuteNonQuery();
                        }
                        cn.Close();

                        cn.Open();
                        cm = new SqlCommand("delete from tblSale where id = '" + this.dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString() + "'", cn);
                        cm.ExecuteNonQuery();
                        cn.Close();

                        LoadRecordsSale();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (this.dataGridView1.RowCount > 0)
            {

                string pprice = double.Parse(this.dataGridView1.Rows[e.RowIndex].Cells["price1"].Value.ToString()).ToString();
                string price = "0";
                string qty = this.dataGridView1.Rows[e.RowIndex].Cells["qty"].Value.ToString().ToString();


                string kg = " ";
                cn.Open();
                cm = new SqlCommand("Select wtype from tblProduct where pname = '" + this.dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString() + "' ", cn);
                SqlDataAdapter sa = new SqlDataAdapter(cm);
                DataTable dt10 = new DataTable();
                sa.Fill(dt10);
                cn.Close();

                if (dt10.Rows[0][0].ToString() == "25KG")
                {
                    kg = (double.Parse(qty) * 25).ToString();
                }
                else if (dt10.Rows[0][0].ToString() == "50KG")
                {

                    kg = (double.Parse(qty) * 50).ToString();
                }
                else
                {
                    kg = double.Parse(qty).ToString();
                }




                if (pprice != "0" && kg != "0")
                {
                    price = (double.Parse(pprice) * double.Parse(kg)).ToString();
                }
                else
                {
                    price = double.Parse(this.dataGridView1.Rows[e.RowIndex].Cells["TOTAL"].Value.ToString()).ToString();
                }
                cn.Open();
                cm = new SqlCommand("Update tblSale set price=@price,qty=@qty,kg=@kg,Total=@Total where id = '" + this.dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString() + "'", cn);
                cm.Parameters.AddWithValue("@price", pprice);
                cm.Parameters.AddWithValue("@qty", double.Parse(qty));
                cm.Parameters.AddWithValue("@kg", double.Parse(kg));
                cm.Parameters.AddWithValue("@Total", price);
                cm.ExecuteNonQuery();
                cn.Close();


                LoadRecordsSale();



                cn.Open();
                cm = new SqlCommand("Update tblPayment set amount=@amount where vno = '" + txtInvoiceNo.Text + "' and vtype = 'SIV' ", cn);
                cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text).ToString());
                cm.ExecuteNonQuery();
                cn.Close();

                cn.Open();
                cm = new SqlCommand("Update tblRecipt set amount=@amount where vno = '" + txtInvoiceNo.Text + "' and vtype = 'SIV' ", cn);
                cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text).ToString());
                cm.ExecuteNonQuery();
                cn.Close();
            }

        }

        private void txtcash_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtcash_KeyDown(object sender, KeyEventArgs e)
        {

        }



        private void cname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txtproductname.Focus();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmCashBook fc = new frmCashBook(f1);
            fc.ShowDialog();
        }

        private void btnledger_Click(object sender, EventArgs e)
        {
            this.Close();
            frmLedger fcb = new frmLedger(f1);
            fcb.Hide();
            fcb.TopLevel = false;
            f1.panel2.Controls.Add(fcb);
            fcb.BringToFront();
            fcb.Show();
        }

        private void delinvoice_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to DELETE THIS INVOICE?", "DELETE BILL", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                cn.Open();
                cm = new SqlCommand("Select pcode,qty from tblsale where Billno ='" + txtInvoiceNo.Text + "'", cn);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cn.Close();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    cn.Open();
                    cm = new SqlCommand("Update tblProduct set qty=qty +" + Double.Parse(dt.Rows[i]["qty"].ToString()) + " where pcode = '" + dt.Rows[i]["pcode"].ToString() + "'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();
                }
                cn.Open();
                cm = new SqlCommand("Delete from tblSale where Billno = '" + txtInvoiceNo.Text + "' ", cn);
                cm.ExecuteNonQuery();
                cn.Close();

                cn.Open();
                cm = new SqlCommand("Delete from tblPayment where vno = '" + txtInvoiceNo.Text + "' and vtype = 'SIV' ", cn);
                cm.ExecuteNonQuery();
                cn.Close();

                cn.Open();
                cm = new SqlCommand("Delete from tblRecipt where vno = '" + txtInvoiceNo.Text + "' and vtype = 'SIV' ", cn);
                cm.ExecuteNonQuery();
                cn.Close();

                MessageBox.Show("Successfully Deleted");
                this.dataGridView1.Rows.Clear();
                txttotal.Text = "0";
                // txtcash.Text = "0";
                txtiteam.Text = "0";
                txtchange.Text = "0";
                labourCharges.Clear();
                discount.Clear();
                txtcash.Clear();
                txtcash.Enabled = false;
                checkBox1.Enabled = false;
                checkBox2.Enabled = false;
                txtchange.Hide();
                label6.Hide();

                cname.Text = "Cash Counter Sale";
                cname.Enabled = true;
                getbillnosale();
                txtproductname.Focus();


            }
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
                    cm = new SqlCommand("Select sum(kg) from tblSale where pname = '" + ds.Rows[j][0].ToString() + "' and active is null ", cn);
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

        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                if(discount.Text == string.Empty)
                {
                    discount.Text = "0";
                }
                if (txtcash.Text != string.Empty && checkBox1.Checked == true && cname.Text != "Cash Counter Sale")
                {
                    cn.Open();
                    cm = new SqlCommand("Delete from tblPayment where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Delete from tblRecipt where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    LoadRecordsSale();

                    string change = txtcash.Text == string.Empty ? "0" : txtcash.Text;
                        cn.Open();
                        cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr,discount) values (@Date,@vno,@cname,@amount,@vtype,@despr,@discount)", cn);
                        cm.Parameters.AddWithValue("@Date", txtdate.Value);
                        cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                        cm.Parameters.AddWithValue("@cname", cname.Text);
                        cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text) -double.Parse(change)-double.Parse(discount.Text));
                        cm.Parameters.AddWithValue("@vtype", "SIV");
                        if(despr.Text != string.Empty)
                        {
                            cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text + " & Bill No # " + despr.Text);
                        }
                        else
                        {

                            cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                        }
                        cm.Parameters.AddWithValue("@discount", discount.Text);
                    cm.ExecuteNonQuery();
                        cn.Close();

                    if (cname.Text != "Cash Counter Sale")
                    {
                        cn.Open();
                        cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr,discount) values (@Date,@vno,@cname,@amount,@vtype,@despr,@discount)", cn);
                        cm.Parameters.AddWithValue("@Date", txtdate.Value);
                        cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                        cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                        cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text));
                        cm.Parameters.AddWithValue("@vtype", "SIV");
                        if (despr.Text != string.Empty)
                        {
                            cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text + " & Bill No # " + despr.Text);
                        }
                        else
                        {

                            cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                        }
                        cm.Parameters.AddWithValue("@discount", discount.Text);
                        cm.ExecuteNonQuery();
                        cn.Close();
                    }

                    cn.Open();
                    cm = new SqlCommand("insert into tblRecipt(Date,vno,cname,amount,vtype,discount) values (@Date,@vno,@cname,@amount,@vtype,@discount)", cn);
                    cm.Parameters.AddWithValue("@Date", txtdate.Value);
                    cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                    cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                    cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text));
                    cm.Parameters.AddWithValue("@vtype", "SIV");
                    cm.Parameters.AddWithValue("@discount", discount.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();


                }
                else if(discount.Text != string.Empty && cname.Text != "Cash Counter Sale")
                {
                    cn.Open();
                    cm = new SqlCommand("Delete from tblPayment where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Delete from tblRecipt where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    LoadRecordsSale();

                    cn.Open();
                    cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr,discount) values (@Date,@vno,@cname,@amount,@vtype,@despr,@discount)", cn);
                    cm.Parameters.AddWithValue("@Date", txtdate.Value);
                    cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                    cm.Parameters.AddWithValue("@cname", cname.Text);
                    cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text) - double.Parse(discount.Text));
                    cm.Parameters.AddWithValue("@vtype", "SIV");
                    if (despr.Text != string.Empty)
                    {
                        cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text + " & Bill No # " + despr.Text);
                    }
                    else
                    {

                        cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                    }
                    cm.Parameters.AddWithValue("@discount", discount.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    if (cname.Text != "Cash Counter Sale")
                    {
                        cn.Open();
                        cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr,discount) values (@Date,@vno,@cname,@amount,@vtype,@despr,@discount)", cn);
                        cm.Parameters.AddWithValue("@Date", txtdate.Value);
                        cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                        cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                        cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text) - double.Parse(discount.Text));
                        cm.Parameters.AddWithValue("@vtype", "SIV");
                        if (despr.Text != string.Empty)
                        {
                            cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text + " & Bill No # " + despr.Text);
                        }
                        else
                        {

                            cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                        }
                        cm.Parameters.AddWithValue("@discount", discount.Text);
                        cm.ExecuteNonQuery();
                        cn.Close();
                    }

                    cn.Open();
                    cm = new SqlCommand("insert into tblRecipt(Date,vno,cname,amount,vtype,discount) values (@Date,@vno,@cname,@amount,@vtype,@discount)", cn);
                    cm.Parameters.AddWithValue("@Date", txtdate.Value);
                    cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                    cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                    cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text) - double.Parse(discount.Text));
                    cm.Parameters.AddWithValue("@vtype", "SIV");
                    cm.Parameters.AddWithValue("@discount", discount.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();
                }
                else if (discount.Text != string.Empty)
                {
                    cn.Open();
                    cm = new SqlCommand("Delete from tblPayment where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Delete from tblRecipt where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    LoadRecordsSale();

                    cn.Open();
                    cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr,discount) values (@Date,@vno,@cname,@amount,@vtype,@despr,@discount)", cn);
                    cm.Parameters.AddWithValue("@Date", txtdate.Value);
                    cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                    cm.Parameters.AddWithValue("@cname", cname.Text);
                    cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text) - double.Parse(discount.Text));
                    cm.Parameters.AddWithValue("@vtype", "SIV");
                    if (despr.Text != string.Empty)
                    {
                        cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text + " & Bill No # " + despr.Text);
                    }
                    else
                    {

                        cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                    }
                    cm.Parameters.AddWithValue("@discount", discount.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    if (cname.Text != "Cash Counter Sale")
                    {
                        cn.Open();
                        cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr,discount) values (@Date,@vno,@cname,@amount,@vtype,@despr,@discount)", cn);
                        cm.Parameters.AddWithValue("@Date", txtdate.Value);
                        cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                        cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                        cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text) - double.Parse(discount.Text));
                        cm.Parameters.AddWithValue("@vtype", "SIV");
                        if (despr.Text != string.Empty)
                        {
                            cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text + " & Bill No # " + despr.Text);
                        }
                        else
                        {

                            cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                        }
                        cm.Parameters.AddWithValue("@discount", discount.Text);
                        cm.ExecuteNonQuery();
                        cn.Close();
                    }

                    cn.Open();
                    cm = new SqlCommand("insert into tblRecipt(Date,vno,cname,amount,vtype,discount) values (@Date,@vno,@cname,@amount,@vtype,@discount)", cn);
                    cm.Parameters.AddWithValue("@Date", txtdate.Value);
                    cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                    cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                    cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text) - double.Parse(discount.Text));
                    cm.Parameters.AddWithValue("@vtype", "SIV");
                    cm.Parameters.AddWithValue("@discount", discount.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();
                }
                this.dataGridView1.Rows.Clear();
                txttotal.Text = "0";
                //   txtcash.Text = "0";
                txtiteam.Text = "0";
                //   txtchange.Text = "0";
                cname.Text = "Cash Counter Sale";
                cname.Enabled = true;
                getbillnosale();
                txtproductname.Focus();
                labourCharges.Clear();
                despr.Clear();
                discount.Clear();
                txtcash.Clear();
                txtcash.Enabled = false;
                checkBox1.Enabled = false;
                checkBox2.Enabled = false;
                txtchange.Hide();
                label6.Hide();
                txtdate.Value = DateTime.Now;
                InActiveOldPurchase();

            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }
        public Double loadPreviousBalance()
        {
            try
            {

                cn.Open();
                cm = new SqlCommand("Select sum(amount) from tblPayment where cname = '" + cname.Text  + "' ", cn);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cn.Close();

                cn.Open();
                cm = new SqlCommand("Select sum(amount) from tblRecipt where cname = '" + cname.Text + "' ", cn);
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
                t = d - c - double.Parse(txttotal.Text);

                return t;


            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
                return 0;
            }
        }
        private void btnprint_Click(object sender, EventArgs e)
        {
            try
            {
                if (discount.Text == string.Empty)
                {
                    discount.Text = "0";
                }
                if (txtcash.Text != string.Empty && checkBox1.Checked == true && cname.Text != "Cash Counter Sale")
                {
                    cn.Open();
                    cm = new SqlCommand("Delete from tblPayment where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Delete from tblRecipt where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    LoadRecordsSale();

                    cn.Open();
                    cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr,discount) values (@Date,@vno,@cname,@amount,@vtype,@despr,@discount)", cn);
                    cm.Parameters.AddWithValue("@Date", txtdate.Value);
                    cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                    cm.Parameters.AddWithValue("@cname", cname.Text);
                    cm.Parameters.AddWithValue("@amount", double.Parse(txtchange.Text));
                    cm.Parameters.AddWithValue("@vtype", "SIV");
                    if (despr.Text != string.Empty)
                    {
                        cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text + " & Bill No # " + despr.Text);
                    }
                    else
                    {

                        cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                    }
                    cm.Parameters.AddWithValue("@discount", discount.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    if (cname.Text != "Cash Counter Sale")
                    {
                        cn.Open();
                        cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr,discount) values (@Date,@vno,@cname,@amount,@vtype,@despr,@discount)", cn);
                        cm.Parameters.AddWithValue("@Date", txtdate.Value);
                        cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                        cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                        cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text));
                        cm.Parameters.AddWithValue("@vtype", "SIV");
                        if (despr.Text != string.Empty)
                        {
                            cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text + " & Bill No # " + despr.Text);
                        }
                        else
                        {

                            cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                        }
                        cm.Parameters.AddWithValue("@discount", discount.Text);
                        cm.ExecuteNonQuery();
                        cn.Close();
                    }

                    cn.Open();
                    cm = new SqlCommand("insert into tblRecipt(Date,vno,cname,amount,vtype,discount) values (@Date,@vno,@cname,@amount,@vtype,@discount)", cn);
                    cm.Parameters.AddWithValue("@Date", txtdate.Value);
                    cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                    cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                    cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text));
                    cm.Parameters.AddWithValue("@vtype", "SIV");
                    cm.Parameters.AddWithValue("@discount", discount.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    frmPosReport fm = new frmPosReport(this);
                    fm.loadReportwithRemaining(discount.Text);
                    fm.BringToFront();

                    fm.ShowDialog();

                }
                else if (discount.Text != string.Empty && cname.Text != "Cash Counter Sale")
                {
                    cn.Open();
                    cm = new SqlCommand("Delete from tblPayment where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Delete from tblRecipt where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    LoadRecordsSale();

                    cn.Open();
                    cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr,discount) values (@Date,@vno,@cname,@amount,@vtype,@despr,@discount)", cn);
                    cm.Parameters.AddWithValue("@Date", txtdate.Value);
                    cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                    cm.Parameters.AddWithValue("@cname", cname.Text);
                    cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text) - double.Parse(discount.Text));
                    cm.Parameters.AddWithValue("@vtype", "SIV");
                    if (despr.Text != string.Empty)
                    {
                        cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text + " & Bill No # " + despr.Text);
                    }
                    else
                    {

                        cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                    }
                    cm.Parameters.AddWithValue("@discount", discount.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    if (cname.Text != "Cash Counter Sale")
                    {
                        cn.Open();
                        cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr,discount) values (@Date,@vno,@cname,@amount,@vtype,@despr,@discount)", cn);
                        cm.Parameters.AddWithValue("@Date", txtdate.Value);
                        cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                        cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                        cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text) - double.Parse(discount.Text));
                        cm.Parameters.AddWithValue("@vtype", "SIV");
                        if (despr.Text != string.Empty)
                        {
                            cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text + " & Bill No # " + despr.Text);
                        }
                        else
                        {

                            cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                        }
                        cm.Parameters.AddWithValue("@discount", discount.Text);
                        cm.ExecuteNonQuery();
                        cn.Close();
                    }

                    cn.Open();
                    cm = new SqlCommand("insert into tblRecipt(Date,vno,cname,amount,vtype,discount) values (@Date,@vno,@cname,@amount,@vtype,@discount)", cn);
                    cm.Parameters.AddWithValue("@Date", txtdate.Value);
                    cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                    cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                    cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text) - double.Parse(discount.Text));
                    cm.Parameters.AddWithValue("@vtype", "SIV");
                    cm.Parameters.AddWithValue("@discount", discount.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();


                    frmPosReport fm = new frmPosReport(this);
                    fm.loadReport1(discount.Text);
                    fm.BringToFront();
                    fm.ShowDialog();
                }
                else if (discount.Text != string.Empty)
                {
                    cn.Open();
                    cm = new SqlCommand("Delete from tblPayment where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("Delete from tblRecipt where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    LoadRecordsSale();

                    cn.Open();
                    cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr,discount) values (@Date,@vno,@cname,@amount,@vtype,@despr,@discount)", cn);
                    cm.Parameters.AddWithValue("@Date", txtdate.Value);
                    cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                    cm.Parameters.AddWithValue("@cname", cname.Text);
                    cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text) - double.Parse(discount.Text));
                    cm.Parameters.AddWithValue("@vtype", "SIV");
                    if (despr.Text != string.Empty)
                    {
                        cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text + " & Bill No # " + despr.Text);
                    }
                    else
                    {

                        cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                    }
                    cm.Parameters.AddWithValue("@discount", discount.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();

                    if (cname.Text != "Cash Counter Sale")
                    {
                        cn.Open();
                        cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr,discount) values (@Date,@vno,@cname,@amount,@vtype,@despr,@discount)", cn);
                        cm.Parameters.AddWithValue("@Date", txtdate.Value);
                        cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                        cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                        cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text) - double.Parse(discount.Text));
                        cm.Parameters.AddWithValue("@vtype", "SIV");
                        if (despr.Text != string.Empty)
                        {
                            cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text + " & Bill No # " + despr.Text);
                        }
                        else
                        {

                            cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                        }
                        cm.Parameters.AddWithValue("@discount", discount.Text);
                        cm.ExecuteNonQuery();
                        cn.Close();
                    }

                    cn.Open();
                    cm = new SqlCommand("insert into tblRecipt(Date,vno,cname,amount,vtype,discount) values (@Date,@vno,@cname,@amount,@vtype,@discount)", cn);
                    cm.Parameters.AddWithValue("@Date", txtdate.Value);
                    cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                    cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                    cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text) - double.Parse(discount.Text));
                    cm.Parameters.AddWithValue("@vtype", "SIV");
                    cm.Parameters.AddWithValue("@discount", discount.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();


                    frmPosReport fm = new frmPosReport(this);
                    fm.loadReport1(discount.Text);
                    fm.BringToFront();
                    fm.ShowDialog();
                }

                this.dataGridView1.Rows.Clear();
                txttotal.Text = "0";
                //   txtcash.Text = "0";
                txtiteam.Text = "0";
                //   txtchange.Text = "0";
                cname.Text = "Cash Counter Sale";
                cname.Enabled = true;
                getbillnosale();
                txtproductname.Focus();
                labourCharges.Clear();
                discount.Clear();
                txtcash.Clear();
                txtcash.Enabled = false;
                checkBox1.Enabled = false;
                checkBox2.Enabled = false;
                txtchange.Hide();
                despr.Clear();
                label6.Hide();
                txtdate.Value = DateTime.Now;

            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }

        }

        private void txtInvoiceNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtproductname.Focus();
            }
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnprint.Focus();
            }
        }

        private void frmPos_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtproductname_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (txtproductname.Text == string.Empty)
                    {
                        btnprint.Focus();
                    }
                    else
                    {
                        cn.Open();
                        cm = new SqlCommand("SELECT pcode,pname,ptype,wtype from tblProduct where pname like '" + txtproductname.Text + "'", cn);
                        dr = cm.ExecuteReader();
                        dr.Read();
                        if (dr.HasRows)
                        {
                            // txtcash.Text = "0";
                            string code = dr["pcode"].ToString();
                            string name = dr["pname"].ToString();
                            string type = dr["ptype"].ToString();
                            string wtype = dr["wtype"].ToString();
                            double kg = 0;
                            dr.Close();
                            cn.Close();

                            frmqty fq = new frmqty();
                            fq.ShowDialog();


                            frmprice fp = new frmprice();
                            fp.ShowDialog();
                            

                            if (fq.quantity == 0 || fp.price1 == 0)
                            {
                                return;
                            }

                            if (fq.quantity.ToString() != string.Empty)
                            {

                                if (wtype == "25KG")
                                {
                                    kg = fq.quantity* 25;
                                }
                                else if (wtype == "50KG")
                                {

                                    kg = fq.quantity * 50;
                                }
                                else
                                {
                                    kg = fq.quantity;
                                }
                            }

                            double Totall = fp.price1 * kg;
                            cn.Open();
                            cm = new SqlCommand("insert into tblSale(Date,Billno,cname,pcode,pname,price,qty,kg,type,mode,Total,pdes)values(@Date,@Billno,@cname,@pcode,@pname,@price,@qty,@kg,@type,@mode,@Total,@pdes)", cn);
                            cm.Parameters.AddWithValue("@Date", txtdate.Value);
                            cm.Parameters.AddWithValue("@Billno", txtInvoiceNo.Text);
                            cm.Parameters.AddWithValue("@cname", cname.Text);
                            cm.Parameters.AddWithValue("@pcode", code);
                            cm.Parameters.AddWithValue("@pname", name);
                            cm.Parameters.AddWithValue("@price", fp.price1);
                            cm.Parameters.AddWithValue("@qty", fq.quantity);
                            cm.Parameters.AddWithValue("@kg", kg);
                            cm.Parameters.AddWithValue("@type", "0");
                            cm.Parameters.AddWithValue("@mode", "Credit");
                            cm.Parameters.AddWithValue("@Total", Totall);
                            cm.Parameters.AddWithValue("@pdes", type);
                            cm.ExecuteNonQuery();
                            cn.Close();

                            cn.Open();
                            cm = new SqlCommand("Delete from tblPayment where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                            cm.ExecuteNonQuery();
                            cn.Close();

                            cn.Open();
                            cm = new SqlCommand("Delete from tblRecipt where vno = '" + txtInvoiceNo.Text + "' and  vtype = 'SIV'", cn);
                            cm.ExecuteNonQuery();
                            cn.Close();

                            LoadRecordsSale();

                            cn.Open();
                            cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr) values (@Date,@vno,@cname,@amount,@vtype,@despr)", cn);
                            cm.Parameters.AddWithValue("@Date", txtdate.Value);
                            cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                            cm.Parameters.AddWithValue("@cname", cname.Text);
                            cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text));
                            cm.Parameters.AddWithValue("@vtype", "SIV");
                            cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                            cm.ExecuteNonQuery();
                            cn.Close();

                            if (cname.Text != "Cash Counter Sale")
                            {
                                cn.Open();
                                cm = new SqlCommand("insert into tblPayment(Date,vno,cname,amount,vtype,despr) values (@Date,@vno,@cname,@amount,@vtype,@despr)", cn);
                                cm.Parameters.AddWithValue("@Date", txtdate.Value);
                                cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                                cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                                cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text));
                                cm.Parameters.AddWithValue("@vtype", "SIV");
                                cm.Parameters.AddWithValue("@despr", "Invoice # " + txtInvoiceNo.Text);
                                cm.ExecuteNonQuery();
                                cn.Close();
                            }

                            cn.Open();
                            cm = new SqlCommand("insert into tblRecipt(Date,vno,cname,amount,vtype) values (@Date,@vno,@cname,@amount,@vtype)", cn);
                            cm.Parameters.AddWithValue("@Date", txtdate.Value);
                            cm.Parameters.AddWithValue("@vno", txtInvoiceNo.Text);
                            cm.Parameters.AddWithValue("@cname", "Cash Counter Sale");
                            cm.Parameters.AddWithValue("@amount", double.Parse(txttotal.Text));
                            cm.Parameters.AddWithValue("@vtype", "SIV");
                            cm.ExecuteNonQuery();
                            cn.Close();



                            txtproductname.Clear();
                            txtproductname.Focus();


                        }
                        else
                        {
                            dr.Close();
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
        }

        int timeleft = 2;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timeleft > 0)
            {
                timeleft = timeleft - 1;
                time.Text = timeleft + "";
            }

            if (time.Text == "0")
            {
                if (dataGridView1.RowCount == 0 && txtproductname.Text == "")
                {
                    getbillnosale();
                    txtdate.Value = DateTime.Now;
                }
                timeleft = 2;

            }
        }

        private void cname_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                txtchange.Show();
                label6.Show();
                txtcash.Enabled = true;
            }
        }
        
        
        private void txtcash_KeyDown_2(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (double.Parse(txtchange.Text) > -1)
                {
                    btnprint.Focus();
                }
            }

        }

        private void txtcash_KeyPress_2(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 46)
            {

            }
            else if (e.KeyChar == 8)
            {

            }
            else if ((e.KeyChar < 48) || (e.KeyChar > 57))
            {
                e.Handled = true;
            }
        }

        private void txtcash_TextChanged_1(object sender, EventArgs e)
        {
            if (txtcash.Text == string.Empty)
            {
                txtchange.Text = "0";
            }
            else
            {
                double total = double.Parse(txttotal.Text);
                double cash = double.Parse(txtcash.Text);
                if(discount.Text != string.Empty)
                {
                    double dst = double.Parse(discount.Text);
                    double subtract = total - cash - dst;
                    txtchange.Text = subtract.ToString() ;
                }
                else
                {
                    double subtract = total - cash;
                    txtchange.Text = subtract.ToString();
                }
            }
        }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                txtchange.Show();
                label6.Show();
                txtcash.Enabled = true;
            }
        }

        private void cname_SelectedIndexChanged_1(object sender, EventArgs e)
        {

            if (cname.Text == "Cash Counter Sale")
            {

            }
            else
            {
                checkBox1.Enabled = true;
                checkBox2.Enabled = true;

            }
        }

        private void txtproductname_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (cname.Text != string.Empty)
            {
                if (MessageBox.Show("Are you sure you want to add this Customer/Company?", "Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string ccode;

                    cn.Open();

                    cm = new SqlCommand("Select top 1  REPLACE(STR(MAX(CAST(Right(ccode, 4) as INT)), 4), SPACE(0), '0') as ccode  from tblCustomer group by ccode order by ccode desc  ", cn);
                    SqlDataAdapter da1 = new SqlDataAdapter(cm);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    if (dt1.Rows.Count < 1)
                    {
                        ccode = "1";
                    }
                    else
                    {
                        ccode = (int.Parse(dt1.Rows[0]["ccode"].ToString()) + 1).ToString();
                    }
                    cn.Close();

                    cn.Open();
                    cm = new SqlCommand("select cname from tblCustomer where cname = '" + cname.Text + "'", cn);
                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cm);
                    da.Fill(dt);
                    cn.Close();
                    if (dt.Rows.Count == 0)
                    {
                        cn.Open();
                        cm = new SqlCommand("INSERT INTO tblCustomer(ctype,ccode,cname) VALUES (@ctype,@ccode,@cname)", cn);
                        cm.Parameters.AddWithValue("@ctype", "CUSTOMER");
                        cm.Parameters.AddWithValue("@ccode", ccode);
                        cm.Parameters.AddWithValue("@cname", cname.Text);
                        cm.ExecuteNonQuery();
                        cn.Close();
                        MessageBox.Show("Customer has been Successfully Saved. ");
                        getcustomer();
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

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                checkBox1.Checked = true;
                txtchange.Show();
                label6.Show();
                txtcash.Enabled = true;
                if(txttotal.Text != string.Empty)
                {
                    txtcash.Text = txttotal.Text.ToString(); 
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            cn.Open();
            cm = new SqlCommand("Update tblSale set cname='"+cname.Text+"', Date= '" + txtdate.Value + "'   where Billno = '" + txtInvoiceNo.Text + "'", cn);
            cm.ExecuteNonQuery();
            cn.Close();

            cn.Open();
            cm = new SqlCommand("Update tblRecipt set cname='" + cname.Text + "',Date= '" + txtdate.Value + "'   where vno = '" + txtInvoiceNo.Text + "' AND vtype = 'SIV' ", cn);
            cm.ExecuteNonQuery();
            cn.Close();

            cn.Open();
            cm = new SqlCommand("Update tblPayment set cname='" + cname.Text + "',Date= '" + txtdate.Value + "'   where vno = '" + txtInvoiceNo.Text + "' AND vtype = 'SIV' ", cn);
            cm.ExecuteNonQuery();
            cn.Close();

            MessageBox.Show("Successfully Updated!");

        }

        private void discount_TextChanged(object sender, EventArgs e)
        {
            if(discount.Text != string.Empty)
            {
                label5.Text = (double.Parse(txttotal.Text) - double.Parse(discount.Text)).ToString();
                if (txtcash.Text == string.Empty)
                {
                    txtchange.Text = "0";
                }
                else
                {
                    double total = double.Parse(txttotal.Text);
                    double cash = double.Parse(txtcash.Text);
                    double dst = double.Parse(discount.Text);
                    double subtract = total - cash - dst;
                    txtchange.Text = subtract.ToString();
                }
            }
            else
            {
                label5.Text = txttotal.Text;
            }
           
        }

        private void txtcash_Click(object sender, EventArgs e)
        {


        }

        private void dataGridView1_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {

        }
    }
}









