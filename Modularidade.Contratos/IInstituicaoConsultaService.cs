namespace Modularidade.Contratos
{
    public interface IInstituicaoConsultaService
    {
        IEnumerable<InstituicaoResumoDto> ListarResumo();
        string ObterNomePorId(long instituicaoId);
    }
}