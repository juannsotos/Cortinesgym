using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CortinesGym
{
    public class FormCobro : Form
    {
        readonly Socio socio;
        List<Plan> planes;
        ComboBox cmbPlanes;
        Label lblSocio, lblActual, lblPeriodo, lblMonto;
        Button btnCobrar, btnCancelar;

        public FormCobro(Socio socio)
        {
            this.socio = socio;
            ConstruirInterfaz();
            CargarPlanes();
        }

        void ConstruirInterfaz()
        {
            Estilo.Form(this, "Cobrar / Renovar Plan", 520, 400);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            lblSocio = Estilo.Etiqueta("Socio: " + socio.Nombre, 14f, true);
            lblSocio.Location = new Point(20, 18);

            string actual = socio.FechaVencimiento.HasValue
                ? "Vencimiento actual: " + socio.FechaVencimiento.Value.ToString("dd/MM/yyyy")
                : "Vencimiento actual: sin plan";
            lblActual = Estilo.Etiqueta(actual, 11f);
            lblActual.ForeColor = Color.Silver;
            lblActual.Location = new Point(20, 55);

            var lblElige = Estilo.Etiqueta("Elige el plan:", 11f);
            lblElige.Location = new Point(20, 95);

            cmbPlanes = new ComboBox
            {
                Location = new Point(20, 125),
                Width = 480,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 13f),
                BackColor = Estilo.Panel,
                ForeColor = Estilo.Texto,
                FlatStyle = FlatStyle.Flat
            };
            cmbPlanes.SelectedIndexChanged += (s, e) => ActualizarResumen();

            lblPeriodo = Estilo.Etiqueta("", 11f);
            lblPeriodo.Location = new Point(20, 185);

            lblMonto = Estilo.Etiqueta("", 22f, true);
            lblMonto.ForeColor = Color.Gold;
            lblMonto.Location = new Point(20, 225);

            btnCobrar = Estilo.Boton("Cobrar");
            btnCobrar.Size = new Size(220, 48);
            btnCobrar.Location = new Point(20, 322);
            btnCobrar.Click += (s, e) => Cobrar();

            btnCancelar = Estilo.Boton("Cancelar", Color.FromArgb(70, 70, 70));
            btnCancelar.Size = new Size(220, 48);
            btnCancelar.Location = new Point(280, 322);
            btnCancelar.DialogResult = DialogResult.Cancel;

            Controls.Add(lblSocio);
            Controls.Add(lblActual);
            Controls.Add(lblElige);
            Controls.Add(cmbPlanes);
            Controls.Add(lblPeriodo);
            Controls.Add(lblMonto);
            Controls.Add(btnCobrar);
            Controls.Add(btnCancelar);
            CancelButton = btnCancelar;
        }

        void CargarPlanes()
        {
            planes = ConexionDB.ObtenerPlanes();
            cmbPlanes.DataSource = planes;
            if (planes.Count > 0) cmbPlanes.SelectedIndex = 0;
            ActualizarResumen();
        }

        DateTime CalcularInicio()
        {
            DateTime hoy = DateTime.Today;
            if (socio.FechaVencimiento.HasValue && socio.FechaVencimiento.Value.Date > hoy)
                return socio.FechaVencimiento.Value.Date;
            return hoy;
        }

        void ActualizarResumen()
        {
            var plan = cmbPlanes.SelectedItem as Plan;
            if (plan == null)
            {
                lblPeriodo.Text = "";
                lblMonto.Text = "";
                btnCobrar.Enabled = false;
                return;
            }

            DateTime inicio = CalcularInicio();
            DateTime fin = inicio.AddDays(plan.DuracionDias);
            lblPeriodo.Text = "Nuevo periodo:  " + inicio.ToString("dd/MM/yyyy") + "  al  " + fin.ToString("dd/MM/yyyy");
            lblMonto.Text = "Total: " + plan.Precio.ToString("C2");
            btnCobrar.Enabled = true;
        }

        void Cobrar()
        {
            var plan = cmbPlanes.SelectedItem as Plan;
            if (plan == null) return;

            DateTime inicio = CalcularInicio();
            DateTime fin = inicio.AddDays(plan.DuracionDias);

            var confirmar = MessageBox.Show(this,
                "¿Cobrar " + plan.Precio.ToString("C2") + " a " + socio.Nombre + " por el plan " + plan.NombrePlan + "?",
                "Confirmar cobro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmar != DialogResult.Yes) return;

            try
            {
                using (var cn = ConexionDB.Crear())
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction())
                    {
                        try
                        {
                            ConexionDB.Insertar(cn, tx, "Pagos", "IdPago",
                                "IdUsuario, IdPlan, FechaPago, FechaInicio, FechaFin, Monto",
                                "@u, @p, GETDATE(), @i, @f, @m",
                                ConexionDB.P("@u", socio.IdUsuario),
                                ConexionDB.P("@p", plan.IdPlan),
                                ConexionDB.P("@i", inicio),
                                ConexionDB.P("@f", fin),
                                ConexionDB.P("@m", plan.Precio));

                            ConexionDB.Ejecutar(cn, tx,
                                "UPDATE Usuarios SET FechaVencimiento = @f WHERE IdUsuario = @u",
                                ConexionDB.P("@f", fin),
                                ConexionDB.P("@u", socio.IdUsuario));

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                Estilo.Aviso(this, "Pago registrado. Nuevo vencimiento: " + fin.ToString("dd/MM/yyyy"));
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Estilo.Error(this, ex);
            }
        }
    }
}
