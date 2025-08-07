namespace OilShop
{
    partial class frmNetProfit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNetProfit));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.Nprofit = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.texpense = new System.Windows.Forms.Label();
            this.tprofit = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.nbalance = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.tdebit = new System.Windows.Forms.Label();
            this.tcredit = new System.Windows.Forms.Label();
            this.cname = new System.Windows.Forms.ComboBox();
            this.productbox = new System.Windows.Forms.ListBox();
            this.tProductValue = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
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
            this.panel1.Size = new System.Drawing.Size(333, 37);
            this.panel1.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(12, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 21);
            this.label2.TabIndex = 6;
            this.label2.Text = "NET BALANCE";
            // 
            // pictureBox3
            // 
            this.pictureBox3.Dock = System.Windows.Forms.DockStyle.Right;
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(301, 0);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(32, 37);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox3.TabIndex = 3;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(16, 240);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 17);
            this.label3.TabIndex = 17;
            this.label3.Text = "TOTAL EXPENSE";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(16, 213);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 17);
            this.label1.TabIndex = 16;
            this.label1.Text = "TOTAL PROFIT";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(16, 290);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(93, 17);
            this.label5.TabIndex = 34;
            this.label5.Text = "NET BALANCE";
            // 
            // Nprofit
            // 
            this.Nprofit.AutoSize = true;
            this.Nprofit.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Nprofit.Location = new System.Drawing.Point(204, 290);
            this.Nprofit.Name = "Nprofit";
            this.Nprofit.Size = new System.Drawing.Size(80, 17);
            this.Nprofit.TabIndex = 35;
            this.Nprofit.Text = "NET PROFIT";
            this.Nprofit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Location = new System.Drawing.Point(19, 274);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(265, 2);
            this.panel2.TabIndex = 36;
            // 
            // texpense
            // 
            this.texpense.AutoSize = true;
            this.texpense.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.texpense.Location = new System.Drawing.Point(204, 240);
            this.texpense.Name = "texpense";
            this.texpense.Size = new System.Drawing.Size(80, 17);
            this.texpense.TabIndex = 37;
            this.texpense.Text = "NET PROFIT";
            this.texpense.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tprofit
            // 
            this.tprofit.AutoSize = true;
            this.tprofit.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tprofit.Location = new System.Drawing.Point(204, 213);
            this.tprofit.Name = "tprofit";
            this.tprofit.Size = new System.Drawing.Size(80, 17);
            this.tprofit.TabIndex = 38;
            this.tprofit.Text = "NET PROFIT";
            this.tprofit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(13, 61);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 17);
            this.label4.TabIndex = 39;
            this.label4.Text = "TOTAL DEBIT";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(13, 98);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 17);
            this.label6.TabIndex = 40;
            this.label6.Text = "TOTAL CREDIT";
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Location = new System.Drawing.Point(19, 162);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(265, 2);
            this.panel3.TabIndex = 43;
            // 
            // nbalance
            // 
            this.nbalance.AutoSize = true;
            this.nbalance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nbalance.Location = new System.Drawing.Point(204, 178);
            this.nbalance.Name = "nbalance";
            this.nbalance.Size = new System.Drawing.Size(80, 17);
            this.nbalance.TabIndex = 42;
            this.nbalance.Text = "NET PROFIT";
            this.nbalance.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(16, 178);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(65, 17);
            this.label8.TabIndex = 41;
            this.label8.Text = "BALANCE";
            // 
            // tdebit
            // 
            this.tdebit.AutoSize = true;
            this.tdebit.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tdebit.Location = new System.Drawing.Point(204, 61);
            this.tdebit.Name = "tdebit";
            this.tdebit.Size = new System.Drawing.Size(80, 17);
            this.tdebit.TabIndex = 45;
            this.tdebit.Text = "NET PROFIT";
            this.tdebit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tcredit
            // 
            this.tcredit.AutoSize = true;
            this.tcredit.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tcredit.Location = new System.Drawing.Point(204, 98);
            this.tcredit.Name = "tcredit";
            this.tcredit.Size = new System.Drawing.Size(80, 17);
            this.tcredit.TabIndex = 44;
            this.tcredit.Text = "NET PROFIT";
            this.tcredit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cname
            // 
            this.cname.FormattingEnabled = true;
            this.cname.Location = new System.Drawing.Point(71, 324);
            this.cname.MaxDropDownItems = 3;
            this.cname.Name = "cname";
            this.cname.Size = new System.Drawing.Size(125, 25);
            this.cname.TabIndex = 72;
            this.cname.Visible = false;
            // 
            // productbox
            // 
            this.productbox.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productbox.FormattingEnabled = true;
            this.productbox.ItemHeight = 20;
            this.productbox.Location = new System.Drawing.Point(135, 324);
            this.productbox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.productbox.Name = "productbox";
            this.productbox.Size = new System.Drawing.Size(160, 24);
            this.productbox.TabIndex = 74;
            this.productbox.Visible = false;
            // 
            // tProductValue
            // 
            this.tProductValue.AutoSize = true;
            this.tProductValue.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tProductValue.Location = new System.Drawing.Point(204, 131);
            this.tProductValue.Name = "tProductValue";
            this.tProductValue.Size = new System.Drawing.Size(80, 17);
            this.tProductValue.TabIndex = 76;
            this.tProductValue.Text = "NET PROFIT";
            this.tProductValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.tProductValue.Click += new System.EventHandler(this.tProductValue_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(13, 131);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(149, 17);
            this.label9.TabIndex = 75;
            this.label9.Text = "TOTAL PRODUCT VALUE";
            // 
            // frmNetProfit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(333, 361);
            this.ControlBox = false;
            this.Controls.Add(this.tProductValue);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.productbox);
            this.Controls.Add(this.cname);
            this.Controls.Add(this.tdebit);
            this.Controls.Add(this.tcredit);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.nbalance);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tprofit);
            this.Controls.Add(this.texpense);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.Nprofit);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmNetProfit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmProduct_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label Nprofit;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label texpense;
        private System.Windows.Forms.Label tprofit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label nbalance;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label tdebit;
        private System.Windows.Forms.Label tcredit;
        public System.Windows.Forms.ComboBox cname;
        public System.Windows.Forms.ListBox productbox;
        private System.Windows.Forms.Label tProductValue;
        private System.Windows.Forms.Label label9;
    }
}