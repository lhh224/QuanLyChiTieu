namespace QuanLyChiTieu.Forms
{
    partial class ThemDanhMuc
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
            this.txt_TenDM = new System.Windows.Forms.TextBox();
            this.btn_ThemDM = new System.Windows.Forms.Button();
            this.btn_ThoatDM = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(65, 144);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tên";
            // 
            // txt_TenDM
            // 
            this.txt_TenDM.Location = new System.Drawing.Point(139, 141);
            this.txt_TenDM.Name = "txt_TenDM";
            this.txt_TenDM.Size = new System.Drawing.Size(199, 30);
            this.txt_TenDM.TabIndex = 1;
            // 
            // btn_ThemDM
            // 
            this.btn_ThemDM.BackColor = System.Drawing.Color.RoyalBlue;
            this.btn_ThemDM.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_ThemDM.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_ThemDM.Location = new System.Drawing.Point(236, 223);
            this.btn_ThemDM.Name = "btn_ThemDM";
            this.btn_ThemDM.Size = new System.Drawing.Size(102, 40);
            this.btn_ThemDM.TabIndex = 2;
            this.btn_ThemDM.Text = "Thêm";
            this.btn_ThemDM.UseVisualStyleBackColor = false;
            this.btn_ThemDM.Click += new System.EventHandler(this.btn_ThemDM_Click);
            // 
            // btn_ThoatDM
            // 
            this.btn_ThoatDM.BackColor = System.Drawing.Color.Crimson;
            this.btn_ThoatDM.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_ThoatDM.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_ThoatDM.Location = new System.Drawing.Point(70, 223);
            this.btn_ThoatDM.Name = "btn_ThoatDM";
            this.btn_ThoatDM.Size = new System.Drawing.Size(102, 40);
            this.btn_ThoatDM.TabIndex = 3;
            this.btn_ThoatDM.Text = "Thoát";
            this.btn_ThoatDM.UseVisualStyleBackColor = false;
            this.btn_ThoatDM.Click += new System.EventHandler(this.btn_ThoatDM_Click);
            // 
            // ThemDanhMuc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(397, 339);
            this.Controls.Add(this.btn_ThoatDM);
            this.Controls.Add(this.btn_ThemDM);
            this.Controls.Add(this.txt_TenDM);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ThemDanhMuc";
            this.Padding = new System.Windows.Forms.Padding(4, 100, 4, 5);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thêm Danh Mục";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_TenDM;
        private System.Windows.Forms.Button btn_ThemDM;
        private System.Windows.Forms.Button btn_ThoatDM;
    }
}