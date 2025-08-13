namespace QuanLyChiTieu.Forms
{
    partial class SuaThuChi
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
            this.cb_ThuChi = new System.Windows.Forms.ComboBox();
            this.btn_ThoatTC = new System.Windows.Forms.Button();
            this.txt_GhiChu = new System.Windows.Forms.TextBox();
            this.btn_SuaTC = new System.Windows.Forms.Button();
            this.cb_DanhMuc = new System.Windows.Forms.ComboBox();
            this.txt_TienTC = new System.Windows.Forms.TextBox();
            this.lb_GhiChu = new System.Windows.Forms.Label();
            this.lb_NgayTC = new System.Windows.Forms.Label();
            this.lb_DanhMuc = new System.Windows.Forms.Label();
            this.lb_TienTC = new System.Windows.Forms.Label();
            this.dtp_NgayTC = new System.Windows.Forms.DateTimePicker();
            this.lb_TenTC = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cb_ThuChi
            // 
            this.cb_ThuChi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_ThuChi.FormattingEnabled = true;
            this.cb_ThuChi.Location = new System.Drawing.Point(204, 126);
            this.cb_ThuChi.Name = "cb_ThuChi";
            this.cb_ThuChi.Size = new System.Drawing.Size(106, 33);
            this.cb_ThuChi.TabIndex = 29;
            // 
            // btn_ThoatTC
            // 
            this.btn_ThoatTC.BackColor = System.Drawing.Color.Crimson;
            this.btn_ThoatTC.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_ThoatTC.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_ThoatTC.Location = new System.Drawing.Point(89, 424);
            this.btn_ThoatTC.Name = "btn_ThoatTC";
            this.btn_ThoatTC.Size = new System.Drawing.Size(123, 40);
            this.btn_ThoatTC.TabIndex = 28;
            this.btn_ThoatTC.Text = "Thoát";
            this.btn_ThoatTC.UseVisualStyleBackColor = false;
            this.btn_ThoatTC.Click += new System.EventHandler(this.btn_ThoatTC_Click);
            // 
            // txt_GhiChu
            // 
            this.txt_GhiChu.Location = new System.Drawing.Point(204, 336);
            this.txt_GhiChu.Multiline = true;
            this.txt_GhiChu.Name = "txt_GhiChu";
            this.txt_GhiChu.Size = new System.Drawing.Size(197, 30);
            this.txt_GhiChu.TabIndex = 27;
            // 
            // btn_SuaTC
            // 
            this.btn_SuaTC.BackColor = System.Drawing.Color.RoyalBlue;
            this.btn_SuaTC.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_SuaTC.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_SuaTC.Location = new System.Drawing.Point(275, 424);
            this.btn_SuaTC.Name = "btn_SuaTC";
            this.btn_SuaTC.Size = new System.Drawing.Size(126, 40);
            this.btn_SuaTC.TabIndex = 26;
            this.btn_SuaTC.Text = "Chỉnh Sửa";
            this.btn_SuaTC.UseVisualStyleBackColor = false;
            this.btn_SuaTC.Click += new System.EventHandler(this.btn_SuaTC_Click);
            // 
            // cb_DanhMuc
            // 
            this.cb_DanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_DanhMuc.FormattingEnabled = true;
            this.cb_DanhMuc.Location = new System.Drawing.Point(204, 173);
            this.cb_DanhMuc.Name = "cb_DanhMuc";
            this.cb_DanhMuc.Size = new System.Drawing.Size(106, 33);
            this.cb_DanhMuc.TabIndex = 25;
            // 
            // txt_TienTC
            // 
            this.txt_TienTC.Location = new System.Drawing.Point(204, 225);
            this.txt_TienTC.Name = "txt_TienTC";
            this.txt_TienTC.Size = new System.Drawing.Size(197, 30);
            this.txt_TienTC.TabIndex = 24;
            // 
            // lb_GhiChu
            // 
            this.lb_GhiChu.AutoSize = true;
            this.lb_GhiChu.Location = new System.Drawing.Point(48, 339);
            this.lb_GhiChu.Name = "lb_GhiChu";
            this.lb_GhiChu.Size = new System.Drawing.Size(84, 25);
            this.lb_GhiChu.TabIndex = 23;
            this.lb_GhiChu.Text = "Ghi Chú";
            // 
            // lb_NgayTC
            // 
            this.lb_NgayTC.AutoSize = true;
            this.lb_NgayTC.Location = new System.Drawing.Point(48, 284);
            this.lb_NgayTC.Name = "lb_NgayTC";
            this.lb_NgayTC.Size = new System.Drawing.Size(58, 25);
            this.lb_NgayTC.TabIndex = 22;
            this.lb_NgayTC.Text = "Ngày";
            // 
            // lb_DanhMuc
            // 
            this.lb_DanhMuc.AutoSize = true;
            this.lb_DanhMuc.Location = new System.Drawing.Point(48, 176);
            this.lb_DanhMuc.Name = "lb_DanhMuc";
            this.lb_DanhMuc.Size = new System.Drawing.Size(102, 25);
            this.lb_DanhMuc.TabIndex = 21;
            this.lb_DanhMuc.Text = "Danh Mục";
            // 
            // lb_TienTC
            // 
            this.lb_TienTC.AutoSize = true;
            this.lb_TienTC.Location = new System.Drawing.Point(48, 230);
            this.lb_TienTC.Name = "lb_TienTC";
            this.lb_TienTC.Size = new System.Drawing.Size(51, 25);
            this.lb_TienTC.TabIndex = 20;
            this.lb_TienTC.Text = "Tiền";
            // 
            // dtp_NgayTC
            // 
            this.dtp_NgayTC.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_NgayTC.Location = new System.Drawing.Point(204, 279);
            this.dtp_NgayTC.Name = "dtp_NgayTC";
            this.dtp_NgayTC.Size = new System.Drawing.Size(150, 30);
            this.dtp_NgayTC.TabIndex = 19;
            // 
            // lb_TenTC
            // 
            this.lb_TenTC.AutoSize = true;
            this.lb_TenTC.Location = new System.Drawing.Point(48, 129);
            this.lb_TenTC.Name = "lb_TenTC";
            this.lb_TenTC.Size = new System.Drawing.Size(123, 25);
            this.lb_TenTC.TabIndex = 18;
            this.lb_TenTC.Text = "Tên Thu/Chi";
            // 
            // SuaThuChi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(493, 514);
            this.Controls.Add(this.cb_ThuChi);
            this.Controls.Add(this.btn_ThoatTC);
            this.Controls.Add(this.txt_GhiChu);
            this.Controls.Add(this.btn_SuaTC);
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
            this.Name = "SuaThuChi";
            this.Padding = new System.Windows.Forms.Padding(4, 100, 4, 5);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sửa Thu Chi";
            this.Load += new System.EventHandler(this.SuaThuChi_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.ComboBox cb_ThuChi;
        public System.Windows.Forms.Button btn_ThoatTC;
        public System.Windows.Forms.TextBox txt_GhiChu;
        public System.Windows.Forms.Button btn_SuaTC;
        public System.Windows.Forms.ComboBox cb_DanhMuc;
        public System.Windows.Forms.TextBox txt_TienTC;
        public System.Windows.Forms.Label lb_GhiChu;
        public System.Windows.Forms.Label lb_NgayTC;
        public System.Windows.Forms.Label lb_DanhMuc;
        public System.Windows.Forms.Label lb_TienTC;
        public System.Windows.Forms.DateTimePicker dtp_NgayTC;
        public System.Windows.Forms.Label lb_TenTC;
    }
}