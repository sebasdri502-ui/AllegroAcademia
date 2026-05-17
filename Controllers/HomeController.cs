using Microsoft.AspNetCore.Mvc;
using AllegroAcademia.Models;
using System.Diagnostics;

namespace AllegroAcademia.Controllers;

public class HomeController : Controller
{
    // Lista en memoria que simula la base de datos
    private static List<Matricula> _listaMatriculas = new List<Matricula>
    {
        new Matricula { Id = 1, Estudiante = "Sebastián Morales", Instrumento = "Guitarra", FechaMatricula = DateTime.Now.AddDays(-5), Activo = true },
        new Matricula { Id = 2, Estudiante = "Camila Restrepo", Instrumento = "Piano", FechaMatricula = DateTime.Now.AddDays(-2), Activo = true },
        new Matricula { Id = 3, Estudiante = "Andrés Jaramillo", Instrumento = "Batería", FechaMatricula = DateTime.Now.AddDays(-10), Activo = false }
    };

    // Texto único para el pie de página
    private readonly string _footerTexto = "© 2026 - AllegroAcademia - Desarrollado por: Sebastián Morales";

    public IActionResult Index()
    {
        ViewBag.TotalInscritos = _listaMatriculas.Count;
        ViewBag.TotalActivos = _listaMatriculas.Count(m => m.Activo);
        ViewBag.FooterTexto = _footerTexto;
        return View();
    }

    public IActionResult Lista()
    {
        ViewBag.FooterTexto = _footerTexto;
        return View(_listaMatriculas);
    }

    public IActionResult Registrar()
    {
        ViewBag.FooterTexto = _footerTexto;
        return View();
    }

    [HttpPost]
    public IActionResult GuardarMatricula(Matricula nuevaMatricula)
    {
        nuevaMatricula.Id = _listaMatriculas.Count > 0 ? _listaMatriculas.Max(m => m.Id) + 1 : 1;
        nuevaMatricula.FechaMatricula = DateTime.Now;
        nuevaMatricula.Activo = true;

        _listaMatriculas.Add(nuevaMatricula);
        return RedirectToAction("Lista");
    }

    public IActionResult AlternarEstado(int id)
    {
        var matricula = _listaMatriculas.FirstOrDefault(m => m.Id == id);
        if (matricula != null)
        {
            matricula.Activo = !matricula.Activo;
        }
        return RedirectToAction("Lista");
    }

    public IActionResult BorrarEstudiante(int id)
    {
        var matricula = _listaMatriculas.FirstOrDefault(m => m.Id == id);
        if (matricula != null)
        {
            _listaMatriculas.Remove(matricula);
        }
        return RedirectToAction("Lista");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}