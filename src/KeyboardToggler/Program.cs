using System.Threading;
using System.Windows.Forms;

namespace KeyboardToggler;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        using var singleInstance = new Mutex(
            initiallyOwned: true,
            name: @"Local\KeyboardToggler.SingleInstance",
            createdNew: out var isFirstInstance);

        if (!isFirstInstance)
        {
            MessageBox.Show(
                "Keyboard Toggler is already running in the notification area.",
                "Keyboard Toggler",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        ApplicationConfiguration.Initialize();
        using var context = new TogglerApplicationContext();
        Application.Run(context);
    }
}
