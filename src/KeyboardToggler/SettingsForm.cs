using System.Drawing;
using System.Windows.Forms;

namespace KeyboardToggler;

internal sealed class SettingsForm : Form
{
    private readonly CheckBox _runWithWindowsCheckBox;
    private readonly BehaviorSettingsControl _behaviorSettings;

    internal SettingsForm()
    {
        Text = "Keyboard Toggler Settings";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = true;
        ClientSize = new Size(600, 300);
        Font = new Font("Segoe UI", 9f);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 1,
            RowCount = 3
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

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

        var buttonPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Margin = new Padding(0)
        };

        var saveButton = new Button
        {
            AutoSize = true,
            Text = "Save",
            Padding = new Padding(14, 5, 14, 5)
        };
        saveButton.Click += (_, _) => SaveAndClose();

        var cancelButton = new Button
        {
            AutoSize = true,
            Text = "Cancel",
            Padding = new Padding(14, 5, 14, 5),
            DialogResult = DialogResult.Cancel
        };

        buttonPanel.Controls.Add(saveButton);
        buttonPanel.Controls.Add(cancelButton);
        layout.Controls.Add(_runWithWindowsCheckBox, 0, 0);
        layout.Controls.Add(_behaviorSettings, 0, 1);
        layout.Controls.Add(buttonPanel, 0, 2);

        Controls.Add(layout);
        AcceptButton = saveButton;
        CancelButton = cancelButton;
    }

    private void SaveAndClose()
    {
        try
        {
            UserSettings.SetRunWithWindows(_runWithWindowsCheckBox.Checked);
            UserSettings.SaveBehaviorOptions(_behaviorSettings.Options);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Keyboard Toggler could not save the settings.\n\n" +
                exception.Message,
                "Keyboard Toggler",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
