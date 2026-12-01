using ShortTextHelper.Classes;
using System;
using System.Windows.Forms;

namespace ShortTextHelper
{
    /// <summary>
    /// Values edited in the options window
    /// </summary>
    public class AppOptions
    {
        /// <summary>
        /// Language code, null = follow Windows
        /// </summary>
        public string Language { get; set; }
        public ThemeMode Theme { get; set; }
        public bool Autostart { get; set; }
        public bool StartMaximized { get; set; }
    }

    public partial class WndOptions : Form
    {
        /// <summary>
        /// Combo box entry: display text + value
        /// </summary>
        private class Choice
        {
            public string Text;
            public object Value;
            public override string ToString() => Text;
        }

        public AppOptions Result { get; private set; }

        public WndOptions(AppOptions current)
        {
            InitializeComponent();
            ApplyTheme();
            ApplyTexts();

            cbLanguage.Items.Add(new Choice { Text = Strings.AutomaticWindows, Value = null });
            foreach (string code in Localization.Supported)
                cbLanguage.Items.Add(new Choice { Text = Localization.NativeName(code), Value = code });
            cbLanguage.SelectedIndex = Math.Max(0, Array.IndexOf(Localization.Supported, current.Language) + 1);

            cbTheme.Items.Add(new Choice { Text = Strings.AutomaticWindows, Value = ThemeMode.System });
            cbTheme.Items.Add(new Choice { Text = Strings.ThemeLight, Value = ThemeMode.Light });
            cbTheme.Items.Add(new Choice { Text = Strings.ThemeDark, Value = ThemeMode.Dark });
            cbTheme.SelectedIndex = (int)current.Theme;

            chkAutostart.Checked = current.Autostart;
            chkStartMaximized.Checked = current.StartMaximized;
        }

        private void ApplyTheme()
        {
            Theme.ApplyForm(this);
            lblLanguage.Font = lblTheme.Font = Theme.UiFontSemibold;
            lblStartMaximizedHint.ForeColor = Theme.TextMuted;
            foreach (ComboBox combo in new[] { cbLanguage, cbTheme })
            {
                combo.FlatStyle = FlatStyle.Flat;
                combo.BackColor = Theme.Surface;
                combo.ForeColor = Theme.Text;
            }
            foreach (CheckBox check in new[] { chkAutostart, chkStartMaximized })
                check.ForeColor = Theme.Text;
        }

        private void ApplyTexts()
        {
            Text = Strings.Options;
            lblLanguage.Text = Strings.Language;
            lblTheme.Text = Strings.Theme;
            chkAutostart.Text = Strings.StartWithWindows;
            chkStartMaximized.Text = Strings.StartMaximized;
            lblStartMaximizedHint.Text = Strings.StartMaximizedHint;
            btnCancel.Text = Strings.Cancel;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK)
            {
                Result = new AppOptions
                {
                    Language = (string)((Choice)cbLanguage.SelectedItem).Value,
                    Theme = (ThemeMode)((Choice)cbTheme.SelectedItem).Value,
                    Autostart = chkAutostart.Checked,
                    StartMaximized = chkStartMaximized.Checked
                };
            }
            base.OnFormClosing(e);
        }
    }
}
