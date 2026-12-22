namespace BigViewer.MultiFile
{
    partial class ResourceFileUI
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
            components = new System.ComponentModel.Container();
            spriteGluInfoButton = new Button();
            resourceList = new DataGridView();
            itemNumberColumn = new DataGridViewTextBoxColumn();
            typeColumn = new DataGridViewTextBoxColumn();
            offsetColumn = new DataGridViewTextBoxColumn();
            sizeColumn = new DataGridViewTextBoxColumn();
            rawSizeColumn = new DataGridViewTextBoxColumn();
            formatColumn = new DataGridViewTextBoxColumn();
            virtualIdColumn = new DataGridViewTextBoxColumn();
            resourceListContextMenu = new ContextMenuStrip(components);
            resourceListContextMenuItemView = new ToolStripMenuItem();
            resourceListContextMenuItemExportSelected = new ToolStripMenuItem();
            resourceListContextMenuItemParse = new ToolStripMenuItem();
            infoBox = new ListBox();
            exportAllButton = new Button();
            viewButton = new Button();
            fileOptionsGroupBox = new GroupBox();
            parseButton = new Button();
            additionalInfoButton = new Button();
            exportToCsvButton = new Button();
            ((System.ComponentModel.ISupportInitialize)resourceList).BeginInit();
            resourceListContextMenu.SuspendLayout();
            fileOptionsGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // spriteGluInfoButton
            // 
            spriteGluInfoButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            spriteGluInfoButton.Enabled = false;
            spriteGluInfoButton.Location = new Point(183, 308);
            spriteGluInfoButton.Name = "spriteGluInfoButton";
            spriteGluInfoButton.Size = new Size(171, 34);
            spriteGluInfoButton.TabIndex = 9;
            spriteGluInfoButton.Text = "SpriteGlu Info";
            spriteGluInfoButton.UseVisualStyleBackColor = true;
            spriteGluInfoButton.Click += spriteGluInfoButton_Click;
            // 
            // resourceList
            // 
            resourceList.AllowUserToAddRows = false;
            resourceList.AllowUserToDeleteRows = false;
            resourceList.AllowUserToResizeColumns = false;
            resourceList.AllowUserToResizeRows = false;
            resourceList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            resourceList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            resourceList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            resourceList.ColumnHeadersHeight = 34;
            resourceList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            resourceList.Columns.AddRange(new DataGridViewColumn[] { itemNumberColumn, typeColumn, offsetColumn, sizeColumn, rawSizeColumn, formatColumn, virtualIdColumn });
            resourceList.EditMode = DataGridViewEditMode.EditProgrammatically;
            resourceList.Location = new Point(12, 12);
            resourceList.MultiSelect = false;
            resourceList.Name = "resourceList";
            resourceList.ReadOnly = true;
            resourceList.RowHeadersVisible = false;
            resourceList.RowHeadersWidth = 62;
            resourceList.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            resourceList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            resourceList.ShowCellToolTips = false;
            resourceList.Size = new Size(662, 840);
            resourceList.StandardTab = true;
            resourceList.TabIndex = 2;
            resourceList.CellMouseDown += resourceList_CellMouseDown;
            // 
            // itemNumberColumn
            // 
            itemNumberColumn.HeaderText = "No.";
            itemNumberColumn.MinimumWidth = 8;
            itemNumberColumn.Name = "itemNumberColumn";
            itemNumberColumn.ReadOnly = true;
            itemNumberColumn.Resizable = DataGridViewTriState.False;
            itemNumberColumn.Width = 76;
            // 
            // typeColumn
            // 
            typeColumn.HeaderText = "Type";
            typeColumn.MinimumWidth = 8;
            typeColumn.Name = "typeColumn";
            typeColumn.ReadOnly = true;
            typeColumn.Resizable = DataGridViewTriState.False;
            typeColumn.Width = 85;
            // 
            // offsetColumn
            // 
            offsetColumn.HeaderText = "Offset";
            offsetColumn.MinimumWidth = 8;
            offsetColumn.Name = "offsetColumn";
            offsetColumn.ReadOnly = true;
            offsetColumn.Resizable = DataGridViewTriState.False;
            offsetColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            offsetColumn.Width = 67;
            // 
            // sizeColumn
            // 
            sizeColumn.HeaderText = "Size";
            sizeColumn.MinimumWidth = 8;
            sizeColumn.Name = "sizeColumn";
            sizeColumn.ReadOnly = true;
            sizeColumn.Resizable = DataGridViewTriState.False;
            sizeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            sizeColumn.Width = 49;
            // 
            // rawSizeColumn
            // 
            rawSizeColumn.HeaderText = "Data Size";
            rawSizeColumn.MinimumWidth = 8;
            rawSizeColumn.Name = "rawSizeColumn";
            rawSizeColumn.ReadOnly = true;
            rawSizeColumn.Resizable = DataGridViewTriState.False;
            rawSizeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            rawSizeColumn.Width = 91;
            // 
            // formatColumn
            // 
            formatColumn.HeaderText = "Format";
            formatColumn.MinimumWidth = 8;
            formatColumn.Name = "formatColumn";
            formatColumn.ReadOnly = true;
            formatColumn.Resizable = DataGridViewTriState.False;
            formatColumn.Width = 105;
            // 
            // virtualIdColumn
            // 
            virtualIdColumn.HeaderText = "Virtual ID";
            virtualIdColumn.MinimumWidth = 8;
            virtualIdColumn.Name = "virtualIdColumn";
            virtualIdColumn.ReadOnly = true;
            virtualIdColumn.Resizable = DataGridViewTriState.False;
            virtualIdColumn.Width = 121;
            // 
            // resourceListContextMenu
            // 
            resourceListContextMenu.Enabled = false;
            resourceListContextMenu.ImageScalingSize = new Size(24, 24);
            resourceListContextMenu.Items.AddRange(new ToolStripItem[] { resourceListContextMenuItemView, resourceListContextMenuItemExportSelected, resourceListContextMenuItemParse });
            resourceListContextMenu.Name = "resourceListContextMenu";
            resourceListContextMenu.Size = new Size(136, 100);
            // 
            // resourceListContextMenuItemView
            // 
            resourceListContextMenuItemView.Enabled = false;
            resourceListContextMenuItemView.Name = "resourceListContextMenuItemView";
            resourceListContextMenuItemView.Size = new Size(135, 32);
            resourceListContextMenuItemView.Text = "View";
            resourceListContextMenuItemView.Click += viewButton_Click;
            // 
            // resourceListContextMenuItemExportSelected
            // 
            resourceListContextMenuItemExportSelected.Enabled = false;
            resourceListContextMenuItemExportSelected.Name = "resourceListContextMenuItemExportSelected";
            resourceListContextMenuItemExportSelected.Size = new Size(135, 32);
            resourceListContextMenuItemExportSelected.Text = "Export";
            resourceListContextMenuItemExportSelected.Click += exportSelectedToolStripMenuItem_Click;
            // 
            // resourceListContextMenuItemParse
            // 
            resourceListContextMenuItemParse.Enabled = false;
            resourceListContextMenuItemParse.Name = "resourceListContextMenuItemParse";
            resourceListContextMenuItemParse.Size = new Size(135, 32);
            resourceListContextMenuItemParse.Text = "Parse";
            resourceListContextMenuItemParse.Click += parseButton_Click;
            // 
            // infoBox
            // 
            infoBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            infoBox.BorderStyle = BorderStyle.FixedSingle;
            infoBox.FormattingEnabled = true;
            infoBox.HorizontalScrollbar = true;
            infoBox.IntegralHeight = false;
            infoBox.Location = new Point(6, 30);
            infoBox.Name = "infoBox";
            infoBox.Size = new Size(348, 192);
            infoBox.TabIndex = 3;
            // 
            // exportAllButton
            // 
            exportAllButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            exportAllButton.Enabled = false;
            exportAllButton.Location = new Point(242, 228);
            exportAllButton.Name = "exportAllButton";
            exportAllButton.Size = new Size(112, 34);
            exportAllButton.TabIndex = 6;
            exportAllButton.Text = "Export All";
            exportAllButton.UseVisualStyleBackColor = true;
            exportAllButton.Click += exportAllButton_Click;
            // 
            // viewButton
            // 
            viewButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            viewButton.Enabled = false;
            viewButton.Location = new Point(6, 228);
            viewButton.Name = "viewButton";
            viewButton.Size = new Size(112, 34);
            viewButton.TabIndex = 4;
            viewButton.Text = "View";
            viewButton.UseVisualStyleBackColor = true;
            viewButton.Click += viewButton_Click;
            // 
            // fileOptionsGroupBox
            // 
            fileOptionsGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            fileOptionsGroupBox.Controls.Add(exportToCsvButton);
            fileOptionsGroupBox.Controls.Add(parseButton);
            fileOptionsGroupBox.Controls.Add(additionalInfoButton);
            fileOptionsGroupBox.Controls.Add(infoBox);
            fileOptionsGroupBox.Controls.Add(viewButton);
            fileOptionsGroupBox.Controls.Add(spriteGluInfoButton);
            fileOptionsGroupBox.Controls.Add(exportAllButton);
            fileOptionsGroupBox.Enabled = false;
            fileOptionsGroupBox.Location = new Point(686, 12);
            fileOptionsGroupBox.Name = "fileOptionsGroupBox";
            fileOptionsGroupBox.Size = new Size(360, 348);
            fileOptionsGroupBox.TabIndex = 3;
            fileOptionsGroupBox.TabStop = false;
            fileOptionsGroupBox.Text = "File";
            // 
            // parseButton
            // 
            parseButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            parseButton.Enabled = false;
            parseButton.Location = new Point(124, 228);
            parseButton.Name = "parseButton";
            parseButton.Size = new Size(112, 34);
            parseButton.TabIndex = 5;
            parseButton.Text = "Parse";
            parseButton.UseVisualStyleBackColor = true;
            parseButton.Click += parseButton_Click;
            // 
            // additionalInfoButton
            // 
            additionalInfoButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            additionalInfoButton.Enabled = false;
            additionalInfoButton.Location = new Point(6, 308);
            additionalInfoButton.Name = "additionalInfoButton";
            additionalInfoButton.Size = new Size(171, 34);
            additionalInfoButton.TabIndex = 8;
            additionalInfoButton.Text = "Additional Info";
            additionalInfoButton.UseVisualStyleBackColor = true;
            additionalInfoButton.Click += additionalInfoButton_Click;
            // 
            // exportToCsvButton
            // 
            exportToCsvButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            exportToCsvButton.Enabled = false;
            exportToCsvButton.Location = new Point(6, 268);
            exportToCsvButton.Name = "exportToCsvButton";
            exportToCsvButton.Size = new Size(171, 34);
            exportToCsvButton.TabIndex = 7;
            exportToCsvButton.Text = "Export to CSV";
            exportToCsvButton.UseVisualStyleBackColor = true;
            exportToCsvButton.Click += exportToCsvButton_Click;
            // 
            // ResourceFileUI
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(fileOptionsGroupBox);
            Controls.Add(resourceList);
            Name = "ResourceFileUI";
            Size = new Size(1058, 864);
            ((System.ComponentModel.ISupportInitialize)resourceList).EndInit();
            resourceListContextMenu.ResumeLayout(false);
            fileOptionsGroupBox.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Button spriteGluInfoButton;
        private DataGridView resourceList;
        private ListBox infoBox;
        private Button exportAllButton;
        private Button viewButton;
        private ContextMenuStrip resourceListContextMenu;
        private ToolStripMenuItem resourceListContextMenuItemView;
        private ToolStripMenuItem resourceListContextMenuItemExportSelected;
        private ToolStripMenuItem resourceListContextMenuItemParse;
        private GroupBox fileOptionsGroupBox;
        private DataGridViewTextBoxColumn itemNumberColumn;
        private DataGridViewTextBoxColumn typeColumn;
        private DataGridViewTextBoxColumn offsetColumn;
        private DataGridViewTextBoxColumn sizeColumn;
        private DataGridViewTextBoxColumn rawSizeColumn;
        private DataGridViewTextBoxColumn formatColumn;
        private DataGridViewTextBoxColumn virtualIdColumn;
        private Button parseButton;
        private Button additionalInfoButton;
        private Button exportToCsvButton;
    }
}