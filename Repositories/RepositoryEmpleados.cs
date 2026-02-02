using System.Data;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using MvcCoreLinqToSql.Models;

namespace MvcCoreLinqToSql.Repositories
{
    public class RepositoryEmpleados
    {
        // Solo tendremos una tabla a nivel de clase para nuestras consultas
        private DataTable tablaEmpleados;

        public RepositoryEmpleados()
        {
            string connectionString =
                @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;User ID=sa;Encrypt=True;Trust Server Certificate=True";
            string sql = "select * from EMP";

            // Creamos el adaptador pente entre SQL Server y LINQ
            SqlDataAdapter adapter = new SqlDataAdapter(sql, connectionString);

            this.tablaEmpleados = new DataTable();
            // Traemos los datos para LINQ
            adapter.Fill(this.tablaEmpleados);
        }

        public List<Empleado> GetEmpleados()
        {
            // Las consultas se almacenan en genéricos
            var consulta = from datos in this.tablaEmpleados.AsEnumerable() select datos;

            // Ahora mismo tenemos dentro de la consulta la información de los empleados
            // Los datos vienen en formato tabla, cada elemento de una tabla es una fila (DataRow)
            // Debemos reconocer las filas, extraerlas y convertirlas a nuestro model empleado
            List<Empleado> empleados = new List<Empleado>();
            foreach (var row in consulta)
            {
                Empleado emp = new Empleado();
                emp.IdEmpleado = row.Field<int>("EMP_NO");
                emp.Apellido = row.Field<string>("APELLIDO");
                emp.Salario = row.Field<int>("SALARIO");
                emp.Oficio = row.Field<string>("OFICIO");
                emp.IdDepartamento = row.Field<int>("DEPT_NO");

                empleados.Add(emp);
            }

            return empleados;
        }

        public Empleado FindEmpleado(int idEmpleado)
        {
            var consulta =
                from datos in this.tablaEmpleados.AsEnumerable()
                where datos.Field<int>("EMP_NO") == idEmpleado
                select datos;
            // Nosotros sabemos que esta consulta devuelve una fila, pero LINQ siempre devuelve un conjunto dentro
            // de este conjunto tenemos metodos lambda para hacer cosas
            // Por ejemplo, podríamos contar, podríamos saber el máximo o reucperar el primer elemento del conjunto.
            var row = consulta.First();
            Empleado emp = new Empleado();
            emp.IdEmpleado = row.Field<int>("EMP_NO");
            emp.Apellido = row.Field<string>("APELLIDO");
            emp.Oficio = row.Field<string>("OFICIO");
            emp.Salario = row.Field<int>("SALARIO");
            emp.IdDepartamento = row.Field<int>("DEPT_NO");

            return emp;
        }

        public List<Empleado> GetEmpleadosByOficioSalario(string oficio, int salario)
        {
            var consulta =
                from datos in this.tablaEmpleados.AsEnumerable()
                where
                    datos.Field<string>("OFICIO") == oficio
                    && datos.Field<int>("SALARIO") >= salario
                select datos;

            if (consulta.Count() == 0)
            {
                // Siempre devolvemos null
                return null;
            }
            else
            {
                List<Empleado> empleados = new List<Empleado>();

                foreach (var row in consulta)
                {
                    Empleado emp = new Empleado
                    {
                        IdEmpleado = row.Field<int>("EMP_NO"),
                        Apellido = row.Field<string>("APELLIDO"),
                        Oficio = row.Field<string>("OFICIO"),
                        Salario = row.Field<int>("SALARIO"),
                        IdDepartamento = row.Field<int>("DEPT_NO"),
                    };

                    empleados.Add(emp);
                }

                return empleados;
            }
        }

        public ResumenEmpleados GetEmpleadosByOficio(string oficio)
        {
            var consulta =
                from datos in this.tablaEmpleados.AsEnumerable()
                where datos.Field<string>("OFICIO") == oficio
                select datos;

            if (consulta.Count() == 0)
            {
                ResumenEmpleados resumen = new ResumenEmpleados
                {
                    NumeroPersonas = 0,
                    MaximoSalarial = 0,
                    MediaSalarial = 0,
                    Empleados = null,
                };

                return resumen;

                // o devolver null directamente, ambas opciones son válidas
            }
            else
            {
                consulta = consulta.OrderBy(e => e.Field<int>("SALARIO"));
                int personas = consulta.Count();
                int maximo = consulta.Max(e => e.Field<int>("SALARIO"));
                double media = consulta.Average(e => e.Field<int>("SALARIO"));

                List<Empleado> empleados = new List<Empleado>();

                foreach (var row in consulta)
                {
                    Empleado emp = new Empleado
                    {
                        IdEmpleado = row.Field<int>("EMP_NO"),
                        Apellido = row.Field<string>("APELLIDO"),
                        Oficio = row.Field<string>("OFICIO"),
                        Salario = row.Field<int>("SALARIO"),
                        IdDepartamento = row.Field<int>("DEPT_NO"),
                    };

                    empleados.Add(emp);
                }

                ResumenEmpleados resumen = new ResumenEmpleados
                {
                    NumeroPersonas = personas,
                    MaximoSalarial = maximo,
                    MediaSalarial = media,
                    Empleados = empleados,
                };

                return resumen;
            }
        }

        public List<string> GetOficios()
        {
            var consulta = (
                from datos in this.tablaEmpleados.AsEnumerable()
                select datos.Field<string>("OFICIO")
            ).Distinct();
            // Ya tenemos lo necesario: un conjunto de string.
            // Por norma, se devuelve la coleccion genérica List<T>

            return consulta.ToList();
        }
    }
}
