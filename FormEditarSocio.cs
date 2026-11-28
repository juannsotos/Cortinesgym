using System;
using System.Drawing;
using System.Windows.Forms;

namespace CortinesGym
{
    public class FormEditarSocio : Form
    {
        readonly Socio existente;     // null = socio nuevo
        readonly bool permitirRol;    // true solo desde el modo administrador

        TextBox txtNombre, txtPassword;
        ComboBox cmbRol;
        Label lblPass;

        public int IdGuardado { get; private set; }

        public FormEditarSocio(Socio existente, bool permitirRol)
        {
            this.existente = existente;
            this.permitirRol = permitirRol;
            ConstruirInterfaz();
        }

        void ConstruirInterfaz()
        {
            Estilo.Form(this, existente == null ? "Registrar nuevo socio" : "Editar socio", 460, 330);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lblNombre = Estilo.Etiqueta("Nombre completo:", 11f);
            lblNombre.Location = new Point(20, 20);

            txtNombre = new TextBox
            {
                Location = new Point(20, 48),
                Width = 420,
                Font = new Font("Segoe UI", 13f),
                CharacterCasing = CharacterCasing.Upper,
                MaxLength = 100,
                Text = existente != null ? existente.Nombre : ""
            };

            var lblRol = Estilo.Etiqueta("Tipo de usuario:", 11f);
            lblRol.Location = new Point(20, 98);

            cmbRol = new ComboBox
            {
                Location = new Point(20, 126),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 12f),
                BackColor = Estilo.Panel,
                ForeColor = Estilo.Texto,
                FlatStyle = FlatStyle.Flat
            };
            cmbRol.Items.Add("Cliente");
            cmbRol.Items.Add("Admin");
            if (existente != null)
                cmbRol.SelectedItem = existente.EsAdmin ? "Admin" : "Cliente";
            else
                cmbRol.SelectedItem = "Cliente";
            // El rol solo se elige al crear, y solo si se está en modo administrador
            cmbRol.Enabled = existente == null && permitirRol;
            cmbRol.SelectedIndexChanged += (s, e) => ActualizarCampoPassword();

            lblPass = Estilo.Etiqueta("Contraseña de administrador:", 11f);
            lblPass.Location = new Point(20, 176);

            txtPassword = new TextBox
            {
                Location = new Point(20, 204),
                Width = 420,
                Font = new Font("Segoe UI", 13f),
                UseSystemPasswordChar = true,
                MaxLength = 50
            };

            var btnGuardar = Estilo.Boton("Guardar");
            btnGuardar.Size = new Size(200, 46);
            btnGuardar.Location = new Point(20, 265);
            btnGuardar.Click += (s, e) => Guardar();

            var btnCancelar = Estilo.Boton("Cancelar", Color.FromArgb(70, 70, 70));
            btnCancelar.Size = new Size(200, 46);
            btnCancelar.Location = new Point(240, 265);
            btnCancelar.DialogResult = DialogResult.Cancel;

            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblRol);
            Controls.Add(cmbRol);
            Controls.Add(lblPass);
            Controls.Add(txtPassword);
            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);
            AcceptButton = btnGuardar;
            CancelButton = btnCancelar;

            ActualizarCampoPassword();
        }

        bool EsAdminSeleccionado()
        {
            return string.Equals((string)cmbRol.SelectedItem, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        void ActualizarCampoPassword()
        {
            bool admin = EsAdminSeleccionado();
            lblPass.Visible = admin;
            txtPassword.Visible = admin;
            lblPass.Text = existente != null
                ? "Nueva contraseña (vacío = no cambiar):"
                : "Contraseña de administrador:";
        }

        void Guardar()
        {
            string nombre = txtNombre.Text.Trim();
            if (nombre.Length == 0)
            {
                Estilo.Aviso(this, "Escribe el nombre del socio.");
                txtNombre.Focus();
                return;
            }

            bool admin = EsAdminSeleccionado();
            string pass = txtPassword.Text;

            if (admin && existente == null && pass.Length == 0)
            {
                Estilo.Aviso(this, "Un administrador necesita una contraseña.");
                txtPassword.Focus();
                return;
            }

            try
            {
                int idActual = existente != null ? existente.IdUsuario : 0;

                int repetidos = Convert.ToInt32(ConexionDB.Escalar(
                    "SELECT COUNT(*) FROM Usuarios WHERE Nombre = @n AND IdUsuario <> @id",
                    ConexionDB.P("@n", nombre),
                    ConexionDB.P("@id", idActual)));

                if (repetidos > 0)
                {
                    Estilo.Aviso(this, "Ya existe un socio con ese nombre. Agrega un apellido o inicial para distinguirlos.");
                    txtNombre.Focus();
                    return;
                }

                if (existente == null)
                {
                    IdGuardado = ConexionDB.Insertar("Usuarios", "IdUsuario",
                        "Nombre, FotoRuta, Rol, Password, FechaVencimiento",
                        "@n, '', @r, @p, NULL",
                        ConexionDB.P("@n", nombre),
                        ConexionDB.P("@r", admin ? "Admin" : "Cliente"),
                        ConexionDB.P("@p", admin ? pass : ""));
                }
                else
                {
                    if (admin && pass.Length > 0)
                    {
                        ConexionDB.Ejecutar(
                            "UPDATE Usuarios SET Nombre = @n, Password = @p WHERE IdUsuario = @id",
                            ConexionDB.P("@n", nombre),
                            ConexionDB.P("@p", pass),
                            ConexionDB.P("@id", existente.IdUsuario));
                    }
                    else
                    {
                        ConexionDB.Ejecutar(
                            "UPDATE Usuarios SET Nombre = @n WHERE IdUsuario = @id",
                            ConexionDB.P("@n", nombre),
                            ConexionDB.P("@id", existente.IdUsuario));
                    }
                    IdGuardado = existente.IdUsuario;
                }

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Estilo.Error(this, ex);
            }
        }
    }
}
