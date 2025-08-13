namespace QuanLyChiTieu.Forms
{
    partial class FormChinh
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormChinh));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.tc_ThuChi = new MaterialSkin.Controls.MaterialTabControl();
            this.tp_Home = new System.Windows.Forms.TabPage();
            this.tp_DanhMuc = new System.Windows.Forms.TabPage();
            this.tp_MucTieu = new System.Windows.Forms.TabPage();
            this.tp_ThongKe = new System.Windows.Forms.TabPage();
            this.p_CaiDat = new System.Windows.Forms.TabPage();
            this.panelCaiDat = new System.Windows.Forms.Panel();
            this.tc_ThuChi.SuspendLayout();
            this.p_CaiDat.SuspendLayout();
            this.SuspendLayout();
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "icons8-circle-chart-32.png");
            this.imageList1.Images.SetKeyName(1, "icons8-pencil-32.png");
            this.imageList1.Images.SetKeyName(2, "icons8-setting-32.png");
            this.imageList1.Images.SetKeyName(3, "icons8-category-32.png");
            this.imageList1.Images.SetKeyName(4, "icons8-home-32.png");
            // 
            // tc_ThuChi
            // 
            this.tc_ThuChi.Controls.Add(this.tp_Home);
            this.tc_ThuChi.Controls.Add(this.tp_DanhMuc);
            this.tc_ThuChi.Controls.Add(this.tp_MucTieu);
            this.tc_ThuChi.Controls.Add(this.tp_ThongKe);
            this.tc_ThuChi.Controls.Add(this.p_CaiDat);
            this.tc_ThuChi.Depth = 0;
            this.tc_ThuChi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tc_ThuChi.ImageList = this.imageList1;
            this.tc_ThuChi.Location = new System.Drawing.Point(4, 65);
            this.tc_ThuChi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tc_ThuChi.MouseState = MaterialSkin.MouseState.HOVER;
            this.tc_ThuChi.Multiline = true;
            this.tc_ThuChi.Name = "tc_ThuChi";
            this.tc_ThuChi.SelectedIndex = 0;
            this.tc_ThuChi.Size = new System.Drawing.Size(1176, 462);
            this.tc_ThuChi.TabIndex = 1;
            // 
            // tp_Home
            // 
            this.tp_Home.BackColor = System.Drawing.SystemColors.Window;
            this.tp_Home.ForeColor = System.Drawing.SystemColors.WindowText;
            this.tp_Home.ImageKey = "icons8-home-32.png";
            this.tp_Home.Location = new System.Drawing.Point(4, 34);
            this.tp_Home.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tp_Home.Name = "tp_Home";
            this.tp_Home.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tp_Home.Size = new System.Drawing.Size(1168, 424);
            this.tp_Home.TabIndex = 2;
            this.tp_Home.Text = "Trang Chủ";
            // 
            // tp_DanhMuc
            // 
            this.tp_DanhMuc.ImageKey = "icons8-category-32.png";
            this.tp_DanhMuc.Location = new System.Drawing.Point(4, 34);
            this.tp_DanhMuc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tp_DanhMuc.Name = "tp_DanhMuc";
            this.tp_DanhMuc.Size = new System.Drawing.Size(1168, 424);
            this.tp_DanhMuc.TabIndex = 3;
            this.tp_DanhMuc.Text = "Danh Mục";
            this.tp_DanhMuc.UseVisualStyleBackColor = true;
            // 
            // tp_MucTieu
            // 
            this.tp_MucTieu.ImageKey = "icons8-pencil-32.png";
            this.tp_MucTieu.Location = new System.Drawing.Point(4, 34);
            this.tp_MucTieu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tp_MucTieu.Name = "tp_MucTieu";
            this.tp_MucTieu.Size = new System.Drawing.Size(1168, 424);
            this.tp_MucTieu.TabIndex = 4;
            this.tp_MucTieu.Text = "Mục Tiêu";
            this.tp_MucTieu.UseVisualStyleBackColor = true;
            // 
            // tp_ThongKe
            // 
            this.tp_ThongKe.ImageKey = "icons8-circle-chart-32.png";
            this.tp_ThongKe.Location = new System.Drawing.Point(4, 34);
            this.tp_ThongKe.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tp_ThongKe.Name = "tp_ThongKe";
            this.tp_ThongKe.Size = new System.Drawing.Size(1168, 424);
            this.tp_ThongKe.TabIndex = 5;
            this.tp_ThongKe.Text = "Thống Kê";
            this.tp_ThongKe.UseVisualStyleBackColor = true;
            // 
            // p_CaiDat
            // 
            this.p_CaiDat.Controls.Add(this.panelCaiDat);
            this.p_CaiDat.ImageKey = "icons8-setting-32.png";
            this.p_CaiDat.Location = new System.Drawing.Point(4, 34);
            this.p_CaiDat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.p_CaiDat.Name = "p_CaiDat";
            this.p_CaiDat.Size = new System.Drawing.Size(1168, 424);
            this.p_CaiDat.TabIndex = 6;
            this.p_CaiDat.Text = "Cài Đặt";
            this.p_CaiDat.UseVisualStyleBackColor = true;
            // 
            // panelCaiDat
            // 
            this.panelCaiDat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCaiDat.Location = new System.Drawing.Point(0, 0);
            this.panelCaiDat.Name = "panelCaiDat";
            this.panelCaiDat.Size = new System.Drawing.Size(1168, 424);
            this.panelCaiDat.TabIndex = 0;
            // 
            // FormChinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(1184, 532);
            this.Controls.Add(this.tc_ThuChi);
            this.DrawerAutoShow = true;
            this.DrawerShowIconsWhenHidden = true;
            this.DrawerTabControl = this.tc_ThuChi;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.WindowText;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FormChinh";
            this.Padding = new System.Windows.Forms.Padding(4, 65, 4, 5);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FormChinh_Load);
            this.tc_ThuChi.ResumeLayout(false);
            this.p_CaiDat.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ImageList imageList1;
        private MaterialSkin.Controls.MaterialTabControl tc_ThuChi;
        private System.Windows.Forms.TabPage tp_Home;
        private System.Windows.Forms.TabPage tp_DanhMuc;
        private System.Windows.Forms.TabPage tp_MucTieu;
        private System.Windows.Forms.TabPage tp_ThongKe;
        private System.Windows.Forms.TabPage p_CaiDat;             
        private System.Windows.Forms.Panel panelCaiDat;
        
    }
}