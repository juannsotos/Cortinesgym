using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CortinesGym
{

    public class FormVencimientos : Form
    {
        DataGridView grid;
        CheckBox chkTodos;
        Label lblResumen;

        public int IdSeleccionado { get; private set; }

        public FormVencimientos()
        {
            ConstruirInterfaz();
            Cargar();
        }

        void ConstruirInterfaz()
        {
            Estilo.Form(this, "Próximos a vencer", 920, 580);
            MinimumSize = new Size(700, 420);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Estilo.Panel };

            chkTodos = new CheckBox
            {
                Text = "Mostrar todos los socios registrados",
                AutoSize = true,
                ForeColor = Estilo.Texto,
                Font = new Font("Segoe UI", 11f),
                Location = new Point(18, 15)
            };
            chkTodos.CheckedChanged += (s, e) => Cargar();
            pnlTop.Controls.Add(chkTodos);

            var lblAyuda = new Label
            {
                Text = "  Doble clic en un socio para abrir su perfil.",
                Dock = DockStyle.Bottom,
                Height = 32,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.Silver,
                BackColor = Estilo.Panel
            };

            lblResumen = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.White,
                BackColor = Estilo.Panel,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
            };

            grid = new DataGridView { Dock = DockStyle.Fill };
            Estilo.Grid(grid);
            grid.DataBindingComplete += (s, e) => Colorear();
            grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                IdSeleccionado = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["Id"].Value);
                DialogResult = DialogResult.OK;
            };

            Controls.Add(grid);
            Controls.Add(lblResumen);
            Controls.Add(lblAyuda);
            Controls.Add(pnlTop);
        }

        void Cargar()
        {
            string filtro = chkTodos.Checked
                ? ""
                : "WHERE FechaVencimiento IS NULL OR FechaVencimiento <= DATEADD(DAY, 5, CAST(GETDATE() AS DATE)) ";

            string sql =
                "SELECT IdUsuario AS Id, Nombre, Rol, FechaVencimiento AS Vencimiento, " +
                "  CASE " +
                "    WHEN FechaVencimiento IS NULL THEN 'Sin plan' " +
                "    WHEN FechaVencimiento < CAST(GETDATE() AS DATE) THEN 'Vencido' " +
                "    WHEN FechaVencimiento <= DATEADD(DAY, 5, CAST(GETDATE() AS DATE)) " +
                "      THEN 'Por vencer (' + CAST(DATEDIFF(DAY, CAST(GETDATE() AS DATE), FechaVencimiento) AS NVARCHAR(10)) + ' día(s))' " +
                "    ELSE 'Vigente (' + CAST(DATEDIFF(DAY, CAST(GETDATE() AS DATE), FechaVencimiento) AS NVARCHAR(10)) + ' días)' " +
                "  END AS Estado " +
                "FROM Usuarios " + filtro +
                "ORDER BY CASE WHEN FechaVencimiento IS NULL THEN 0 ELSE 1 END, FechaVencimiento, Nombre";

            try
            {
                DataTable dt = ConexionDB.Consultar(sql);
                grid.DataSource = dt;

                if (grid.Columns.Contains("Vencimiento"))
                    grid.Columns["Vencimiento"].DefaultCellStyle.Format = "dd/MM/yyyy";
                if (grid.Columns.Contains("Id"))
                    grid.Columns["Id"].FillWeight = 8;

                lblResumen.Text = "  Socios mostrados: " + dt.Rows.Count;
            }
            catch (Exception ex)
            {
                Estilo.Error(this, ex);
            }
        }

        void Colorear()
        {
            if (!grid.Columns.Contains("Estado")) return;

            foreach (DataGridViewRow fila in grid.Rows)
            {
                string estado = Convert.ToString(fila.Cells["Estado"].Value) ?? "";
                Color c;
                if (estado.StartsWith("Vencido") || estado.StartsWith("Sin plan"))
                    c = Color.FromArgb(110, 25, 25);
                else if (estado.StartsWith("Por vencer"))
                    c = Color.FromArgb(120, 95, 0);
                else
                    c = Color.FromArgb(25, 90, 40);
                fila.DefaultCellStyle.BackColor = c;
                fila.DefaultCellStyle.ForeColor = Color.White;
            }
        }
    }


    public class FormCorte : Form
    {
        DataGridView grid;
        Label lblTotal;

        public FormCorte()
        {
            ConstruirInterfaz();
            Cargar();
        }

        void ConstruirInterfaz()
        {
            Estilo.Form(this, "Corte de Caja - " + DateTime.Today.ToString("dd/MM/yyyy"), 820, 540);
            MinimumSize = new Size(640, 400);

            lblTotal = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Color.Gold,
                BackColor = Estilo.Panel,
                Padding = new Padding(0, 0, 20, 0)
            };

            var lblTitulo = new Label
            {
                Dock = DockStyle.Top,
                Height = 44,
                Text = "  Pagos cobrados hoy",
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                BackColor = Estilo.Panel,
                ForeColor = Color.White
            };

            grid = new DataGridView { Dock = DockStyle.Fill };
            Estilo.Grid(grid);

            Controls.Add(grid);
            Controls.Add(lblTotal);
            Controls.Add(lblTitulo);
        }

        void Cargar()
        {
            try
            {
                DataTable dt = ConexionDB.Consultar(
                    "SELECT p.IdPago AS Folio, p.FechaPago AS Hora, u.Nombre AS Socio, " +
                    "       pl.NombrePlan AS [Plan], p.Monto " +
                    "FROM Pagos p " +
                    "INNER JOIN Usuarios u ON u.IdUsuario = p.IdUsuario " +
                    "INNER JOIN Planes pl ON pl.IdPlan = p.IdPlan " +
                    "WHERE CAST(p.FechaPago AS DATE) = CAST(GETDATE() AS DATE) " +
                    "ORDER BY p.FechaPago");

                grid.DataSource = dt;
                if (grid.Columns.Contains("Hora"))
                    grid.Columns["Hora"].DefaultCellStyle.Format = "HH:mm";
                if (grid.Columns.Contains("Monto"))
                {
                    grid.Columns["Monto"].DefaultCellStyle.Format = "C2";
                    grid.Columns["Monto"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                decimal total = 0m;
                foreach (DataRow f in dt.Rows)
                    total += Convert.ToDecimal(f["Monto"]);

                lblTotal.Text = "Total del día (" + dt.Rows.Count + " pagos):  " + total.ToString("C2");
            }
            catch (Exception ex)
            {
                Estilo.Error(this, ex);
            }
        }
    }
}
