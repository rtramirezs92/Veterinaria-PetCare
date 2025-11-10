using Microsoft.AspNetCore.Mvc;
using Veterinaria_PetCare.Data;
using Veterinaria_PetCare.Models;


namespace Veterinaria_PetCare.Controllers
{
    public class MascotasController : Controller
    {
        //Tipo Get
        public IActionResult Index()
        {
            var mascotas = MascotasRepo.ObtenerTodos();
            return View(mascotas);
        }

        public IActionResult Registrar()
        {

            return View(new Mascota());
        }

        //Tipo Post
        [HttpPost]
        public IActionResult Registrar(Mascota model)
        {
            if (ModelState.IsValid)
            {
                return View(model);
            }
            MascotasRepo.Agregar(model);

            TempData["Mensaje"] = $"Mascota '{model.Nombre_Mascota}' registrada correctamente";

            return RedirectToAction(nameof(Index));
        }
    }
}
