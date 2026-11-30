using ClinicaVida.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVida.Web.Controllers;

public class MedicosController : Controller
{
    public IActionResult Index(int? especialidadeId)
    {
        IEnumerable<Medico> medicos = ClinicaEmMemoria.MedicosComEspecialidade();

        if (especialidadeId.HasValue)
        {
            medicos = medicos.Where(m => m.EspecialidadeId == especialidadeId.Value);
        }

        var resultado = medicos.OrderBy(m => m.Nome).ToList();
        ViewBag.Especialidades = ClinicaEmMemoria.Especialidades;
        ViewBag.EspecialidadeSelecionada = especialidadeId;
        return View(resultado);
    }

    public IActionResult Details(int id)
    {
        var medico = ClinicaEmMemoria.MedicosComEspecialidade()
            .FirstOrDefault(m => m.Id == id);

        return medico is null ? NotFound() : View(medico);
    }
}
