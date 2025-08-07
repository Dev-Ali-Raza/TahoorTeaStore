namespace OilShop
{
    partial class frmPos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPos));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnprint = new System.Windows.Forms.Button();
            this.txtiteam = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.price1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TOTAL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Delete = new System.Windows.Forms.DataGridViewImageColumn();
            this.btnsave = new System.Windows.Forms.Button();
            this.cname = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txttotal = new System.Windows.Forms.Label();
            this.txtInvoiceNo = new System.Windows.Forms.TextBox();
            this.delinvoice = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btnledger = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.txtproductname = new MetroFramework.Controls.MetroTextBox();
            this.time = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.txtcash = new MetroFramework.Controls.MetroTextBox();
            this.txtchange = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.labourCharges = new MetroFramework.Controls.MetroTextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.txtdate = new System.Windows.Forms.DateTimePicker();
            this.button4 = new System.Windows.Forms.Button();
            this.discount = new MetroFramework.Controls.MetroTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.despr = new MetroFramework.Controls.MetroTextBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Navy;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.pictureBox3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1358, 30);
            this.panel1.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(12, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 21);
            this.label2.TabIndex = 6;
            this.label2.Text = "POINT OF SALE";
            // 
            // pictureBox3
            // 
            this.pictureBox3.Dock = System.Windows.Forms.DockStyle.Right;
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(1326, 0);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(32, 30);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox3.TabIndex = 3;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(535, 99);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(796, 517);
            this.flowLayoutPanel1.TabIndex = 10;
            this.flowLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label9.Location = new System.Drawing.Point(337, 85);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(57, 20);
            this.label9.TabIndex = 40;
            this.label9.Text = "DATE  :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label8.Location = new System.Drawing.Point(12, 85);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(102, 20);
            this.label8.TabIndex = 38;
            this.label8.Text = "INVOICE NO :";
            // 
            // btnprint
            // 
            this.btnprint.BackColor = System.Drawing.Color.Navy;
            this.btnprint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnprint.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnprint.ForeColor = System.Drawing.Color.White;
            this.btnprint.Location = new System.Drawing.Point(387, 582);
            this.btnprint.Name = "btnprint";
            this.btnprint.Size = new System.Drawing.Size(133, 38);
            this.btnprint.TabIndex = 37;
            this.btnprint.Text = "PRINT";
            this.btnprint.UseVisualStyleBackColor = false;
            this.btnprint.Click += new System.EventHandler(this.btnprint_Click);
            // 
            // txtiteam
            // 
            this.txtiteam.AutoSize = true;
            this.txtiteam.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtiteam.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtiteam.Location = new System.Drawing.Point(219, 482);
            this.txtiteam.Name = "txtiteam";
            this.txtiteam.Size = new System.Drawing.Size(17, 20);
            this.txtiteam.TabIndex = 33;
            this.txtiteam.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(157, 482);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 20);
            this.label3.TabIndex = 32;
            this.label3.Text = "ITEMS : ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(9, 482);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 20);
            this.label1.TabIndex = 31;
            this.label1.Text = "TOTAL : ";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeight = 30;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.pcode,
            this.Column3,
            this.price1,
            this.qty,
            this.kg,
            this.TOTAL,
            this.Delete});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LemonChiffon;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(6, 141);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 25;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(524, 341);
            this.dataGridView1.TabIndex = 30;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dataGridView1_CellValidating);
            this.dataGridView1.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellValueChanged);
            this.dataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "ID";
            this.Column1.Name = "Column1";
            this.Column1.Visible = false;
            // 
            // pcode
            // 
            this.pcode.HeaderText = "P CODE";
            this.pcode.Name = "pcode";
            this.pcode.Visible = false;
            // 
            // Column3
            // 
            this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column3.HeaderText = "PRODUCT NAME";
            this.Column3.Name = "Column3";
            // 
            // price1
            // 
            this.price1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.price1.HeaderText = "PRICE";
            this.price1.Name = "price1";
            this.price1.Width = 66;
            // 
            // qty
            // 
            this.qty.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.qty.HeaderText = "QUANTITY";
            this.qty.Name = "qty";
            this.qty.Width = 95;
            // 
            // kg
            // 
            this.kg.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.kg.HeaderText = "K.G";
            this.kg.Name = "kg";
            this.kg.Width = 51;
            // 
            // TOTAL
            // 
            this.TOTAL.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.TOTAL.HeaderText = "TOTAL";
            this.TOTAL.Name = "TOTAL";
            this.TOTAL.Width = 67;
            // 
            // Delete
            // 
            this.Delete.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Delete.HeaderText = "";
            this.Delete.Image = ((System.Drawing.Image)(resources.GetObject("Delete.Image")));
            this.Delete.Name = "Delete";
            this.Delete.Width = 5;
            // 
            // btnsave
            // 
            this.btnsave.BackColor = System.Drawing.Color.Navy;
            this.btnsave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnsave.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsave.ForeColor = System.Drawing.Color.White;
            this.btnsave.Location = new System.Drawing.Point(248, 582);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(133, 38);
            this.btnsave.TabIndex = 42;
            this.btnsave.Text = "SAVE";
            this.btnsave.UseVisualStyleBackColor = false;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // cname
            // 
            this.cname.FormattingEnabled = true;
            this.cname.Location = new System.Drawing.Point(9, 57);
            this.cname.MaxDropDownItems = 3;
            this.cname.Name = "cname";
            this.cname.Size = new System.Drawing.Size(521, 25);
            this.cname.TabIndex = 43;
            this.cname.SelectedIndexChanged += new System.EventHandler(this.cname_SelectedIndexChanged_1);
            this.cname.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cname_KeyDown);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.Location = new System.Drawing.Point(9, 34);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(138, 20);
            this.label4.TabIndex = 44;
            this.label4.Text = "CUSTOMER NAME ";
            // 
            // txttotal
            // 
            this.txttotal.AutoSize = true;
            this.txttotal.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttotal.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txttotal.Location = new System.Drawing.Point(65, 483);
            this.txttotal.Name = "txttotal";
            this.txttotal.Size = new System.Drawing.Size(17, 20);
            this.txttotal.TabIndex = 45;
            this.txttotal.Text = "0";
            // 
            // txtInvoiceNo
            // 
            this.txtInvoiceNo.Location = new System.Drawing.Point(115, 84);
            this.txtInvoiceNo.Name = "txtInvoiceNo";
            this.txtInvoiceNo.Size = new System.Drawing.Size(83, 25);
            this.txtInvoiceNo.TabIndex = 46;
            this.txtInvoiceNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInvoiceNo.TextChanged += new System.EventHandler(this.txtInvoiceNo_TextChanged);
            this.txtInvoiceNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtInvoiceNo_KeyDown);
            // 
            // delinvoice
            // 
            this.delinvoice.BackColor = System.Drawing.Color.Navy;
            this.delinvoice.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.delinvoice.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delinvoice.ForeColor = System.Drawing.Color.White;
            this.delinvoice.Location = new System.Drawing.Point(689, 55);
            this.delinvoice.Name = "delinvoice";
            this.delinvoice.Size = new System.Drawing.Size(129, 38);
            this.delinvoice.TabIndex = 47;
            this.delinvoice.Text = "DELETE INVOICE";
            this.delinvoice.UseVisualStyleBackColor = false;
            this.delinvoice.Click += new System.EventHandler(this.delinvoice_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Navy;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(824, 55);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(132, 38);
            this.button2.TabIndex = 48;
            this.button2.Text = "CASH BOOK";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnledger
            // 
            this.btnledger.BackColor = System.Drawing.Color.Navy;
            this.btnledger.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnledger.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnledger.ForeColor = System.Drawing.Color.White;
            this.btnledger.Location = new System.Drawing.Point(962, 55);
            this.btnledger.Name = "btnledger";
            this.btnledger.Size = new System.Drawing.Size(124, 38);
            this.btnledger.TabIndex = 49;
            this.btnledger.Text = "LEDGER";
            this.btnledger.UseVisualStyleBackColor = false;
            this.btnledger.Click += new System.EventHandler(this.btnledger_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Navy;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(17, 620);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(133, 38);
            this.button1.TabIndex = 50;
            this.button1.Text = "VOICE INVOICE";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Visible = false;
            // 
            // txtproductname
            // 
            this.txtproductname.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtproductname.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            // 
            // 
            // 
            this.txtproductname.CustomButton.Image = null;
            this.txtproductname.CustomButton.Location = new System.Drawing.Point(495, 2);
            this.txtproductname.CustomButton.Name = "";
            this.txtproductname.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtproductname.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtproductname.CustomButton.TabIndex = 1;
            this.txtproductname.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtproductname.CustomButton.UseSelectable = true;
            this.txtproductname.CustomButton.Visible = false;
            this.txtproductname.DisplayIcon = true;
            this.txtproductname.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtproductname.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.txtproductname.Icon = ((System.Drawing.Image)(resources.GetObject("txtproductname.Icon")));
            this.txtproductname.Lines = new string[0];
            this.txtproductname.Location = new System.Drawing.Point(9, 111);
            this.txtproductname.MaxLength = 32767;
            this.txtproductname.Name = "txtproductname";
            this.txtproductname.PasswordChar = '\0';
            this.txtproductname.PromptText = "Type Product Name";
            this.txtproductname.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtproductname.SelectedText = "";
            this.txtproductname.SelectionLength = 0;
            this.txtproductname.SelectionStart = 0;
            this.txtproductname.ShortcutsEnabled = true;
            this.txtproductname.Size = new System.Drawing.Size(521, 28);
            this.txtproductname.TabIndex = 51;
            this.txtproductname.UseSelectable = true;
            this.txtproductname.WaterMark = "Type Product Name";
            this.txtproductname.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtproductname.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtproductname.Click += new System.EventHandler(this.txtproductname_Click);
            this.txtproductname.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtproductname_KeyDown_1);
            // 
            // time
            // 
            this.time.AutoSize = true;
            this.time.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.time.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.time.Location = new System.Drawing.Point(356, 34);
            this.time.Name = "time";
            this.time.Size = new System.Drawing.Size(25, 20);
            this.time.TabIndex = 52;
            this.time.Text = "00";
            this.time.Visible = false;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(443, 502);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(86, 21);
            this.checkBox1.TabIndex = 60;
            this.checkBox1.Text = "PAYMENT";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged_1);
            // 
            // txtcash
            // 
            this.txtcash.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            // 
            // 
            // 
            this.txtcash.CustomButton.Image = null;
            this.txtcash.CustomButton.Location = new System.Drawing.Point(391, 2);
            this.txtcash.CustomButton.Name = "";
            this.txtcash.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txtcash.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtcash.CustomButton.TabIndex = 1;
            this.txtcash.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtcash.CustomButton.UseSelectable = true;
            this.txtcash.CustomButton.Visible = false;
            this.txtcash.DisplayIcon = true;
            this.txtcash.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtcash.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.txtcash.Icon = ((System.Drawing.Image)(resources.GetObject("txtcash.Icon")));
            this.txtcash.Lines = new string[0];
            this.txtcash.Location = new System.Drawing.Point(6, 506);
            this.txtcash.MaxLength = 32767;
            this.txtcash.Name = "txtcash";
            this.txtcash.PasswordChar = '\0';
            this.txtcash.PromptText = "CASH";
            this.txtcash.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtcash.SelectedText = "";
            this.txtcash.SelectionLength = 0;
            this.txtcash.SelectionStart = 0;
            this.txtcash.ShortcutsEnabled = true;
            this.txtcash.Size = new System.Drawing.Size(421, 32);
            this.txtcash.TabIndex = 59;
            this.txtcash.UseSelectable = true;
            this.txtcash.WaterMark = "CASH";
            this.txtcash.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtcash.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcash.TextChanged += new System.EventHandler(this.txtcash_TextChanged_1);
            this.txtcash.Click += new System.EventHandler(this.txtcash_Click);
            this.txtcash.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtcash_KeyDown_2);
            this.txtcash.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtcash_KeyPress_2);
            // 
            // txtchange
            // 
            this.txtchange.AutoSize = true;
            this.txtchange.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtchange.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtchange.Location = new System.Drawing.Point(439, 484);
            this.txtchange.Name = "txtchange";
            this.txtchange.Size = new System.Drawing.Size(17, 20);
            this.txtchange.TabIndex = 58;
            this.txtchange.Text = "0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label6.Location = new System.Drawing.Point(337, 484);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 20);
            this.label6.TabIndex = 57;
            this.label6.Text = "REMANING : ";
            // 
            // labourCharges
            // 
            this.labourCharges.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            // 
            // 
            // 
            this.labourCharges.CustomButton.Image = null;
            this.labourCharges.CustomButton.Location = new System.Drawing.Point(484, 2);
            this.labourCharges.CustomButton.Name = "";
            this.labourCharges.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.labourCharges.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.labourCharges.CustomButton.TabIndex = 1;
            this.labourCharges.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.labourCharges.CustomButton.UseSelectable = true;
            this.labourCharges.CustomButton.Visible = false;
            this.labourCharges.DisplayIcon = true;
            this.labourCharges.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.labourCharges.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.labourCharges.Icon = ((System.Drawing.Image)(resources.GetObject("labourCharges.Icon")));
            this.labourCharges.Lines = new string[0];
            this.labourCharges.Location = new System.Drawing.Point(731, 620);
            this.labourCharges.MaxLength = 32767;
            this.labourCharges.Name = "labourCharges";
            this.labourCharges.PasswordChar = '\0';
            this.labourCharges.PromptText = "LABOUR CHARGES";
            this.labourCharges.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.labourCharges.SelectedText = "";
            this.labourCharges.SelectionLength = 0;
            this.labourCharges.SelectionStart = 0;
            this.labourCharges.ShortcutsEnabled = true;
            this.labourCharges.Size = new System.Drawing.Size(514, 32);
            this.labourCharges.TabIndex = 61;
            this.labourCharges.UseSelectable = true;
            this.labourCharges.Visible = false;
            this.labourCharges.WaterMark = "LABOUR CHARGES";
            this.labourCharges.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.labourCharges.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Navy;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button3.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(432, 33);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(97, 22);
            this.button3.TabIndex = 62;
            this.button3.Text = "SAVE CUSTOMER";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(443, 520);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(61, 21);
            this.checkBox2.TabIndex = 63;
            this.checkBox2.Text = "CASH";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // txtdate
            // 
            this.txtdate.CustomFormat = " dd/MM/yyyy";
            this.txtdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.txtdate.Location = new System.Drawing.Point(400, 84);
            this.txtdate.MaxDate = new System.DateTime(2025, 1, 5, 0, 0, 0, 0);
            this.txtdate.MinDate = new System.DateTime(2020, 1, 1, 0, 0, 0, 0);
            this.txtdate.Name = "txtdate";
            this.txtdate.Size = new System.Drawing.Size(130, 25);
            this.txtdate.TabIndex = 38;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Navy;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.Location = new System.Drawing.Point(536, 57);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(147, 38);
            this.button4.TabIndex = 64;
            this.button4.Text = "UPDATE";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // discount
            // 
            this.discount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            // 
            // 
            // 
            this.discount.CustomButton.Image = null;
            this.discount.CustomButton.Location = new System.Drawing.Point(391, 2);
            this.discount.CustomButton.Name = "";
            this.discount.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.discount.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.discount.CustomButton.TabIndex = 1;
            this.discount.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.discount.CustomButton.UseSelectable = true;
            this.discount.CustomButton.Visible = false;
            this.discount.DisplayIcon = true;
            this.discount.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.discount.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.discount.Icon = ((System.Drawing.Image)(resources.GetObject("discount.Icon")));
            this.discount.Lines = new string[0];
            this.discount.Location = new System.Drawing.Point(6, 544);
            this.discount.MaxLength = 32767;
            this.discount.Name = "discount";
            this.discount.PasswordChar = '\0';
            this.discount.PromptText = "DISCOUNT";
            this.discount.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.discount.SelectedText = "";
            this.discount.SelectionLength = 0;
            this.discount.SelectionStart = 0;
            this.discount.ShortcutsEnabled = true;
            this.discount.Size = new System.Drawing.Size(421, 32);
            this.discount.TabIndex = 65;
            this.discount.UseSelectable = true;
            this.discount.WaterMark = "DISCOUNT";
            this.discount.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.discount.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.discount.TextChanged += new System.EventHandler(this.discount_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label5.Location = new System.Drawing.Point(109, 582);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(17, 20);
            this.label5.TabIndex = 67;
            this.label5.Text = "0";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label7.Location = new System.Drawing.Point(9, 582);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(94, 20);
            this.label7.TabIndex = 66;
            this.label7.Text = "NET TOTAL : ";
            // 
            // despr
            // 
            this.despr.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.despr.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            // 
            // 
            // 
            this.despr.CustomButton.Image = null;
            this.despr.CustomButton.Location = new System.Drawing.Point(54, 2);
            this.despr.CustomButton.Name = "";
            this.despr.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.despr.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.despr.CustomButton.TabIndex = 1;
            this.despr.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.despr.CustomButton.UseSelectable = true;
            this.despr.CustomButton.Visible = false;
            this.despr.DisplayIcon = true;
            this.despr.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.despr.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.despr.Lines = new string[0];
            this.despr.Location = new System.Drawing.Point(219, 82);
            this.despr.MaxLength = 32767;
            this.despr.Name = "despr";
            this.despr.PasswordChar = '\0';
            this.despr.PromptText = "BILL NO";
            this.despr.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.despr.SelectedText = "";
            this.despr.SelectionLength = 0;
            this.despr.SelectionStart = 0;
            this.despr.ShortcutsEnabled = true;
            this.despr.Size = new System.Drawing.Size(80, 28);
            this.despr.TabIndex = 68;
            this.despr.UseSelectable = true;
            this.despr.WaterMark = "BILL NO";
            this.despr.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.despr.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // frmPos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.ClientSize = new System.Drawing.Size(1358, 664);
            this.ControlBox = false;
            this.Controls.Add(this.despr);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.discount);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.txtdate);
            this.Controls.Add(this.checkBox2);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.labourCharges);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.txtcash);
            this.Controls.Add(this.txtchange);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.time);
            this.Controls.Add(this.txtproductname);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnledger);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.delinvoice);
            this.Controls.Add(this.txtInvoiceNo);
            this.Controls.Add(this.txttotal);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cname);
            this.Controls.Add(this.btnsave);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnprint);
            this.Controls.Add(this.txtiteam);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmPos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmPos_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.frmPos_KeyPress);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox3;
        public System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        public System.Windows.Forms.Button btnprint;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        public System.Windows.Forms.Button btnsave;
        public System.Windows.Forms.ComboBox cname;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.Label txttotal;
        public System.Windows.Forms.TextBox txtInvoiceNo;
        public System.Windows.Forms.Button delinvoice;
        public System.Windows.Forms.Button button2;
        public System.Windows.Forms.Button btnledger;
        public System.Windows.Forms.Button button1;
        public System.Windows.Forms.Label txtiteam;
        public MetroFramework.Controls.MetroTextBox txtproductname;
        public System.Windows.Forms.Label time;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.CheckBox checkBox1;
        public MetroFramework.Controls.MetroTextBox txtcash;
        public System.Windows.Forms.Label txtchange;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn pcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn price1;
        private System.Windows.Forms.DataGridViewTextBoxColumn qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn kg;
        private System.Windows.Forms.DataGridViewTextBoxColumn TOTAL;
        private System.Windows.Forms.DataGridViewImageColumn Delete;
        public MetroFramework.Controls.MetroTextBox labourCharges;
        public System.Windows.Forms.Button button3;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.DateTimePicker txtdate;
        public System.Windows.Forms.Button button4;
        public MetroFramework.Controls.MetroTextBox discount;
        public System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        public MetroFramework.Controls.MetroTextBox despr;
    }
}