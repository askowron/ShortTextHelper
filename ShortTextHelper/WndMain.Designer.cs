namespace ShortTextHelper
{
    partial class WndMain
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WndMain));
			this.Grid = new System.Windows.Forms.DataGridView();
			this.TitleColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TextColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.UsagesColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TakeColumn = new System.Windows.Forms.DataGridViewButtonColumn();
			this.statusStrip1 = new System.Windows.Forms.StatusStrip();
			this.tsslPath = new System.Windows.Forms.ToolStripStatusLabel();
			this.toolStrip1 = new System.Windows.Forms.ToolStrip();
			this.tsbCreate = new System.Windows.Forms.ToolStripButton();
			this.tsbEdit = new System.Windows.Forms.ToolStripButton();
			this.tsbDelete = new System.Windows.Forms.ToolStripButton();
			this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
			this.tsbSettings = new System.Windows.Forms.ToolStripButton();
			this.tsbClear = new System.Windows.Forms.ToolStripButton();
			this.tstbFilter = new System.Windows.Forms.ToolStripTextBox();
			this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
			this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
			this.pnlGrid = new System.Windows.Forms.Panel();
			this.pnlCard = new System.Windows.Forms.Panel();
			((System.ComponentModel.ISupportInitialize)(this.Grid)).BeginInit();
			this.statusStrip1.SuspendLayout();
			this.toolStrip1.SuspendLayout();
			this.pnlGrid.SuspendLayout();
			this.pnlCard.SuspendLayout();
			this.SuspendLayout();
			//
			// Grid
			//
			this.Grid.AllowUserToAddRows = false;
			this.Grid.AllowUserToDeleteRows = false;
			this.Grid.AllowUserToResizeRows = false;
			this.Grid.BackgroundColor = System.Drawing.SystemColors.Window;
			this.Grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.Grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
			this.Grid.ColumnHeadersHeight = 38;
			this.Grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.Grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TitleColumn,
            this.TextColumn,
            this.UsagesColumn,
            this.TakeColumn});
			this.Grid.Dock = System.Windows.Forms.DockStyle.Fill;
			this.Grid.Location = new System.Drawing.Point(1, 1);
			this.Grid.MultiSelect = false;
			this.Grid.Name = "Grid";
			this.Grid.RowHeadersVisible = false;
			this.Grid.RowTemplate.Height = 38;
			this.Grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.Grid.Size = new System.Drawing.Size(758, 377);
			this.Grid.TabIndex = 0;
			this.Grid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Grid_CellClick);
			this.Grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Grid_CellDoubleClick);
			this.Grid.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.Grid_CellFormatting);
			this.Grid.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.Grid_CellMouseEnter);
			this.Grid.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.Grid_CellPainting);
			this.Grid.Paint += new System.Windows.Forms.PaintEventHandler(this.Grid_Paint);
			this.Grid.MouseLeave += new System.EventHandler(this.Grid_MouseLeave);
			//
			// TitleColumn
			//
			this.TitleColumn.HeaderText = "Title";
			this.TitleColumn.Name = "TitleColumn";
			this.TitleColumn.ReadOnly = true;
			this.TitleColumn.Width = 220;
			//
			// TextColumn
			//
			this.TextColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			this.TextColumn.HeaderText = "Text";
			this.TextColumn.Name = "TextColumn";
			this.TextColumn.ReadOnly = true;
			//
			// UsagesColumn
			//
			this.UsagesColumn.HeaderText = "Usages";
			this.UsagesColumn.Name = "UsagesColumn";
			this.UsagesColumn.ReadOnly = true;
			this.UsagesColumn.Width = 80;
			//
			// TakeColumn
			//
			this.TakeColumn.HeaderText = "";
			this.TakeColumn.Name = "TakeColumn";
			this.TakeColumn.ReadOnly = true;
			this.TakeColumn.Text = "Copy";
			this.TakeColumn.UseColumnTextForButtonValue = true;
			this.TakeColumn.Width = 92;
			//
			// statusStrip1
			//
			this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsslPath});
			this.statusStrip1.Location = new System.Drawing.Point(0, 437);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.SizingGrip = false;
			this.statusStrip1.Size = new System.Drawing.Size(784, 24);
			this.statusStrip1.TabIndex = 2;
			this.statusStrip1.Text = "statusStrip1";
			//
			// tsslPath
			//
			this.tsslPath.Name = "tsslPath";
			this.tsslPath.Size = new System.Drawing.Size(35, 19);
			this.tsslPath.Text = "PATH";
			//
			// toolStrip1
			//
			this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbCreate,
            this.tsbEdit,
            this.tsbDelete,
            this.toolStripButton2,
            this.tsbSettings,
            this.tsbClear,
            this.tstbFilter,
            this.toolStripLabel1});
			this.toolStrip1.Location = new System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Padding = new System.Windows.Forms.Padding(10, 8, 14, 8);
			this.toolStrip1.Size = new System.Drawing.Size(784, 48);
			this.toolStrip1.TabIndex = 1;
			this.toolStrip1.Text = "toolStrip1";
			//
			// tsbCreate
			//
			this.tsbCreate.Image = global::ShortTextHelper.Properties.Resources.icons8_add_16;
			this.tsbCreate.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.tsbCreate.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbCreate.Name = "tsbCreate";
			this.tsbCreate.Padding = new System.Windows.Forms.Padding(6, 4, 8, 4);
			this.tsbCreate.Size = new System.Drawing.Size(62, 32);
			this.tsbCreate.Text = "New";
			this.tsbCreate.Click += new System.EventHandler(this.tsbCreate_Click);
			//
			// tsbEdit
			//
			this.tsbEdit.Image = global::ShortTextHelper.Properties.Resources.icons8_edit_16;
			this.tsbEdit.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.tsbEdit.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbEdit.Name = "tsbEdit";
			this.tsbEdit.Padding = new System.Windows.Forms.Padding(6, 4, 8, 4);
			this.tsbEdit.Size = new System.Drawing.Size(58, 32);
			this.tsbEdit.Text = "Edit";
			this.tsbEdit.Click += new System.EventHandler(this.tsbEdit_Click);
			//
			// tsbDelete
			//
			this.tsbDelete.Image = global::ShortTextHelper.Properties.Resources.icons8_delete_16;
			this.tsbDelete.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.tsbDelete.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbDelete.Name = "tsbDelete";
			this.tsbDelete.Padding = new System.Windows.Forms.Padding(6, 4, 8, 4);
			this.tsbDelete.Size = new System.Drawing.Size(72, 32);
			this.tsbDelete.Text = "Delete";
			this.tsbDelete.Click += new System.EventHandler(this.tsbDelete_Click);
			//
			// toolStripButton2
			//
			this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.toolStripButton2.Image = global::ShortTextHelper.Properties.Resources.icons8_database_export_16;
			this.toolStripButton2.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.toolStripButton2.Name = "toolStripButton2";
			this.toolStripButton2.Size = new System.Drawing.Size(23, 32);
			this.toolStripButton2.Text = "Export";
			this.toolStripButton2.Visible = false;
			//
			// tsbSettings
			//
			this.tsbSettings.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
			this.tsbSettings.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.tsbSettings.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.tsbSettings.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
			this.tsbSettings.Name = "tsbSettings";
			this.tsbSettings.Padding = new System.Windows.Forms.Padding(4);
			this.tsbSettings.Size = new System.Drawing.Size(32, 32);
			this.tsbSettings.Text = "Options";
			this.tsbSettings.Click += new System.EventHandler(this.tsbSettings_Click);
			//
			// tsbClear
			//
			this.tsbClear.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
			this.tsbClear.AutoSize = false;
			this.tsbClear.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.tsbClear.Image = global::ShortTextHelper.Properties.Resources.icons8_close_16;
			this.tsbClear.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
			this.tsbClear.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbClear.Name = "tsbClear";
			this.tsbClear.Size = new System.Drawing.Size(26, 26);
			this.tsbClear.Text = "Clear search";
			this.tsbClear.Visible = false;
			this.tsbClear.Click += new System.EventHandler(this.tsbClear_Click);
			//
			// tstbFilter
			//
			this.tstbFilter.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
			this.tstbFilter.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.tstbFilter.Name = "tstbFilter";
			this.tstbFilter.Size = new System.Drawing.Size(240, 32);
			this.tstbFilter.Enter += new System.EventHandler(this.tstbFilter_FocusChanged);
			this.tstbFilter.Leave += new System.EventHandler(this.tstbFilter_FocusChanged);
			this.tstbFilter.TextChanged += new System.EventHandler(this.tstbFilter_TextChanged);
			//
			// toolStripLabel1
			//
			this.toolStripLabel1.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
			this.toolStripLabel1.Name = "toolStripLabel1";
			this.toolStripLabel1.Padding = new System.Windows.Forms.Padding(6, 0, 2, 0);
			this.toolStripLabel1.Size = new System.Drawing.Size(50, 29);
			this.toolStripLabel1.Text = "Search";
			//
			// notifyIcon
			//
			this.notifyIcon.BalloonTipIcon = System.Windows.Forms.ToolTipIcon.Info;
			this.notifyIcon.BalloonTipText = "Short Text Helper";
			this.notifyIcon.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon.Icon")));
			this.notifyIcon.Text = "Short Text Helper";
			this.notifyIcon.Visible = true;
			this.notifyIcon.MouseClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon_MouseClick);
			//
			// pnlGrid
			//
			this.pnlGrid.Controls.Add(this.pnlCard);
			this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlGrid.Location = new System.Drawing.Point(0, 48);
			this.pnlGrid.Name = "pnlGrid";
			this.pnlGrid.Padding = new System.Windows.Forms.Padding(12, 0, 12, 12);
			this.pnlGrid.Size = new System.Drawing.Size(784, 389);
			this.pnlGrid.TabIndex = 0;
			//
			// pnlCard
			//
			this.pnlCard.Controls.Add(this.Grid);
			this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlCard.Location = new System.Drawing.Point(12, 0);
			this.pnlCard.Name = "pnlCard";
			this.pnlCard.Padding = new System.Windows.Forms.Padding(1);
			this.pnlCard.Size = new System.Drawing.Size(760, 377);
			this.pnlCard.TabIndex = 0;
			//
			// WndMain
			//
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(784, 461);
			this.Controls.Add(this.pnlGrid);
			this.Controls.Add(this.toolStrip1);
			this.Controls.Add(this.statusStrip1);
			this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MinimumSize = new System.Drawing.Size(700, 320);
			this.Name = "WndMain";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Short Text Helper";
			this.TopMost = true;
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.WndMain_FormClosing);
			this.Resize += new System.EventHandler(this.WndMain_Resize);
			((System.ComponentModel.ISupportInitialize)(this.Grid)).EndInit();
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			this.pnlGrid.ResumeLayout(false);
			this.pnlCard.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView Grid;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tsslPath;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbCreate;
        private System.Windows.Forms.ToolStripButton tsbEdit;
        private System.Windows.Forms.ToolStripButton tsbDelete;
        private System.Windows.Forms.DataGridViewTextBoxColumn TitleColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TextColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn UsagesColumn;
        private System.Windows.Forms.DataGridViewButtonColumn TakeColumn;
        private System.Windows.Forms.NotifyIcon notifyIcon;
		private System.Windows.Forms.ToolStripLabel toolStripLabel1;
		private System.Windows.Forms.ToolStripTextBox tstbFilter;
		private System.Windows.Forms.ToolStripButton tsbSettings;
		private System.Windows.Forms.ToolStripButton tsbClear;
		private System.Windows.Forms.ToolStripButton toolStripButton2;
		private System.Windows.Forms.Panel pnlGrid;
		private System.Windows.Forms.Panel pnlCard;
	}
}
