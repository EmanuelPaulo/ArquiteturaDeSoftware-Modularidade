using Modularidade.Contratos;
using Modularidade.Instituicoes.Models;
using Modularidade.Instituicoes.Services;

namespace Modularidade.Instituicoes.Repositories
{
    internal class InMemoryInstituicaoRepository : IInstituicaoService, IInstituicaoConsultaService
    {
        private static readonly List<Instituicao> _instituicoes = new()
        {
            new Instituicao { InstituicaoID = 1, Nome = "Hogwarts", Endereco = "Escócia" },
            new Instituicao { InstituicaoID = 2, Nome = "Mansao X", Endereco = "Nova York" }
        };

        public IEnumerable<Instituicao> ObterTodas() => _instituicoes.ToList();

        public Instituicao? ObterPorId(long id) =>
            _instituicoes.FirstOrDefault(i => i.InstituicaoID == id);

        public void Adicionar(Instituicao instituicao)
        {
            instituicao.InstituicaoID = _instituicoes.Any()
                ? _instituicoes.Max(i => i.InstituicaoID) + 1
                : 1;
            _instituicoes.Add(instituicao);
        }

        public void Atualizar(Instituicao instituicao)
        {
            var existente = ObterPorId(instituicao.InstituicaoID);
            if (existente != null)
            {
                existente.Nome = instituicao.Nome;
                existente.Endereco = instituicao.Endereco;
            }
        }

        public void Remover(long id)
        {
            var existente = ObterPorId(id);
            if (existente != null)
            {
                _instituicoes.Remove(existente);
            }
        }

        public IEnumerable<InstituicaoResumoDto> ListarResumo() =>
            _instituicoes.Select(i => new InstituicaoResumoDto
            {
                InstituicaoID = i.InstituicaoID,
                Nome = i.Nome
            }).ToList();

        public string ObterNomePorId(long instituicaoId) =>
            ObterPorId(instituicaoId)?.Nome ?? "Não vinculada";
    }
}