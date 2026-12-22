namespace GreenFlashSoftware.WinForms;

/// <summary>2026-12-21 (George): a Button that shows ON / OFF in its own colours. It does not group itself: the
/// form keeps its buttons in a collection and, in one shared Click handler, sets the clicked one On and the rest off.
/// Code that changes the view calls the button's PerformClick(), so the look always matches the view.</summary>
public class ToggleButton : Button
{
    private bool _on;

    public Color OnBackColor  { get; set; } = Color.SteelBlue;
    public Color OnForeColor  { get; set; } = Color.White;
    public Color OffBackColor { get; set; } = SystemColors.Control;
    public Color OffForeColor { get; set; } = SystemColors.ControlText;

    public ToggleButton()
    {
        FlatStyle = FlatStyle.Flat;
        UseVisualStyleBackColor = false;
        ApplyLook();
    }

    /// <summary>ON: OnBackColor / OnForeColor and bold text; OFF: the Off colours, regular text.</summary>
    [System.ComponentModel.DefaultValue(false)]
    public bool On
    {
        get => _on;
        set { if( _on == value ) return; _on = value; ApplyLook(); }
    }

    private void ApplyLook()
    {
        BackColor = _on ? OnBackColor : OffBackColor;
        ForeColor = _on ? OnForeColor : OffForeColor;
        Font = new Font(Font, _on ? FontStyle.Bold : FontStyle.Regular);
    }
}
