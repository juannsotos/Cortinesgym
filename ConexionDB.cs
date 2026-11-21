using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CortinesGym
{
    public class Socio
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string FotoRuta { get; set; }
        public string Rol { get; set; }
        public string Password { get; set; }
        public DateTime? FechaVencimiento { get; set; }

        public bool EsAdmin
        {
            get { return string.Equals(Rol, "Admin", StringComparison.OrdinalIgnoreCase); }
        }

        public override string ToString() { return Nombre; }
    }

    public class Plan
    {
        public int IdPlan { get; set; }
        public string NombrePlan { get; set; }
        public int DuracionDias { get; set; }
        public decimal Precio { get; set; }

        public override string ToString()
        {
            return NombrePlan + "  -  " + DuracionDias + " día(s)  -  " + Precio.ToString("C2");
        }
    }

    public static class ConexionDB
    {
        public const string Cadena =
            "Server=localhost;Database=CortinesGymDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection Crear()
        {
            return new SqlConnection(Cadena);
        }

        public static SqlParameter P(string nombre, object valor)
        {
            return new SqlParameter(nombre, valor ?? DBNull.Value);
        }

   
        public static DataTable Consultar(string sql, params SqlParameter[] ps)
        {
            using (var cn = Crear())
            using (var cmd = new SqlCommand(sql, cn))
            using (var da = new SqlDataAdapter(cmd))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static object Escalar(string sql, params SqlParameter[] ps)
        {
            using (var cn = Crear())
            using (var cmd = new SqlCommand(sql, cn))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                cn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static int Ejecutar(string sql, params SqlParameter[] ps)
        {
            using (var cn = Crear())
            using (var cmd = new SqlCommand(sql, cn))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static int Ejecutar(SqlConnection cn, SqlTransaction tx, string sql, params SqlParameter[] ps)
        {
            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                return cmd.ExecuteNonQuery();
            }
        }


        public static int Insertar(string tabla, string colId, string columnas, string valores, params SqlParameter[] ps)
        {
            using (var cn = Crear())
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    try
                    {
                        int id = Insertar(cn, tx, tabla, colId, columnas, valores, ps);
                        tx.Commit();
                        return id;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public static int Insertar(SqlConnection cn, SqlTransaction tx, string tabla, string colId,
                                   string columnas, string valores, params SqlParameter[] ps)
        {
            bool esIdentity;
            using (var c = new SqlCommand(
                "SELECT COLUMNPROPERTY(OBJECT_ID(@t), @c, 'IsIdentity')", cn, tx))
            {
                c.Parameters.AddWithValue("@t", tabla);
                c.Parameters.AddWithValue("@c", colId);
                object r = c.ExecuteScalar();
                esIdentity = (r is int) && (int)r == 1;
            }

            string sql;
            if (esIdentity)
            {
                sql = "INSERT INTO " + tabla + " (" + columnas + ") OUTPUT INSERTED." + colId +
                      " VALUES (" + valores + ");";
            }
            else
            {
                sql = "DECLARE @nid INT = (SELECT ISNULL(MAX(" + colId + "), 0) + 1 FROM " + tabla +
                      " WITH (UPDLOCK, HOLDLOCK)); " +
                      "INSERT INTO " + tabla + " (" + colId + ", " + columnas + ") OUTPUT INSERTED." + colId +
                      " VALUES (@nid, " + valores + ");";
            }

            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }


        static string Txt(SqlDataReader r, int i)
        {
            return r.IsDBNull(i) ? "" : r.GetString(i);
        }

        static List<Socio> LeerSocios(string where, params SqlParameter[] ps)
        {
            var lista = new List<Socio>();
            using (var cn = Crear())
            using (var cmd = new SqlCommand(
                "SELECT IdUsuario, Nombre, FotoRuta, Rol, Password, FechaVencimiento FROM Usuarios " +
                where + " ORDER BY Nombre", cn))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                cn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        lista.Add(new Socio
                        {
                            IdUsuario = r.GetInt32(0),
                            Nombre = Txt(r, 1).Trim(),
                            FotoRuta = Txt(r, 2).Trim(),
                            Rol = Txt(r, 3).Trim(),
                            Password = Txt(r, 4),
                            FechaVencimiento = r.IsDBNull(5) ? (DateTime?)null : r.GetDateTime(5)
                        });
                    }
                }
            }
            return lista;
        }

        public static List<Socio> TodosLosSocios()
        {
            return LeerSocios("");
        }

        public static Socio ObtenerPorId(int id)
        {
            var l = LeerSocios("WHERE IdUsuario = @id", P("@id", id));
            return l.Count > 0 ? l[0] : null;
        }

        public static List<Socio> BuscarPorNombre(string texto)
        {
            string t = texto.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            return LeerSocios("WHERE Nombre LIKE @n", P("@n", "%" + t + "%"));
        }

        public static List<Plan> ObtenerPlanes()
        {
            var lista = new List<Plan>();
            DataTable dt = Consultar("SELECT IdPlan, NombrePlan, DuracionDias, Precio FROM Planes ORDER BY DuracionDias");
            foreach (DataRow f in dt.Rows)
            {
                lista.Add(new Plan
                {
                    IdPlan = Convert.ToInt32(f["IdPlan"]),
                    NombrePlan = Convert.ToString(f["NombrePlan"]),
                    DuracionDias = Convert.ToInt32(f["DuracionDias"]),
                    Precio = Convert.ToDecimal(f["Precio"])
                });
            }
            return lista;
        }
    }
}
