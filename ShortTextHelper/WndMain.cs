using ShortTextHelper.Classes;
using ShortTextHelper.Model;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq;
using System.Reflection;

namespace ShortTextHelper
{
    public partial class WndMain : Form
    {
        private bool Modified = false;

        /// <summary>
        /// Grid row under the mouse cursor (-1 = none)
        /// </summary>
        private int hoverRow = -1;

        /// <summary>
        /// Saved language choice (null = follow Windows); Localization.Current is the resolved language
        /// </summary>
        private string savedLanguage;

        /// <summary>
        /// Show the window maximized at startup instead of starting hidden in the tray
        /// </summary>
        private bool startMaximized;

        /// <summary>
        /// Constructor
        /// </summary>
        public WndMain()
        {
            InitializeComponent();

            var Version = Assembly.GetExecutingAssembly().GetName().Version;
            Text += $" - APPIT v.{Version.Major}.{Version.Minor}.{Version.Build}" + (Version.Revision > 0 ? $".{Version.Revision}" : "");

            tsslPath.Text = Storage.Init();

            StorageModel model = Storage.GetStorage().ReadData(tsslPath.Text);
            savedLanguage = model.Language;
            startMaximized = model.StartMaximized;
            // Saved choice first; the SHORTTEXTHELPER_LANG test override wins over it
            Localization.SetLanguage(Environment.GetEnvironmentVariable("SHORTTEXTHELPER_LANG") ?? savedLanguage ?? Localization.Detect());
            Theme.SetMode(model.Theme);

            ApplyTheme();
            BuildTrayMenu();
            ApplyTexts();
            LoadItems(model);

            if (startMaximized)
            {
                WindowState = FormWindowState.Maximized;
                allowVisible = true; // Application.Run() shows the window instead of starting in the tray
            }
        }

        /// <summary>
        /// Options window: language, theme, start with Windows, start maximized
        /// </summary>
        private void tsbSettings_Click(object sender, EventArgs e)
        {
            AppOptions current = new AppOptions
            {
                Language = savedLanguage,
                Theme = Theme.Mode,
                Autostart = Autostart.IsEnabled(),
                StartMaximized = startMaximized
            };

            using (WndOptions options = new WndOptions(current))
            {
                if (options.ShowDialog(this) == DialogResult.OK)
                    ApplyOptions(current, options.Result);
            }
        }

        private void ApplyOptions(AppOptions before, AppOptions after)
        {
            savedLanguage = after.Language;
            Localization.SetLanguage(savedLanguage ?? Localization.Detect());
            ApplyTexts();

            if (after.Theme != before.Theme)
            {
                Theme.SetMode(after.Theme);
                ApplyTheme();
                Refresh();
            }

            startMaximized = after.StartMaximized;

            if (after.Autostart != before.Autostart)
            {
                try
                {
                    Autostart.SetEnabled(after.Autostart);
                }
                catch (Exception exc)
                {
                    MessageBox.Show(exc.Message, Strings.ErrorCaption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            // Settings are written right away, together with the snippets
            SaveData();
        }

        /// <summary>
        /// Right-click menu of the tray icon: Show/Hide and Exit (texts are set each time it opens)
        /// </summary>
        private void BuildTrayMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip(components)
            {
                Renderer = new ModernToolStripRenderer(),
                Font = Theme.UiFont,
                ShowImageMargin = false,
                Padding = new Padding(Theme.S(4))
            };

            Padding itemPadding = new Padding(Theme.S(8), Theme.S(6), Theme.S(24), Theme.S(6));
            ToolStripMenuItem showHide = new ToolStripMenuItem { Font = Theme.UiFontSemibold, Padding = itemPadding };
            showHide.Click += (s, e) => ToggleWindow();
            ToolStripMenuItem exit = new ToolStripMenuItem { Padding = itemPadding };
            exit.Click += (s, e) => ExitFromTray();

            menu.Items.Add(showHide);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(exit);
            menu.Opening += (s, e) =>
            {
                showHide.Text = IsShownOnScreen() ? Strings.TrayHide : Strings.TrayShow;
                exit.Text = Strings.TrayExit;
            };

            notifyIcon.ContextMenuStrip = menu;
        }

        /// <summary>
        /// Close the app from the tray; closing the window saves changes (WndMain_FormClosing)
        /// </summary>
        private void ExitFromTray()
        {
            // An open dialog (e.g. editing a snippet) has to be finished first
            if (OwnedForms.Length > 0)
            {
                ShowFromTray();
                OwnedForms[0].Activate();
                return;
            }

            Close();
        }

        /// <summary>
        /// Set all user-visible texts in the current language
        /// </summary>
        private void ApplyTexts()
        {
            tsbCreate.Text = Strings.New;
            tsbEdit.Text = Strings.Edit;
            tsbDelete.Text = Strings.Delete;
            tsbClear.Text = Strings.ClearSearch;
            toolStripLabel1.Text = Strings.Search;
            Theme.SetCueBanner(tstbFilter.TextBox, Strings.SearchPlaceholder);

            tsbSettings.Text = Strings.Options;

            TitleColumn.HeaderText = Strings.ColumnTitle;
            TextColumn.HeaderText = Strings.ColumnText;
            UsagesColumn.HeaderText = Strings.ColumnUsages;
            TakeColumn.Text = Strings.Copy;
            Grid.Invalidate();
        }

        /// <summary>
        /// Colors, icons and DPI-dependent sizes (see Classes/Theme.cs)
        /// </summary>
        private void ApplyTheme()
        {
            Theme.ApplyForm(this);

            // Toolbar
            toolStrip1.Font = Theme.UiFont;
            toolStrip1.Padding = new Padding(Theme.S(10), Theme.S(8), Theme.S(14), Theme.S(8));
            toolStrip1.Renderer = new ModernToolStripRenderer
            {
                SearchBoxItems = new ToolStripItem[] { toolStripLabel1, tstbFilter, tsbClear },
                IsSearchFocused = () => tstbFilter.Focused
            };

            Padding buttonPadding = new Padding(Theme.S(6), Theme.S(4), Theme.S(8), Theme.S(4));
            foreach (ToolStripButton button in new[] { tsbCreate, tsbEdit, tsbDelete })
            {
                button.Padding = buttonPadding;
                button.Margin = new Padding(0, 0, Theme.S(2), 0);
            }
            tsbCreate.Image = Theme.Glyph('', Theme.Accent, tsbCreate.Image);   // Add
            tsbEdit.Image = Theme.Glyph('', Theme.Text, tsbEdit.Image);         // Edit
            tsbDelete.Image = Theme.Glyph('', Theme.Text, tsbDelete.Image);     // Delete

            // Search box: [search icon][text box][clear] drawn as one rounded field by the renderer
            Image searchIcon = Theme.Glyph('', Theme.TextMuted);
            if (searchIcon != null)
            {
                toolStripLabel1.Image = searchIcon;
                toolStripLabel1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            }
            toolStripLabel1.Padding = new Padding(Theme.S(6), 0, Theme.S(2), 0);
            tsbClear.Image = Theme.Glyph('', Theme.TextMuted, tsbClear.Image, 12);

            // Options button
            tsbSettings.Image = Theme.Glyph('', Theme.Text);                  // Settings
            tsbSettings.Padding = new Padding(Theme.S(6));
            tsbSettings.Margin = new Padding(Theme.S(8), 0, 0, 0);
            tsbClear.Size = new Size(Theme.S(26), Theme.S(26));
            tstbFilter.BackColor = Theme.Surface;
            tstbFilter.ForeColor = Theme.Text;
            tstbFilter.Font = Theme.UiFont;
            tstbFilter.Width = Theme.S(240);

            // Status bar
            statusStrip1.Font = Theme.UiFont;
            statusStrip1.Padding = new Padding(Theme.S(12), 0, Theme.S(12), Theme.S(2));
            statusStrip1.Renderer = new ModernToolStripRenderer();

            // Grid as a card with a 1px border
            pnlGrid.BackColor = Theme.Background;
            pnlGrid.Padding = new Padding(Theme.S(12), 0, Theme.S(12), Theme.S(12));
            pnlCard.BackColor = Theme.Border;
            Theme.StyleGrid(Grid);

            // DataGridView column widths are not DPI-scaled automatically
            TitleColumn.Width = Theme.S(220);
            TitleColumn.DefaultCellStyle.Font = Theme.UiFontSemibold;
            TextColumn.DefaultCellStyle.ForeColor = Theme.TextMuted;
            TextColumn.DefaultCellStyle.SelectionForeColor = Theme.TextMuted;
            UsagesColumn.Width = Theme.S(96);
            UsagesColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            UsagesColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            UsagesColumn.DefaultCellStyle.ForeColor = Theme.TextMuted;
            UsagesColumn.DefaultCellStyle.SelectionForeColor = Theme.TextMuted;
            TakeColumn.Width = Theme.S(104);
        }

        /// <summary>
        /// Fill Grid with short text items from storage
        /// </summary>
        /// <param name="model"></param>
        private void LoadItems(StorageModel model)
        {
            if (model != null)
            {
                foreach (ShortTextItemModel item in model.Items)
                    Grid.Rows.Add(item.Title, item.TextContent, item.Usages);
            }
        }

        /// <summary>
        /// Create new short text item
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tsbCreate_Click(object sender, EventArgs e)
        {
            using (WndEditItem editItem = new WndEditItem())
            {
                if (editItem.ShowDialog(this) == DialogResult.OK)
                {
                    Grid.Rows.Add(editItem.Data.Title, editItem.Data.TextContent);

                    SetModified();
                }
            }
        }

        /// <summary>
        /// Edit short text item
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tsbEdit_Click(object sender, EventArgs e)
        {
            if (Grid.SelectedRows.Count == 1)
            {
                using (WndEditItem editItem = new WndEditItem(
                    new Model.ShortTextItemModel()
                    {
                        Title = (string)Grid.SelectedRows[0].Cells["TitleColumn"].Value,
                        TextContent = (string)Grid.SelectedRows[0].Cells["TextColumn"].Value
                    }
                    ))
                {
                    if (editItem.ShowDialog(this) == DialogResult.OK)
                    {
                        if (MessageBox.Show(Strings.ResetUsagesQuestion, Strings.ResetUsagesCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            Grid.SelectedRows[0].Cells["UsagesColumn"].Value = null;

                        Grid.SelectedRows[0].Cells["TitleColumn"].Value = editItem.Data.Title;
                        Grid.SelectedRows[0].Cells["TextColumn"].Value = editItem.Data.TextContent;

                        SetModified();
                    }
                }
            }

        }

        /// <summary>
        /// Double click on cell action
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // header

            CopySelectedRowToClipboard();
            MinimizeMainForm();
        }

        /// <summary>
        /// Set modification flag
        /// </summary>
        private void SetModified()
        {
            Modified = true;
        }

        /// <summary>
        /// Action before close main window
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void WndMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            // If modified flag is on - try to save model to storage
            if (Modified)
                SaveData();
        }

        /// <summary>
        /// Write snippets and settings to storage.xml
        /// </summary>
        private void SaveData()
        {
            try
            {
                StorageModel storageModel = new StorageModel();
                storageModel.LoadItems(Grid.Rows);
                storageModel.Language = savedLanguage;
                storageModel.Theme = Theme.Mode;
                storageModel.StartMaximized = startMaximized;
                Storage.GetStorage().SaveData(tsslPath.Text, storageModel);
                Modified = false;
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message, Strings.ErrorCaption, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Delete short text item
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tsbDelete_Click(object sender, EventArgs e)
        {
            if (Grid.SelectedRows.Count == 1)
            {
                Grid.Rows.RemoveAt(Grid.SelectedRows[0].Index);
                SetModified();
            }
        }

        /// <summary>
        /// Click on grid cell action
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // If clicked on button - copy short text content to clipboard and minimize window
            if (e.RowIndex >= 0 && e.ColumnIndex == TakeColumn.Index)
            {
                CopySelectedRowToClipboard();
                MinimizeMainForm();
            }
        }

        /// <summary>
        /// Copy selected grid row short text content to system clipboard
        /// </summary>
        private void CopySelectedRowToClipboard()
        {
            if (Grid.SelectedRows.Count == 1)
            {
                // If Text content is empty - just clear clipboard
                if (Grid.SelectedRows[0].Cells["TextColumn"].Value == null || ((string)Grid.SelectedRows[0].Cells["TextColumn"].Value).Length == 0)
                    Clipboard.Clear();
                else
                {
                    Clipboard.SetText((string)Grid.SelectedRows[0].Cells["TextColumn"].Value);
                    if (Grid.SelectedRows[0].Cells["UsagesColumn"].Value == null)
                        Grid.SelectedRows[0].Cells["UsagesColumn"].Value = 1;
                    else
                        Grid.SelectedRows[0].Cells["UsagesColumn"].Value = ((int)Grid.SelectedRows[0].Cells["UsagesColumn"].Value) + 1;

                    SetModified();
                }
            }
        }

        private void MinimizeMainForm()
        {
            HideToTray();
        }

        /// <summary>
        /// False until the user first opens the window from the tray - the app starts hidden
        /// </summary>
        private bool allowVisible = false;

        /// <summary>
        /// Start hidden in the system tray: Application.Run() would otherwise show the window.
        /// The handle is still created, so the form receives Windows shutdown messages and saves on close.
        /// </summary>
        protected override void SetVisibleCore(bool value)
        {
            if (!allowVisible)
            {
                value = false;
                if (!IsHandleCreated) CreateHandle();
            }
            base.SetVisibleCore(value);
        }

        /// <summary>
        /// Kliknięcie w ikonę zasobnika: pokazuje okno, a gdy jest widoczne - chowa je
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void notifyIcon_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                ToggleWindow();
        }

        private bool IsShownOnScreen()
        {
            return Visible && WindowState != FormWindowState.Minimized;
        }

        /// <summary>
        /// Show the window, or hide it when it is already shown
        /// </summary>
        private void ToggleWindow()
        {
            if (IsShownOnScreen())
            {
                // An open dialog (e.g. editing a snippet) must not disappear behind its owner
                if (OwnedForms.Length > 0)
                    OwnedForms[0].Activate();
                else
                    HideToTray();
            }
            else
                ShowFromTray();
        }

        private void ShowFromTray()
        {
            allowVisible = true;
            // Always open in the middle of the screen with the mouse cursor (where the tray icon was clicked);
            // StartPosition alone is not enough, because the handle exists before the first show
            if (WindowState == FormWindowState.Normal)
                CenterOnCursorScreen();
            Show();
            if (WindowState == FormWindowState.Minimized)
            {
                WindowState = FormWindowState.Normal;
                CenterOnCursorScreen(); // hidden by minimizing: restored to the old place, so center it now
            }
            Activate();
        }

        /// <summary>
        /// Center the window in the working area of the monitor the mouse cursor is on
        /// </summary>
        private void CenterOnCursorScreen()
        {
            Rectangle area = Screen.FromPoint(Cursor.Position).WorkingArea;
            int width = Math.Min(Width, area.Width);
            int height = Math.Min(Height, area.Height);
            SetBounds(area.Left + (area.Width - width) / 2, area.Top + (area.Height - height) / 2, width, height);
        }

        private void HideToTray()
        {
            Hide();
        }

        /// <summary>
        /// Ukrywanie okna do zasobnika systemowego podczas minimalizowania
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void WndMain_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
                HideToTray();
        }

        /// <summary>
        /// Filtrowanie wyników
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
		private void tstbFilter_TextChanged(object sender, EventArgs e)
        {
            string filter = SanitizeSqlInput(tstbFilter.Text);

            foreach (DataGridViewRow row in Grid.Rows)
                row.Visible = string.IsNullOrEmpty(filter)
                    || CellContains(row.Cells["TitleColumn"], filter)
                    || CellContains(row.Cells["TextColumn"], filter);

            tsbClear.Visible = tstbFilter.Text.Length > 0;
            Grid.Invalidate(); // refresh empty-state message
		}

        /// <summary>
        /// Repaint the search box border when it gains or loses focus
        /// </summary>
        private void tstbFilter_FocusChanged(object sender, EventArgs e)
        {
            toolStrip1.Invalidate();
        }

        /// <summary>
        /// Case-insensitive, null-safe check whether cell text contains the filter
        /// </summary>
        private static bool CellContains(DataGridViewCell cell, string filter)
        {
            string value = cell.Value as string;
            return value != null && value.IndexOf(filter, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        static string SanitizeSqlInput(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // Usuń niebezpieczne znaki
            string pattern = @"['"";\-]";
            string sanitized = Regex.Replace(input, pattern, string.Empty);

            // Możesz dodać dodatkowe reguły, np. zastąpienie znaków specjalnych
            return sanitized;
        }

		private void tsbClear_Click(object sender, EventArgs e)
		{
            tstbFilter.Text = string.Empty;
            tstbFilter.Focus();
		}

        /// <summary>
        /// Row hover highlight and single-line preview of multi-line text
        /// </summary>
        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.RowIndex == hoverRow)
                e.CellStyle.BackColor = Theme.Hover;

            if (e.ColumnIndex == TextColumn.Index && e.Value is string text)
            {
                e.Value = Regex.Replace(text.Trim(), @"\s*\r?\n\s*", "  ·  ");
                e.FormattingApplied = true;
            }
        }

        /// <summary>
        /// Flat header, no focus rectangle, and the "Copy" column drawn as a rounded button
        /// </summary>
        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.Border);
                using (Pen pen = new Pen(Theme.Border))
                    e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
                e.Handled = true;
                return;
            }

            if (e.ColumnIndex == TakeColumn.Index)
            {
                e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border | DataGridViewPaintParts.SelectionBackground);
                DrawCopyButton(e);
                e.Handled = true;
                return;
            }

            e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.Focus);
            e.Handled = true;
        }

        private void DrawCopyButton(DataGridViewCellPaintingEventArgs e)
        {
            Rectangle cell = e.CellBounds;
            // Width follows the (translated) caption, e.g. "Kopieren" is wider than "Copy"
            int textWidth = TextRenderer.MeasureText(TakeColumn.Text, Theme.UiFont).Width;
            int width = Math.Min(cell.Width - Theme.S(12), Math.Max(Theme.S(64), textWidth + Theme.S(16)));
            int height = Math.Min(cell.Height - Theme.S(8), Theme.S(26));
            Rectangle pill = new Rectangle(cell.Left + (cell.Width - width) / 2, cell.Top + (cell.Height - height) / 2, width, height);

            bool active = e.RowIndex == hoverRow || (e.State & DataGridViewElementStates.Selected) != 0;

            Graphics g = e.Graphics;
            SmoothingMode old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = Theme.RoundedRect(pill, Theme.S(4)))
            {
                if (active)
                    using (SolidBrush brush = new SolidBrush(Theme.Accent))
                        g.FillPath(brush, path);
                else
                    using (Pen pen = new Pen(Theme.Border))
                        g.DrawPath(pen, path);
            }
            g.SmoothingMode = old;

            TextRenderer.DrawText(g, TakeColumn.Text, Theme.UiFont, pill, active ? Theme.AccentText : Theme.Accent,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }

        private void Grid_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            SetHoverRow(e.RowIndex);
            Grid.Cursor = e.RowIndex >= 0 && e.ColumnIndex == TakeColumn.Index ? Cursors.Hand : Cursors.Default;
        }

        private void Grid_MouseLeave(object sender, EventArgs e)
        {
            SetHoverRow(-1);
        }

        private void SetHoverRow(int row)
        {
            if (row == hoverRow) return;

            int previous = hoverRow;
            hoverRow = row;
            if (previous >= 0 && previous < Grid.Rows.Count) Grid.InvalidateRow(previous);
            if (row >= 0) Grid.InvalidateRow(row);
        }

        /// <summary>
        /// Message shown when there is nothing to display
        /// </summary>
        private void Grid_Paint(object sender, PaintEventArgs e)
        {
            if (Grid.Rows.GetRowCount(DataGridViewElementStates.Visible) > 0) return;

            string message = string.IsNullOrEmpty(tstbFilter.Text) ? Strings.EmptyNoItems : Strings.EmptyNoMatch;
            Rectangle area = new Rectangle(0, Grid.ColumnHeadersHeight, Grid.ClientSize.Width, Grid.ClientSize.Height - Grid.ColumnHeadersHeight);
            TextRenderer.DrawText(e.Graphics, message, Theme.UiFont, area, Theme.TextMuted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }
	}
}
