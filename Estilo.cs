using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CortinesGym
{
    public static class Estilo
    {
        public static readonly Color Fondo = Color.FromArgb(24, 24, 24);
        public static readonly Color Panel = Color.FromArgb(40, 40, 40);
        public static readonly Color Rojo = Color.FromArgb(139, 0, 0);
        public static readonly Color Texto = Color.WhiteSmoke;

        public static void Form(Form f, string titulo, int ancho, int alto)
        {
            f.Text = titulo;
            f.ClientSize = new Size(ancho, alto);
            f.StartPosition = FormStartPosition.CenterScreen;
            f.BackColor = Fondo;
            f.ForeColor = Texto;
            f.Font = new Font("Segoe UI", 10f);
        }

        public static Button Boton(string texto, Color? color = null)
        {
            var b = new Button
            {
                Text = texto,
                FlatStyle = FlatStyle.Flat,
                BackColor = color ?? Rojo,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Height = 44
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        public static Label Etiqueta(string texto, float tamano = 11f, bool negrita = false)
        {
            return new Label
            {
                Text = texto,
                AutoSize = true,
                ForeColor = Texto,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", tamano, negrita ? FontStyle.Bold : FontStyle.Regular)
            };
        }

        public static void Grid(DataGridView g)
        {
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.RowHeadersVisible = false;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.BackgroundColor = Panel;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Color.FromArgb(65, 65, 65);
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 34;
            g.ColumnHeadersDefaultCellStyle.BackColor = Rojo;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Rojo;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            g.DefaultCellStyle.BackColor = Color.FromArgb(32, 32, 32);
            g.DefaultCellStyle.ForeColor = Texto;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 25, 25);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 10.5f);
            g.RowTemplate.Height = 30;
        }

        public static string RutaAbsoluta(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta)) return null;
            return Path.IsPathRooted(ruta) ? ruta : Path.Combine(AppContext.BaseDirectory, ruta);
        }

        public static Image CargarImagen(string ruta)
        {
            try
            {
                string abs = RutaAbsoluta(ruta);
                if (abs == null || !File.Exists(abs)) return null;
                using (var fs = new FileStream(abs, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var img = Image.FromStream(fs))
                {
                    return new Bitmap(img);
                }
            }
            catch
            {
                return null;
            }
        }

        public static void Error(IWin32Window dueno, Exception ex)
        {
            MessageBox.Show(dueno, "Ocurrió un error:\n\n" + ex.Message, "Cortines Fitness Center",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void Aviso(IWin32Window dueno, string texto)
        {
            MessageBox.Show(dueno, texto, "Cortines Fitness Center",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
