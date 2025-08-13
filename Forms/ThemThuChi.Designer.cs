namespace QuanLyChiTieu.Forms
{
    partial class ThemThuChi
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
            this.lb_TenTC = new System.Windows.Forms.Label();
            this.dtp_NgayTC = new System.Windows.Forms.DateTimePicker();
            this.lb_TienTC = new System.Windows.Forms.Label();
            this.lb_DanhMuc = new System.Windows.Forms.Label();
            this.lb_NgayTC = new System.Windows.Forms.Label();
            this.lb_GhiChu = new System.Windows.Forms.Label();
            this.txt_TienTC = new System.Windows.Forms.TextBox();
            this.cb_DanhMuc = new System.Windows.Forms.ComboBox();
            this.btn_ThemTC = new System.Windows.Forms.Button();
            this.txt_GhiChu = new System.Windows.Forms.TextBox();
            this.btn_ThoatTC = new System.Windows.Forms.Button();
            this.cb_ThuChi = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // lb_TenTC
            // 
            this.lb_TenTC.AutoSize = true;
            this.lb_TenTC.Location = new System.Drawing.Point(48, 121);
            this.lb_TenTC.Name = "lb_TenTC";
            this.lb_TenTC.Size = new System.Drawing.Size(123, 25);
            this.lb_TenTC.TabIndex = 1;
            this.lb_TenTC.Text = "Tên Thu/Chi";
            // 
            // dtp_NgayTC
            // 
            this.dtp_NgayTC.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_NgayTC.Location = new System.Drawing.Point(204, 271);
            this.dtp_NgayTC.Name = "dtp_NgayTC";
            this.dtp_NgayTC.Size = new System.Drawing.Size(150, 30);
            this.dtp_NgayTC.TabIndex = 2;
            // 
            // lb_TienTC
            // 
            this.lb_TienTC.AutoSize = true;
            this.lb_TienTC.Location = new System.Drawing.Point(48, 222);
            this.lb_TienTC.Name = "lb_TienTC";
            this.lb_TienTC.Size = new System.Drawing.Size(51, 25);
            this.lb_TienTC.TabIndex = 6;
            this.lb_TienTC.Text = "Tiền";
            // 
            // lb_DanhMuc
            // 
            this.lb_DanhMuc.AutoSize = true;
            this.lb_DanhMuc.Location = new System.Drawing.Point(48, 168);
            this.lb_DanhMuc.Name = "lb_DanhMuc";
            this.lb_DanhMuc.Size = new System.Drawing.Size(102, 25);
            this.lb_DanhMuc.TabIndex = 7;
            this.lb_DanhMuc.Text = "Danh Mục";
            // 
            // lb_NgayTC
            // 
            this.lb_NgayTC.AutoSize = true;
            this.lb_NgayTC.Location = new System.Drawing.Point(48, 276);
            this.lb_NgayTC.Name = "lb_NgayTC";
            this.lb_NgayTC.Size = new System.Drawing.Size(58, 25);
            this.lb_NgayTC.TabIndex = 8;
            this.lb_NgayTC.Text = "Ngày";
            // 
            // lb_GhiChu
            // 
            this.lb_GhiChu.AutoSize = true;
            this.lb_GhiChu.Location = new System.Drawing.Point(48, 331);
            this.lb_GhiChu.Name = "lb_GhiChu";
            this.lb_GhiChu.Size = new System.Drawing.Size(84, 25);
            this.lb_GhiChu.TabIndex = 9;
            this.lb_GhiChu.Text = "Ghi Chú";
            // 
            // txt_TienTC
            // 
            this.txt_TienTC.Location = new System.Drawing.Point(204, 217);
            this.txt_TienTC.Name = "txt_TienTC";
            this.txt_TienTC.Size = new System.Drawing.Size(197, 30);
            this.txt_TienTC.TabIndex = 10;
            // 
            // cb_DanhMuc
            // 
            this.cb_DanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_DanhMuc.FormattingEnabled = true;
            this.cb_DanhMuc.Location = new System.Drawing.Point(204, 165);
            this.cb_DanhMuc.Name = "cb_DanhMuc";
            this.cb_DanhMuc.Size = new System.Drawing.Size(106, 33);
            this.cb_DanhMuc.TabIndex = 11;
            // 
            // btn_ThemTC
            // 
            this.btn_ThemTC.BackColor = System.Drawing.Color.RoyalBlue;
            this.btn_ThemTC.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_ThemTC.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_ThemTC.Location = new System.Drawing.Point(299, 416);
            this.btn_ThemTC.Name = "btn_ThemTC";
            this.btn_ThemTC.Size = new System.Drawing.Size(102, 40);
            this.btn_ThemTC.TabIndex = 13;
            this.btn_ThemTC.Text = "Thêm";
            this.btn_ThemTC.UseVisualStyleBackColor = false;
            this.btn_ThemTC.Click += new System.EventHandler(this.btn_ThemTC_Click);
            // 
            // txt_GhiChu
            // 
            this.txt_GhiChu.Location = new System.Drawing.Point(204, 328);
            this.txt_GhiChu.Multiline = true;
            this.txt_GhiChu.Name = "txt_GhiChu";
            this.txt_GhiChu.Size = new System.Drawing.Size(197, 30);
            this.txt_GhiChu.TabIndex = 15;
            // 
            // btn_ThoatTC
            // 
            this.btn_ThoatTC.BackColor = System.Drawing.Color.Crimson;
            this.btn_ThoatTC.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_ThoatTC.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_ThoatTC.Location = new System.Drawing.Point(152, 416);
            this.btn_ThoatTC.Name = "btn_ThoatTC";
            this.btn_ThoatTC.Size = new System.Drawing.Size(102, 40);
            this.btn_ThoatTC.TabIndex = 16;
            this.btn_ThoatTC.Text = "Thoát";
            this.btn_ThoatTC.UseVisualStyleBackColor = false;
            this.btn_ThoatTC.Click += new System.EventHandler(this.btn_ThoatTC_Click);
            // 
            // cb_ThuChi
            // 
            this.cb_ThuChi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_ThuChi.FormattingEnabled = true;
            this.cb_ThuChi.Location = new System.Drawing.Point(204, 118);
            this.cb_ThuChi.Name = "cb_ThuChi";
            this.cb_ThuChi.Size = new System.Drawing.Size(106, 33);
            this.cb_ThuChi.TabIndex = 17;
            // 
            // ThemThuChi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(493, 514);
            this.Controls.Add(this.cb_ThuChi);
            this.Controls.Add(this.btn_ThoatTC);
            this.Controls.Add(this.txt_GhiChu);
            this.Controls.Add(this.btn_ThemTC);
            this.Controls.Add(this.cb_DanhMuc);
            this.Controls.Add(this.txt_TienTC);
            this.Controls.Add(this.lb_GhiChu);
            this.Controls.Add(this.lb_NgayTC);
            this.Controls.Add(this.lb_DanhMuc);
            this.Controls.Add(this.lb_TienTC);
            this.Controls.Add(this.dtp_NgayTC);
            this.Controls.Add(this.lb_TenTC);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ThemThuChi";
            this.Padding = new System.Windows.Forms.Padding(4, 100, 4, 5);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thêm Thu Chi";
            this.Load += new System.EventHandler(this.ThemThuChi_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lb_TenTC;
        private System.Windows.Forms.DateTimePicker dtp_NgayTC;
        private System.Windows.Forms.Label lb_TienTC;
        private System.Windows.Forms.Label lb_DanhMuc;
        private System.Windows.Forms.Label lb_NgayTC;
        private System.Windows.Forms.Label lb_GhiChu;
        private System.Windows.Forms.TextBox txt_TienTC;
        private System.Windows.Forms.ComboBox cb_DanhMuc;
        private System.Windows.Forms.Button btn_ThemTC;
        private System.Windows.Forms.TextBox txt_GhiChu;
        private System.Windows.Forms.Button btn_ThoatTC;
        private System.Windows.Forms.ComboBox cb_ThuChi;
    }
}