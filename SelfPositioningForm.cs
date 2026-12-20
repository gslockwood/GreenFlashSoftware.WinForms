using System.ComponentModel;
using System.Reflection;
using Microsoft.Win32;

namespace GreenFlashSoftware.WinForms;

/// <summary>
/// A form that REMEMBERS WHERE IT WAS: its position and monitor are kept in the registry,
/// HKEY_CURRENT_USER\Software\GreenFlashSoftware\&lt;the app's product name&gt; (Top, Left -- relative to the monitor --
/// and DeviceName), and restored the next time it opens. Use it instead of Form: MainForm : SelfPositioningForm.
/// George's class (DCS Mission Utility), moved into this shared library 2026-12-19 with these fixes:
///   - applied in OnLoad, AFTER the form's InitializeComponent: a designer StartPosition (CenterScreen) set in the
///     derived form no longer overrides the saved position (the base constructor ran first);
///   - the RUNNING app's product name (Assembly.GetEntryAssembly) -- GetExecutingAssembly would be this library's, and
///     every app would share one key;
///   - closed while minimized / maximized: the NORMAL position is saved (RestoreBounds) -- minimized saved -32000 and the
///     app reopened off-screen ("sometimes the apps are hidden"); a saved position is also pulled back onto the monitor's
///     working area (a resolution or monitor change);
///   - nothing runs in the Visual Studio designer; no product name -> the assembly name (no exception); OnFormClosing
///     (OnClosing is the old event).
/// No saved position yet: the form's own StartPosition (the designer's) is used.
/// </summary>
public class SelfPositioningForm : Form
{
    private const string Company = "GreenFlashSoftware"; // HKEY_CURRENT_USER\Software\GreenFlashSoftware

    /// <summary>Software\GreenFlashSoftware\&lt;product&gt; -- the product of the RUNNING app (its csproj &lt;Product&gt;).</summary>
    protected virtual string PositionKeyPath => $@"Software\{Company}\{AppProduct()}";

    private static string AppProduct()
    {
        var asm = Assembly.GetEntryAssembly();
        string? p = asm?.GetCustomAttribute<AssemblyProductAttribute>()?.Product;
        return !string.IsNullOrWhiteSpace(p) ? p : asm?.GetName().Name ?? "App";
    }

    /// <summary>True in the Visual Studio designer (it creates the base class too): no registry there.</summary>
    private bool InDesigner => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    protected override void OnLoad(EventArgs e)
    {
        if( !InDesigner ) Reposition();
        base.OnLoad(e);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if( !e.Cancel && !InDesigner ) SavePosition();
    }

    /// <summary>The saved position, on its monitor (gone: the primary one), kept inside that monitor's working area.</summary>
    private void Reposition()
    {
        try
        {
            using RegistryKey? key = Registry.CurrentUser.OpenSubKey(PositionKeyPath);
            if( key?.GetValue("Top") is not int top || key.GetValue("Left") is not int left
                || key.GetValue("DeviceName") is not string device ) return; // none saved yet: the form's own StartPosition

            Screen screen = Screen.AllScreens.FirstOrDefault(s => s.DeviceName == device) ?? Screen.PrimaryScreen!;
            Rectangle area = screen.WorkingArea;
            int x = screen.Bounds.Left + left, y = screen.Bounds.Top + top;
            x = Math.Max(area.Left, Math.Min(x, area.Right - Math.Min(Width, area.Width)));
            y = Math.Max(area.Top, Math.Min(y, area.Bottom - Math.Min(Height, area.Height)));
            StartPosition = FormStartPosition.Manual;
            Location = new Point(x, y);
        }
        catch( Exception ex ) when( ex is System.Security.SecurityException or UnauthorizedAccessException or IOException )
        {
            // no registry access: the form opens where its StartPosition says
        }
    }

    /// <summary>Where it is NOW when normal; minimized / maximized: where it was when last normal (RestoreBounds).</summary>
    private void SavePosition()
    {
        try
        {
            Rectangle b = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            Screen screen = Screen.FromRectangle(b);
            using RegistryKey key = Registry.CurrentUser.CreateSubKey(PositionKeyPath);
            key.SetValue("Top", b.Top - screen.Bounds.Top, RegistryValueKind.DWord);
            key.SetValue("Left", b.Left - screen.Bounds.Left, RegistryValueKind.DWord);
            key.SetValue("DeviceName", screen.DeviceName, RegistryValueKind.String);
        }
        catch( Exception ex ) when( ex is System.Security.SecurityException or UnauthorizedAccessException or IOException )
        {
            // not saved: it opens where it was saved last time
        }
    }
}
