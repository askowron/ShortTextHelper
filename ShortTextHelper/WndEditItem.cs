using ShortTextHelper.Classes;
using ShortTextHelper.Model;
using System;
using System.Windows.Forms;

namespace ShortTextHelper
{
    public partial class WndEditItem : Form
    {
        private bool Modified = false;

        public ShortTextItemModel Data { get; private set; }

        public WndEditItem()
        {
            InitializeComponent();
            ApplyTheme();
            Data = new ShortTextItemModel();
            Text = Strings.NewItemTitle;
        }

        public WndEditItem(ShortTextItemModel model)
        {
            InitializeComponent();
            ApplyTheme();
            Data = model;
            Text = Strings.EditItemTitle;
            tbTitle.Text = model.Title;
            tbTextContent.Text = model.TextContent;
            // Filling the text boxes fires TextChanged - this is not a user modification
            Modified = false;
        }

        private void ApplyTheme()
        {
            Theme.ApplyForm(this);
            label1.Font = label2.Font = Theme.UiFontSemibold;
            Theme.StyleTextBox(tbTitle);
            Theme.StyleTextBox(tbTextContent);

            label1.Text = Strings.ColumnTitle;
            label2.Text = Strings.ColumnText;
            btnCancel.Text = Strings.Cancel;
        }

        private void btnOK_Click(object sender, System.EventArgs e)
        {
            Data.Title = tbTitle.Text;
            Data.TextContent = tbTextContent.Text;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, System.EventArgs e)
        {
            if (Modified)
                if (MessageBox.Show(Strings.DiscardQuestion, Strings.DiscardCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void SetModified()
        {
            Modified = true;
        }

        private void tbTitle_TextChanged(object sender, EventArgs e)
        {
            SetModified();
        }

        private void tbTextContent_TextChanged(object sender, EventArgs e)
        {
            SetModified();
        }
    }
}
