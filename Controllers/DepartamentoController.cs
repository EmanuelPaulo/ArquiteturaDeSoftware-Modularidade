using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Modularidade.Contratos;
using Modularidade.Departamentos.Models;
using Modularidade.Departamentos.Services;

namespace Modularidade.Controllers
{
    public class DepartamentoController : Controller
    {
        private readonly IDepartamentoService _departamentoService;
        private readonly IInstituicaoConsultaService _instituicaoConsulta;

        public DepartamentoController(
            IDepartamentoService departamentoService,
            IInstituicaoConsultaService instituicaoConsulta)
        {
            _departamentoService = departamentoService;
            _instituicaoConsulta = instituicaoConsulta;
        }

        public IActionResult Index()
        {
            return View(_departamentoService.ObterTodos());
        }

        public IActionResult Details(long id)
        {
            var departamento = _departamentoService.ObterPorId(id);
            if (departamento == null) return NotFound();
            return View(departamento);
        }

        public IActionResult Create()
        {
            ViewBag.Instituicoes = new SelectList(_instituicaoConsulta.ListarResumo(), "InstituicaoID", "Nome");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Departamento departamento)
        {
            _departamentoService.Adicionar(departamento);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(long id)
        {
            var departamento = _departamentoService.ObterPorId(id);
            if (departamento == null) return NotFound();
            ViewBag.Instituicoes = new SelectList(_instituicaoConsulta.ListarResumo(), "InstituicaoID", "Nome", departamento.InstituicaoID);
            return View(departamento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Departamento departamento)
        {
            _departamentoService.Atualizar(departamento);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(long id)
        {
            var departamento = _departamentoService.ObterPorId(id);
            if (departamento == null) return NotFound();
            return View(departamento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Departamento departamento)
        {
            _departamentoService.Remover(departamento.DepartamentoID);
            return RedirectToAction(nameof(Index));
        }
    }
}