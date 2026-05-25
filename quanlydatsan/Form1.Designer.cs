namespace quanlydatsan
{
    partial class Form1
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
            this.button1 = new System.Windows.Forms.Button();
            this.txthoten = new System.Windows.Forms.Label();
            this.txthoten1 = new System.Windows.Forms.TextBox();
            this.txtsdt = new System.Windows.Forms.Label();
            this.textSDT = new System.Windows.Forms.TextBox();
            this.txtemail = new System.Windows.Forms.Label();
            this.textEmail = new System.Windows.Forms.TextBox();
            this.dgvDanhSach = new System.Windows.Forms.DataGridView();
            this.txtmakh = new System.Windows.Forms.Label();
            this.txtmakh1 = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cboloaisan = new System.Windows.Forms.ComboBox();
            this.dtpngayda = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cboGioBD = new System.Windows.Forms.ComboBox();
            this.txttongtien = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.cboGioKT = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtthanhtien = new System.Windows.Forms.TextBox();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Location = new System.Drawing.Point(534, 291);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(116, 37);
            this.button1.TabIndex = 2;
            this.button1.Text = "Xác Nhận";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txthoten
            // 
            this.txthoten.AutoSize = true;
            this.txthoten.Location = new System.Drawing.Point(17, 87);
            this.txthoten.Name = "txthoten";
            this.txthoten.Size = new System.Drawing.Size(67, 16);
            this.txthoten.TabIndex = 0;
            this.txthoten.Text = "Họ và tên:";
            // 
            // txthoten1
            // 
            this.txthoten1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txthoten1.Location = new System.Drawing.Point(129, 84);
            this.txthoten1.Name = "txthoten1";
            this.txthoten1.Size = new System.Drawing.Size(297, 22);
            this.txthoten1.TabIndex = 1;
            // 
            // txtsdt
            // 
            this.txtsdt.AutoSize = true;
            this.txtsdt.Location = new System.Drawing.Point(18, 138);
            this.txtsdt.Name = "txtsdt";
            this.txtsdt.Size = new System.Drawing.Size(85, 16);
            this.txtsdt.TabIndex = 2;
            this.txtsdt.Text = "Số điện thoại";
            // 
            // textSDT
            // 
            this.textSDT.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textSDT.Location = new System.Drawing.Point(130, 132);
            this.textSDT.Name = "textSDT";
            this.textSDT.Size = new System.Drawing.Size(297, 22);
            this.textSDT.TabIndex = 3;
            // 
            // txtemail
            // 
            this.txtemail.AutoSize = true;
            this.txtemail.Location = new System.Drawing.Point(17, 181);
            this.txtemail.Name = "txtemail";
            this.txtemail.Size = new System.Drawing.Size(44, 16);
            this.txtemail.TabIndex = 4;
            this.txtemail.Text = "Email ";
            // 
            // textEmail
            // 
            this.textEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textEmail.Location = new System.Drawing.Point(129, 178);
            this.textEmail.Name = "textEmail";
            this.textEmail.Size = new System.Drawing.Size(297, 22);
            this.textEmail.TabIndex = 5;
            // 
            // dgvDanhSach
            // 
            this.dgvDanhSach.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDanhSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDanhSach.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column7,
            this.Column2,
            this.Column6,
            this.Column3,
            this.Column4,
            this.Column5});
            this.dgvDanhSach.Location = new System.Drawing.Point(4, 377);
            this.dgvDanhSach.Name = "dgvDanhSach";
            this.dgvDanhSach.RowHeadersWidth = 51;
            this.dgvDanhSach.RowTemplate.Height = 24;
            this.dgvDanhSach.Size = new System.Drawing.Size(929, 227);
            this.dgvDanhSach.TabIndex = 4;
            this.dgvDanhSach.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // txtmakh
            // 
            this.txtmakh.AutoSize = true;
            this.txtmakh.Location = new System.Drawing.Point(18, 44);
            this.txtmakh.Name = "txtmakh";
            this.txtmakh.Size = new System.Drawing.Size(43, 16);
            this.txtmakh.TabIndex = 6;
            this.txtmakh.Text = "Mã kh";
            // 
            // txtmakh1
            // 
            this.txtmakh1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtmakh1.Location = new System.Drawing.Point(127, 44);
            this.txtmakh1.Name = "txtmakh1";
            this.txtmakh1.Size = new System.Drawing.Size(297, 22);
            this.txtmakh1.TabIndex = 7;
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.Location = new System.Drawing.Point(689, 291);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(86, 37);
            this.button2.TabIndex = 5;
            this.button2.Text = "Sửa ";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.Location = new System.Drawing.Point(817, 291);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(90, 37);
            this.button3.TabIndex = 6;
            this.button3.Text = "Hủy ";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "Loại sân ";
            // 
            // cboloaisan
            // 
            this.cboloaisan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboloaisan.FormattingEnabled = true;
            this.cboloaisan.Items.AddRange(new object[] {
            "sân 5 ",
            "sân 7 ",
            "sân 11"});
            this.cboloaisan.Location = new System.Drawing.Point(92, 27);
            this.cboloaisan.Name = "cboloaisan";
            this.cboloaisan.Size = new System.Drawing.Size(267, 24);
            this.cboloaisan.TabIndex = 1;
            // 
            // dtpngayda
            // 
            this.dtpngayda.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpngayda.CustomFormat = "";
            this.dtpngayda.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpngayda.Location = new System.Drawing.Point(92, 65);
            this.dtpngayda.Name = "dtpngayda";
            this.dtpngayda.Size = new System.Drawing.Size(267, 22);
            this.dtpngayda.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "Ngày đá ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 105);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Giờ bắt đầu ";
            // 
            // cboGioBD
            // 
            this.cboGioBD.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboGioBD.FormattingEnabled = true;
            this.cboGioBD.Items.AddRange(new object[] {
            "05:00 ",
            "06:00",
            "07:00  ",
            "08:00",
            "09:00  ",
            "10:00",
            "14:00  ",
            "15:00",
            "16:00  ",
            "17:00",
            "18:00  ",
            "19:00",
            "20:00  ",
            "21:00  ",
            "22:00",
            "23:00 "});
            this.cboGioBD.Location = new System.Drawing.Point(92, 97);
            this.cboGioBD.Name = "cboGioBD";
            this.cboGioBD.Size = new System.Drawing.Size(267, 24);
            this.cboGioBD.TabIndex = 5;
            this.cboGioBD.SelectedIndexChanged += new System.EventHandler(this.cboGioBD_SelectedIndexChanged);
            // 
            // txttongtien
            // 
            this.txttongtien.AutoSize = true;
            this.txttongtien.Location = new System.Drawing.Point(6, 181);
            this.txttongtien.Name = "txttongtien";
            this.txttongtien.Size = new System.Drawing.Size(75, 16);
            this.txttongtien.TabIndex = 6;
            this.txttongtien.Text = "Thành tiền :";
            this.txttongtien.Click += new System.EventHandler(this.label8_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 147);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(79, 16);
            this.label10.TabIndex = 7;
            this.label10.Text = "Giờ kết thúc ";
            // 
            // cboGioKT
            // 
            this.cboGioKT.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboGioKT.FormattingEnabled = true;
            this.cboGioKT.Items.AddRange(new object[] {
            "05:00 ",
            "06:00",
            "07:00  ",
            "08:00",
            "09:00  ",
            "10:00",
            "14:00  ",
            "15:00",
            "16:00  ",
            "17:00",
            "18:00  ",
            "19:00",
            "20:00  ",
            "21:00  ",
            "22:00",
            "23:00 "});
            this.cboGioKT.Location = new System.Drawing.Point(92, 138);
            this.cboGioKT.Name = "cboGioKT";
            this.cboGioKT.Size = new System.Drawing.Size(267, 24);
            this.cboGioKT.TabIndex = 8;
            this.cboGioKT.SelectedIndexChanged += new System.EventHandler(this.cboGioKT_SelectedIndexChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBox2.Controls.Add(this.txtmakh1);
            this.groupBox2.Controls.Add(this.textEmail);
            this.groupBox2.Controls.Add(this.txtemail);
            this.groupBox2.Controls.Add(this.txtmakh);
            this.groupBox2.Controls.Add(this.textSDT);
            this.groupBox2.Controls.Add(this.txthoten1);
            this.groupBox2.Controls.Add(this.txthoten);
            this.groupBox2.Controls.Add(this.txtsdt);
            this.groupBox2.Location = new System.Drawing.Point(462, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(471, 262);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "thông tin khách hàng ";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBox1.Controls.Add(this.txtthanhtien);
            this.groupBox1.Controls.Add(this.cboGioKT);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.txttongtien);
            this.groupBox1.Controls.Add(this.cboGioBD);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.dtpngayda);
            this.groupBox1.Controls.Add(this.cboloaisan);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(4, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(452, 262);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin đăng kí ";
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Mã KH";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Width = 125;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "Tên khách hàng";
            this.Column7.MinimumWidth = 6;
            this.Column7.Name = "Column7";
            this.Column7.Width = 125;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Loại sân ";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.Width = 125;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Ngày đá";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            this.Column6.Width = 125;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "thời gian bắt đầu ";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.Width = 125;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "thời gian kết thúc ";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.Width = 125;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Tổng tiền ";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.Width = 125;
            // 
            // txtthanhtien
            // 
            this.txtthanhtien.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtthanhtien.Location = new System.Drawing.Point(92, 181);
            this.txtthanhtien.Name = "txtthanhtien";
            this.txtthanhtien.Size = new System.Drawing.Size(267, 22);
            this.txtthanhtien.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Green;
            this.ClientSize = new System.Drawing.Size(932, 605);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.dgvDanhSach);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đặt sân ";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textSDT;
        private System.Windows.Forms.Label txtsdt;
        private System.Windows.Forms.TextBox txthoten1;
        private System.Windows.Forms.Label txthoten;
        private System.Windows.Forms.TextBox textEmail;
        private System.Windows.Forms.Label txtemail;
        private System.Windows.Forms.DataGridView dgvDanhSach;
        private System.Windows.Forms.TextBox txtmakh1;
        private System.Windows.Forms.Label txtmakh;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboloaisan;
        private System.Windows.Forms.DateTimePicker dtpngayda;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboGioBD;
        private System.Windows.Forms.Label txttongtien;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cboGioKT;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.TextBox txtthanhtien;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
    }
}

