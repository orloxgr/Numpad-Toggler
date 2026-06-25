using System.Drawing;
using System.Windows.Forms;

namespace KeyboardToggler;

internal sealed class BehaviorSettingsControl : UserControl
{
    private readonly CheckBox _periodicPressCheckBox;
    private readonly NumericUpDown _intervalSecondsInput;
    private readonly NumericUpDown _randomFactorInput;
    private readonly Label _intervalLabel;
    private readonly Label _secondsLabel;
    private readonly Label _randomLabel;
    private readonly Label _percentLabel;
    private readonly Label _previewLabel;

    internal BehaviorSettingsControl()
    {
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Dock = DockStyle.Top;

        var group = new GroupBox
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top,
            Text = "Toggle behavior",
            Padding = new Padding(12)
        };

        var layout = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top,
            ColumnCount = 3,
            RowCount = 4
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

        _periodicPressCheckBox = new CheckBox
        {
            AutoSize = true,
            Text = "Auto-press active keys at intervals instead of " +
                   "continuously repeating them",
            Margin = new Padding(0, 0, 0, 10)
        };
        _periodicPressCheckBox.CheckedChanged += (_, _) => UpdateState();

        _intervalLabel = new Label
        {
            AutoSize = true,
            Text = "Press every",
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 4, 8, 4)
        };

        _intervalSecondsInput = new NumericUpDown
        {
            Minimum = 1,
            Maximum = 3600,
            Value = 10,
            Width = 80,
            TextAlign = HorizontalAlignment.Right,
            Margin = new Padding(0, 2, 8, 2)
        };
        _intervalSecondsInput.ValueChanged += (_, _) => UpdatePreview();

        _secondsLabel = new Label
        {
            AutoSize = true,
            Text = "seconds",
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 4, 0, 4)
        };

        _randomLabel = new Label
        {
            AutoSize = true,
            Text = "Random factor",
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 4, 8, 4)
        };

        _randomFactorInput = new NumericUpDown
        {
            Minimum = 0,
            Maximum = 100,
            Value = 10,
            Width = 80,
            TextAlign = HorizontalAlignment.Right,
            Margin = new Padding(0, 2, 8, 2)
        };
        _randomFactorInput.ValueChanged += (_, _) => UpdatePreview();

        _percentLabel = new Label
        {
            AutoSize = true,
            Text = "%",
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 4, 0, 4)
        };

        _previewLabel = new Label
        {
            AutoSize = true,
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(0, 8, 0, 0)
        };

        layout.Controls.Add(_periodicPressCheckBox, 0, 0);
        layout.SetColumnSpan(_periodicPressCheckBox, 3);
        layout.Controls.Add(_intervalLabel, 0, 1);
        layout.Controls.Add(_intervalSecondsInput, 1, 1);
        layout.Controls.Add(_secondsLabel, 2, 1);
        layout.Controls.Add(_randomLabel, 0, 2);
        layout.Controls.Add(_randomFactorInput, 1, 2);
        layout.Controls.Add(_percentLabel, 2, 2);
        layout.Controls.Add(_previewLabel, 0, 3);
        layout.SetColumnSpan(_previewLabel, 3);

        group.Controls.Add(layout);
        Controls.Add(group);

        LoadOptions(UserSettings.LoadBehaviorOptions());
    }

    internal BehaviorOptions Options => new(
        PeriodicPressEnabled: _periodicPressCheckBox.Checked,
        IntervalSeconds: decimal.ToInt32(_intervalSecondsInput.Value),
        RandomFactorPercent: decimal.ToInt32(_randomFactorInput.Value));

    internal void LoadOptions(BehaviorOptions options)
    {
        _periodicPressCheckBox.Checked = options.PeriodicPressEnabled;
        _intervalSecondsInput.Value = Math.Clamp(
            options.IntervalSeconds,
            decimal.ToInt32(_intervalSecondsInput.Minimum),
            decimal.ToInt32(_intervalSecondsInput.Maximum));
        _randomFactorInput.Value = Math.Clamp(
            options.RandomFactorPercent,
            decimal.ToInt32(_randomFactorInput.Minimum),
            decimal.ToInt32(_randomFactorInput.Maximum));
        UpdateState();
    }

    private void UpdateState()
    {
        var enabled = _periodicPressCheckBox.Checked;
        _intervalLabel.Enabled = enabled;
        _intervalSecondsInput.Enabled = enabled;
        _secondsLabel.Enabled = enabled;
        _randomLabel.Enabled = enabled;
        _randomFactorInput.Enabled = enabled;
        _percentLabel.Enabled = enabled;
        UpdatePreview();
    }

    private void UpdatePreview()
    {
        if (!_periodicPressCheckBox.Checked)
        {
            _previewLabel.Text =
                "Active keys use continuous Windows-style repeating.";
            return;
        }

        var options = Options;
        _previewLabel.Text =
            $"Each active key will be tapped every " +
            $"{options.MinimumIntervalSeconds:0.##}–" +
            $"{options.MaximumIntervalSeconds:0.##} seconds.";
    }
}
