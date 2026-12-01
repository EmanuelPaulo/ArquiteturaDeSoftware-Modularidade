using Microsoft.AspNetCore.Mvc;
using Modularidade.Instituicoes.Models;
using Modularidade.Instituicoes.Services;

namespace Modularidade.Controllers
{
    public class InstituicaoController : Controller
    {
        private readonly IInstituicaoService _instituicaoService;

        public InstituicaoController(IInstituicaoService instituicaoService)
        {
            _instituicaoService = instituicaoService;
        }

        public IActionResult Index()
        {
            return View(_instituicaoService.ObterTodas());
        }

        public IActionResult Details(long id)
        {
            var instituicao = _instituicaoService.ObterPorId(id);
            if (instituicao == null) return NotFound();
            return View(instituicao);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Instituicao instituicao)
        {
            _instituicaoService.Adicionar(instituicao);
            return RedirectToAction(nameof(Index));
        }

        public ActionResult Edit(long id)
        {
            var instituicao = _instituicaoService.ObterPorId(id);
            if (instituicao == null) return NotFound();
            return View(instituicao);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Instituicao instituicao)
        {
            _instituicaoService.Atualizar(instituicao);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(long id)
        {
            var instituicao = _instituicaoService.ObterPorId(id);
            if (instituicao == null) return NotFound();
            return View(instituicao);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Instituicao instituicao)
        {
            _instituicaoService.Remover(instituicao.InstituicaoID);
            return RedirectToAction(nameof(Index));
        }
    }
}