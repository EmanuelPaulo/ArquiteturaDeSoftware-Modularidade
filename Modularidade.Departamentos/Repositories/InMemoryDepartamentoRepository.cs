using Modularidade.Contratos;
using Modularidade.Departamentos.Models;
using Modularidade.Departamentos.Services;

namespace Modularidade.Departamentos.Repositories
{
    internal class InMemoryDepartamentoRepository : IDepartamentoService
    {
        private readonly IInstituicaoConsultaService _instituicaoConsulta;

        private static readonly List<Departamento> _departamentos = new()
        {
            new Departamento { DepartamentoID = 1, Nome = "Defesa Contra as Artes das Trevas", InstituicaoID = 1 },
            new Departamento { DepartamentoID = 2, Nome = "Ciências Mutantes", InstituicaoID = 2 }
        };

        public InMemoryDepartamentoRepository(IInstituicaoConsultaService instituicaoConsulta)
        {
            _instituicaoConsulta = instituicaoConsulta;
        }

        public IEnumerable<Departamento> ObterTodos()
        {
            foreach (var dep in _departamentos)
            {
                dep.NomeInstituicao = _instituicaoConsulta.ObterNomePorId(dep.InstituicaoID);
            }
            return _departamentos.ToList();
        }

        public Departamento? ObterPorId(long id)
        {
            var dep = _departamentos.FirstOrDefault(d => d.DepartamentoID == id);
            if (dep != null)
            {
                dep.NomeInstituicao = _instituicaoConsulta.ObterNomePorId(dep.InstituicaoID);
            }
            return dep;
        }

        public void Adicionar(Departamento departamento)
        {
            departamento.DepartamentoID = _departamentos.Any()
                ? _departamentos.Max(d => d.DepartamentoID) + 1
                : 1;
            departamento.NomeInstituicao = _instituicaoConsulta.ObterNomePorId(departamento.InstituicaoID);
            _departamentos.Add(departamento);
        }

        public void Atualizar(Departamento departamento)
        {
            var existente = _departamentos.FirstOrDefault(d => d.DepartamentoID == departamento.DepartamentoID);
            if (existente != null)
            {
                existente.Nome = departamento.Nome;
                existente.InstituicaoID = departamento.InstituicaoID;
                existente.NomeInstituicao = _instituicaoConsulta.ObterNomePorId(departamento.InstituicaoID);
            }
        }

        public void Remover(long id)
        {
            var existente = _departamentos.FirstOrDefault(d => d.DepartamentoID == id);
            if (existente != null)
            {
                _departamentos.Remove(existente);
            }
        }
    }
}