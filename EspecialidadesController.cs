using ClinicaVida.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVida.Web.Controllers;

public class EspecialidadesController : Controller
{
    public IActionResult Index()
    {
        Dictionary<int, int> quantidadePorEspecialidade = ClinicaEmMemoria.Medicos
            .GroupBy(m => m.EspecialidadeId)
            .ToDictionary(g => g.Key, g => g.Count());

        ViewBag.QuantidadePorEspecialidade = quantidadePorEspecialidade;
        return View(ClinicaEmMemoria.Especialidades);
    }
}
