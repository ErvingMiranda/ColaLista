using System.Drawing;
using System.Windows.Forms;

namespace ListasWinFormsDemo
{
    internal static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(0xF4, 0xF7, 0xF5);         // fondo general
        public static readonly Color Card = Color.FromArgb(0xFF, 0xFF, 0xFF);        // paneles
        public static readonly Color Primary = Color.FromArgb(0x2E, 0x7D, 0x32);     // verde principal
        public static readonly Color PrimaryDark = Color.FromArgb(0x1B, 0x5E, 0x20); // verde oscuro
        public static readonly Color Accent = Color.FromArgb(0x81, 0xC7, 0x84);      // verde suave
        public static readonly Color Text = Color.FromArgb(0x12, 0x12, 0x12);        // texto
        public static readonly Color Muted = Color.FromArgb(0x66, 0x66, 0x66);       // texto secundario
        public static readonly Padding CardPadding = new Padding(10);

        public static void StyleForm(Form f)
        {
            f.AutoScaleMode = AutoScaleMode.Dpi;
            f.Font = new Font("Segoe UI", 10f);
            f.BackColor = Bg;
        }

        public static void StyleGroupBox(GroupBox gb)
        {
            gb.BackColor = Card;
            gb.ForeColor = Text;
            gb.Padding = CardPadding;
        }

        public static void StyleLabel(Label l, bool muted = false)
        {
            l.ForeColor = muted ? Muted : Text;
        }

        public static void StyleTextBox(TextBox t)
        {
            t.BorderStyle = BorderStyle.FixedSingle;
            t.BackColor = Color.White;
        }

        public static void StyleListBox(ListBox lb)
        {
            lb.BorderStyle = BorderStyle.FixedSingle;
            lb.BackColor = Color.White;
        }

        public static void StyleButton(Button b, bool primary = false)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = primary ? PrimaryDark : Color.FromArgb(235, 238, 236);
            b.FlatAppearance.MouseDownBackColor = primary ? PrimaryDark : Color.FromArgb(225, 230, 226);
            b.BackColor = primary ? Primary : Color.FromArgb(244, 247, 245);
            b.ForeColor = primary ? Color.WhiteSmoke : Text; // texto claro para mejor contraste en botón primario
            b.Height = 32;
            b.UseVisualStyleBackColor = false; // respetar BackColor/ForeColor personalizados
        }
    }
}
