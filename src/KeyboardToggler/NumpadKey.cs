namespace KeyboardToggler;

internal readonly record struct NumpadKey(
    ushort ScanCode,
    bool Extended,
    string DisplayName)
{
    public bool IsActivationKey =>
        this == NumpadKeys.Zero || this == NumpadKeys.Decimal;
}

internal static class NumpadKeys
{
    // Set 1 keyboard scan codes. Identifying the physical keys this way keeps
    // the utility independent of the current Num Lock state.
    public static readonly NumpadKey Zero     = new(0x52, false, "0");
    public static readonly NumpadKey One      = new(0x4F, false, "1");
    public static readonly NumpadKey Two      = new(0x50, false, "2");
    public static readonly NumpadKey Three    = new(0x51, false, "3");
    public static readonly NumpadKey Four     = new(0x4B, false, "4");
    public static readonly NumpadKey Five     = new(0x4C, false, "5");
    public static readonly NumpadKey Six      = new(0x4D, false, "6");
    public static readonly NumpadKey Seven    = new(0x47, false, "7");
    public static readonly NumpadKey Eight    = new(0x48, false, "8");
    public static readonly NumpadKey Nine     = new(0x49, false, "9");
    public static readonly NumpadKey Decimal  = new(0x53, false, ".");
    public static readonly NumpadKey Divide   = new(0x35, true,  "/");
    public static readonly NumpadKey Multiply = new(0x37, false, "*");
    public static readonly NumpadKey Subtract = new(0x4A, false, "-");
    public static readonly NumpadKey Add      = new(0x4E, false, "+");
    public static readonly NumpadKey Enter    = new(0x1C, true,  "Enter");

    public static readonly IReadOnlyList<NumpadKey> All =
    [
        Zero, One, Two, Three, Four, Five, Six, Seven, Eight, Nine,
        Decimal, Divide, Multiply, Subtract, Add, Enter
    ];

    public static bool TryFind(uint scanCode, bool extended, out NumpadKey key)
    {
        foreach (var candidate in All)
        {
            if (candidate.ScanCode == scanCode && candidate.Extended == extended)
            {
                key = candidate;
                return true;
            }
        }

        key = default;
        return false;
    }
}
