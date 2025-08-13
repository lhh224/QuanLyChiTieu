namespace QuanLyChiTieu.Forms
{
    partial class FormDangKy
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
            this.lb_TenTK = new System.Windows.Forms.Label();
            this.txt_TenTK = new System.Windows.Forms.TextBox();
            this.txt_MatKhauDK = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_DangKy = new MaterialSkin.Controls.MaterialButton();
            this.btn_ThoatDK = new MaterialSkin.Controls.MaterialButton();
            this.SuspendLayout();
            // 
            // lb_TenTK
            // 
            this.lb_TenTK.AutoSize = true;
            this.lb_TenTK.Location = new System.Drawing.Point(48, 113);
            this.lb_TenTK.Name = "lb_TenTK";
            this.lb_TenTK.Size = new System.Drawing.Size(128, 22);
            this.lb_TenTK.TabIndex = 2;
            this.lb_TenTK.Text = "Tên Tài Khoản";
            // 
            // txt_TenTK
            // 
            this.txt_TenTK.Location = new System.Drawing.Point(197, 110);
            this.txt_TenTK.Name = "txt_TenTK";
            this.txt_TenTK.Size = new System.Drawing.Size(228, 30);
            this.txt_TenTK.TabIndex = 3;
            // 
            // txt_MatKhauDK
            // 
            this.txt_MatKhauDK.Location = new System.Drawing.Point(197, 167);
            this.txt_MatKhauDK.Name = "txt_MatKhauDK";
            this.txt_MatKhauDK.Size = new System.Drawing.Size(228, 30);
            this.txt_MatKhauDK.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(48, 170);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 22);
            this.label1.TabIndex = 7;
            this.label1.Text = "Mật Khẩu";
            // 
            // btn_DangKy
            // 
            this.btn_DangKy.AutoSize = false;
            this.btn_DangKy.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_DangKy.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_DangKy.Depth = 0;
            this.btn_DangKy.HighEmphasis = true;
            this.btn_DangKy.Icon = null;
            this.btn_DangKy.Location = new System.Drawing.Point(197, 228);
            this.btn_DangKy.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_DangKy.MouseState = MaterialSkin.MouseState.HOVER;
            this.btn_DangKy.Name = "btn_DangKy";
            this.btn_DangKy.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_DangKy.Size = new System.Drawing.Size(108, 36);
            this.btn_DangKy.TabIndex = 8;
            this.btn_DangKy.Text = "Đăng Ký";
            this.btn_DangKy.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_DangKy.UseAccentColor = false;
            this.btn_DangKy.UseVisualStyleBackColor = true;
            this.btn_DangKy.Click += new System.EventHandler(this.btn_DangKy_Click);
            // 
            // btn_ThoatDK
            // 
            this.btn_ThoatDK.AutoSize = false;
            this.btn_ThoatDK.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_ThoatDK.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_ThoatDK.Depth = 0;
            this.btn_ThoatDK.HighEmphasis = true;
            this.btn_ThoatDK.Icon = null;
            this.btn_ThoatDK.Location = new System.Drawing.Point(317, 228);
            this.btn_ThoatDK.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_ThoatDK.MouseState = MaterialSkin.MouseState.HOVER;
            this.btn_ThoatDK.Name = "btn_ThoatDK";
            this.btn_ThoatDK.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_ThoatDK.Size = new System.Drawing.Size(108, 36);
            this.btn_ThoatDK.TabIndex = 9;
            this.btn_ThoatDK.Text = "Thoát";
            this.btn_ThoatDK.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_ThoatDK.UseAccentColor = true;
            this.btn_ThoatDK.UseVisualStyleBackColor = true;
            this.btn_ThoatDK.Click += new System.EventHandler(this.btn_ThoatDK_Click);
            // 
            // FormDangKy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(522, 310);
            this.Controls.Add(this.btn_ThoatDK);
            this.Controls.Add(this.btn_DangKy);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_MatKhauDK);
            this.Controls.Add(this.txt_TenTK);
            this.Controls.Add(this.lb_TenTK);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormDangKy";
            this.Padding = new System.Windows.Forms.Padding(4, 88, 4, 4);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng Ký";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lb_TenTK;
        private System.Windows.Forms.TextBox txt_TenTK;
        private System.Windows.Forms.TextBox txt_MatKhauDK;
        private System.Windows.Forms.Label label1;
        private MaterialSkin.Controls.MaterialButton btn_DangKy;
        private MaterialSkin.Controls.MaterialButton btn_ThoatDK;
    }
}