using System.Drawing;
using System.Drawing.Drawing2D;

namespace KeyboardToggler;

internal static class TrayIconFactory
{
    internal static Icon Create(bool enabled)
    {
        using var bitmap = new Bitmap(32, 32);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.Clear(Color.Transparent);

        var fill = enabled
            ? Color.FromArgb(38, 166, 91)
            : Color.FromArgb(105, 105, 105);

        using (var brush = new SolidBrush(fill))
        using (var border = new Pen(Color.White, 2f))
        {
            graphics.FillEllipse(brush, 2, 2, 28, 28);
            graphics.DrawEllipse(border, 3, 3, 26, 26);
        }

        using (var font = new Font(
                   "Segoe UI",
                   15f,
                   FontStyle.Bold,
                   GraphicsUnit.Pixel))
        using (var textBrush = new SolidBrush(Color.White))
        {
            const string text = "K";
            var size = graphics.MeasureString(text, font);
            graphics.DrawString(
                text,
                font,
                textBrush,
                (32f - size.Width) / 2f,
                (32f - size.Height) / 2f - 1f);
        }

        var nativeHandle = bitmap.GetHicon();
        try
        {
            using var temporary = Icon.FromHandle(nativeHandle);
            return (Icon)temporary.Clone();
        }
        finally
        {
            NativeMethods.DestroyIcon(nativeHandle);
        }
    }
}
