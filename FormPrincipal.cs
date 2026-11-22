using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace CortinesGym
{
    public class FormPrincipal : Form
    {
        TextBox txtNombre;
        Button btnBuscar;
        Button btnRegistrar;
        PictureBox picLogo;
        Panel pnlCentro;

        public FormPrincipal()
        {
            ConstruirInterfaz();
            CargarAutocompletado();
            Activated += (s, e) => CargarAutocompletado();
        }

        void ConstruirInterfaz()
        {
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            Estilo.Form(this, "Cortines Fitness Center", 900, 640);
            MinimumSize = new Size(760, 520);
            WindowState = FormWindowState.Maximized;

            // ---------- Barra superior ----------
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 90, Width = ClientSize.Width, BackColor = Estilo.Panel };

            var lbl = Estilo.Etiqueta("NOMBRE", 15f, true);
            lbl.Location = new Point(24, 28);

            txtNombre = new TextBox
            {
                Font = new Font("Segoe UI", 16f),
                Location = new Point(170, 24),
                Width = pnlTop.Width - 170 - 190,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                CharacterCasing = CharacterCasing.Upper,
                MaxLength = 100
            };
            txtNombre.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtNombre.AutoCompleteSource = AutoCompleteSource.CustomSource;

            btnBuscar = Estilo.Boton("BUSCAR");
            btnBuscar.Size = new Size(150, 44);
            btnBuscar.Location = new Point(pnlTop.Width - 170, 23);
            btnBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBuscar.Click += (s, e) => Buscar();

            pnlTop.Controls.Add(lbl);
            pnlTop.Controls.Add(txtNombre);
            pnlTop.Controls.Add(btnBuscar);

            pnlCentro = new Panel { Dock = DockStyle.Fill, BackColor = Estilo.Fondo };

            picLogo = new PictureBox
            {
                Size = new Size(560, 340),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Estilo.Fondo
            };
            CargarLogo();

            btnRegistrar = new Button
            {
                Text = "+ Registrar Nuevo Socio",
                Visible = false,
                FlatStyle = FlatStyle.Flat,
                BackColor = Estilo.Fondo,
                ForeColor = Color.Silver,
                Font = new Font("Segoe UI", 10f, FontStyle.Underline),
                Cursor = Cursors.Hand,
                Size = new Size(240, 36)
            };
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.FlatAppearance.MouseOverBackColor = Estilo.Panel;
            btnRegistrar.Click += (s, e) => RegistrarNuevo();

            pnlCentro.Controls.Add(picLogo);
            pnlCentro.Controls.Add(btnRegistrar);
            pnlCentro.Resize += (s, e) => Centrar();

            Controls.Add(pnlCentro);
            Controls.Add(pnlTop);

            AcceptButton = btnBuscar;
            Centrar();
        }

        void Centrar()
        {
            int ancho = Math.Max(300, (int)(pnlCentro.Width * 0.75));
            int alto = Math.Max(200, (int)(pnlCentro.Height * 0.75));
            picLogo.Size = new Size(ancho, alto);

            int y = Math.Max(10, (pnlCentro.Height - alto) / 2);
            picLogo.Location = new Point((pnlCentro.Width - ancho) / 2, y);
        }

        void CargarLogo()
        {
            foreach (string nombre in new[] { "logo.png", "logo.jpg", "logo.jpeg" })
            {
                Image img = Estilo.CargarImagen(nombre);
                if (img != null)
                {

                    picLogo.Image = img;
                    return;
                }
            }
        }


        void CargarAutocompletado()
        {
            try
            {
                var fuente = new AutoCompleteStringCollection();
                foreach (Socio s in ConexionDB.TodosLosSocios())
                    fuente.Add(s.Nombre);
                txtNombre.AutoCompleteCustomSource = fuente;
            }
            catch
            {

            }
        }

        void Buscar()
        {
            string texto = txtNombre.Text.Trim();
            if (texto.Length == 0)
            {
                Estilo.Aviso(this, "Escribe el nombre del socio que quieres buscar.");
                txtNombre.Focus();
                return;
            }

            List<Socio> lista;
            try
            {
                lista = ConexionDB.BuscarPorNombre(texto);
            }
            catch (Exception ex)
            {
                Estilo.Error(this, ex);
                return;
            }

            if (lista.Count == 0)
            {
                Estilo.Aviso(this, "No se encontró ningún socio con ese nombre.");
                return;
            }

            Socio elegido = null;
            List<Socio> exactos = lista.FindAll(
                s => string.Equals(s.Nombre, texto, StringComparison.OrdinalIgnoreCase));

            if (exactos.Count == 1) elegido = exactos[0];
            else if (lista.Count == 1) elegido = lista[0];

            if (elegido == null)
            {
                using (var f = new FormSeleccion(lista))
                {
                    if (f.ShowDialog(this) != DialogResult.OK) return;
                    elegido = f.Elegido;
                }
            }

            AbrirPerfil(elegido);
        }

        void AbrirPerfil(Socio socio)
        {
            bool modoAdmin = false;

            if (socio.EsAdmin)
            {
                using (var dlg = new FormPassword(socio.Nombre))
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;
                    if (dlg.Clave != socio.Password)
                    {
                        MessageBox.Show(this, "Contraseña incorrecta.", "Cortines Fitness Center",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    modoAdmin = true;
                }
            }

            Hide();
            using (var perfil = new FormPerfil(socio, modoAdmin))
            {
                perfil.ShowDialog();
            }
            Show();
            txtNombre.Clear();
            txtNombre.Focus();
            CargarAutocompletado();
        }

        void RegistrarNuevo()
        {

            using (var f = new FormEditarSocio(null, false))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    Estilo.Aviso(this, "Socio registrado correctamente. Ya puedes buscarlo por su nombre.");
                    CargarAutocompletado();
                }
            }
        }
    }
}
