using System.Drawing;
using System.Windows.Forms;

namespace BasvuruTakip.WinForms;

public static class NightInkGoldTheme
{
    public static readonly Color Background = ColorTranslator.FromHtml("#141619");
    public static readonly Color Surface = ColorTranslator.FromHtml("#1D2026");
    public static readonly Color InkPrimary = ColorTranslator.FromHtml("#ECEAE4");
    public static readonly Color AccentGold = ColorTranslator.FromHtml("#D9A441");

    public static void ApplyToForm(Form form)
    {
        form.BackColor = Background;
        form.ForeColor = InkPrimary;
    }
}