namespace BigViewer.SingleFile
{
    partial class AddRemoveResourceOutsideNamedSectionDialog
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
            cancelButton = new Button();
            typeLabel = new Label();
            formatLabel = new Label();
            typeSelect = new ComboBox();
            formatSelect = new ComboBox();
            positionInSectionLabel = new Label();
            precedingRleRadioButton = new RadioButton();
            rleLabel = new Label();
            followingRleRadioButton = new RadioButton();
            SuspendLayout();
            // 
            // positionSelect
            // 
            positionSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            positionSelect.FormattingEnabled = true;
            positionSelect.Location = new Point(97, 54);
            positionSelect.Name = "positionSelect";
            positionSelect.Size = new Size(182, 33);
            positionSelect.TabIndex = 2;
            // 
            // openFileButton
            // 
            openFileButton.Enabled = false;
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
            okButton.Location = new Point(194, 174);
            okButton.Name = "okButton";
            okButton.Size = new Size(112, 34);
            okButton.TabIndex = 7;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Anchor = AnchorStyles.Bottom;
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(312, 174);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(112, 34);
            cancelButton.TabIndex = 8;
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
            typeLabel.TabIndex = 11;
            typeLabel.Text = "Type:";
            // 
            // formatLabel
            // 
            formatLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            formatLabel.AutoSize = true;
            formatLabel.Location = new Point(345, 96);
            formatLabel.Name = "formatLabel";
            formatLabel.Size = new Size(73, 25);
            formatLabel.TabIndex = 12;
            formatLabel.Text = "Format:";
            // 
            // typeSelect
            // 
            typeSelect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            typeSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            typeSelect.Enabled = false;
            typeSelect.FormattingEnabled = true;
            typeSelect.Location = new Point(424, 54);
            typeSelect.Name = "typeSelect";
            typeSelect.Size = new Size(182, 33);
            typeSelect.TabIndex = 5;
            // 
            // formatSelect
            // 
            formatSelect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            formatSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            formatSelect.Enabled = false;
            formatSelect.FormattingEnabled = true;
            formatSelect.Location = new Point(424, 93);
            formatSelect.Name = "formatSelect";
            formatSelect.Size = new Size(182, 33);
            formatSelect.TabIndex = 6;
            // 
            // positionInSectionLabel
            // 
            positionInSectionLabel.AutoSize = true;
            positionInSectionLabel.Location = new Point(12, 57);
            positionInSectionLabel.Name = "positionInSectionLabel";
            positionInSectionLabel.Size = new Size(79, 25);
            positionInSectionLabel.TabIndex = 9;
            positionInSectionLabel.Text = "Position:";
            // 
            // precedingRleRadioButton
            // 
            precedingRleRadioButton.AutoSize = true;
            precedingRleRadioButton.Enabled = false;
            precedingRleRadioButton.Location = new Point(62, 95);
            precedingRleRadioButton.Name = "precedingRleRadioButton";
            precedingRleRadioButton.Size = new Size(115, 29);
            precedingRleRadioButton.TabIndex = 3;
            precedingRleRadioButton.TabStop = true;
            precedingRleRadioButton.Text = "Preceding";
            precedingRleRadioButton.UseVisualStyleBackColor = true;
            // 
            // rleLabel
            // 
            rleLabel.AutoSize = true;
            rleLabel.Location = new Point(12, 96);
            rleLabel.Name = "rleLabel";
            rleLabel.Size = new Size(44, 25);
            rleLabel.TabIndex = 10;
            rleLabel.Text = "RLE:";
            // 
            // followingRleRadioButton
            // 
            followingRleRadioButton.AutoSize = true;
            followingRleRadioButton.Enabled = false;
            followingRleRadioButton.Location = new Point(183, 95);
            followingRleRadioButton.Name = "followingRleRadioButton";
            followingRleRadioButton.Size = new Size(114, 29);
            followingRleRadioButton.TabIndex = 4;
            followingRleRadioButton.TabStop = true;
            followingRleRadioButton.Text = "Following";
            followingRleRadioButton.UseVisualStyleBackColor = true;
            // 
            // AddRemoveResourceOutsideNamedSectionDialog
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(618, 220);
            Controls.Add(followingRleRadioButton);
            Controls.Add(rleLabel);
            Controls.Add(precedingRleRadioButton);
            Controls.Add(formatSelect);
            Controls.Add(typeSelect);
            Controls.Add(formatLabel);
            Controls.Add(typeLabel);
            Controls.Add(cancelButton);
            Controls.Add(positionInSectionLabel);
            Controls.Add(okButton);
            Controls.Add(pathBox);
            Controls.Add(openFileButton);
            Controls.Add(positionSelect);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = Properties.Resources.icon;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddRemoveResourceOutsideNamedSectionDialog";
            Text = "AddRemoveResourceOutsideNamedSectionDialog";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox positionSelect;
        private Button openFileButton;
        private TextBox pathBox;
        private Button okButton;
        private Button cancelButton;
        private Label typeLabel;
        private Label formatLabel;
        private ComboBox typeSelect;
        private ComboBox formatSelect;
        private Label positionInSectionLabel;
        private RadioButton precedingRleRadioButton;
        private Label rleLabel;
        private RadioButton followingRleRadioButton;
    }
}