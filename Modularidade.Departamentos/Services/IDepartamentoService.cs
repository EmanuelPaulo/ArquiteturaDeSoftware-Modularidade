using Modularidade.Departamentos.Models;

namespace Modularidade.Departamentos.Services
{
    public interface IDepartamentoService
    {
        IEnumerable<Departamento> ObterTodos();
        Departamento? ObterPorId(long id);
        void Adicionar(Departamento departamento);
        void Atualizar(Departamento departamento);
        void Remover(long id);
    }
}