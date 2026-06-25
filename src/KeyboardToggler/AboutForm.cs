using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace KeyboardToggler;

internal sealed class AboutForm : Form
{
    internal AboutForm()
    {
        Text = "About Keyboard Toggler";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = true;
        ClientSize = new Size(600, 650);
        Font = new Font("Segoe UI", 9f);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 1,
            RowCount = 4
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var aboutBox = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = SystemColors.Window,
            Text = AppInfo.AboutText,
            TabStop = false,
            Margin = new Padding(0, 0, 0, 10)
        };

        var supportLink = CreateLink(
            "Buy me a Beer",
            AppInfo.WebsiteUrl);

        var repositoryLink = CreateLink(
            "View Keyboard Toggler on GitHub",
            AppInfo.RepositoryUrl);

        var buttonPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Margin = new Padding(0, 12, 0, 0)
        };

        var closeButton = new Button
        {
            AutoSize = true,
            Text = "Close",
            Padding = new Padding(14, 5, 14, 5),
            DialogResult = DialogResult.OK
        };

        buttonPanel.Controls.Add(closeButton);
        layout.Controls.Add(aboutBox, 0, 0);
        layout.Controls.Add(supportLink, 0, 1);
        layout.Controls.Add(repositoryLink, 0, 2);
        layout.Controls.Add(buttonPanel, 0, 3);

        Controls.Add(layout);
        AcceptButton = closeButton;
        CancelButton = closeButton;
    }

    internal static LinkLabel CreateLink(string text, string url)
    {
        var link = new LinkLabel
        {
            AutoSize = true,
            Text = text,
            Margin = new Padding(0, 3, 0, 3)
        };
        link.LinkClicked += (_, _) => OpenUrl(url);
        return link;
    }

    private static void OpenUrl(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url)
            {
                UseShellExecute = true
            });
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Windows could not open the link.\n\n{exception.Message}",
                "Keyboard Toggler",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
