namespace BigViewer.SingleFile
{
    partial class AddResourceToAggDialog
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
            positionSelect = new ComboBox();
            openFileButton = new Button();
            pathBox = new TextBox();
            okButton = new Button();
            positionInAggLabel = new Label();
            cancelButton = new Button();
            typeLabel = new Label();
            formatLabel = new Label();
            typeSelect = new ComboBox();
            formatSelect = new ComboBox();
            virtualIdNumericUpDown = new NumericUpDown();
            virtualIdLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)virtualIdNumericUpDown).BeginInit();
            SuspendLayout();
            // 
            // positionSelect
            // 
            positionSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            positionSelect.FormattingEnabled = true;
            positionSelect.Location = new Point(107, 54);
            positionSelect.Name = "positionSelect";
            positionSelect.Size = new Size(182, 33);
            positionSelect.TabIndex = 2;
            positionSelect.SelectedIndexChanged += positionSelect_SelectedIndexChanged;
            // 
            // openFileButton
            // 
            openFileButton.Location = new Point(12, 12);
            openFileButton.Name = "openFileButton";
            openFileButton.Size = new Size(112, 34);
            openFileButton.TabIndex = 0;
            openFileButton.Text = "Open";
            openFileButton.UseVisualStyleBackColor = true;
            openFileButton.Click += openFileButton_Click;
            // 
            // pathBox
            // 
            pathBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pathBox.Location = new Point(130, 14);
            pathBox.Name = "pathBox";
            pathBox.ReadOnly = true;
            pathBox.Size = new Size(476, 31);
            pathBox.TabIndex = 1;
            pathBox.TabStop = false;
            // 
            // okButton
            // 
            okButton.Anchor = AnchorStyles.Bottom;
            okButton.Location = new Point(194, 132);
            okButton.Name = "okButton";
            okButton.Size = new Size(112, 34);
            okButton.TabIndex = 6;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // positionInAggLabel
            // 
            positionInAggLabel.AutoSize = true;
            positionInAggLabel.Location = new Point(22, 57);
            positionInAggLabel.Name = "positionInAggLabel";
            positionInAggLabel.Size = new Size(79, 25);
            positionInAggLabel.TabIndex = 8;
            positionInAggLabel.Text = "Position:";
            // 
            // cancelButton
            // 
            cancelButton.Anchor = AnchorStyles.Bottom;
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(312, 132);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(112, 34);
            cancelButton.TabIndex = 7;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // typeLabel
            // 
            typeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            typeLabel.AutoSize = true;
            typeLabel.Location = new Point(365, 57);
            typeLabel.Name = "typeLabel";
            typeLabel.Size = new Size(53, 25);
            typeLabel.TabIndex = 10;
            typeLabel.Text = "Type:";
            // 
            // formatLabel
            // 
            formatLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            formatLabel.AutoSize = true;
            formatLabel.Location = new Point(345, 96);
            formatLabel.Name = "formatLabel";
            formatLabel.Size = new Size(73, 25);
            formatLabel.TabIndex = 11;
            formatLabel.Text = "Format:";
            // 
            // typeSelect
            // 
            typeSelect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            typeSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            typeSelect.Enabled = false;
            typeSelect.FormattingEnabled = true;
            typeSelect.Items.AddRange(new object[] { "string" });
            typeSelect.Location = new Point(424, 54);
            typeSelect.Name = "typeSelect";
            typeSelect.Size = new Size(182, 33);
            typeSelect.TabIndex = 4;
            // 
            // formatSelect
            // 
            formatSelect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            formatSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            formatSelect.Enabled = false;
            formatSelect.FormattingEnabled = true;
            formatSelect.Items.AddRange(new object[] { "none" });
            formatSelect.Location = new Point(424, 93);
            formatSelect.Name = "formatSelect";
            formatSelect.Size = new Size(182, 33);
            formatSelect.TabIndex = 5;
            // 
            // virtualIdNumericUpDown
            // 
            virtualIdNumericUpDown.Enabled = false;
            virtualIdNumericUpDown.Location = new Point(107, 93);
            virtualIdNumericUpDown.Maximum = new decimal(new int[] { 32767, 0, 0, 0 });
            virtualIdNumericUpDown.Name = "virtualIdNumericUpDown";
            virtualIdNumericUpDown.Size = new Size(182, 31);
            virtualIdNumericUpDown.TabIndex = 3;
            // 
            // virtualIdLabel
            // 
            virtualIdLabel.AutoSize = true;
            virtualIdLabel.Location = new Point(12, 95);
            virtualIdLabel.Name = "virtualIdLabel";
            virtualIdLabel.Size = new Size(89, 25);
            virtualIdLabel.TabIndex = 9;
            virtualIdLabel.Text = "Virtual ID:";
            // 
            // AddResourceToAggDialog
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(618, 178);
            Controls.Add(virtualIdLabel);
            Controls.Add(virtualIdNumericUpDown);
            Controls.Add(formatSelect);
            Controls.Add(typeSelect);
            Controls.Add(formatLabel);
            Controls.Add(typeLabel);
            Controls.Add(cancelButton);
            Controls.Add(positionInAggLabel);
            Controls.Add(okButton);
            Controls.Add(pathBox);
            Controls.Add(openFileButton);
            Controls.Add(positionSelect);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = Properties.Resources.icon;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddResourceToAggDialog";
            Text = "Add Resource to Agg";
            ((System.ComponentModel.ISupportInitialize)virtualIdNumericUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox positionSelect;
        private Button openFileButton;
        private TextBox pathBox;
        private Button okButton;
        private Label positionInAggLabel;
        private Button cancelButton;
        private Label typeLabel;
        private Label formatLabel;
        private ComboBox typeSelect;
        private ComboBox formatSelect;
        private NumericUpDown virtualIdNumericUpDown;
        private Label virtualIdLabel;
    }
}