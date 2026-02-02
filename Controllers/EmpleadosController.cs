using Microsoft.AspNetCore.Mvc;
using MvcCoreLinqToSql.Models;
using MvcCoreLinqToSql.Repositories;

namespace MvcCoreLinqToSql.Controllers
{
    public class EmpleadosController : Controller
    {
        private RepositoryEmpleados repo;

        public EmpleadosController()
        {
            this.repo = new RepositoryEmpleados();
        }

        public IActionResult Index()
        {
            List<Empleado> empleados = this.repo.GetEmpleados();
            return View(empleados);
        }

        public IActionResult Details(int id)
        {
            Empleado emp = this.repo.FindEmpleado(id);

            return View(emp);
        }

        public IActionResult BuscadorEmpleados()
        {
            ViewData["mensaje"] = null;
            return View();
        }

        [HttpPost]
        public IActionResult BuscadorEmpleados(string oficio, int salario)
        {
            List<Empleado> empleados = this.repo.GetEmpleadosByOficioSalario(oficio, salario);

            if (empleados == null)
            {
                ViewData["mensaje"] = "No existen empleados con estas características";
                return View();
            }
            else
            {
                ViewData["mensaje"] = null;
                return View(empleados);
            }
        }

        public IActionResult DatosEmpleados()
        {
            List<string> oficios = this.repo.GetOficios();
            ViewData["oficios"] = oficios;
            return View();
        }

        [HttpPost]
        public IActionResult DatosEmpleados(string oficio)
        {
            ResumenEmpleados resumen = this.repo.GetEmpleadosByOficio(oficio);
            List<string> oficios = this.repo.GetOficios();
            ViewData["oficios"] = oficios;
            return View(resumen);
        }
    }
}
