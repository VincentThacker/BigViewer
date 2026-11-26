namespace BigViewer.SingleFile
{
    partial class SpriteGluParamsEditor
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
            packCountNumericUpDown = new NumericUpDown();
            spriteCountNumericUpDown = new NumericUpDown();
            spriteMapCountNumericUpDown = new NumericUpDown();
            archetypeCountNumericUpDown = new NumericUpDown();
            okButton = new Button();
            cancelButton = new Button();
            packCountLabel = new Label();
            spriteCountLabel = new Label();
            spriteMapCountLabel = new Label();
            archetypeCountLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)packCountNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spriteCountNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spriteMapCountNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)archetypeCountNumericUpDown).BeginInit();
            SuspendLayout();
            // 
            // packCountNumericUpDown
            // 
            packCountNumericUpDown.Enabled = false;
            packCountNumericUpDown.Location = new Point(158, 12);
            packCountNumericUpDown.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            packCountNumericUpDown.Name = "packCountNumericUpDown";
            packCountNumericUpDown.Size = new Size(180, 31);
            packCountNumericUpDown.TabIndex = 0;
            // 
            // spriteCountNumericUpDown
            // 
            spriteCountNumericUpDown.Enabled = false;
            spriteCountNumericUpDown.Location = new Point(158, 49);
            spriteCountNumericUpDown.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            spriteCountNumericUpDown.Name = "spriteCountNumericUpDown";
            spriteCountNumericUpDown.Size = new Size(180, 31);
            spriteCountNumericUpDown.TabIndex = 1;
            // 
            // spriteMapCountNumericUpDown
            // 
            spriteMapCountNumericUpDown.Enabled = false;
            spriteMapCountNumericUpDown.Location = new Point(158, 86);
            spriteMapCountNumericUpDown.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            spriteMapCountNumericUpDown.Name = "spriteMapCountNumericUpDown";
            spriteMapCountNumericUpDown.Size = new Size(180, 31);
            spriteMapCountNumericUpDown.TabIndex = 2;
            // 
            // archetypeCountNumericUpDown
            // 
            archetypeCountNumericUpDown.Enabled = false;
            archetypeCountNumericUpDown.Location = new Point(158, 123);
            archetypeCountNumericUpDown.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            archetypeCountNumericUpDown.Name = "archetypeCountNumericUpDown";
            archetypeCountNumericUpDown.Size = new Size(180, 31);
            archetypeCountNumericUpDown.TabIndex = 3;
            // 
            // okButton
            // 
            okButton.DialogResult = DialogResult.OK;
            okButton.Location = new Point(57, 160);
            okButton.Name = "okButton";
            okButton.Size = new Size(112, 34);
            okButton.TabIndex = 4;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(175, 160);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(112, 34);
            cancelButton.TabIndex = 5;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // packCountLabel
            // 
            packCountLabel.AutoSize = true;
            packCountLabel.Location = new Point(57, 14);
            packCountLabel.Name = "packCountLabel";
            packCountLabel.Size = new Size(95, 25);
            packCountLabel.TabIndex = 6;
            packCountLabel.Text = "PackCount";
            // 
            // spriteCountLabel
            // 
            spriteCountLabel.AutoSize = true;
            spriteCountLabel.Location = new Point(46, 51);
            spriteCountLabel.Name = "spriteCountLabel";
            spriteCountLabel.Size = new Size(106, 25);
            spriteCountLabel.TabIndex = 7;
            spriteCountLabel.Text = "SpriteCount";
            // 
            // spriteMapCountLabel
            // 
            spriteMapCountLabel.AutoSize = true;
            spriteMapCountLabel.Location = new Point(10, 88);
            spriteMapCountLabel.Name = "spriteMapCountLabel";
            spriteMapCountLabel.Size = new Size(142, 25);
            spriteMapCountLabel.TabIndex = 8;
            spriteMapCountLabel.Text = "SpriteMapCount";
            // 
            // archetypeCountLabel
            // 
            archetypeCountLabel.AutoSize = true;
            archetypeCountLabel.Location = new Point(12, 125);
            archetypeCountLabel.Name = "archetypeCountLabel";
            archetypeCountLabel.Size = new Size(140, 25);
            archetypeCountLabel.TabIndex = 9;
            archetypeCountLabel.Text = "ArchetypeCount";
            // 
            // SpriteGluParamsEditor
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(350, 206);
            Controls.Add(archetypeCountLabel);
            Controls.Add(spriteMapCountLabel);
            Controls.Add(spriteCountLabel);
            Controls.Add(packCountLabel);
            Controls.Add(cancelButton);
            Controls.Add(okButton);
            Controls.Add(archetypeCountNumericUpDown);
            Controls.Add(spriteMapCountNumericUpDown);
            Controls.Add(spriteCountNumericUpDown);
            Controls.Add(packCountNumericUpDown);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = Properties.Resources.icon;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SpriteGluParamsEditor";
            Text = "Edit SpriteGlu Params";
            ((System.ComponentModel.ISupportInitialize)packCountNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)spriteCountNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)spriteMapCountNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)archetypeCountNumericUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown packCountNumericUpDown;
        private NumericUpDown spriteCountNumericUpDown;
        private NumericUpDown spriteMapCountNumericUpDown;
        private NumericUpDown archetypeCountNumericUpDown;
        private Button okButton;
        private Button cancelButton;
        private Label packCountLabel;
        private Label spriteCountLabel;
        private Label spriteMapCountLabel;
        private Label archetypeCountLabel;
    }
}