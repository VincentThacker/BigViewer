namespace BigViewer.MultiFile
{
    partial class MainWindow
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            openFileButton = new Button();
            pathBox = new TextBox();
            resourceFileTabs = new TabControl();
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
            openFileButton.Click += openFileButton_Click;
            // 
            // pathBox
            // 
            pathBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pathBox.BorderStyle = BorderStyle.FixedSingle;
            pathBox.Location = new Point(130, 46);
            pathBox.Name = "pathBox";
            pathBox.ReadOnly = true;
            pathBox.Size = new Size(948, 31);
            pathBox.TabIndex = 1;
            pathBox.TabStop = false;
            // 
            // resourceFileTabs
            // 
            resourceFileTabs.Location = new Point(12, 84);
            resourceFileTabs.Name = "resourceFileTabs";
            resourceFileTabs.SelectedIndex = 0;
            resourceFileTabs.Size = new Size(1066, 902);
            resourceFileTabs.TabIndex = 2;
            // 
            // MainWindow
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1090, 999);
            Controls.Add(resourceFileTabs);
            Controls.Add(openFileButton);
            Controls.Add(pathBox);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = Properties.Resources.icon;
            MaximizeBox = false;
            Name = "MainWindow";
            Text = "Big Viewer";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button openFileButton;
        internal TextBox pathBox;
        private TabControl resourceFileTabs;
    }
}
