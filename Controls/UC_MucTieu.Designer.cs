namespace QuanLyChiTieu.Controls
{
    partial class UC_MucTieu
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
            this.components = new System.ComponentModel.Container();
            this.lv_MucTieu = new MaterialSkin.Controls.MaterialListView();
            this.cl_MaMT = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cl_TenMT = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cl_LoaiMT = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cl_TienMT = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cl_NgayBD = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cl_NgayKT = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cl_TrangThaiMT = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cms_MucTieu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolThemMT = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolSuaMT = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolXoaMT = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolLamMoi = new System.Windows.Forms.ToolStripMenuItem();
            this.cms_MucTieu.SuspendLayout();
            this.SuspendLayout();
            // 
            // lv_MucTieu
            // 
            this.lv_MucTieu.AutoSizeTable = false;
            this.lv_MucTieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lv_MucTieu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lv_MucTieu.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.cl_MaMT,
            this.cl_TenMT,
            this.cl_LoaiMT,
            this.cl_TienMT,
            this.cl_NgayBD,
            this.cl_NgayKT,
            this.cl_TrangThaiMT});
            this.lv_MucTieu.ContextMenuStrip = this.cms_MucTieu;
            this.lv_MucTieu.Depth = 0;
            this.lv_MucTieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_MucTieu.FullRowSelect = true;
            this.lv_MucTieu.HideSelection = false;
            this.lv_MucTieu.Location = new System.Drawing.Point(0, 0);
            this.lv_MucTieu.MinimumSize = new System.Drawing.Size(200, 100);
            this.lv_MucTieu.MouseLocation = new System.Drawing.Point(-1, -1);
            this.lv_MucTieu.MouseState = MaterialSkin.MouseState.OUT;
            this.lv_MucTieu.Name = "lv_MucTieu";
            this.lv_MucTieu.OwnerDraw = true;
            this.lv_MucTieu.Size = new System.Drawing.Size(867, 424);
            this.lv_MucTieu.TabIndex = 0;
            this.lv_MucTieu.UseCompatibleStateImageBehavior = false;
            this.lv_MucTieu.View = System.Windows.Forms.View.Details;
            // 
            // cl_MaMT
            // 
            this.cl_MaMT.Text = "Mã";
            this.cl_MaMT.Width = 100;
            // 
            // cl_TenMT
            // 
            this.cl_TenMT.Text = "Tên";
            this.cl_TenMT.Width = 160;
            // 
            // cl_LoaiMT
            // 
            this.cl_LoaiMT.Text = "Loại";
            this.cl_LoaiMT.Width = 100;
            // 
            // cl_TienMT
            // 
            this.cl_TienMT.Text = "Tiền";
            this.cl_TienMT.Width = 160;
            // 
            // cl_NgayBD
            // 
            this.cl_NgayBD.Text = "Ngày Bắt Đầu";
            this.cl_NgayBD.Width = 150;
            // 
            // cl_NgayKT
            // 
            this.cl_NgayKT.Text = "Ngày Kết Thúc";
            this.cl_NgayKT.Width = 150;
            // 
            // cl_TrangThaiMT
            // 
            this.cl_TrangThaiMT.Text = "Trạng Thái";
            this.cl_TrangThaiMT.Width = 220;
            // 
            // cms_MucTieu
            // 
            this.cms_MucTieu.BackColor = System.Drawing.SystemColors.Window;
            this.cms_MucTieu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cms_MucTieu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolThemMT,
            this.ToolSuaMT,
            this.ToolXoaMT,
            this.ToolLamMoi});
            this.cms_MucTieu.Name = "cms_MucTieu";
            this.cms_MucTieu.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.cms_MucTieu.Size = new System.Drawing.Size(145, 100);
            // 
            // ToolThemMT
            // 
            this.ToolThemMT.Name = "ToolThemMT";
            this.ToolThemMT.Size = new System.Drawing.Size(144, 24);
            this.ToolThemMT.Text = "Thêm";
            this.ToolThemMT.Click += new System.EventHandler(this.ToolThemMT_Click);
            // 
            // ToolSuaMT
            // 
            this.ToolSuaMT.Name = "ToolSuaMT";
            this.ToolSuaMT.Size = new System.Drawing.Size(144, 24);
            this.ToolSuaMT.Text = "Chỉnh Sửa";
            this.ToolSuaMT.Click += new System.EventHandler(this.ToolSuaMT_Click);
            // 
            // ToolXoaMT
            // 
            this.ToolXoaMT.Name = "ToolXoaMT";
            this.ToolXoaMT.Size = new System.Drawing.Size(144, 24);
            this.ToolXoaMT.Text = "Xóa";
            this.ToolXoaMT.Click += new System.EventHandler(this.ToolXoaMT_Click);
            // 
            // ToolLamMoi
            // 
            this.ToolLamMoi.Name = "ToolLamMoi";
            this.ToolLamMoi.Size = new System.Drawing.Size(144, 24);
            this.ToolLamMoi.Text = "Làm Mới";
            this.ToolLamMoi.Click += new System.EventHandler(this.ToolLamMoi_Click);
            // 
            // UC_MucTieu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lv_MucTieu);
            this.Name = "UC_MucTieu";
            this.Size = new System.Drawing.Size(867, 424);
            this.Load += new System.EventHandler(this.UC_MucTieu_Load);
            this.cms_MucTieu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ColumnHeader cl_TenMT;
        private System.Windows.Forms.ColumnHeader cl_TienMT;
        private System.Windows.Forms.ColumnHeader cl_TrangThaiMT;
        private System.Windows.Forms.ColumnHeader cl_NgayBD;
        private System.Windows.Forms.ColumnHeader cl_NgayKT;
        public MaterialSkin.Controls.MaterialListView lv_MucTieu;
        private System.Windows.Forms.ContextMenuStrip cms_MucTieu;
        private System.Windows.Forms.ToolStripMenuItem ToolThemMT;
        private System.Windows.Forms.ToolStripMenuItem ToolSuaMT;
        private System.Windows.Forms.ToolStripMenuItem ToolXoaMT;
        private System.Windows.Forms.ColumnHeader cl_MaMT;
        private System.Windows.Forms.ColumnHeader cl_LoaiMT;
        private System.Windows.Forms.ToolStripMenuItem ToolLamMoi;
    }
}
