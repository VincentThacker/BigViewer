namespace BigViewer.SingleFile
{
    partial class MainWindow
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
            openFileButton = new Button();
            editButton = new Button();
            pathBox = new TextBox();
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
            resourceListContextMenuItemEdit = new ToolStripMenuItem();
            resourceListContextMenuItemReplace = new ToolStripMenuItem();
            resourceListContextMenuItemChangeType = new ToolStripMenuItem();
            resourceListContextMenuItemChangeFormat = new ToolStripMenuItem();
            infoBox = new ListBox();
            searchButton = new Button();
            resultsBox = new ListBox();
            replaceButton = new Button();
            viewButton = new Button();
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
            changeFormatButton = new Button();
            changeTypeButton = new Button();
            menuStrip = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            openFileToolStripMenuItem = new ToolStripMenuItem();
            exportSelectedToolStripMenuItem = new ToolStripMenuItem();
            exportAllToolStripMenuItem = new ToolStripMenuItem();
            exportToCsvToolStripMenuItem = new ToolStripMenuItem();
            saveFileToolStripMenuItem = new ToolStripMenuItem();
            toolsToolStripMenuItem = new ToolStripMenuItem();
            addResourceOutsideNamedSectionToolStripMenuItem = new ToolStripMenuItem();
            removeResourceOutsideNamedSectionToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            additionalInfoToolStripMenuItem = new ToolStripMenuItem();
            addResourceToNamedSectionToolStripMenuItem = new ToolStripMenuItem();
            removeResourceFromNamedSectionToolStripMenuItem = new ToolStripMenuItem();
            editSpriteGluParamsToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)resourceList).BeginInit();
            resourceListContextMenu.SuspendLayout();
            searchOptionsGroupBox.SuspendLayout();
            searchTabControl.SuspendLayout();
            searchTabPageBinary.SuspendLayout();
            searchTabPageNumber.SuspendLayout();
            searchTabPageString.SuspendLayout();
            fileOptionsGroupBox.SuspendLayout();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // openFileButton
            // 
            openFileButton.Location = new Point(12, 44);
            openFileButton.Name = "openFileButton";
            openFileButton.Size = new Size(112, 34);
            openFileButton.TabIndex = 0;
            openFileButton.Text = "Open";
            openFileButton.UseVisualStyleBackColor = true;
            openFileButton.Click += openFileToolStripMenuItem_Click;
            // 
            // editButton
            // 
            editButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            editButton.Enabled = false;
            editButton.Location = new Point(124, 228);
            editButton.Name = "editButton";
            editButton.Size = new Size(112, 34);
            editButton.TabIndex = 5;
            editButton.Text = "Edit";
            editButton.UseVisualStyleBackColor = true;
            editButton.Click += editButton_Click;
            // 
            // pathBox
            // 
            pathBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pathBox.BorderStyle = BorderStyle.FixedSingle;
            pathBox.Location = new Point(130, 46);
            pathBox.Name = "pathBox";
            pathBox.ReadOnly = true;
            pathBox.Size = new Size(916, 31);
            pathBox.TabIndex = 1;
            pathBox.TabStop = false;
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
            resourceList.Location = new Point(12, 84);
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
            resourceListContextMenuItemExportSelected.Click += exportSelectedToolStripMenuItem_Click;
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
            infoBox.Size = new Size(348, 192);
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
            // replaceButton
            // 
            replaceButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            replaceButton.Enabled = false;
            replaceButton.Location = new Point(242, 228);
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
            viewButton.Location = new Point(6, 228);
            viewButton.Name = "viewButton";
            viewButton.Size = new Size(112, 34);
            viewButton.TabIndex = 4;
            viewButton.Text = "View";
            viewButton.UseVisualStyleBackColor = true;
            viewButton.Click += viewButton_Click;
            // 
            // searchOptionsGroupBox
            // 
            searchOptionsGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            searchOptionsGroupBox.Controls.Add(searchDataOnlyCheckBox);
            searchOptionsGroupBox.Controls.Add(searchTabControl);
            searchOptionsGroupBox.Controls.Add(searchButton);
            searchOptionsGroupBox.Controls.Add(resultsBox);
            searchOptionsGroupBox.Enabled = false;
            searchOptionsGroupBox.Location = new Point(686, 398);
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
            fileOptionsGroupBox.Controls.Add(changeFormatButton);
            fileOptionsGroupBox.Controls.Add(changeTypeButton);
            fileOptionsGroupBox.Controls.Add(infoBox);
            fileOptionsGroupBox.Controls.Add(viewButton);
            fileOptionsGroupBox.Controls.Add(editButton);
            fileOptionsGroupBox.Controls.Add(replaceButton);
            fileOptionsGroupBox.Enabled = false;
            fileOptionsGroupBox.Location = new Point(686, 84);
            fileOptionsGroupBox.Name = "fileOptionsGroupBox";
            fileOptionsGroupBox.Size = new Size(360, 308);
            fileOptionsGroupBox.TabIndex = 3;
            fileOptionsGroupBox.TabStop = false;
            fileOptionsGroupBox.Text = "File";
            // 
            // changeFormatButton
            // 
            changeFormatButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            changeFormatButton.Enabled = false;
            changeFormatButton.Location = new Point(183, 268);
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
            changeTypeButton.Location = new Point(6, 268);
            changeTypeButton.Name = "changeTypeButton";
            changeTypeButton.Size = new Size(171, 34);
            changeTypeButton.TabIndex = 7;
            changeTypeButton.Text = "Change Type";
            changeTypeButton.UseVisualStyleBackColor = true;
            changeTypeButton.Click += changeTypeButton_Click;
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(24, 24);
            menuStrip.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, toolsToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1058, 33);
            menuStrip.TabIndex = 12;
            menuStrip.Text = "Menu";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openFileToolStripMenuItem, exportSelectedToolStripMenuItem, exportAllToolStripMenuItem, exportToCsvToolStripMenuItem, saveFileToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(54, 29);
            fileToolStripMenuItem.Text = "File";
            // 
            // openFileToolStripMenuItem
            // 
            openFileToolStripMenuItem.Name = "openFileToolStripMenuItem";
            openFileToolStripMenuItem.Size = new Size(236, 34);
            openFileToolStripMenuItem.Text = "Open";
            openFileToolStripMenuItem.Click += openFileToolStripMenuItem_Click;
            // 
            // exportSelectedToolStripMenuItem
            // 
            exportSelectedToolStripMenuItem.Enabled = false;
            exportSelectedToolStripMenuItem.Name = "exportSelectedToolStripMenuItem";
            exportSelectedToolStripMenuItem.Size = new Size(236, 34);
            exportSelectedToolStripMenuItem.Text = "Export Selected";
            exportSelectedToolStripMenuItem.Click += exportSelectedToolStripMenuItem_Click;
            // 
            // exportAllToolStripMenuItem
            // 
            exportAllToolStripMenuItem.Enabled = false;
            exportAllToolStripMenuItem.Name = "exportAllToolStripMenuItem";
            exportAllToolStripMenuItem.Size = new Size(236, 34);
            exportAllToolStripMenuItem.Text = "Export All";
            exportAllToolStripMenuItem.Click += exportAllToolStripMenuItem_Click;
            // 
            // exportToCsvToolStripMenuItem
            // 
            exportToCsvToolStripMenuItem.Enabled = false;
            exportToCsvToolStripMenuItem.Name = "exportToCsvToolStripMenuItem";
            exportToCsvToolStripMenuItem.Size = new Size(236, 34);
            exportToCsvToolStripMenuItem.Text = "Export to CSV";
            exportToCsvToolStripMenuItem.Click += exportToCsvToolStripMenuItem_Click;
            // 
            // saveFileToolStripMenuItem
            // 
            saveFileToolStripMenuItem.Enabled = false;
            saveFileToolStripMenuItem.Name = "saveFileToolStripMenuItem";
            saveFileToolStripMenuItem.Size = new Size(236, 34);
            saveFileToolStripMenuItem.Text = "Save As";
            saveFileToolStripMenuItem.Click += saveFileToolStripMenuItem_Click;
            // 
            // toolsToolStripMenuItem
            // 
            toolsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addResourceOutsideNamedSectionToolStripMenuItem, removeResourceOutsideNamedSectionToolStripMenuItem, toolStripSeparator1, additionalInfoToolStripMenuItem, addResourceToNamedSectionToolStripMenuItem, removeResourceFromNamedSectionToolStripMenuItem, editSpriteGluParamsToolStripMenuItem });
            toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            toolsToolStripMenuItem.Size = new Size(69, 29);
            toolsToolStripMenuItem.Text = "Tools";
            // 
            // addResourceOutsideNamedSectionToolStripMenuItem
            // 
            addResourceOutsideNamedSectionToolStripMenuItem.Enabled = false;
            addResourceOutsideNamedSectionToolStripMenuItem.Name = "addResourceOutsideNamedSectionToolStripMenuItem";
            addResourceOutsideNamedSectionToolStripMenuItem.Size = new Size(327, 34);
            addResourceOutsideNamedSectionToolStripMenuItem.Text = "Add Resource";
            addResourceOutsideNamedSectionToolStripMenuItem.Click += addResourceOutsideNamedSectionToolStripMenuItem_Click;
            // 
            // removeResourceOutsideNamedSectionToolStripMenuItem
            // 
            removeResourceOutsideNamedSectionToolStripMenuItem.Enabled = false;
            removeResourceOutsideNamedSectionToolStripMenuItem.Name = "removeResourceOutsideNamedSectionToolStripMenuItem";
            removeResourceOutsideNamedSectionToolStripMenuItem.Size = new Size(327, 34);
            removeResourceOutsideNamedSectionToolStripMenuItem.Text = "Remove Resource";
            removeResourceOutsideNamedSectionToolStripMenuItem.Click += removeResourceOutsideNamedSectionToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(324, 6);
            // 
            // additionalInfoToolStripMenuItem
            // 
            additionalInfoToolStripMenuItem.Enabled = false;
            additionalInfoToolStripMenuItem.Name = "additionalInfoToolStripMenuItem";
            additionalInfoToolStripMenuItem.Size = new Size(327, 34);
            additionalInfoToolStripMenuItem.Text = "Additional Info";
            additionalInfoToolStripMenuItem.Click += additionalInfoToolStripMenuItem_Click;
            // 
            // addResourceToNamedSectionToolStripMenuItem
            // 
            addResourceToNamedSectionToolStripMenuItem.Enabled = false;
            addResourceToNamedSectionToolStripMenuItem.Name = "addResourceToNamedSectionToolStripMenuItem";
            addResourceToNamedSectionToolStripMenuItem.Size = new Size(327, 34);
            addResourceToNamedSectionToolStripMenuItem.Text = "Add Resource (Section)";
            addResourceToNamedSectionToolStripMenuItem.Click += addResourceToNamedSectionToolStripMenuItem_Click;
            // 
            // removeResourceFromNamedSectionToolStripMenuItem
            // 
            removeResourceFromNamedSectionToolStripMenuItem.Enabled = false;
            removeResourceFromNamedSectionToolStripMenuItem.Name = "removeResourceFromNamedSectionToolStripMenuItem";
            removeResourceFromNamedSectionToolStripMenuItem.Size = new Size(327, 34);
            removeResourceFromNamedSectionToolStripMenuItem.Text = "Remove Resource (Section)";
            removeResourceFromNamedSectionToolStripMenuItem.Click += removeResourceFromNamedSectionToolStripMenuItem_Click;
            // 
            // editSpriteGluParamsToolStripMenuItem
            // 
            editSpriteGluParamsToolStripMenuItem.Enabled = false;
            editSpriteGluParamsToolStripMenuItem.Name = "editSpriteGluParamsToolStripMenuItem";
            editSpriteGluParamsToolStripMenuItem.Size = new Size(327, 34);
            editSpriteGluParamsToolStripMenuItem.Text = "Edit SpriteGlu Params";
            editSpriteGluParamsToolStripMenuItem.Click += editSpriteGluParamsToolStripMenuItem_Click;
            // 
            // MainWindow
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1058, 936);
            Controls.Add(menuStrip);
            Controls.Add(fileOptionsGroupBox);
            Controls.Add(searchOptionsGroupBox);
            Controls.Add(resourceList);
            Controls.Add(pathBox);
            Controls.Add(openFileButton);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = Properties.Resources.icon;
            MainMenuStrip = menuStrip;
            MaximizeBox = false;
            Name = "MainWindow";
            Text = "Big Viewer";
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
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button openFileButton;
        private Button editButton;
        private TextBox pathBox;
        private DataGridView resourceList;
        private ListBox infoBox;
        private Button searchButton;
        private ListBox resultsBox;
        private Button replaceButton;
        private Button viewButton;
        private ContextMenuStrip resourceListContextMenu;
        private ToolStripMenuItem resourceListContextMenuItemView;
        private ToolStripMenuItem resourceListContextMenuItemExportSelected;
        private ToolStripMenuItem resourceListContextMenuItemEdit;
        private ToolStripMenuItem resourceListContextMenuItemReplace;
        private ToolStripMenuItem resourceListContextMenuItemChangeType;
        private ToolStripMenuItem resourceListContextMenuItemChangeFormat;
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
        private DataGridViewTextBoxColumn itemNumberColumn;
        private DataGridViewTextBoxColumn typeColumn;
        private DataGridViewTextBoxColumn offsetColumn;
        private DataGridViewTextBoxColumn sizeColumn;
        private DataGridViewTextBoxColumn rawSizeColumn;
        private DataGridViewTextBoxColumn formatColumn;
        private DataGridViewTextBoxColumn virtualIdColumn;
        private CheckBox searchDataOnlyCheckBox;
        private RadioButton searchTabPageStringLatin;
        private RadioButton searchTabPageStringUTF16;
        private MenuStrip menuStrip;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem additionalInfoToolStripMenuItem;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem openFileToolStripMenuItem;
        private ToolStripMenuItem exportSelectedToolStripMenuItem;
        private ToolStripMenuItem exportAllToolStripMenuItem;
        private ToolStripMenuItem saveFileToolStripMenuItem;
        private Button changeFormatButton;
        private Button changeTypeButton;
        private ToolStripMenuItem addResourceToNamedSectionToolStripMenuItem;
        private ToolStripMenuItem editSpriteGluParamsToolStripMenuItem;
        private ToolStripMenuItem exportToCsvToolStripMenuItem;
        private ToolStripMenuItem removeResourceFromNamedSectionToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem addResourceOutsideNamedSectionToolStripMenuItem;
        private ToolStripMenuItem removeResourceOutsideNamedSectionToolStripMenuItem;
    }
}