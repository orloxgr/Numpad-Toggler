namespace KeyboardToggler;

internal readonly record struct BehaviorOptions(
    bool PeriodicPressEnabled,
    int IntervalSeconds,
    int RandomFactorPercent)
{
    internal static BehaviorOptions Default => new(
        PeriodicPressEnabled: false,
        IntervalSeconds: 10,
        RandomFactorPercent: 10);

    internal double MinimumIntervalSeconds =>
        IntervalSeconds * (1.0 - RandomFactorPercent / 100.0);

    internal double MaximumIntervalSeconds =>
        IntervalSeconds * (1.0 + RandomFactorPercent / 100.0);
}
