using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ShortTextHelper.Classes
{
    /// <summary>
    /// Flat tool/status strip: no gradients or borders, rounded hover highlight,
    /// and an optional rounded "search box" drawn behind a group of items.
    /// </summary>
    class ModernToolStripRenderer : ToolStripProfessionalRenderer
    {
        /// <summary>
        /// Items (icon, text box, clear button) that are drawn together as one search box
        /// </summary>
        public ToolStripItem[] SearchBoxItems { get; set; }

        public Func<bool> IsSearchFocused { get; set; }

        public ModernToolStripRenderer()
        {
            RoundedEdges = false;
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            bool isMenu = e.ToolStrip is ToolStripDropDown;
            using (SolidBrush brush = new SolidBrush(isMenu ? Theme.Surface : Theme.Background))
                e.Graphics.FillRectangle(brush, e.AffectedBounds);

            if (SearchBoxItems != null && SearchBoxItems.Length > 0 && SearchBoxItems[0].Owner == e.ToolStrip)
                DrawSearchBox(e.Graphics);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            // Only drop-down menus get a thin border
            if (!(e.ToolStrip is ToolStripDropDown)) return;
            using (Pen pen = new Pen(Theme.Border))
                e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
        }

        protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e)
        {
            ToolStripButton button = e.Item as ToolStripButton;
            if (button != null)
                DrawHighlight(e, button.Selected || button.Checked, button.Pressed);
        }

        protected override void OnRenderDropDownButtonBackground(ToolStripItemRenderEventArgs e)
        {
            DrawHighlight(e, e.Item.Selected, e.Item.Pressed);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            DrawHighlight(e, e.Item.Selected && e.Item.Enabled, false, Theme.S(3));
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        {
            // no separate image column background
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            using (Image check = Theme.Glyph('', Theme.Accent))
            {
                if (check != null)
                    e.Graphics.DrawImage(check, e.ImageRectangle.Left + (e.ImageRectangle.Width - check.Width) / 2,
                        e.ImageRectangle.Top + (e.ImageRectangle.Height - check.Height) / 2);
                else
                    base.OnRenderItemCheck(e);
            }
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            int y = e.Item.Height / 2;
            using (Pen pen = new Pen(Theme.Border))
                e.Graphics.DrawLine(pen, Theme.S(4), y, e.Item.Width - Theme.S(4), y);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = Theme.TextMuted;
            base.OnRenderArrow(e);
        }

        private static void DrawHighlight(ToolStripItemRenderEventArgs e, bool selected, bool pressed, int inset = 1)
        {
            if (!selected && !pressed) return;

            Rectangle r = new Rectangle(inset, 1, e.Item.Width - 2 * inset - 1, e.Item.Height - 3);
            SmoothingMode old = e.Graphics.SmoothingMode;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = Theme.RoundedRect(r, Theme.S(4)))
            using (SolidBrush brush = new SolidBrush(pressed ? Theme.Pressed : Theme.Hover))
                e.Graphics.FillPath(brush, path);
            e.Graphics.SmoothingMode = old;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item is ToolStripStatusLabel || !e.Item.Enabled ? Theme.TextMuted : Theme.Text;
            base.OnRenderItemText(e);
        }

        private void DrawSearchBox(Graphics g)
        {
            Rectangle box = Rectangle.Empty;
            foreach (ToolStripItem item in SearchBoxItems)
                if (item.Available)
                    box = box.IsEmpty ? item.Bounds : Rectangle.Union(box, item.Bounds);
            if (box.IsEmpty) return;

            int height = Theme.S(32);
            box = new Rectangle(box.Left - Theme.S(4), box.Top + (box.Height - height) / 2, box.Width + Theme.S(8), height);

            bool focused = IsSearchFocused != null && IsSearchFocused();
            SmoothingMode old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = Theme.RoundedRect(box, Theme.S(4)))
            using (SolidBrush fill = new SolidBrush(Theme.Surface))
            using (Pen pen = new Pen(focused ? Theme.Accent : Theme.Border))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
            g.SmoothingMode = old;
        }
    }
}
