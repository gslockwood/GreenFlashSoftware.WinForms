namespace GreenFlashSoftware.WinForms;

/// <summary>2026-12-17: a one-line text prompt (was built in code in the launcher's MainForm.Prompt); 2026-12-19: in the
/// shared library (the Mission Book's Campaigns > New campaign uses it). Designer form: the layout is in
/// PromptForm.Designer.cs.</summary>
public partial class PromptForm : Form
{
    public PromptForm()
    {
        InitializeComponent();
    }

    public PromptForm(string title, string text) : this()
    {
        Text = title;
        labelText.Text = text;
    }

    /// <summary>What was typed.</summary>
    public string Value => textValue.Text;
}
