using Modularidade.Instituicoes.Models;

namespace Modularidade.Instituicoes.Services
{
    public interface IInstituicaoService
    {
        IEnumerable<Instituicao> ObterTodas();
        Instituicao? ObterPorId(long id);
        void Adicionar(Instituicao instituicao);
        void Atualizar(Instituicao instituicao);
        void Remover(long id);
    }
}