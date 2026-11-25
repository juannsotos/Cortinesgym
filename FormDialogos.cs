using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CortinesGym
{

    public class FormSeleccion : Form
    {
        ListBox lista;
        readonly List<Socio> socios;

        public Socio Elegido { get; private set; }

        public FormSeleccion(List<Socio> socios)
        {
            this.socios = socios;
            ConstruirInterfaz();
        }

        void ConstruirInterfaz()
        {
            Estilo.Form(this, "Selecciona un socio", 460, 420);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lbl = Estilo.Etiqueta("Se encontraron varios socios parecidos:", 11f);
            lbl.Location = new Point(16, 14);

            lista = new ListBox
            {
                Location = new Point(16, 46),
                Size = new Size(428, 290),
                Font = new Font("Segoe UI", 13f),
                BackColor = Estilo.Panel,
                ForeColor = Estilo.Texto,
                BorderStyle = BorderStyle.FixedSingle,
                ItemHeight = 28
            };
            foreach (Socio s in socios)
                lista.Items.Add(s.Nombre + (s.EsAdmin ? "   (Admin)" : ""));
            if (lista.Items.Count > 0) lista.SelectedIndex = 0;
            lista.DoubleClick += (s, e) => Aceptar();

            var btnOk = Estilo.Boton("Abrir");
            btnOk.Size = new Size(140, 44);
            btnOk.Location = new Point(16, 355);
            btnOk.Click += (s, e) => Aceptar();

            var btnCancel = Estilo.Boton("Cancelar", Color.FromArgb(70, 70, 70));
            btnCancel.Size = new Size(140, 44);
            btnCancel.Location = new Point(304, 355);
            btnCancel.DialogResult = DialogResult.Cancel;

            Controls.Add(lbl);
            Controls.Add(lista);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }

        void Aceptar()
        {
            if (lista.SelectedIndex < 0) return;
            Elegido = socios[lista.SelectedIndex];
            DialogResult = DialogResult.OK;
        }
    }

    public class FormPassword : Form
    {
        TextBox txtClave;
        readonly string nombre;

        public string Clave { get; private set; }

        public FormPassword(string nombre)
        {
            this.nombre = nombre;
            ConstruirInterfaz();
        }

        void ConstruirInterfaz()
        {
            Estilo.Form(this, "Acceso de administrador", 400, 210);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lbl = Estilo.Etiqueta("Contraseña de " + nombre + ":", 11f);
            lbl.Location = new Point(20, 20);

            txtClave = new TextBox
            {
                Location = new Point(20, 56),
                Width = 360,
                Font = new Font("Segoe UI", 14f),
                UseSystemPasswordChar = true,
                MaxLength = 50
            };

            var btnOk = Estilo.Boton("Entrar");
            btnOk.Size = new Size(140, 44);
            btnOk.Location = new Point(20, 130);
            btnOk.Click += (s, e) =>
            {
                Clave = txtClave.Text;
                DialogResult = DialogResult.OK;
            };

            var btnCancel = Estilo.Boton("Cancelar", Color.FromArgb(70, 70, 70));
            btnCancel.Size = new Size(140, 44);
            btnCancel.Location = new Point(240, 130);
            btnCancel.DialogResult = DialogResult.Cancel;

            Controls.Add(lbl);
            Controls.Add(txtClave);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }
    }
}
