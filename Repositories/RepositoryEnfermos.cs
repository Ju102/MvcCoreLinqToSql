using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
using MvcCoreLinqToSql.Models;

namespace MvcCoreLinqToSql.Repositories
{
    public class RepositoryEnfermos
    {
        private DataTable tablaEnfermos;
        private SqlConnection cn;
        private SqlCommand com;

        public RepositoryEnfermos()
        {
            string connectionString =
                @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;User ID=sa;Encrypt=True;Trust Server Certificate=True";

            string sql = "select * from ENFERMO";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, connectionString);
            this.tablaEnfermos = new DataTable();
            adapter.Fill(this.tablaEnfermos);

            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public List<Enfermo> GetListaEnfermos()
        {
            var consulta = from datos in this.tablaEnfermos.AsEnumerable() select datos;

            if (consulta.Count() == 0)
            {
                return null;
            }
            else
            {
                List<Enfermo> enfermos = new List<Enfermo>();

                foreach (var row in consulta)
                {
                    Enfermo enfermo = new Enfermo
                    {
                        Inscripcion = row.Field<string>("INSCRIPCION"),
                        Apellido = row.Field<string>("APELLIDO"),
                        Direccion = row.Field<string>("DIRECCION"),
                        FechaNacimiento = row.Field<DateTime>("FECHA_NAC"),
                        Sexo = row.Field<string>("S"),
                        NumeroSS = row.Field<string>("NSS"),
                    };

                    enfermos.Add(enfermo);
                }

                return enfermos;
            }
        }

        public Enfermo GetEnfermoByInscripcion(string inscripcion)
        {
            var consulta =
                from datos in this.tablaEnfermos.AsEnumerable()
                where datos.Field<string>("INSCRIPCION") == inscripcion
                select datos;

            if (consulta.Count() == 0)
            {
                return null;
            }
            else
            {
                var row = consulta.First();

                Enfermo enfermo = new Enfermo
                {
                    Inscripcion = row.Field<string>("INSCRIPCION"),
                    Apellido = row.Field<string>("APELLIDO"),
                    Direccion = row.Field<string>("DIRECCION"),
                    FechaNacimiento = row.Field<DateTime>("FECHA_NAC"),
                    Sexo = row.Field<string>("S"),
                    NumeroSS = row.Field<string>("NSS"),
                };

                return enfermo;
            }
        }

        // Las consultas de acción se hacen con ADO .NET

        public async Task DeleteEnfermoByInscripcion(string inscripcion)
        {
            string sql = "delete from ENFERMO where INSCRIPCION = @inscripcion";

            this.com.Parameters.AddWithValue("@inscripcion", inscripcion);

            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();

            await this.com.ExecuteNonQueryAsync();

            await this.cn.CloseAsync();

            this.com.Parameters.Clear();
        }
    }
}
