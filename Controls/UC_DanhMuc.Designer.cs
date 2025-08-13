namespace QuanLyChiTieu.Controls
{
    partial class UC_DanhMuc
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
            this.lv_DanhMuc = new MaterialSkin.Controls.MaterialListView();
            this.cl_MaDM = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cl_TenDM = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cms_DanhMuc = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolThemDM = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolXoaDM = new System.Windows.Forms.ToolStripMenuItem();
            this.cms_DanhMuc.SuspendLayout();
            this.SuspendLayout();
            // 
            // lv_DanhMuc
            // 
            this.lv_DanhMuc.AutoSizeTable = false;
            this.lv_DanhMuc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lv_DanhMuc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lv_DanhMuc.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.cl_MaDM,
            this.cl_TenDM});
            this.lv_DanhMuc.ContextMenuStrip = this.cms_DanhMuc;
            this.lv_DanhMuc.Depth = 0;
            this.lv_DanhMuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lv_DanhMuc.FullRowSelect = true;
            this.lv_DanhMuc.HideSelection = false;
            this.lv_DanhMuc.Location = new System.Drawing.Point(0, 0);
            this.lv_DanhMuc.MinimumSize = new System.Drawing.Size(200, 100);
            this.lv_DanhMuc.MouseLocation = new System.Drawing.Point(-1, -1);
            this.lv_DanhMuc.MouseState = MaterialSkin.MouseState.OUT;
            this.lv_DanhMuc.Name = "lv_DanhMuc";
            this.lv_DanhMuc.OwnerDraw = true;
            this.lv_DanhMuc.Size = new System.Drawing.Size(708, 414);
            this.lv_DanhMuc.TabIndex = 0;
            this.lv_DanhMuc.UseCompatibleStateImageBehavior = false;
            this.lv_DanhMuc.View = System.Windows.Forms.View.Details;
            // 
            // cl_MaDM
            // 
            this.cl_MaDM.Text = "Mã";
            this.cl_MaDM.Width = 150;
            // 
            // cl_TenDM
            // 
            this.cl_TenDM.Text = "Tên";
            this.cl_TenDM.Width = 150;
            // 
            // cms_DanhMuc
            // 
            this.cms_DanhMuc.BackColor = System.Drawing.SystemColors.Window;
            this.cms_DanhMuc.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cms_DanhMuc.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolThemDM,
            this.ToolXoaDM});
            this.cms_DanhMuc.Name = "cms_DanhMuc";
            this.cms_DanhMuc.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.cms_DanhMuc.Size = new System.Drawing.Size(116, 52);
            // 
            // ToolThemDM
            // 
            this.ToolThemDM.Name = "ToolThemDM";
            this.ToolThemDM.Size = new System.Drawing.Size(115, 24);
            this.ToolThemDM.Text = "Thêm";
            this.ToolThemDM.Click += new System.EventHandler(this.ToolThemDM_Click);
            // 
            // ToolXoaDM
            // 
            this.ToolXoaDM.Name = "ToolXoaDM";
            this.ToolXoaDM.Size = new System.Drawing.Size(115, 24);
            this.ToolXoaDM.Text = "Xóa";
            this.ToolXoaDM.Click += new System.EventHandler(this.ToolXoaDM_Click);
            // 
            // UC_DanhMuc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lv_DanhMuc);
            this.Name = "UC_DanhMuc";
            this.Size = new System.Drawing.Size(708, 414);
            this.cms_DanhMuc.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private MaterialSkin.Controls.MaterialListView lv_DanhMuc;
        private System.Windows.Forms.ColumnHeader cl_MaDM;
        private System.Windows.Forms.ColumnHeader cl_TenDM;
        private System.Windows.Forms.ContextMenuStrip cms_DanhMuc;
        private System.Windows.Forms.ToolStripMenuItem ToolThemDM;
        private System.Windows.Forms.ToolStripMenuItem ToolXoaDM;
    }
}
