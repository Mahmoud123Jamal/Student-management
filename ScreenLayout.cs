using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    internal static class ScreenLayout
    {
        private const int DesignWidth = 900;
        private const int DesignHeight = 655;

        private class Placement
        {
            public Control Control;
            public Rectangle OriginalBounds;
            public Font OriginalFont;
            public float OriginalFontSize;
        }

        private static Dictionary<Form, List<Placement>> placements =
            new Dictionary<Form, List<Placement>>();

        public static void Attach(Form form)
        {
            if (form == null || placements.ContainsKey(form))
            {
                return;
            }

            form.AutoScroll = false;
            form.MaximizeBox = false;

            if (form.FormBorderStyle != FormBorderStyle.None)
            {
                form.FormBorderStyle = FormBorderStyle.FixedSingle;
            }

            form.StartPosition = FormStartPosition.CenterScreen;

            List<Placement> snapshot = new List<Placement>();

            foreach (Control control in form.Controls)
            {
                Placement placement = new Placement();
                placement.Control = control;
                placement.OriginalBounds = control.Bounds;
                placement.OriginalFont = control.Font;
                placement.OriginalFontSize = control.Font.Size;
                snapshot.Add(placement);
            }

            placements[form] = snapshot;

            form.Resize += WhenFormResizes;
            form.Shown += WhenFormResizes;
            form.Disposed += WhenFormDisposed;

            form.WindowState = FormWindowState.Maximized;

            ApplyScale(form);
        }

        private static void WhenFormResizes(object sender, EventArgs e)
        {
            Form form = sender as Form;

            if (form != null)
            {
                ApplyScale(form);
            }
        }

        private static void WhenFormDisposed(object sender, EventArgs e)
        {
            Form form = sender as Form;

            if (form == null)
            {
                return;
            }

            placements.Remove(form);
        }

        private static void ApplyScale(Form form)
        {
            if (form == null || form.IsDisposed)
            {
                return;
            }

            List<Placement> snapshot = null;

            if (!placements.TryGetValue(form, out snapshot))
            {
                return;
            }

            float scaleX = (float)form.ClientSize.Width / DesignWidth;
            float scaleY = (float)form.ClientSize.Height / DesignHeight;

            if (scaleX <= 0f || scaleY <= 0f)
            {
                return;
            }

            float fontScale = (scaleX + scaleY) / 2f;

            int contentLeft = int.MaxValue;
            int contentRight = 0;
            int contentTop = int.MaxValue;
            int contentBottom = 0;

            foreach (Placement placement in snapshot)
            {
                if (placement.Control.Parent != form)
                {
                    continue;
                }

                if (placement.Control.Dock != DockStyle.None)
                {
                    continue;
                }

                int left = (int)Math.Round(placement.OriginalBounds.X * scaleX);
                int right = left + (int)Math.Round(placement.OriginalBounds.Width * scaleX);
                int top = (int)Math.Round(placement.OriginalBounds.Y * scaleY);
                int bottom = top + (int)Math.Round(placement.OriginalBounds.Height * scaleY);

                if (left < contentLeft)
                {
                    contentLeft = left;
                }

                if (right > contentRight)
                {
                    contentRight = right;
                }

                if (top < contentTop)
                {
                    contentTop = top;
                }

                if (bottom > contentBottom)
                {
                    contentBottom = bottom;
                }
            }

            if (contentLeft == int.MaxValue)
            {
                contentLeft = 0;
            }

            int contentWidth = contentRight - contentLeft;
            int contentHeight = contentBottom - contentTop;
            int freeWidth = form.ClientSize.Width - contentWidth;
            int freeHeight = form.ClientSize.Height - contentHeight;
            int offsetX = freeWidth > 0 ? (freeWidth / 2) - contentLeft : -contentLeft;
            int offsetY = freeHeight > 0 ? (freeHeight / 2) - contentTop : -contentTop;

            form.SuspendLayout();

            foreach (Placement placement in snapshot)
            {
                Control control = placement.Control;

                if (control.Parent != form)
                {
                    continue;
                }

                if (control.Dock != DockStyle.None)
                {
                    continue;
                }

                int left = (int)Math.Round(placement.OriginalBounds.X * scaleX) + offsetX;
                int top = (int)Math.Round(placement.OriginalBounds.Y * scaleY) + offsetY;
                int width = Math.Max(1, (int)Math.Round(placement.OriginalBounds.Width * scaleX));
                int height = Math.Max(1, (int)Math.Round(placement.OriginalBounds.Height * scaleY));

                control.Bounds = new Rectangle(left, top, width, height);

                if (placement.OriginalFont != null)
                {
                    float fontSize = placement.OriginalFontSize * fontScale;

                    if (fontSize < 1f)
                    {
                        fontSize = 1f;
                    }

                    control.Font = new Font(
                        placement.OriginalFont.FontFamily,
                        fontSize,
                        placement.OriginalFont.Style);
                }
            }

            form.ResumeLayout();
        }
    }
}
