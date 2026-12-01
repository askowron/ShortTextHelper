using Microsoft.Win32;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ShortTextHelper.Classes
{
    public enum ThemeMode
    {
        System,
        Light,
        Dark
    }

    /// <summary>
    /// Flat, Windows 11-like look shared by all windows.
    /// Mode System follows the Windows light/dark app mode; environment variable SHORTTEXTHELPER_THEME=light|dark overrides any mode.
    /// Forms re-run their ApplyTheme() after <see cref="SetMode"/> to switch live.
    /// </summary>
    static class Theme
    {
        public static readonly float Scale = DetectScale();

        public static ThemeMode Mode { get; private set; }
        public static bool IsDark { get; private set; }

        public static Color Background { get; private set; }
        public static Color Surface { get; private set; }
        public static Color SurfaceAlt { get; private set; }
        public static Color Border { get; private set; }
        public static Color Hover { get; private set; }
        public static Color Pressed { get; private set; }
        public static Color Text { get; private set; }
        public static Color TextMuted { get; private set; }
        public static Color Accent { get; private set; }
        public static Color AccentHover { get; private set; }
        public static Color AccentPressed { get; private set; }
        public static Color AccentText { get; private set; }
        public static Color Selection { get; private set; }

        static Theme()
        {
            SetMode(ThemeMode.System);
        }

        public static void SetMode(ThemeMode mode)
        {
            Mode = mode;
            IsDark = DetectDarkMode(mode);

            Background = IsDark ? Color.FromArgb(32, 32, 32) : Color.FromArgb(243, 243, 243);
            Surface = IsDark ? Color.FromArgb(43, 43, 43) : Color.White;
            SurfaceAlt = IsDark ? Color.FromArgb(48, 48, 48) : Color.FromArgb(250, 250, 250);
            Border = IsDark ? Color.FromArgb(66, 66, 66) : Color.FromArgb(222, 222, 222);
            Hover = IsDark ? Color.FromArgb(58, 58, 58) : Color.FromArgb(234, 234, 234);
            Pressed = IsDark ? Color.FromArgb(70, 70, 70) : Color.FromArgb(222, 222, 222);
            Text = IsDark ? Color.FromArgb(242, 242, 242) : Color.FromArgb(28, 28, 28);
            TextMuted = IsDark ? Color.FromArgb(170, 170, 170) : Color.FromArgb(100, 100, 100);
            Accent = IsDark ? Color.FromArgb(96, 205, 255) : Color.FromArgb(0, 95, 184);
            AccentHover = Blend(Accent, Background, 0.12f);
            AccentPressed = Blend(Accent, Background, 0.24f);
            AccentText = IsDark ? Color.Black : Color.White;
            Selection = IsDark ? Color.FromArgb(30, 66, 94) : Color.FromArgb(214, 232, 248);
        }

        public static readonly Font UiFont = new Font("Segoe UI", 9.75f);
        public static readonly Font UiFontSemibold = new Font("Segoe UI Semibold", 9.75f);

        private static readonly string IconFontFamily = FindIconFont();

        /// <summary>
        /// Scale a 96-DPI pixel value to the current DPI
        /// </summary>
        public static int S(int px) => (int)Math.Round(px * Scale);

        /// <summary>
        /// Window background, text color and (in dark mode) dark title bar
        /// </summary>
        public static void ApplyForm(Form form)
        {
            form.BackColor = Background;
            form.ForeColor = Text;
            OnHandle(form, () => SetDarkTitleBar(form));
        }

        public static void StyleTextBox(TextBox textBox)
        {
            textBox.BackColor = Surface;
            textBox.ForeColor = Text;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            ApplyDarkScrollbars(textBox);
        }

        public static void StyleGrid(DataGridView grid)
        {
            EnableDoubleBuffering(grid);
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Surface;
            grid.GridColor = Border;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowHeadersVisible = false;
            grid.AllowUserToResizeRows = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = S(38);
            grid.RowTemplate.Height = S(38);

            DataGridViewCellStyle header = grid.ColumnHeadersDefaultCellStyle;
            header.BackColor = Surface;
            header.ForeColor = TextMuted;
            header.SelectionBackColor = Surface;
            header.SelectionForeColor = TextMuted;
            header.Font = UiFontSemibold;
            header.Padding = new Padding(S(10), 0, S(10), 0);

            DataGridViewCellStyle cell = grid.DefaultCellStyle;
            cell.BackColor = Surface;
            cell.ForeColor = Text;
            cell.SelectionBackColor = Selection;
            cell.SelectionForeColor = Text;
            cell.Font = UiFont;
            cell.Padding = new Padding(S(10), 0, S(10), 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = SurfaceAlt;

            ApplyDarkScrollbars(grid);
        }

        /// <summary>
        /// Grey placeholder text shown in an empty text box
        /// </summary>
        public static void SetCueBanner(TextBox textBox, string text)
        {
            OnHandle(textBox, () => SendMessage(textBox.Handle, EM_SETCUEBANNER, (IntPtr)1, text));
        }

        /// <summary>
        /// Render a Segoe Fluent Icons / Segoe MDL2 Assets glyph as an image; returns fallback when neither font is installed
        /// </summary>
        public static Image Glyph(char glyph, Color color, Image fallback = null, int size = 16)
        {
            if (IconFontFamily == null) return fallback;

            int px = S(size);
            Bitmap bmp = new Bitmap(px, px);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Font font = new Font(IconFontFamily, px, GraphicsUnit.Pixel))
            using (SolidBrush brush = new SolidBrush(color))
            using (StringFormat format = new StringFormat(StringFormat.GenericTypographic))
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.DrawString(glyph.ToString(), font, brush, new RectangleF(0, 0, px, px), format);
            }
            return bmp;
        }

        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            if (d <= 0)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Color Blend(Color a, Color b, float amountOfB)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * amountOfB),
                (int)(a.G + (b.G - a.G) * amountOfB),
                (int)(a.B + (b.B - a.B) * amountOfB));
        }

        private static void ApplyDarkScrollbars(Control control)
        {
            OnHandle(control, () =>
            {
                string theme = IsDark ? "DarkMode_Explorer" : "Explorer";
                SetWindowTheme(control.Handle, theme, null);
                // DataGridView hosts its scrollbars as child controls
                foreach (Control child in control.Controls)
                    SetWindowTheme(child.Handle, theme, null);
            });
        }

        private static void SetDarkTitleBar(Form form)
        {
            int dark = IsDark ? 1 : 0;
            // 20 = DWMWA_USE_IMMERSIVE_DARK_MODE, 19 on Windows 10 builds before 20H1
            if (DwmSetWindowAttribute(form.Handle, 20, ref dark, sizeof(int)) != 0)
                DwmSetWindowAttribute(form.Handle, 19, ref dark, sizeof(int));
        }

        private static void EnableDoubleBuffering(Control control)
        {
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(control, true, null);
        }

        /// <summary>
        /// Run native styling once the window handle exists; failures only cost the cosmetic effect
        /// </summary>
        private static void OnHandle(Control control, Action action)
        {
            Action safe = () =>
            {
                try { action(); }
                catch (DllNotFoundException) { }
                catch (EntryPointNotFoundException) { }
            };

            if (control.IsHandleCreated)
                safe();
            else
                control.HandleCreated += (s, e) => safe();
        }

        private static bool DetectDarkMode(ThemeMode mode)
        {
            string forced = Environment.GetEnvironmentVariable("SHORTTEXTHELPER_THEME");
            if (string.Equals(forced, "dark", StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(forced, "light", StringComparison.OrdinalIgnoreCase)) return false;
            if (mode != ThemeMode.System) return mode == ThemeMode.Dark;

            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                    return key?.GetValue("AppsUseLightTheme") is int value && value == 0;
            }
            catch
            {
                return false;
            }
        }

        private static float DetectScale()
        {
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                return g.DpiX / 96f;
        }

        private static string FindIconFont()
        {
            foreach (string name in new[] { "Segoe Fluent Icons", "Segoe MDL2 Assets" })
                using (Font font = new Font(name, 10f))
                    if (font.Name == name) return name;
            return null;
        }

        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string subAppName, string subIdList);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, string lParam);
    }
}
