#nullable enable

namespace Translator;

partial class AnaForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 650);
        MinimumSize = new Size(800, 520);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 — Çok Dilli Sözlük ve Çeviri";
        ResumeLayout(false);
    }
}
