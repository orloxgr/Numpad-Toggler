using System.Drawing;
using System.Windows.Forms;

namespace KeyboardToggler;

internal sealed class WelcomeForm : Form
{
    private readonly CheckBox _runWithWindowsCheckBox;
    private readonly BehaviorSettingsControl _behaviorSettings;
    private bool _settingsSaved;

    internal WelcomeForm()
    {
        Text = "Welcome to Keyboard Toggler";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = true;
        ClientSize = new Size(620, 800);
        Font = new Font("Segoe UI", 9f);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 1,
            RowCount = 7
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var heading = new Label
        {
            AutoSize = true,
            Text = "Keyboard Toggler is ready",
            Font = new Font(Font, FontStyle.Bold),
            Margin = new Padding(0, 0, 0, 12)
        };

        var aboutBox = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = SystemColors.Window,
            Text = AppInfo.AboutText,
            TabStop = false,
            Margin = new Padding(0, 0, 0, 14)
        };

        _runWithWindowsCheckBox = new CheckBox
        {
            AutoSize = true,
            Checked = UserSettings.RunWithWindowsIsEnabled(),
            Text = "Run Keyboard Toggler when Windows starts",
            Margin = new Padding(0, 0, 0, 14)
        };

        _behaviorSettings = new BehaviorSettingsControl
        {
            Margin = new Padding(0, 0, 0, 14)
        };

        var supportLink = AboutForm.CreateLink(
            "Buy me a Beer",
            AppInfo.WebsiteUrl);

        var repositoryLink = AboutForm.CreateLink(
            "View Keyboard Toggler on GitHub",
            AppInfo.RepositoryUrl);

        var buttonPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Margin = new Padding(0)
        };

        var minimizeButton = new Button
        {
            AutoSize = true,
            Text = "Minimize to tray",
            Padding = new Padding(14, 5, 14, 5)
        };
        minimizeButton.Click += (_, _) => SaveAndClose();

        buttonPanel.Controls.Add(minimizeButton);
        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(aboutBox, 0, 1);
        layout.Controls.Add(supportLink, 0, 2);
        layout.Controls.Add(repositoryLink, 0, 3);
        layout.Controls.Add(_runWithWindowsCheckBox, 0, 4);
        layout.Controls.Add(_behaviorSettings, 0, 5);
        layout.Controls.Add(buttonPanel, 0, 6);

        Controls.Add(layout);
        AcceptButton = minimizeButton;
        FormClosing += HandleFormClosing;
    }

    private void SaveAndClose()
    {
        if (SaveSettings())
        {
            Close();
        }
    }

    private void HandleFormClosing(object? sender, FormClosingEventArgs args)
    {
        if (!_settingsSaved && !SaveSettings())
        {
            args.Cancel = true;
        }
    }

    private bool SaveSettings()
    {
        try
        {
            UserSettings.SetRunWithWindows(_runWithWindowsCheckBox.Checked);
            UserSettings.SaveBehaviorOptions(_behaviorSettings.Options);
            UserSettings.MarkWelcomeAsShown();
            _settingsSaved = true;
            return true;
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Keyboard Toggler could not save your settings.\n\n" +
                exception.Message,
                "Keyboard Toggler",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return false;
        }
    }
}
