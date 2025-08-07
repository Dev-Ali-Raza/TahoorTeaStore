using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OilShop
{
    public partial class frmPosReport : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBconnection dbcon = new DBconnection();
        SqlDataReader dr;

        string[] ptype;

        public static int a;
        private static List<Stream> m_streams;
        private static int m_currentPageIndex = 0;
        string[] name;
        double[] price;
        double[] qty;
        double[] total;

        frmPos fpos;
        public frmPosReport(frmPos frpos)
        {
            InitializeComponent();

            cn = new SqlConnection(dbcon.MyConnection());
            fpos = frpos;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void frmPosReport_Load(object sender, EventArgs e)
        {
            this.reportViewer1.RefreshReport();
            btnPRINT.Focus();
        }
        public void loadReport2()
        {
            fpos.txtproductname.Focus();
        }

        public void loadReportfromledger(string billno , string cname,string Total)
        {
            try
            {

                OilShopDataSet3 ds = new OilShopDataSet3();
                SqlDataAdapter da = new SqlDataAdapter();
                //LocalReport report = new LocalReport();
                this.reportViewer1.LocalReport.DataSources.Clear();
                this.reportViewer1.LocalReport.ReportPath = Application.StartupPath + @"\Reports\posInvoice.rdlc";
                cn.Open();
                da.SelectCommand = new SqlCommand("select * from tblSale  where Billno like '" + billno + "' ", cn);
                da.Fill(ds.Tables["tblSale"]);
                cn.Close();

                // double cashh = double.Parse(fpos.txtcash.Text);
                ReportParameter ptotal = new ReportParameter("ptotal", Total);
                //  ReportParameter pCash = new ReportParameter("pcash", cashh.ToString("#,##0.00"));
                // ReportParameter pChange = new ReportParameter("pchange", fpos.txtchange.Text);

                this.reportViewer1.LocalReport.SetParameters(ptotal);
                // this.reportViewer1.LocalReport.SetParameters(pCash);
                // this.reportViewer1.LocalReport.SetParameters(pChange);

                if (cname == "Cash Counter Sale")
                {
                    ReportParameter type = new ReportParameter("Baki", "CASH PAID");
                    this.reportViewer1.LocalReport.SetParameters(type);
                }
                else
                {
                    ReportParameter type = new ReportParameter("Baki", "رقم باقی ہے");
                    this.reportViewer1.LocalReport.SetParameters(type);
                }

                ReportDataSource rds = new ReportDataSource("DataSet1", ds.Tables["tblSale"]);
                this.reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.Normal);

                reportViewer1.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(Token);



                /**
                int i = 0;
                cn.Open();
                cm = new SqlCommand("select * from tblSale  where Billno like '" + fpos.txtInvoiceNo.Text + "' ", cn);
                SqlDataAdapter sdr = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                sdr.Fill(dt);

                name = new string[dt.Rows.Count];
                qty = new double[dt.Rows.Count];
                price = new double[dt.Rows.Count];
                total = new double[dt.Rows.Count];
                if (i < dt.Rows.Count)
                {
                    while (i < dt.Rows.Count)
                    {

                        name[i] = dt.Rows[i]["pname"].ToString();
                        qty[i] = double.Parse(dt.Rows[i]["qty"].ToString());
                        price[i] = double.Parse(dt.Rows[i]["price"].ToString());
                        total[i] = double.Parse(dt.Rows[i]["Total"].ToString());
                        i++;

                    }
                }
                else
                {
                    cn.Close();
                    return;
                }
                cn.Close();
                Print1();

    **/

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.Message);
                cn.Close();
            }
        }

        public void loadReportfromledger2(string billno, string cname, string Total,string discount)
        {
            try
            {

                OilShopDataSet3 ds = new OilShopDataSet3();
                SqlDataAdapter da = new SqlDataAdapter();
                //LocalReport report = new LocalReport();
                this.reportViewer1.LocalReport.DataSources.Clear();
                this.reportViewer1.LocalReport.ReportPath = Application.StartupPath + @"\Reports\posInvoice2.rdlc";
                cn.Open();
                da.SelectCommand = new SqlCommand("select * from tblSale  where Billno like '" + billno + "' ", cn);
                da.Fill(ds.Tables["tblSale"]);
                cn.Close();

                // double cashh = double.Parse(fpos.txtcash.Text);
                ReportParameter ptotal = new ReportParameter("ptotal", Total);
                //  ReportParameter pCash = new ReportParameter("pcash", cashh.ToString("#,##0.00"));
                // ReportParameter pChange = new ReportParameter("pchange", fpos.txtchange.Text);
                ReportParameter dis = new ReportParameter("discount", discount);

                this.reportViewer1.LocalReport.SetParameters(ptotal);
                this.reportViewer1.LocalReport.SetParameters(dis);
                // this.reportViewer1.LocalReport.SetParameters(pCash);
                // this.reportViewer1.LocalReport.SetParameters(pChange);

                if (cname == "Cash Counter Sale")
                {
                    ReportParameter type = new ReportParameter("Baki", "CASH PAID");
                    this.reportViewer1.LocalReport.SetParameters(type);
                }
                else
                {
                    ReportParameter type = new ReportParameter("Baki", "رقم باقی ہے");
                    this.reportViewer1.LocalReport.SetParameters(type);
                }

                ReportDataSource rds = new ReportDataSource("DataSet1", ds.Tables["tblSale"]);
                this.reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.Normal);

                reportViewer1.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(Token);



                /**
                int i = 0;
                cn.Open();
                cm = new SqlCommand("select * from tblSale  where Billno like '" + fpos.txtInvoiceNo.Text + "' ", cn);
                SqlDataAdapter sdr = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                sdr.Fill(dt);

                name = new string[dt.Rows.Count];
                qty = new double[dt.Rows.Count];
                price = new double[dt.Rows.Count];
                total = new double[dt.Rows.Count];
                if (i < dt.Rows.Count)
                {
                    while (i < dt.Rows.Count)
                    {

                        name[i] = dt.Rows[i]["pname"].ToString();
                        qty[i] = double.Parse(dt.Rows[i]["qty"].ToString());
                        price[i] = double.Parse(dt.Rows[i]["price"].ToString());
                        total[i] = double.Parse(dt.Rows[i]["Total"].ToString());
                        i++;

                    }
                }
                else
                {
                    cn.Close();
                    return;
                }
                cn.Close();
                Print1();

    **/

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.Message);
                cn.Close();
            }
        }

        public void loadReport1(string discount = "0")
        {
            try
            {

                OilShopDataSet3 ds = new OilShopDataSet3();
                SqlDataAdapter da = new SqlDataAdapter();
                //LocalReport report = new LocalReport();
                this.reportViewer1.LocalReport.DataSources.Clear();
                this.reportViewer1.LocalReport.ReportPath = Application.StartupPath + @"\Reports\posInvoice.rdlc";
                cn.Open();
                da.SelectCommand = new SqlCommand("select * from tblSale  where Billno like '" + fpos.txtInvoiceNo.Text + "' ", cn);
                da.Fill(ds.Tables["tblSale"]);
                cn.Close();

                // double cashh = double.Parse(fpos.txtcash.Text);
                ReportParameter ptotal = new ReportParameter("ptotal", fpos.txttotal.Text);
                //  ReportParameter pCash = new ReportParameter("pcash", cashh.ToString("#,##0.00"));
                // ReportParameter pChange = new ReportParameter("pchange", fpos.txtchange.Text);

                this.reportViewer1.LocalReport.SetParameters(ptotal);


                ReportParameter dst = new ReportParameter("discount", discount);
                this.reportViewer1.LocalReport.SetParameters(dst);

                // this.reportViewer1.LocalReport.SetParameters(pCash);
                // this.reportViewer1.LocalReport.SetParameters(pChange);

                if (fpos.cname.Text == "Cash Counter Sale")
                {
                    ReportParameter type = new ReportParameter("Baki", "CASH PAID");
                    this.reportViewer1.LocalReport.SetParameters(type);
                }
                else
                {
                    ReportParameter type = new ReportParameter("Baki", "رقم باقی ہے");
                    this.reportViewer1.LocalReport.SetParameters(type);
                }

                ReportDataSource rds = new ReportDataSource("DataSet1", ds.Tables["tblSale"]);
                this.reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.Normal);

                reportViewer1.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(Token);



                /**
                int i = 0;
                cn.Open();
                cm = new SqlCommand("select * from tblSale  where Billno like '" + fpos.txtInvoiceNo.Text + "' ", cn);
                SqlDataAdapter sdr = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                sdr.Fill(dt);

                name = new string[dt.Rows.Count];
                qty = new double[dt.Rows.Count];
                price = new double[dt.Rows.Count];
                total = new double[dt.Rows.Count];
                if (i < dt.Rows.Count)
                {
                    while (i < dt.Rows.Count)
                    {

                        name[i] = dt.Rows[i]["pname"].ToString();
                        qty[i] = double.Parse(dt.Rows[i]["qty"].ToString());
                        price[i] = double.Parse(dt.Rows[i]["price"].ToString());
                        total[i] = double.Parse(dt.Rows[i]["Total"].ToString());
                        i++;

                    }
                }
                else
                {
                    cn.Close();
                    return;
                }
                cn.Close();
                Print1();

    **/

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.Message);
                cn.Close();
            }
        }

        public void loadReportwithRemaining(string discount = "0")
        {
            try
            {

                OilShopDataSet3 ds = new OilShopDataSet3();
                SqlDataAdapter da = new SqlDataAdapter();
                //LocalReport report = new LocalReport();
                this.reportViewer1.LocalReport.DataSources.Clear();
                this.reportViewer1.LocalReport.ReportPath = Application.StartupPath + @"\Reports\posInvoiceWithRemaining.rdlc";
                cn.Open();
                da.SelectCommand = new SqlCommand("select * from tblSale  where Billno like '" + fpos.txtInvoiceNo.Text + "' ", cn);
                da.Fill(ds.Tables["tblSale"]);
                cn.Close();

                double cashh = double.Parse(fpos.txtcash.Text);
                ReportParameter ptotal = new ReportParameter("ptotal", fpos.txttotal.Text);
                ReportParameter pCash = new ReportParameter("pcash", cashh.ToString("#,##0.00"));
                ReportParameter premaining = new ReportParameter("premaining", double.Parse(fpos.txtchange.Text.ToString()).ToString("#,##0.00"));

                this.reportViewer1.LocalReport.SetParameters(ptotal);
                this.reportViewer1.LocalReport.SetParameters(pCash);
                this.reportViewer1.LocalReport.SetParameters(premaining);

                ReportParameter dst = new ReportParameter("discount", discount);
                this.reportViewer1.LocalReport.SetParameters(dst);

                if (fpos.cname.Text == "Cash Counter Sale")
                {
                    ReportParameter type = new ReportParameter("Baki", "CASH PAID");
                    this.reportViewer1.LocalReport.SetParameters(type);
                }
                else
                {
                    ReportParameter type = new ReportParameter("Baki", "رقم باقی ہے");
                    this.reportViewer1.LocalReport.SetParameters(type);
                }

                ReportDataSource rds = new ReportDataSource("DataSet1", ds.Tables["tblSale"]);
                this.reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.Normal);

                reportViewer1.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(Token);



                /**
                int i = 0;
                cn.Open();
                cm = new SqlCommand("select * from tblSale  where Billno like '" + fpos.txtInvoiceNo.Text + "' ", cn);
                SqlDataAdapter sdr = new SqlDataAdapter(cm);
                DataTable dt = new DataTable();
                sdr.Fill(dt);

                name = new string[dt.Rows.Count];
                qty = new double[dt.Rows.Count];
                price = new double[dt.Rows.Count];
                total = new double[dt.Rows.Count];
                if (i < dt.Rows.Count)
                {
                    while (i < dt.Rows.Count)
                    {

                        name[i] = dt.Rows[i]["pname"].ToString();
                        qty[i] = double.Parse(dt.Rows[i]["qty"].ToString());
                        price[i] = double.Parse(dt.Rows[i]["price"].ToString());
                        total[i] = double.Parse(dt.Rows[i]["Total"].ToString());
                        i++;

                    }
                }
                else
                {
                    cn.Close();
                    return;
                }
                cn.Close();
                Print1();

    **/

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.Message);
                cn.Close();
            }
        }


        void Token(object sender, SubreportProcessingEventArgs e)
        {

            ReportDataSource dsa = new ReportDataSource();
            DataTable dt1 = gettoken();
            dsa = new ReportDataSource("DataSet1", dt1);
            e.DataSources.Add(dsa);
        }

        private DataTable gettoken()
        {
            DataTable dt = new DataTable();
            DataSet ds = new DataSet();

            cn.Open();
            SqlCommand cmd = new SqlCommand("select * from tblSale where Billno like '" + fpos.txtInvoiceNo.Text + "' ORDER BY pname", cn);
            dr = cmd.ExecuteReader();
            if (dr.HasRows)
            {
                dt.Load(dr);
            }

            return dt;

        }

        private void btnPRINT_Click(object sender, EventArgs e)
        {
            try

            {
                this.reportViewer1.PrintDialog();
                this.Close();
            }
            catch (Exception ex)
            {

            }
        }

        public void loadReportmix()
        {

            int i = 0;
            cn.Open();
            cm = new SqlCommand("SELECT p.pname, c.qty , c.despr from tblSale as c inner join tblProduct as p on c.pcode = p.pcode where Billno like '" + fpos.txtInvoiceNo.Text + "' ", cn);
            SqlDataAdapter sdr = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            sdr.Fill(dt);
            name = new string[dt.Rows.Count];
            qty = new double[dt.Rows.Count];
            if (i < dt.Rows.Count)
            {
                while (i < dt.Rows.Count)
                {

                    name[i] = dt.Rows[i]["pname"].ToString();
                    qty[i] = double.Parse(dt.Rows[i]["qty"].ToString() + dt.Rows[i]["despr"].ToString());
                    i++;

                }
            }
            else
            {
                cn.Close();
                return;
            }
            cn.Close();
            //Print2();
        }

        //public void Print2()
        //{
        //    var doc = new PrintDocument();
        //    var paperSize = new PaperSize("Custom", 520, 820);
        //    doc.DefaultPageSettings.PaperSize = paperSize;
        //    //doc.DefaultPageSettings.PaperSize.Kind = PaperKind.Custom;
        //    //doc.DefaultPageSettings.PaperSize.Height = 820;
        //    //doc.DefaultPageSettings.PaperSize.Width = 520;
        //    doc.PrintPage += new PrintPageEventHandler(ProvideContent);
        //    //var pd = new PrintDialog();
        //    //pd.ShowDialog();
        //    doc.Print();
        //}

        //public void ProvideContent(object sender, PrintPageEventArgs e)
        //{

        //    var sb = new StringBuilder();
        //    const int FIRST_COL_PAD = 5;
        //    const int SECOND_COL_PAD = 20;
        //    sb.AppendLine("INVOICE NUMBER : " + fpos.txtInvoiceNo.Text);
        //    sb.Append(("QUANTITY").PadLeft(FIRST_COL_PAD));
        //    sb.AppendLine(("NAME").PadLeft(SECOND_COL_PAD - 8));
        //    sb.AppendLine("-".PadRight(60, '-'));
        //    for (int i = 0; i < name.Length; i++)
        //    {
        //        sb.Append(qty[i].ToString().PadLeft(FIRST_COL_PAD - 2));
        //        sb.AppendLine(name[i].PadLeft(SECOND_COL_PAD));

        //    }
        //    sb.AppendLine("-".PadRight(60, '-'));
        //    var printText = new PrintText(sb.ToString(), new Font(System.Drawing.FontFamily.GenericMonospace, 9, System.Drawing.FontStyle.Bold));
        //    Graphics graphics = e.Graphics;
        //    int startX = 0;
        //    int startY = 0;
        //    int Offset = 20;

        //    graphics.DrawString(printText.Text, new Font(System.Drawing.FontFamily.GenericMonospace, 10, System.Drawing.FontStyle.Bold),
        //                        new SolidBrush(System.Drawing.Color.Black), startX, startY + Offset);
        //    Offset = Offset + 20;
        //}

        /**
        public void Print1()
        {
            var doc = new PrintDocument();
            var paperSize = new PaperSize("Custom", 520, 820);
            doc.DefaultPageSettings.PaperSize = paperSize;
            //doc.DefaultPageSettings.PaperSize.Kind = PaperKind.Custom;
            //doc.DefaultPageSettings.PaperSize.Height = 820;
            //doc.DefaultPageSettings.PaperSize.Width = 520;
            doc.PrintPage += new PrintPageEventHandler(ProvideContent);
            //var pd = new PrintDialog();
            //pd.ShowDialog();
            doc.Print();
        }

        public void ProvideContent(object sender, PrintPageEventArgs e)
        {

            var sb = new StringBuilder();
            const int FIRST_COL_PAD = 5;
            const int SECOND_COL_PAD = 7;
            const int THIRD_COL_PAD = 8;
            sb.Append(("QASIM OIL TRADERS").PadLeft(17));
            sb.AppendLine(" ");
            sb.AppendLine("-".PadRight(35, '-'));
            sb.Append(("Customer Name : "+ fpos.cname.Text));
            sb.AppendLine(" ");
            sb.Append(("Invoice : " + fpos.txtInvoiceNo.Text));
            sb.Append(("Date : " + fpos.txtdate.Text).PadLeft(20));
            sb.AppendLine(" ");

            sb.Append(("QUANTITY").PadLeft(7));
            sb.Append(("NAME").PadLeft(7));
            sb.Append(("PRICE").PadLeft(7));
            sb.Append(("TOTAL").PadLeft(7));


            sb.AppendLine("-".PadRight(60, '-'));
            for (int i = 0; i < name.Length; i++)
            {
                sb.Append(qty[i].ToString().PadLeft(7));
                sb.Append(name[i].PadLeft(7));
                sb.Append(price[i].ToString().PadLeft(7));
                sb.AppendLine(total[i].ToString().PadLeft(7));

            }
            sb.AppendLine("-".PadRight(60, '-'));

            sb.AppendLine("TOTAL AMOUNT : " + fpos.txttotal.Text.PadLeft(10));
           // sb.AppendLine ("CASH RECIVE : " + fpos.txtcash.Text.PadLeft(10));
           // sb.AppendLine("RETURN : " + fpos.txtchange.Text.PadLeft(10));
            

            var printText = new PrintText(sb.ToString(), new Font(System.Drawing.FontFamily.GenericMonospace, 9, System.Drawing.FontStyle.Bold));
            Graphics graphics = e.Graphics;
            int startX = 0;
            int startY = 0;
            int Offset = 20;

            graphics.DrawString(printText.Text, new Font(System.Drawing.FontFamily.GenericMonospace, 9, System.Drawing.FontStyle.Bold),
                                new SolidBrush(System.Drawing.Color.Black), startX, startY + Offset);
            Offset = Offset + 20;
        }

        public static void PrintToPrinter(LocalReport report)
        {
            Export(report);

        }
        **/
        public static void Export(LocalReport report, bool print = true)
        {



            string deviceInfo =
                $@"<DeviceInfo>
                    <OutputFormat>EMF</OutputFormat>
                   <PageWidth>3.5in</PageWidth>
                  <MarginTop>0.1in</MarginTop>
                <MarginLeft>0.1in</MarginLeft>
                <MarginRight>0.1in</MarginRight>
                <MarginBottom>0.1in</MarginBottom>
                </DeviceInfo>";



            Warning[] warnings;
            m_streams = new List<Stream>();
            report.Render("Image", deviceInfo, CreateStream, out warnings);
            foreach (Stream stream in m_streams)
                stream.Position = 0;

            if (print)
            {
                Print();
            }
        }


        public static void Print()
        {
            if (m_streams == null || m_streams.Count == 0)
                throw new Exception("Error: no stream to print.");
            PrintDocument printDoc = new PrintDocument();
            if (!printDoc.PrinterSettings.IsValid)
            {
                throw new Exception("Error: cannot find the default printer.");
            }
            else
            {
                printDoc.PrintPage += new PrintPageEventHandler(PrintPage);
                m_currentPageIndex = 0;
                printDoc.Print();
            }
        }

        public static Stream CreateStream(string name, string fileNameExtension, Encoding encoding, string mimeType, bool willSeek)
        {
            Stream stream = new MemoryStream();
            m_streams.Add(stream);
            return stream;
        }

        public static void PrintPage(object sender, PrintPageEventArgs ev)
        {
            Metafile pageImage = new
               Metafile(m_streams[m_currentPageIndex]);

            // Adjust rectangular area with printer margins.
            Rectangle adjustedRect = new Rectangle(
                ev.PageBounds.Left - (int)ev.PageSettings.HardMarginX,
                ev.PageBounds.Top - (int)ev.PageSettings.HardMarginY,
                ev.PageBounds.Width,
                ev.PageBounds.Height);

            // Draw a white background for the report
            ev.Graphics.FillRectangle(Brushes.White, adjustedRect);

            // Draw the report content
            ev.Graphics.DrawImage(pageImage, adjustedRect);

            // Prepare for the next page. Make sure we haven't hit the end.
            m_currentPageIndex++;
            ev.HasMorePages = (m_currentPageIndex < m_streams.Count);
        }

        public static void DisposePrint()
        {
            if (m_streams != null)
            {
                foreach (Stream stream in m_streams)
                    stream.Close();
                m_streams = null;
            }
        }

        private void frmPosReport_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        private void frmPosReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                this.reportViewer1.PrintDialog();
                this.Dispose();


            }
        }

        private void btnPRINT_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void reportViewer1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (reportViewer1.PrintDialog() == DialogResult.Yes)
            {
                this.Dispose();

            }
        }

        private void frmPosReport_MouseClick(object sender, MouseEventArgs e)
        {
            if (this.reportViewer1.PrintDialog() == DialogResult.Yes)
            {
                this.Dispose();

            }
        }

        private void reportViewer1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                reportViewer1.PrintDialog();
            }
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}


