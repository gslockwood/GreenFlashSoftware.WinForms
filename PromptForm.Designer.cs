namespace GreenFlashSoftware.WinForms;

partial class PromptForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        labelText = new Label();
        textValue = new TextBox();
        buttonOk = new Button();
        buttonCancel = new Button();
        SuspendLayout();
        //
        // labelText
        //
        labelText.AutoSize = true;
        labelText.Location = new Point(12, 12);
        labelText.Name = "labelText";
        labelText.TabIndex = 0;
        labelText.Text = "Text:";
        //
        // textValue
        //
        textValue.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        textValue.Location = new Point(12, 52);
        textValue.Name = "textValue";
        textValue.Size = new Size(396, 23);
        textValue.TabIndex = 1;
        //
        // buttonOk
        //
        buttonOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        buttonOk.DialogResult = DialogResult.OK;
        buttonOk.Location = new Point(222, 88);
        buttonOk.Name = "buttonOk";
        buttonOk.Size = new Size(90, 31);
        buttonOk.TabIndex = 2;
        buttonOk.Text = "OK";
        buttonOk.UseVisualStyleBackColor = true;
        //
        // buttonCancel
        //
        buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        buttonCancel.DialogResult = DialogResult.Cancel;
        buttonCancel.Location = new Point(318, 88);
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Size = new Size(90, 31);
        buttonCancel.TabIndex = 3;
        buttonCancel.Text = "Cancel";
        buttonCancel.UseVisualStyleBackColor = true;
        //
        // PromptForm
        //
        AcceptButton = buttonOk;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = buttonCancel;
        ClientSize = new Size(420, 131);
        Controls.Add(labelText);
        Controls.Add(textValue);
        Controls.Add(buttonOk);
        Controls.Add(buttonCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "PromptForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Prompt";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelText;
    private TextBox textValue;
    private Button buttonOk;
    private Button buttonCancel;
}
