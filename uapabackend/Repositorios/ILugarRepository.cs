using uapabackend.Entidades;

namespace uapabackend.Repositorios
{
    public interface ILugarRepository
    {
        Task<string> CargarDesdeExcelAsync(IFormFile file);
        Task<List<Tlugar>> ObtenerDepartamentosAsync();
        Task<List<Tlugar>> ObtenerMunicipiosPorDepartamentoAsync(string departamentoId);
    }
}
