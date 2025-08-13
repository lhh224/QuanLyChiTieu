namespace QuanLyChiTieu.Forms
{
    partial class FormDangNhap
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
            this.lb_TenDN = new System.Windows.Forms.Label();
            this.lb_MatKhau = new System.Windows.Forms.Label();
            this.txt_MatKhau = new System.Windows.Forms.TextBox();
            this.txt_TaiKhoan = new System.Windows.Forms.TextBox();
            this.btn_DangNhap = new MaterialSkin.Controls.MaterialButton();
            this.btn_Thoat = new MaterialSkin.Controls.MaterialButton();
            this.btn_DangKyCT = new MaterialSkin.Controls.MaterialButton();
            this.SuspendLayout();
            // 
            // lb_TenDN
            // 
            this.lb_TenDN.AutoSize = true;
            this.lb_TenDN.Location = new System.Drawing.Point(62, 107);
            this.lb_TenDN.Name = "lb_TenDN";
            this.lb_TenDN.Size = new System.Drawing.Size(93, 22);
            this.lb_TenDN.TabIndex = 0;
            this.lb_TenDN.Text = "Tài Khoản";
            // 
            // lb_MatKhau
            // 
            this.lb_MatKhau.AutoSize = true;
            this.lb_MatKhau.Location = new System.Drawing.Point(62, 178);
            this.lb_MatKhau.Name = "lb_MatKhau";
            this.lb_MatKhau.Size = new System.Drawing.Size(87, 22);
            this.lb_MatKhau.TabIndex = 1;
            this.lb_MatKhau.Text = "Mật Khẩu";
            // 
            // txt_MatKhau
            // 
            this.txt_MatKhau.Location = new System.Drawing.Point(176, 178);
            this.txt_MatKhau.Name = "txt_MatKhau";
            this.txt_MatKhau.PasswordChar = '*';
            this.txt_MatKhau.Size = new System.Drawing.Size(239, 30);
            this.txt_MatKhau.TabIndex = 2;
            // 
            // txt_TaiKhoan
            // 
            this.txt_TaiKhoan.Location = new System.Drawing.Point(176, 104);
            this.txt_TaiKhoan.Name = "txt_TaiKhoan";
            this.txt_TaiKhoan.Size = new System.Drawing.Size(239, 30);
            this.txt_TaiKhoan.TabIndex = 3;
            // 
            // btn_DangNhap
            // 
            this.btn_DangNhap.AutoSize = false;
            this.btn_DangNhap.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_DangNhap.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_DangNhap.Depth = 0;
            this.btn_DangNhap.HighEmphasis = true;
            this.btn_DangNhap.Icon = null;
            this.btn_DangNhap.Location = new System.Drawing.Point(176, 260);
            this.btn_DangNhap.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_DangNhap.MouseState = MaterialSkin.MouseState.HOVER;
            this.btn_DangNhap.Name = "btn_DangNhap";
            this.btn_DangNhap.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_DangNhap.Size = new System.Drawing.Size(106, 36);
            this.btn_DangNhap.TabIndex = 4;
            this.btn_DangNhap.Text = "Đăng Nhập";
            this.btn_DangNhap.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_DangNhap.UseAccentColor = false;
            this.btn_DangNhap.UseVisualStyleBackColor = true;
            this.btn_DangNhap.Click += new System.EventHandler(this.btn_DangNhap_Click);
            // 
            // btn_Thoat
            // 
            this.btn_Thoat.AutoSize = false;
            this.btn_Thoat.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_Thoat.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_Thoat.Depth = 0;
            this.btn_Thoat.HighEmphasis = true;
            this.btn_Thoat.Icon = null;
            this.btn_Thoat.Location = new System.Drawing.Point(321, 260);
            this.btn_Thoat.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_Thoat.MouseState = MaterialSkin.MouseState.HOVER;
            this.btn_Thoat.Name = "btn_Thoat";
            this.btn_Thoat.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_Thoat.Size = new System.Drawing.Size(106, 36);
            this.btn_Thoat.TabIndex = 5;
            this.btn_Thoat.Text = "Thoát";
            this.btn_Thoat.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_Thoat.UseAccentColor = true;
            this.btn_Thoat.UseVisualStyleBackColor = true;
            this.btn_Thoat.Click += new System.EventHandler(this.btn_Thoat_Click);
            // 
            // btn_DangKyCT
            // 
            this.btn_DangKyCT.AutoSize = false;
            this.btn_DangKyCT.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_DangKyCT.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_DangKyCT.Depth = 0;
            this.btn_DangKyCT.HighEmphasis = true;
            this.btn_DangKyCT.Icon = null;
            this.btn_DangKyCT.Location = new System.Drawing.Point(321, 212);
            this.btn_DangKyCT.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_DangKyCT.MouseState = MaterialSkin.MouseState.HOVER;
            this.btn_DangKyCT.Name = "btn_DangKyCT";
            this.btn_DangKyCT.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_DangKyCT.Size = new System.Drawing.Size(106, 36);
            this.btn_DangKyCT.TabIndex = 6;
            this.btn_DangKyCT.Text = "Đăng Ký";
            this.btn_DangKyCT.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Text;
            this.btn_DangKyCT.UseAccentColor = false;
            this.btn_DangKyCT.UseVisualStyleBackColor = true;
            this.btn_DangKyCT.Click += new System.EventHandler(this.btn_DangKyCT_Click);
            // 
            // FormDangNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(488, 331);
            this.Controls.Add(this.btn_DangKyCT);
            this.Controls.Add(this.btn_Thoat);
            this.Controls.Add(this.btn_DangNhap);
            this.Controls.Add(this.txt_TaiKhoan);
            this.Controls.Add(this.txt_MatKhau);
            this.Controls.Add(this.lb_MatKhau);
            this.Controls.Add(this.lb_TenDN);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormDangNhap";
            this.Padding = new System.Windows.Forms.Padding(4, 88, 4, 4);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng Nhập";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lb_TenDN;
        private System.Windows.Forms.Label lb_MatKhau;
        private System.Windows.Forms.TextBox txt_MatKhau;
        private System.Windows.Forms.TextBox txt_TaiKhoan;
        private MaterialSkin.Controls.MaterialButton btn_DangNhap;
        private MaterialSkin.Controls.MaterialButton btn_Thoat;
        private MaterialSkin.Controls.MaterialButton btn_DangKyCT;
    }
}