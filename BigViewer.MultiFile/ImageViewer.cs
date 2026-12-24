namespace BigViewer.MultiFile
{
    public class ImageViewer : Form //, IUpdatableForm
    {
        private PictureBox imageBox;

        public ImageViewer(ReadOnlySpan<byte> data, string titleSuffix, (string, int) resId)
        {
            this.Tag = resId;
            this.MinimumSize = Size.Empty;
            this.AutoSize = true;
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.Icon = Properties.Resources.icon;
            SetTitle(titleSuffix);

            imageBox = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.AutoSize,
                BackColor = Color.Transparent
            };
            using (MemoryStream ms = new MemoryStream(data.Length))
            {
                ms.Write(data);
                ms.Position = 0;
                imageBox.Image = Image.FromStream(ms);
            }
            this.Controls.Add(imageBox);
        }

        public void SetTitle(string suffix)
        {
            this.Text = "[View] " + (this.Tag?.ToString() ?? "") + " in " + suffix;
        }

        public void DisplayInfoUI()
        {
            return;
        }
    }
}