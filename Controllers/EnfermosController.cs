using Microsoft.AspNetCore.Mvc;
using MvcCoreLinqToSql.Models;
using MvcCoreLinqToSql.Repositories;

namespace MvcCoreLinqToSql.Controllers
{
    public class EnfermosController : Controller
    {
        private RepositoryEnfermos repo;

        public EnfermosController()
        {
            this.repo = new RepositoryEnfermos();
        }

        public IActionResult Index()
        {
            List<Enfermo> enfermos = this.repo.GetListaEnfermos();
            if (enfermos == null)
            {
                ViewData["mensaje"] = "No hay ningún paciente.";
                return View();
            }
            else
            {
                return View(enfermos);
            }
        }

        public IActionResult Details(string inscripcion)
        {
            Enfermo enfermo = this.repo.GetEnfermoByInscripcion(inscripcion);

            return View(enfermo);
        }

        public async Task<IActionResult> Delete(string inscripcion)
        {
            await this.repo.DeleteEnfermoByInscripcion(inscripcion);

            return RedirectToAction("Index");
        }
    }
}
