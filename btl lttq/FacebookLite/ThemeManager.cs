using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace btl_lttq.FacebookLite
{
    public static class ThemeManager
    {
        public static bool IsDark { get; private set; } = false;
        public static event Action<bool> ThemeChanged;

        public static void Broadcast(bool dark)
        {
            IsDark = dark;
            ThemeChanged?.Invoke(dark);
            foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
                ApplyToForm(f, dark);
        }

        public static void ApplyToForm(Form f, bool dark)
        {
            if (f == null || f.IsDisposed) return;
            f.BackColor = dark ? Color.FromArgb(24, 26, 27) : Color.White;
            f.ForeColor = dark ? Color.Gainsboro : Color.Black;
            ApplyToControlTree(f, dark);
            if (f is btl_lttq.ChatClient.MessengerForm mf)
                mf.ApplyGlobalTheme(dark);
        }

        private static void ApplyToControlTree(Control c, bool dark)
        {
            if (c == null) return;
            if (!(c is TextBoxBase) && !(c is ListView) && !(c is TreeView) && !(c is DataGridView))
            {
                c.BackColor = dark ? Color.FromArgb(32, 34, 36) : Color.White;
                c.ForeColor = dark ? Color.Gainsboro : Color.Black;
            }
            foreach (Control child in c.Controls)
                ApplyToControlTree(child, dark);
        }
    }
}
