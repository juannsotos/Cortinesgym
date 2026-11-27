using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CortinesGym
{
    public class FormPerfil : Form
    {
        Socio socio;
        readonly bool esAdmin;
        readonly string adminNombre;
        bool planVencido;

        PictureBox picFoto;
        Label lblNombre, lblEstado, lblSocio, lblModo;
        ComboBox cmbSocios;
        DataGridView gridHistorial;
        Button btnAsistencia, btnCobrar, btnEditar, btnVencer, btnCorte;

        public FormPerfil(Socio socio, bool esAdmin)
        {
            this.socio = socio;
            this.esAdmin = esAdmin;
            this.adminNombre = socio.Nombre;
            ConstruirInterfaz();
            RefrescarTodo();
        }

        void ConstruirInterfaz()
        {
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            Estilo.Form(this, "Cortines Fitness Center - Perfil", 1000, 700);
            MinimumSize = new Size(860, 600);
            WindowState = FormWindowState.Maximized;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 225, Width = ClientSize.Width, BackColor = Estilo.Fondo };

            picFoto = new PictureBox
            {
                Location = new Point(20, 20),
                Size = new Size(185, 185),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Estilo.Panel,
                Cursor = Cursors.Hand
            };
            picFoto.Paint += (s, e) =>
            {
                if (picFoto.Image != null) return;
                using (var f = new Font("Segoe UI", 11f))
                using (var b = new SolidBrush(Color.Silver))
                {
                    var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    e.Graphics.DrawString("Clic para\nagregar foto", f, b, picFoto.ClientRectangle, fmt);
                }
            };
            picFoto.Click += (s, e) => CambiarFoto();

            lblNombre = new Label
            {
                Location = new Point(225, 14),
                Size = new Size(570, 56),
                Font = new Font("Segoe UI", 28f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoEllipsis = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            lblEstado = new Label
            {
                Location = new Point(227, 80),
                Size = new Size(738, 46),
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            var btnRegresar = Estilo.Boton("← Regresar", Color.FromArgb(65, 65, 65));
            btnRegresar.Size = new Size(150, 42);
            btnRegresar.Location = new Point(pnlTop.Width - 175, 20);
            btnRegresar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRegresar.Click += (s, e) => Close();

            pnlTop.Controls.Add(picFoto);
            pnlTop.Controls.Add(lblNombre);
            pnlTop.Controls.Add(lblEstado);
            pnlTop.Controls.Add(btnRegresar);

            if (esAdmin)
            {
                lblSocio = Estilo.Etiqueta("Ver / operar sobre el socio:", 10.5f);
                lblSocio.Location = new Point(227, 146);

                cmbSocios = new ComboBox
                {
                    Location = new Point(450, 142),
                    Width = 380,
                    DropDownStyle = ComboBoxStyle.DropDown,
                    AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                    AutoCompleteSource = AutoCompleteSource.ListItems,
                    Font = new Font("Segoe UI", 12f),
                    BackColor = Estilo.Panel,
                    ForeColor = Estilo.Texto,
                    FlatStyle = FlatStyle.Flat
                };
                cmbSocios.SelectedIndexChanged += (s, e) =>
                {
                    var elegido = cmbSocios.SelectedItem as Socio;
                    if (elegido == null || elegido.IdUsuario == socio.IdUsuario) return;
                    socio = elegido;
                    RefrescarTodo(false);
                };

                lblModo = new Label
                {
                    Location = new Point(227, 182),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                    ForeColor = Color.Gold,
                    Text = "MODO ADMINISTRADOR ACTIVO  (sesión de " + adminNombre + ")"
                };

                pnlTop.Controls.Add(lblSocio);
                pnlTop.Controls.Add(cmbSocios);
                pnlTop.Controls.Add(lblModo);
            }

            var lblHistorial = new Label
            {
                Text = "  Historial (pagos y asistencias)",
                Dock = DockStyle.Top,
                Height = 34,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                BackColor = Estilo.Panel,
                ForeColor = Color.White
            };

            gridHistorial = new DataGridView { Dock = DockStyle.Fill };
            Estilo.Grid(gridHistorial);

            var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 76, BackColor = Estilo.Panel, Padding = new Padding(8) };

            btnAsistencia = Estilo.Boton("Registrar Asistencia", Color.FromArgb(30, 110, 50));
            btnAsistencia.Click += (s, e) => RegistrarAsistencia();

            var botones = new List<Button> { btnAsistencia };

            if (esAdmin)
            {
                btnCobrar = Estilo.Boton("Cobrar / Renovar Plan");
                btnCobrar.Click += (s, e) => Cobrar();

                btnEditar = Estilo.Boton("Editar Socio", Color.FromArgb(70, 70, 70));
                btnEditar.Click += (s, e) => MostrarMenuEditar();

                btnVencer = Estilo.Boton("Próximos a Vencer", Color.FromArgb(150, 90, 0));
                btnVencer.Click += (s, e) => AbrirVencimientos();

                btnCorte = Estilo.Boton("Corte de Caja", Color.FromArgb(40, 70, 130));
                btnCorte.Click += (s, e) => AbrirCorte();

                botones.AddRange(new[] { btnCobrar, btnEditar, btnVencer, btnCorte });
            }

            var tabla = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = botones.Count,
                RowCount = 1,
                BackColor = Estilo.Panel
            };
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            for (int i = 0; i < botones.Count; i++)
            {
                tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / botones.Count));
                botones[i].Dock = DockStyle.Fill;
                botones[i].Margin = new Padding(4);
                tabla.Controls.Add(botones[i], i, 0);
            }
            pnlBottom.Controls.Add(tabla);

            Controls.Add(gridHistorial);
            Controls.Add(lblHistorial);
            Controls.Add(pnlTop);
            Controls.Add(pnlBottom);
        }

        void RefrescarTodo(bool recargarCombo = true)
        {
            lblNombre.Text = socio.Nombre;
            CargarFoto();
            ActualizarEstado();
            CargarHistorial();
            if (esAdmin && recargarCombo) CargarCombo();
        }

        void CargarCombo()
        {
            try
            {
                cmbSocios.DataSource = null;
                cmbSocios.DataSource = ConexionDB.TodosLosSocios();
                cmbSocios.DisplayMember = "Nombre";
                foreach (object o in cmbSocios.Items)
                {
                    var s = o as Socio;
                    if (s != null && s.IdUsuario == socio.IdUsuario)
                    {
                        cmbSocios.SelectedItem = o;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Estilo.Error(this, ex);
            }
        }

        void Recargar()
        {
            Socio s = ConexionDB.ObtenerPorId(socio.IdUsuario);
            if (s != null) socio = s;
            RefrescarTodo();
        }

        void CargarFoto()
        {
            if (picFoto.Image != null)
            {
                picFoto.Image.Dispose();
                picFoto.Image = null;
            }
            picFoto.Image = Estilo.CargarImagen(socio.FotoRuta);
            picFoto.Invalidate();
        }

        void ActualizarEstado()
        {
            Color fondo, texto;
            string mensaje;

            if (!socio.FechaVencimiento.HasValue)
            {
                planVencido = true;
                fondo = Color.FromArgb(190, 30, 30);
                texto = Color.White;
                mensaje = "SIN PLAN ACTIVO";
            }
            else
            {
                DateTime venc = socio.FechaVencimiento.Value.Date;
                int dias = (venc - DateTime.Today).Days;

                if (dias < 0)
                {
                    planVencido = true;
                    fondo = Color.FromArgb(190, 30, 30);
                    texto = Color.White;
                    mensaje = "VENCIDO desde el " + venc.ToString("dd/MM/yyyy") + "  (hace " + (-dias) + " día(s))";
                }
                else if (dias <= 3)
                {
                    planVencido = false;
                    fondo = Color.FromArgb(245, 195, 0);
                    texto = Color.Black;
                    mensaje = dias == 0
                        ? "VENCE HOY  (" + venc.ToString("dd/MM/yyyy") + ")"
                        : "POR VENCER - vence el " + venc.ToString("dd/MM/yyyy") + "  (en " + dias + " día(s))";
                }
                else
                {
                    planVencido = false;
                    fondo = Color.FromArgb(40, 150, 60);
                    texto = Color.White;
                    mensaje = "VIGENTE - vence el " + venc.ToString("dd/MM/yyyy") + "  (" + dias + " días)";
                }
            }

            lblEstado.BackColor = fondo;
            lblEstado.ForeColor = texto;
            lblEstado.Text = mensaje;
            btnAsistencia.Enabled = !planVencido;
            btnAsistencia.BackColor = planVencido ? Color.FromArgb(65, 65, 65) : Color.FromArgb(30, 110, 50);
        }

        void CargarHistorial()
        {
            try
            {
                DataTable dt = ConexionDB.Consultar(
                    "SELECT 'Pago' AS Tipo, p.FechaPago AS Fecha, " +
                    "       pl.NombrePlan + ' - $' + CONVERT(NVARCHAR(20), p.Monto) + " +
                    "       '  (del ' + CONVERT(NVARCHAR(10), p.FechaInicio, 103) + " +
                    "       ' al ' + CONVERT(NVARCHAR(10), p.FechaFin, 103) + ')' AS Detalle " +
                    "FROM Pagos p INNER JOIN Planes pl ON pl.IdPlan = p.IdPlan " +
                    "WHERE p.IdUsuario = @id " +
                    "UNION ALL " +
                    "SELECT 'Asistencia', a.FechaHoraEntrada, 'Entrada al gimnasio' " +
                    "FROM Asistencias a WHERE a.IdUsuario = @id " +
                    "ORDER BY Fecha DESC",
                    ConexionDB.P("@id", socio.IdUsuario));

                gridHistorial.DataSource = dt;
                if (gridHistorial.Columns.Contains("Fecha"))
                    gridHistorial.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                if (gridHistorial.Columns.Contains("Tipo"))
                    gridHistorial.Columns["Tipo"].FillWeight = 20;
                if (gridHistorial.Columns.Contains("Fecha"))
                    gridHistorial.Columns["Fecha"].FillWeight = 25;
                if (gridHistorial.Columns.Contains("Detalle"))
                    gridHistorial.Columns["Detalle"].FillWeight = 55;
            }
            catch (Exception ex)
            {
                Estilo.Error(this, ex);
            }
        }

        void CambiarFoto()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Selecciona la foto del socio";
                dlg.Filter = "Imágenes (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    string carpeta = Path.Combine(AppContext.BaseDirectory, "FotosUsuarios");
                    Directory.CreateDirectory(carpeta);

                    string archivo = "usuario_" + socio.IdUsuario + "_" +
                                     DateTime.Now.ToString("yyyyMMddHHmmss") +
                                     Path.GetExtension(dlg.FileName).ToLowerInvariant();
                    File.Copy(dlg.FileName, Path.Combine(carpeta, archivo), true);

                    string relativa = Path.Combine("FotosUsuarios", archivo);
                    ConexionDB.Ejecutar("UPDATE Usuarios SET FotoRuta = @r WHERE IdUsuario = @id",
                        ConexionDB.P("@r", relativa),
                        ConexionDB.P("@id", socio.IdUsuario));

                    socio.FotoRuta = relativa;
                    CargarFoto();
                }
                catch (Exception ex)
                {
                    Estilo.Error(this, ex);
                }
            }
        }

 
        void RegistrarAsistencia()
        {
            if (planVencido) return;

            try
            {
                ConexionDB.Insertar("Asistencias", "IdAsistencia",
                    "IdUsuario, FechaHoraEntrada", "@u, GETDATE()",
                    ConexionDB.P("@u", socio.IdUsuario));
                CargarHistorial();
            }
            catch (Exception ex)
            {
                Estilo.Error(this, ex);
            }
        }


        void Cobrar()
        {
            try
            {
                using (var f = new FormCobro(socio))
                {
                    if (f.ShowDialog(this) == DialogResult.OK)
                        Recargar();
                }
            }
            catch (Exception ex)
            {
                Estilo.Error(this, ex);
            }
        }

        void MostrarMenuEditar()
        {
            var menu = new ContextMenuStrip();
            menu.Font = new Font("Segoe UI", 11f);
            menu.Items.Add("Editar el socio mostrado (nombre / contraseña)", null, (s, e) => EditarActual());
            menu.Items.Add("Crear nuevo socio o administrador", null, (s, e) => CrearNuevo());
            menu.Show(btnEditar, new Point(0, 0), ToolStripDropDownDirection.AboveRight);
        }

        void EditarActual()
        {
            try
            {
                using (var f = new FormEditarSocio(socio, true))
                {
                    if (f.ShowDialog(this) == DialogResult.OK)
                        Recargar();
                }
            }
            catch (Exception ex)
            {
                Estilo.Error(this, ex);
            }
        }

        void CrearNuevo()
        {
            try
            {
                using (var f = new FormEditarSocio(null, true))
                {
                    if (f.ShowDialog(this) == DialogResult.OK)
                    {
                        Socio nuevo = ConexionDB.ObtenerPorId(f.IdGuardado);
                        if (nuevo != null) socio = nuevo;
                        RefrescarTodo();
                    }
                }
            }
            catch (Exception ex)
            {
                Estilo.Error(this, ex);
            }
        }

        void AbrirVencimientos()
        {
            try
            {
                using (var f = new FormVencimientos())
                {
                    if (f.ShowDialog(this) == DialogResult.OK && f.IdSeleccionado > 0)
                    {
                        Socio s = ConexionDB.ObtenerPorId(f.IdSeleccionado);
                        if (s != null)
                        {
                            socio = s;
                            RefrescarTodo();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Estilo.Error(this, ex);
            }
        }

        void AbrirCorte()
        {
            try
            {
                using (var f = new FormCorte())
                {
                    f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                Estilo.Error(this, ex);
            }
        }
    }
}
