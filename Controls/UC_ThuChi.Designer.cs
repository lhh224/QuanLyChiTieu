namespace QuanLyChiTieu.Controls
{
    partial class UC_ThuChi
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
            this.cms_ThuChi = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolThemTC = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolSuaTC = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolXoaTC = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolLamMoi = new System.Windows.Forms.ToolStripMenuItem();
            this.lv_ThuChi = new MaterialSkin.Controls.MaterialListView();
            this.cl_MaTC = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cl_DanhMucTC = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cl_TenTC = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cl_TienTC = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cl_NgayTC = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cl_GhiChu = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cms_ThuChi.SuspendLayout();
            this.SuspendLayout();
            // 
            // cms_ThuChi
            // 
            this.cms_ThuChi.BackColor = System.Drawing.SystemColors.Window;
            this.cms_ThuChi.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cms_ThuChi.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolThemTC,
            this.ToolSuaTC,
            this.ToolXoaTC,
            this.ToolLamMoi});
            this.cms_ThuChi.Name = "contextMenuStrip1";
            this.cms_ThuChi.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.cms_ThuChi.Size = new System.Drawing.Size(145, 100);
            // 
            // ToolThemTC
            // 
            this.ToolThemTC.Name = "ToolThemTC";
            this.ToolThemTC.Size = new System.Drawing.Size(144, 24);
            this.ToolThemTC.Text = "Thêm";
            this.ToolThemTC.Click += new System.EventHandler(this.ToolThemTC_Click);
            // 
            // ToolSuaTC
            // 
            this.ToolSuaTC.Name = "ToolSuaTC";
            this.ToolSuaTC.Size = new System.Drawing.Size(144, 24);
            this.ToolSuaTC.Text = "Chỉnh Sửa";
            this.ToolSuaTC.Click += new System.EventHandler(this.ToolSuaTC_Click);
            // 
            // ToolXoaTC
            // 
            this.ToolXoaTC.Name = "ToolXoaTC";
            this.ToolXoaTC.Size = new System.Drawing.Size(144, 24);
            this.ToolXoaTC.Text = "Xóa";
            this.ToolXoaTC.Click += new System.EventHandler(this.ToolXoaTC_Click);
            // 
            // ToolLamMoi
            // 
            this.ToolLamMoi.Name = "ToolLamMoi";
            this.ToolLamMoi.Size = new System.Drawing.Size(144, 24);
            this.ToolLamMoi.Text = "Làm Mới";
            this.ToolLamMoi.Click += new System.EventHandler(this.ToolLamMoi_Click);
            // 
            // lv_ThuChi
            // 
            this.lv_ThuChi.AutoSizeTable = false;
            this.lv_ThuChi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lv_ThuChi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lv_ThuChi.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.cl_MaTC,
            this.cl_DanhMucTC,
            this.cl_TenTC,
            this.cl_TienTC,
            this.cl_NgayTC,
            this.cl_GhiChu});
            this.lv_ThuChi.ContextMenuStrip = this.cms_ThuChi;
            this.lv_ThuChi.Depth = 0;
            this.lv_ThuChi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_ThuChi.FullRowSelect = true;
            this.lv_ThuChi.HideSelection = false;
            this.lv_ThuChi.Location = new System.Drawing.Point(0, 0);
            this.lv_ThuChi.Margin = new System.Windows.Forms.Padding(4);
            this.lv_ThuChi.MinimumSize = new System.Drawing.Size(200, 100);
            this.lv_ThuChi.MouseLocation = new System.Drawing.Point(-1, -1);
            this.lv_ThuChi.MouseState = MaterialSkin.MouseState.OUT;
            this.lv_ThuChi.Name = "lv_ThuChi";
            this.lv_ThuChi.OwnerDraw = true;
            this.lv_ThuChi.Size = new System.Drawing.Size(890, 424);
            this.lv_ThuChi.TabIndex = 1;
            this.lv_ThuChi.UseCompatibleStateImageBehavior = false;
            this.lv_ThuChi.View = System.Windows.Forms.View.Details;
            // 
            // cl_MaTC
            // 
            this.cl_MaTC.Text = "Mã";
            this.cl_MaTC.Width = 80;
            // 
            // cl_DanhMucTC
            // 
            this.cl_DanhMucTC.Text = "Danh Mục";
            this.cl_DanhMucTC.Width = 130;
            // 
            // cl_TenTC
            // 
            this.cl_TenTC.Text = "Loại";
            this.cl_TenTC.Width = 120;
            // 
            // cl_TienTC
            // 
            this.cl_TienTC.Text = "Tiền";
            this.cl_TienTC.Width = 150;
            // 
            // cl_NgayTC
            // 
            this.cl_NgayTC.Text = "Ngày";
            this.cl_NgayTC.Width = 150;
            // 
            // cl_GhiChu
            // 
            this.cl_GhiChu.Text = "Ghi Chú";
            this.cl_GhiChu.Width = 150;
            // 
            // UC_ThuChi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lv_ThuChi);
            this.Name = "UC_ThuChi";
            this.Size = new System.Drawing.Size(890, 424);
            this.Load += new System.EventHandler(this.UC_ThuChi_Load);
            this.cms_ThuChi.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip cms_ThuChi;
        private System.Windows.Forms.ToolStripMenuItem ToolThemTC;
        private System.Windows.Forms.ToolStripMenuItem ToolSuaTC;
        private System.Windows.Forms.ToolStripMenuItem ToolXoaTC;
        public MaterialSkin.Controls.MaterialListView lv_ThuChi;
        private System.Windows.Forms.ColumnHeader cl_TenTC;
        private System.Windows.Forms.ColumnHeader cl_TienTC;
        private System.Windows.Forms.ColumnHeader cl_DanhMucTC;
        private System.Windows.Forms.ColumnHeader cl_NgayTC;
        private System.Windows.Forms.ColumnHeader cl_GhiChu;
        private System.Windows.Forms.ColumnHeader cl_MaTC;
        private System.Windows.Forms.ToolStripMenuItem ToolLamMoi;
    }
}
