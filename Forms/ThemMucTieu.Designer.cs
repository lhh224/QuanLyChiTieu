namespace QuanLyChiTieu.Forms
{
    partial class ThemMucTieu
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
            this.label1 = new System.Windows.Forms.Label();
            this.txt_TenMT = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_TienMT = new System.Windows.Forms.TextBox();
            this.dtp_NgayKT = new System.Windows.Forms.DateTimePicker();
            this.dtp_NgayBD = new System.Windows.Forms.DateTimePicker();
            this.btn_ThemMT = new System.Windows.Forms.Button();
            this.btn_ThoatMT = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.cb_LoaiMT = new System.Windows.Forms.ComboBox();
            this.lb_TrangThai = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(61, 106);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tên";
            // 
            // txt_TenMT
            // 
            this.txt_TenMT.Location = new System.Drawing.Point(211, 103);
            this.txt_TenMT.Name = "txt_TenMT";
            this.txt_TenMT.Size = new System.Drawing.Size(202, 30);
            this.txt_TenMT.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(61, 206);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "Tiền";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(61, 373);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "Trạng Thái";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(61, 261);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(133, 25);
            this.label4.TabIndex = 5;
            this.label4.Text = "Ngày Bắt Đầu";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(61, 318);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(143, 25);
            this.label5.TabIndex = 6;
            this.label5.Text = "Ngày Kết Thúc";
            // 
            // txt_TienMT
            // 
            this.txt_TienMT.Location = new System.Drawing.Point(211, 206);
            this.txt_TienMT.Name = "txt_TienMT";
            this.txt_TienMT.Size = new System.Drawing.Size(202, 30);
            this.txt_TienMT.TabIndex = 7;
            // 
            // dtp_NgayKT
            // 
            this.dtp_NgayKT.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_NgayKT.Location = new System.Drawing.Point(211, 313);
            this.dtp_NgayKT.Name = "dtp_NgayKT";
            this.dtp_NgayKT.Size = new System.Drawing.Size(154, 30);
            this.dtp_NgayKT.TabIndex = 9;
            // 
            // dtp_NgayBD
            // 
            this.dtp_NgayBD.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_NgayBD.Location = new System.Drawing.Point(211, 256);
            this.dtp_NgayBD.Name = "dtp_NgayBD";
            this.dtp_NgayBD.Size = new System.Drawing.Size(154, 30);
            this.dtp_NgayBD.TabIndex = 10;
            // 
            // btn_ThemMT
            // 
            this.btn_ThemMT.BackColor = System.Drawing.Color.RoyalBlue;
            this.btn_ThemMT.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_ThemMT.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_ThemMT.Location = new System.Drawing.Point(311, 450);
            this.btn_ThemMT.Name = "btn_ThemMT";
            this.btn_ThemMT.Size = new System.Drawing.Size(102, 40);
            this.btn_ThemMT.TabIndex = 11;
            this.btn_ThemMT.Text = "Thêm";
            this.btn_ThemMT.UseVisualStyleBackColor = false;
            this.btn_ThemMT.Click += new System.EventHandler(this.btn_ThemMT_Click);
            // 
            // btn_ThoatMT
            // 
            this.btn_ThoatMT.BackColor = System.Drawing.Color.Crimson;
            this.btn_ThoatMT.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_ThoatMT.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_ThoatMT.Location = new System.Drawing.Point(153, 450);
            this.btn_ThoatMT.Name = "btn_ThoatMT";
            this.btn_ThoatMT.Size = new System.Drawing.Size(102, 40);
            this.btn_ThoatMT.TabIndex = 12;
            this.btn_ThoatMT.Text = "Thoát";
            this.btn_ThoatMT.UseVisualStyleBackColor = false;
            this.btn_ThoatMT.Click += new System.EventHandler(this.btn_ThoatMT_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(61, 157);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(49, 25);
            this.label6.TabIndex = 14;
            this.label6.Text = "Loại";
            // 
            // cb_LoaiMT
            // 
            this.cb_LoaiMT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_LoaiMT.FormattingEnabled = true;
            this.cb_LoaiMT.Items.AddRange(new object[] {
            "Đang Hoàn Thành ",
            "Đã Hoàn Thành"});
            this.cb_LoaiMT.Location = new System.Drawing.Point(211, 154);
            this.cb_LoaiMT.Name = "cb_LoaiMT";
            this.cb_LoaiMT.Size = new System.Drawing.Size(154, 33);
            this.cb_LoaiMT.TabIndex = 15;
            // 
            // lb_TrangThai
            // 
            this.lb_TrangThai.AutoSize = true;
            this.lb_TrangThai.Location = new System.Drawing.Point(206, 373);
            this.lb_TrangThai.Name = "lb_TrangThai";
            this.lb_TrangThai.Size = new System.Drawing.Size(0, 25);
            this.lb_TrangThai.TabIndex = 16;
            // 
            // ThemMucTieu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 528);
            this.Controls.Add(this.lb_TrangThai);
            this.Controls.Add(this.cb_LoaiMT);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btn_ThoatMT);
            this.Controls.Add(this.btn_ThemMT);
            this.Controls.Add(this.dtp_NgayBD);
            this.Controls.Add(this.dtp_NgayKT);
            this.Controls.Add(this.txt_TienMT);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_TenMT);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ThemMucTieu";
            this.Padding = new System.Windows.Forms.Padding(4, 100, 4, 5);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thêm Mục Tiêu";
            this.Load += new System.EventHandler(this.ThemMucTieu_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_TenMT;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_TienMT;
        private System.Windows.Forms.DateTimePicker dtp_NgayKT;
        private System.Windows.Forms.DateTimePicker dtp_NgayBD;
        private System.Windows.Forms.Button btn_ThemMT;
        private System.Windows.Forms.Button btn_ThoatMT;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cb_LoaiMT;
        private System.Windows.Forms.Label lb_TrangThai;
    }
}