namespace BigViewer.UI
{
    partial class AggEditor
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
            components = new System.ComponentModel.Container();
            editButton = new Button();
            resourceList = new DataGridView();
            resourceListContextMenu = new ContextMenuStrip(components);
            resourceListContextMenuItemView = new ToolStripMenuItem();
            resourceListContextMenuItemExportSelected = new ToolStripMenuItem();
            resourceListContextMenuItemEdit = new ToolStripMenuItem();
            resourceListContextMenuItemReplace = new ToolStripMenuItem();
            resourceListContextMenuItemChangeType = new ToolStripMenuItem();
            resourceListContextMenuItemChangeFormat = new ToolStripMenuItem();
            infoBox = new ListBox();
            searchButton = new Button();
            resultsBox = new ListBox();
            exportSelectedButton = new Button();
            replaceButton = new Button();
            viewButton = new Button();
            exportAllButton = new Button();
            searchOptionsGroupBox = new GroupBox();
            searchDataOnlyCheckBox = new CheckBox();
            searchTabControl = new TabControl();
            searchTabPageBinary = new TabPage();
            searchTabPageBinaryInput = new TextBox();
            searchTabPageNumber = new TabPage();
            searchTabPageNumber16Bit = new RadioButton();
            searchTabPageNumber32Bit = new RadioButton();
            searchTabPageNumber64Bit = new RadioButton();
            searchTabPageNumberInput = new TextBox();
            searchTabPageString = new TabPage();
            searchTabPageStringUTF16 = new RadioButton();
            searchTabPageStringLatin = new RadioButton();
            searchTabPageStringInput = new TextBox();
            fileOptionsGroupBox = new GroupBox();
            addResourceToAggButton = new Button();
            changeFormatButton = new Button();
            changeTypeButton = new Button();
            closeButton = new Button();
            itemNumberColumn = new DataGridViewTextBoxColumn();
            typeColumn = new DataGridViewTextBoxColumn();
            offsetColumn = new DataGridViewTextBoxColumn();
            sizeColumn = new DataGridViewTextBoxColumn();
            rawSizeColumn = new DataGridViewTextBoxColumn();
            formatColumn = new DataGridViewTextBoxColumn();
            virtualIdColumn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)resourceList).BeginInit();
            resourceListContextMenu.SuspendLayout();
            searchOptionsGroupBox.SuspendLayout();
            searchTabControl.SuspendLayout();
            searchTabPageBinary.SuspendLayout();
            searchTabPageNumber.SuspendLayout();
            searchTabPageString.SuspendLayout();
            fileOptionsGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // editButton
            // 
            editButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            editButton.Enabled = false;
            editButton.Location = new Point(124, 108);
            editButton.Name = "editButton";
            editButton.Size = new Size(112, 34);
            editButton.TabIndex = 5;
            editButton.Text = "Edit";
            editButton.UseVisualStyleBackColor = true;
            editButton.Click += editButton_Click;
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
            resourceList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            resourceList.ShowCellToolTips = false;
            resourceList.Size = new Size(662, 840);
            resourceList.StandardTab = true;
            resourceList.TabIndex = 2;
            resourceList.CellMouseDown += resourceList_CellMouseDown;
            // 
            // resourceListContextMenu
            // 
            resourceListContextMenu.Enabled = false;
            resourceListContextMenu.ImageScalingSize = new Size(24, 24);
            resourceListContextMenu.Items.AddRange(new ToolStripItem[] { resourceListContextMenuItemView, resourceListContextMenuItemExportSelected, resourceListContextMenuItemEdit, resourceListContextMenuItemReplace, resourceListContextMenuItemChangeType, resourceListContextMenuItemChangeFormat });
            resourceListContextMenu.Name = "resourceListContextMenu";
            resourceListContextMenu.Size = new Size(207, 196);
            // 
            // resourceListContextMenuItemView
            // 
            resourceListContextMenuItemView.Enabled = false;
            resourceListContextMenuItemView.Name = "resourceListContextMenuItemView";
            resourceListContextMenuItemView.Size = new Size(206, 32);
            resourceListContextMenuItemView.Text = "View";
            resourceListContextMenuItemView.Click += viewButton_Click;
            // 
            // resourceListContextMenuItemExportSelected
            // 
            resourceListContextMenuItemExportSelected.Enabled = false;
            resourceListContextMenuItemExportSelected.Name = "resourceListContextMenuItemExportSelected";
            resourceListContextMenuItemExportSelected.Size = new Size(206, 32);
            resourceListContextMenuItemExportSelected.Text = "Export";
            resourceListContextMenuItemExportSelected.Click += exportSelectedButton_Click;
            // 
            // resourceListContextMenuItemEdit
            // 
            resourceListContextMenuItemEdit.Enabled = false;
            resourceListContextMenuItemEdit.Name = "resourceListContextMenuItemEdit";
            resourceListContextMenuItemEdit.Size = new Size(206, 32);
            resourceListContextMenuItemEdit.Text = "Edit";
            resourceListContextMenuItemEdit.Click += editButton_Click;
            // 
            // resourceListContextMenuItemReplace
            // 
            resourceListContextMenuItemReplace.Enabled = false;
            resourceListContextMenuItemReplace.Name = "resourceListContextMenuItemReplace";
            resourceListContextMenuItemReplace.Size = new Size(206, 32);
            resourceListContextMenuItemReplace.Text = "Replace";
            resourceListContextMenuItemReplace.Click += replaceButton_Click;
            // 
            // resourceListContextMenuItemChangeType
            // 
            resourceListContextMenuItemChangeType.Enabled = false;
            resourceListContextMenuItemChangeType.Name = "resourceListContextMenuItemChangeType";
            resourceListContextMenuItemChangeType.Size = new Size(206, 32);
            resourceListContextMenuItemChangeType.Text = "Change Type";
            resourceListContextMenuItemChangeType.Click += changeTypeButton_Click;
            // 
            // resourceListContextMenuItemChangeFormat
            // 
            resourceListContextMenuItemChangeFormat.Enabled = false;
            resourceListContextMenuItemChangeFormat.Name = "resourceListContextMenuItemChangeFormat";
            resourceListContextMenuItemChangeFormat.Size = new Size(206, 32);
            resourceListContextMenuItemChangeFormat.Text = "Change Format";
            resourceListContextMenuItemChangeFormat.Click += changeFormatButton_Click;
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
            infoBox.Size = new Size(348, 72);
            infoBox.TabIndex = 3;
            // 
            // searchButton
            // 
            searchButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchButton.Enabled = false;
            searchButton.Location = new Point(242, 148);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(112, 34);
            searchButton.TabIndex = 22;
            searchButton.Text = "Search";
            searchButton.UseVisualStyleBackColor = true;
            searchButton.Click += searchButton_Click;
            // 
            // resultsBox
            // 
            resultsBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            resultsBox.BorderStyle = BorderStyle.FixedSingle;
            resultsBox.FormattingEnabled = true;
            resultsBox.HorizontalScrollbar = true;
            resultsBox.IntegralHeight = false;
            resultsBox.Location = new Point(6, 188);
            resultsBox.Name = "resultsBox";
            resultsBox.Size = new Size(348, 327);
            resultsBox.TabIndex = 23;
            resultsBox.SelectedIndexChanged += resultsBox_SelectedIndexChanged;
            // 
            // exportSelectedButton
            // 
            exportSelectedButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            exportSelectedButton.Enabled = false;
            exportSelectedButton.Location = new Point(6, 228);
            exportSelectedButton.Name = "exportSelectedButton";
            exportSelectedButton.Size = new Size(171, 34);
            exportSelectedButton.TabIndex = 10;
            exportSelectedButton.Text = "Export Selected";
            exportSelectedButton.UseVisualStyleBackColor = true;
            exportSelectedButton.Click += exportSelectedButton_Click;
            // 
            // replaceButton
            // 
            replaceButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            replaceButton.Enabled = false;
            replaceButton.Location = new Point(242, 108);
            replaceButton.Name = "replaceButton";
            replaceButton.Size = new Size(112, 34);
            replaceButton.TabIndex = 6;
            replaceButton.Text = "Replace";
            replaceButton.UseVisualStyleBackColor = true;
            replaceButton.Click += replaceButton_Click;
            // 
            // viewButton
            // 
            viewButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            viewButton.Enabled = false;
            viewButton.Location = new Point(6, 108);
            viewButton.Name = "viewButton";
            viewButton.Size = new Size(112, 34);
            viewButton.TabIndex = 4;
            viewButton.Text = "View";
            viewButton.UseVisualStyleBackColor = true;
            viewButton.Click += viewButton_Click;
            // 
            // exportAllButton
            // 
            exportAllButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            exportAllButton.Enabled = false;
            exportAllButton.Location = new Point(183, 228);
            exportAllButton.Name = "exportAllButton";
            exportAllButton.Size = new Size(171, 34);
            exportAllButton.TabIndex = 11;
            exportAllButton.Text = "Export All";
            exportAllButton.UseVisualStyleBackColor = true;
            exportAllButton.Click += exportAllButton_Click;
            // 
            // searchOptionsGroupBox
            // 
            searchOptionsGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            searchOptionsGroupBox.Controls.Add(searchDataOnlyCheckBox);
            searchOptionsGroupBox.Controls.Add(searchTabControl);
            searchOptionsGroupBox.Controls.Add(searchButton);
            searchOptionsGroupBox.Controls.Add(resultsBox);
            searchOptionsGroupBox.Enabled = false;
            searchOptionsGroupBox.Location = new Point(686, 286);
            searchOptionsGroupBox.Name = "searchOptionsGroupBox";
            searchOptionsGroupBox.Size = new Size(360, 526);
            searchOptionsGroupBox.TabIndex = 11;
            searchOptionsGroupBox.TabStop = false;
            searchOptionsGroupBox.Text = "Search";
            // 
            // searchDataOnlyCheckBox
            // 
            searchDataOnlyCheckBox.AutoSize = true;
            searchDataOnlyCheckBox.Enabled = false;
            searchDataOnlyCheckBox.Location = new Point(6, 152);
            searchDataOnlyCheckBox.Name = "searchDataOnlyCheckBox";
            searchDataOnlyCheckBox.Size = new Size(114, 29);
            searchDataOnlyCheckBox.TabIndex = 21;
            searchDataOnlyCheckBox.Text = "Data only";
            searchDataOnlyCheckBox.UseVisualStyleBackColor = true;
            // 
            // searchTabControl
            // 
            searchTabControl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            searchTabControl.Controls.Add(searchTabPageBinary);
            searchTabControl.Controls.Add(searchTabPageNumber);
            searchTabControl.Controls.Add(searchTabPageString);
            searchTabControl.Enabled = false;
            searchTabControl.Location = new Point(6, 30);
            searchTabControl.Name = "searchTabControl";
            searchTabControl.SelectedIndex = 0;
            searchTabControl.Size = new Size(348, 116);
            searchTabControl.TabIndex = 20;
            // 
            // searchTabPageBinary
            // 
            searchTabPageBinary.Controls.Add(searchTabPageBinaryInput);
            searchTabPageBinary.Location = new Point(4, 34);
            searchTabPageBinary.Name = "searchTabPageBinary";
            searchTabPageBinary.Padding = new Padding(3);
            searchTabPageBinary.Size = new Size(340, 78);
            searchTabPageBinary.TabIndex = 0;
            searchTabPageBinary.Text = "Binary";
            searchTabPageBinary.UseVisualStyleBackColor = true;
            // 
            // searchTabPageBinaryInput
            // 
            searchTabPageBinaryInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            searchTabPageBinaryInput.BorderStyle = BorderStyle.FixedSingle;
            searchTabPageBinaryInput.Enabled = false;
            searchTabPageBinaryInput.Location = new Point(6, 6);
            searchTabPageBinaryInput.Multiline = true;
            searchTabPageBinaryInput.Name = "searchTabPageBinaryInput";
            searchTabPageBinaryInput.PlaceholderText = "Enter bytes (separated by \"-\")";
            searchTabPageBinaryInput.Size = new Size(328, 66);
            searchTabPageBinaryInput.TabIndex = 0;
            // 
            // searchTabPageNumber
            // 
            searchTabPageNumber.Controls.Add(searchTabPageNumber16Bit);
            searchTabPageNumber.Controls.Add(searchTabPageNumber32Bit);
            searchTabPageNumber.Controls.Add(searchTabPageNumber64Bit);
            searchTabPageNumber.Controls.Add(searchTabPageNumberInput);
            searchTabPageNumber.Location = new Point(4, 34);
            searchTabPageNumber.Name = "searchTabPageNumber";
            searchTabPageNumber.Padding = new Padding(3);
            searchTabPageNumber.Size = new Size(340, 78);
            searchTabPageNumber.TabIndex = 1;
            searchTabPageNumber.Text = "Number";
            searchTabPageNumber.UseVisualStyleBackColor = true;
            // 
            // searchTabPageNumber16Bit
            // 
            searchTabPageNumber16Bit.AutoSize = true;
            searchTabPageNumber16Bit.Enabled = false;
            searchTabPageNumber16Bit.Location = new Point(6, 43);
            searchTabPageNumber16Bit.Name = "searchTabPageNumber16Bit";
            searchTabPageNumber16Bit.Size = new Size(85, 29);
            searchTabPageNumber16Bit.TabIndex = 1;
            searchTabPageNumber16Bit.TabStop = true;
            searchTabPageNumber16Bit.Text = "16-bit";
            searchTabPageNumber16Bit.UseVisualStyleBackColor = true;
            // 
            // searchTabPageNumber32Bit
            // 
            searchTabPageNumber32Bit.AutoSize = true;
            searchTabPageNumber32Bit.Enabled = false;
            searchTabPageNumber32Bit.Location = new Point(97, 43);
            searchTabPageNumber32Bit.Name = "searchTabPageNumber32Bit";
            searchTabPageNumber32Bit.Size = new Size(85, 29);
            searchTabPageNumber32Bit.TabIndex = 2;
            searchTabPageNumber32Bit.TabStop = true;
            searchTabPageNumber32Bit.Text = "32-bit";
            searchTabPageNumber32Bit.UseVisualStyleBackColor = true;
            // 
            // searchTabPageNumber64Bit
            // 
            searchTabPageNumber64Bit.AutoSize = true;
            searchTabPageNumber64Bit.Enabled = false;
            searchTabPageNumber64Bit.Location = new Point(188, 43);
            searchTabPageNumber64Bit.Name = "searchTabPageNumber64Bit";
            searchTabPageNumber64Bit.Size = new Size(85, 29);
            searchTabPageNumber64Bit.TabIndex = 3;
            searchTabPageNumber64Bit.TabStop = true;
            searchTabPageNumber64Bit.Text = "64-bit";
            searchTabPageNumber64Bit.UseVisualStyleBackColor = true;
            // 
            // searchTabPageNumberInput
            // 
            searchTabPageNumberInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            searchTabPageNumberInput.BorderStyle = BorderStyle.FixedSingle;
            searchTabPageNumberInput.Enabled = false;
            searchTabPageNumberInput.Location = new Point(6, 6);
            searchTabPageNumberInput.MaxLength = 512;
            searchTabPageNumberInput.Name = "searchTabPageNumberInput";
            searchTabPageNumberInput.PlaceholderText = "Enter number";
            searchTabPageNumberInput.Size = new Size(328, 31);
            searchTabPageNumberInput.TabIndex = 0;
            // 
            // searchTabPageString
            // 
            searchTabPageString.Controls.Add(searchTabPageStringUTF16);
            searchTabPageString.Controls.Add(searchTabPageStringLatin);
            searchTabPageString.Controls.Add(searchTabPageStringInput);
            searchTabPageString.Location = new Point(4, 34);
            searchTabPageString.Name = "searchTabPageString";
            searchTabPageString.Size = new Size(340, 78);
            searchTabPageString.TabIndex = 2;
            searchTabPageString.Text = "String";
            searchTabPageString.UseVisualStyleBackColor = true;
            // 
            // searchTabPageStringUTF16
            // 
            searchTabPageStringUTF16.AutoSize = true;
            searchTabPageStringUTF16.Enabled = false;
            searchTabPageStringUTF16.Location = new Point(142, 43);
            searchTabPageStringUTF16.Name = "searchTabPageStringUTF16";
            searchTabPageStringUTF16.Size = new Size(94, 29);
            searchTabPageStringUTF16.TabIndex = 2;
            searchTabPageStringUTF16.Text = "UTF-16";
            searchTabPageStringUTF16.UseVisualStyleBackColor = true;
            // 
            // searchTabPageStringLatin
            // 
            searchTabPageStringLatin.AutoSize = true;
            searchTabPageStringLatin.Checked = true;
            searchTabPageStringLatin.Enabled = false;
            searchTabPageStringLatin.Location = new Point(6, 43);
            searchTabPageStringLatin.Name = "searchTabPageStringLatin";
            searchTabPageStringLatin.Size = new Size(130, 29);
            searchTabPageStringLatin.TabIndex = 1;
            searchTabPageStringLatin.TabStop = true;
            searchTabPageStringLatin.Text = "ISO-8859-1";
            searchTabPageStringLatin.UseVisualStyleBackColor = true;
            // 
            // searchTabPageStringInput
            // 
            searchTabPageStringInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            searchTabPageStringInput.BorderStyle = BorderStyle.FixedSingle;
            searchTabPageStringInput.Enabled = false;
            searchTabPageStringInput.Location = new Point(6, 6);
            searchTabPageStringInput.MaxLength = 256;
            searchTabPageStringInput.Name = "searchTabPageStringInput";
            searchTabPageStringInput.PlaceholderText = "Enter string";
            searchTabPageStringInput.Size = new Size(328, 31);
            searchTabPageStringInput.TabIndex = 0;
            // 
            // fileOptionsGroupBox
            // 
            fileOptionsGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            fileOptionsGroupBox.Controls.Add(addResourceToAggButton);
            fileOptionsGroupBox.Controls.Add(changeFormatButton);
            fileOptionsGroupBox.Controls.Add(changeTypeButton);
            fileOptionsGroupBox.Controls.Add(infoBox);
            fileOptionsGroupBox.Controls.Add(viewButton);
            fileOptionsGroupBox.Controls.Add(editButton);
            fileOptionsGroupBox.Controls.Add(exportAllButton);
            fileOptionsGroupBox.Controls.Add(replaceButton);
            fileOptionsGroupBox.Controls.Add(exportSelectedButton);
            fileOptionsGroupBox.Enabled = false;
            fileOptionsGroupBox.Location = new Point(686, 12);
            fileOptionsGroupBox.Name = "fileOptionsGroupBox";
            fileOptionsGroupBox.Size = new Size(360, 268);
            fileOptionsGroupBox.TabIndex = 3;
            fileOptionsGroupBox.TabStop = false;
            fileOptionsGroupBox.Text = "File";
            // 
            // addResourceToAggButton
            // 
            addResourceToAggButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            addResourceToAggButton.Enabled = false;
            addResourceToAggButton.Location = new Point(6, 188);
            addResourceToAggButton.Name = "addResourceToAggButton";
            addResourceToAggButton.Size = new Size(171, 34);
            addResourceToAggButton.TabIndex = 9;
            addResourceToAggButton.Text = "Add Resource";
            addResourceToAggButton.UseVisualStyleBackColor = true;
            addResourceToAggButton.Click += addResourceToAggButton_Click;
            // 
            // changeFormatButton
            // 
            changeFormatButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            changeFormatButton.Enabled = false;
            changeFormatButton.Location = new Point(183, 148);
            changeFormatButton.Name = "changeFormatButton";
            changeFormatButton.Size = new Size(171, 34);
            changeFormatButton.TabIndex = 8;
            changeFormatButton.Text = "Change Format";
            changeFormatButton.UseVisualStyleBackColor = true;
            changeFormatButton.Click += changeFormatButton_Click;
            // 
            // changeTypeButton
            // 
            changeTypeButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            changeTypeButton.Enabled = false;
            changeTypeButton.Location = new Point(6, 148);
            changeTypeButton.Name = "changeTypeButton";
            changeTypeButton.Size = new Size(171, 34);
            changeTypeButton.TabIndex = 7;
            changeTypeButton.Text = "Change Type";
            changeTypeButton.UseVisualStyleBackColor = true;
            changeTypeButton.Click += changeTypeButton_Click;
            // 
            // closeButton
            // 
            closeButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            closeButton.Location = new Point(934, 818);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(112, 34);
            closeButton.TabIndex = 12;
            closeButton.Text = "Close";
            closeButton.UseVisualStyleBackColor = true;
            closeButton.Click += closeButton_Click;
            // 
            // itemNumberColumn
            // 
            itemNumberColumn.HeaderText = "No.";
            itemNumberColumn.MinimumWidth = 8;
            itemNumberColumn.Name = "itemNumberColumn";
            itemNumberColumn.ReadOnly = true;
            itemNumberColumn.Resizable = DataGridViewTriState.False;
            itemNumberColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            itemNumberColumn.ValueType = typeof(int);
            itemNumberColumn.Width = 75;
            // 
            // typeColumn
            // 
            typeColumn.HeaderText = "Type";
            typeColumn.MinimumWidth = 8;
            typeColumn.Name = "typeColumn";
            typeColumn.ReadOnly = true;
            typeColumn.Resizable = DataGridViewTriState.False;
            typeColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            typeColumn.ValueType = typeof(string);
            typeColumn.Width = 75;
            // 
            // offsetColumn
            // 
            offsetColumn.HeaderText = "Offset";
            offsetColumn.MinimumWidth = 8;
            offsetColumn.Name = "offsetColumn";
            offsetColumn.ReadOnly = true;
            offsetColumn.Resizable = DataGridViewTriState.False;
            offsetColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            offsetColumn.ValueType = typeof(string);
            offsetColumn.Width = 75;
            // 
            // sizeColumn
            // 
            sizeColumn.HeaderText = "Size";
            sizeColumn.MinimumWidth = 8;
            sizeColumn.Name = "sizeColumn";
            sizeColumn.ReadOnly = true;
            sizeColumn.Resizable = DataGridViewTriState.False;
            sizeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            sizeColumn.ValueType = typeof(string);
            sizeColumn.Width = 75;
            // 
            // rawSizeColumn
            // 
            rawSizeColumn.HeaderText = "Data Size";
            rawSizeColumn.MinimumWidth = 8;
            rawSizeColumn.Name = "rawSizeColumn";
            rawSizeColumn.ReadOnly = true;
            rawSizeColumn.Resizable = DataGridViewTriState.False;
            rawSizeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            rawSizeColumn.ValueType = typeof(string);
            rawSizeColumn.Width = 75;
            // 
            // formatColumn
            // 
            formatColumn.HeaderText = "Format";
            formatColumn.MinimumWidth = 8;
            formatColumn.Name = "formatColumn";
            formatColumn.ReadOnly = true;
            formatColumn.Resizable = DataGridViewTriState.False;
            formatColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            formatColumn.ValueType = typeof(string);
            formatColumn.Width = 75;
            // 
            // virtualIdColumn
            // 
            virtualIdColumn.HeaderText = "Virtual ID";
            virtualIdColumn.MinimumWidth = 8;
            virtualIdColumn.Name = "virtualIdColumn";
            virtualIdColumn.ReadOnly = true;
            virtualIdColumn.Resizable = DataGridViewTriState.False;
            virtualIdColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            virtualIdColumn.ValueType = typeof(int);
            virtualIdColumn.Width = 75;
            // 
            // AggEditor
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1058, 864);
            Controls.Add(closeButton);
            Controls.Add(fileOptionsGroupBox);
            Controls.Add(searchOptionsGroupBox);
            Controls.Add(resourceList);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AggEditor";
            ((System.ComponentModel.ISupportInitialize)resourceList).EndInit();
            resourceListContextMenu.ResumeLayout(false);
            searchOptionsGroupBox.ResumeLayout(false);
            searchOptionsGroupBox.PerformLayout();
            searchTabControl.ResumeLayout(false);
            searchTabPageBinary.ResumeLayout(false);
            searchTabPageBinary.PerformLayout();
            searchTabPageNumber.ResumeLayout(false);
            searchTabPageNumber.PerformLayout();
            searchTabPageString.ResumeLayout(false);
            searchTabPageString.PerformLayout();
            fileOptionsGroupBox.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Button editButton;
        private DataGridView resourceList;
        private ListBox infoBox;
        private Button searchButton;
        private ListBox resultsBox;
        private Button exportSelectedButton;
        private Button replaceButton;
        private Button viewButton;
        private Button exportAllButton;
        private ContextMenuStrip resourceListContextMenu;
        private ToolStripMenuItem resourceListContextMenuItemView;
        private ToolStripMenuItem resourceListContextMenuItemEdit;
        private ToolStripMenuItem resourceListContextMenuItemReplace;
        private ToolStripMenuItem resourceListContextMenuItemExportSelected;
        private GroupBox searchOptionsGroupBox;
        private GroupBox fileOptionsGroupBox;
        private TabControl searchTabControl;
        private TabPage searchTabPageBinary;
        private TabPage searchTabPageNumber;
        private TextBox searchTabPageBinaryInput;
        private TextBox searchTabPageNumberInput;
        private RadioButton searchTabPageNumber16Bit;
        private RadioButton searchTabPageNumber32Bit;
        private RadioButton searchTabPageNumber64Bit;
        private TabPage searchTabPageString;
        private TextBox searchTabPageStringInput;
        private CheckBox searchDataOnlyCheckBox;
        private RadioButton searchTabPageStringLatin;
        private RadioButton searchTabPageStringUTF16;
        private Button closeButton;
        private Button changeFormatButton;
        private Button changeTypeButton;
        private ToolStripMenuItem resourceListContextMenuItemChangeType;
        private ToolStripMenuItem resourceListContextMenuItemChangeFormat;
        private Button addResourceToAggButton;
        private DataGridViewTextBoxColumn itemNumberColumn;
        private DataGridViewTextBoxColumn typeColumn;
        private DataGridViewTextBoxColumn offsetColumn;
        private DataGridViewTextBoxColumn sizeColumn;
        private DataGridViewTextBoxColumn rawSizeColumn;
        private DataGridViewTextBoxColumn formatColumn;
        private DataGridViewTextBoxColumn virtualIdColumn;
    }
}