using BigViewer.Core;

namespace BigViewer.MultiFile
{
    public abstract partial class FixedSizeViewer : Form //, IUpdatableForm
    {
        protected ResourceFile parentResourceFile;
        protected string parentResourceFilePath;

        public FixedSizeViewer(ResourceFile? _parentResourceFile, string _parentResourceFilePath, object? tag)
        {
            if (_parentResourceFile != null && _parentResourceFile.IsEnhanced)
            {
                InitializeComponent();
                parentResourceFile = _parentResourceFile;
                parentResourceFilePath = _parentResourceFilePath;
                this.Tag = tag;
            }
            else
            {
                throw new ArgumentException("Parent resource cannot be null or not self-consistent!");
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            if (this.Owner == null || this.Owner.GetType() != typeof(MainWindow))
            {
                Close();
                throw new InvalidOperationException("Owner must be MainWindow!");
            }
            base.OnLoad(e);
        }

        public abstract void SetTitle(string _parentResourceFilePath);

        public abstract void DisplayInfoUI();

        protected virtual void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected virtual void exportButton_Click(object sender, EventArgs e)
        {
        }
    }
}