namespace QuanLyChiTieu.Controls
{
    partial class UC_CaiDat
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_XuatBC = new MaterialSkin.Controls.MaterialButton();
            this.btn_DangXuat = new MaterialSkin.Controls.MaterialButton();
            this.lb_TenND = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_XuatBC
            // 
            this.btn_XuatBC.AutoSize = false;
            this.btn_XuatBC.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_XuatBC.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_XuatBC.Depth = 0;
            this.btn_XuatBC.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_XuatBC.HighEmphasis = true;
            this.btn_XuatBC.Icon = null;
            this.btn_XuatBC.Location = new System.Drawing.Point(29, 255);
            this.btn_XuatBC.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_XuatBC.MouseState = MaterialSkin.MouseState.HOVER;
            this.btn_XuatBC.Name = "btn_XuatBC";
            this.btn_XuatBC.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_XuatBC.Size = new System.Drawing.Size(101, 36);
            this.btn_XuatBC.TabIndex = 7;
            this.btn_XuatBC.Text = "Xuất Báo Cáo";
            this.btn_XuatBC.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Text;
            this.btn_XuatBC.UseAccentColor = false;
            this.btn_XuatBC.UseVisualStyleBackColor = true;
            this.btn_XuatBC.Click += new System.EventHandler(this.btn_XuatBC_Click);
            // 
            // btn_DangXuat
            // 
            this.btn_DangXuat.AutoSize = false;
            this.btn_DangXuat.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_DangXuat.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_DangXuat.Depth = 0;
            this.btn_DangXuat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DangXuat.HighEmphasis = true;
            this.btn_DangXuat.Icon = null;
            this.btn_DangXuat.Location = new System.Drawing.Point(29, 303);
            this.btn_DangXuat.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_DangXuat.MouseState = MaterialSkin.MouseState.HOVER;
            this.btn_DangXuat.Name = "btn_DangXuat";
            this.btn_DangXuat.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_DangXuat.Size = new System.Drawing.Size(81, 36);
            this.btn_DangXuat.TabIndex = 9;
            this.btn_DangXuat.Text = "Đăng Xuất";
            this.btn_DangXuat.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Text;
            this.btn_DangXuat.UseAccentColor = false;
            this.btn_DangXuat.UseVisualStyleBackColor = true;
            this.btn_DangXuat.Click += new System.EventHandler(this.btn_DangXuat_Click);
            // 
            // lb_TenND
            // 
            this.lb_TenND.AutoSize = true;
            this.lb_TenND.Font = new System.Drawing.Font("Imprint MT Shadow", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_TenND.Location = new System.Drawing.Point(33, 27);
            this.lb_TenND.Name = "lb_TenND";
            this.lb_TenND.Size = new System.Drawing.Size(0, 27);
            this.lb_TenND.TabIndex = 10;
            // 
            // UC_CaiDat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.lb_TenND);
            this.Controls.Add(this.btn_DangXuat);
            this.Controls.Add(this.btn_XuatBC);
            this.Name = "UC_CaiDat";
            this.Size = new System.Drawing.Size(631, 366);
            this.Load += new System.EventHandler(this.UC_CaiDat_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MaterialSkin.Controls.MaterialButton btn_XuatBC;
        private MaterialSkin.Controls.MaterialButton btn_DangXuat;
        private System.Windows.Forms.Label lb_TenND;
    }
}
