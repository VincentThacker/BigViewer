namespace BigViewer.SingleFile
{
    partial class AddRemoveResourceNamedSectionDialog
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
            sectionNumberSelect = new ComboBox();
            positionInSectionSelect = new ComboBox();
            openFileButton = new Button();
            pathBox = new TextBox();
            okButton = new Button();
            sectionLabel = new Label();
            positionInSectionLabel = new Label();
            cancelButton = new Button();
            typeLabel = new Label();
            formatLabel = new Label();
            typeSelect = new ComboBox();
            formatSelect = new ComboBox();
            resourcePositionTextLabel = new Label();
            resourcePositionLabel = new Label();
            SuspendLayout();
            // 
            // sectionNumberSelect
            // 
            sectionNumberSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            sectionNumberSelect.FormattingEnabled = true;
            sectionNumberSelect.Location = new Point(97, 54);
            sectionNumberSelect.Name = "sectionNumberSelect";
            sectionNumberSelect.Size = new Size(182, 33);
            sectionNumberSelect.TabIndex = 2;
            sectionNumberSelect.SelectedIndexChanged += sectionNumberSelect_SelectedIndexChanged;
            // 
            // positionInSectionSelect
            // 
            positionInSectionSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            positionInSectionSelect.FormattingEnabled = true;
            positionInSectionSelect.Location = new Point(97, 93);
            positionInSectionSelect.Name = "positionInSectionSelect";
            positionInSectionSelect.Size = new Size(182, 33);
            positionInSectionSelect.TabIndex = 3;
            positionInSectionSelect.SelectedIndexChanged += positionInSectionSelect_SelectedIndexChanged;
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
            okButton.TabIndex = 6;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // sectionLabel
            // 
            sectionLabel.AutoSize = true;
            sectionLabel.Location = new Point(17, 57);
            sectionLabel.Name = "sectionLabel";
            sectionLabel.Size = new Size(74, 25);
            sectionLabel.TabIndex = 8;
            sectionLabel.Text = "Section:";
            // 
            // positionInSectionLabel
            // 
            positionInSectionLabel.AutoSize = true;
            positionInSectionLabel.Location = new Point(12, 96);
            positionInSectionLabel.Name = "positionInSectionLabel";
            positionInSectionLabel.Size = new Size(79, 25);
            positionInSectionLabel.TabIndex = 9;
            positionInSectionLabel.Text = "Position:";
            // 
            // cancelButton
            // 
            cancelButton.Anchor = AnchorStyles.Bottom;
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(312, 174);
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
            formatSelect.Location = new Point(424, 93);
            formatSelect.Name = "formatSelect";
            formatSelect.Size = new Size(182, 33);
            formatSelect.TabIndex = 5;
            // 
            // resourcePositionTextLabel
            // 
            resourcePositionTextLabel.Anchor = AnchorStyles.Bottom;
            resourcePositionTextLabel.AutoSize = true;
            resourcePositionTextLabel.Location = new Point(12, 138);
            resourcePositionTextLabel.Name = "resourcePositionTextLabel";
            resourcePositionTextLabel.Size = new Size(0, 25);
            resourcePositionTextLabel.TabIndex = 12;
            // 
            // resourcePositionLabel
            // 
            resourcePositionLabel.Anchor = AnchorStyles.Bottom;
            resourcePositionLabel.AutoSize = true;
            resourcePositionLabel.Location = new Point(288, 138);
            resourcePositionLabel.Name = "resourcePositionLabel";
            resourcePositionLabel.Size = new Size(0, 25);
            resourcePositionLabel.TabIndex = 13;
            // 
            // AddRemoveResourceNamedSectionDialog
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(618, 220);
            Controls.Add(resourcePositionLabel);
            Controls.Add(resourcePositionTextLabel);
            Controls.Add(formatSelect);
            Controls.Add(typeSelect);
            Controls.Add(formatLabel);
            Controls.Add(typeLabel);
            Controls.Add(cancelButton);
            Controls.Add(positionInSectionLabel);
            Controls.Add(sectionLabel);
            Controls.Add(okButton);
            Controls.Add(pathBox);
            Controls.Add(openFileButton);
            Controls.Add(positionInSectionSelect);
            Controls.Add(sectionNumberSelect);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = Properties.Resources.icon;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddRemoveResourceNamedSectionDialog";
            Text = "AddRemoveResourceNamedSectionDialog";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox sectionNumberSelect;
        private ComboBox positionInSectionSelect;
        private Button openFileButton;
        private TextBox pathBox;
        private Button okButton;
        private Label sectionLabel;
        private Label positionInSectionLabel;
        private Button cancelButton;
        private Label typeLabel;
        private Label formatLabel;
        private ComboBox typeSelect;
        private ComboBox formatSelect;
        private Label resourcePositionTextLabel;
        private Label resourcePositionLabel;
    }
}