namespace MvcCoreLinqToSql.Models
{
    public class ResumenEmpleados
    {
        public int NumeroPersonas { get; set; }
        public int MaximoSalarial { get; set; }
        public double MediaSalarial { get; set; }
        public List<Empleado> Empleados { get; set; }

        public ResumenEmpleados()
        {
            this.Empleados = new List<Empleado>();
        }
    }
}
