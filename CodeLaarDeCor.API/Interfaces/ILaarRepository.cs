using CodeLaarDeCor.API.ViewModels;

namespace CodeLaarDeCor.API.Interfaces
{
    public interface ILaarRepository
    { // define os métodos para acessar os dados dos bolos

        Task<IEnumerable<LaarResponseViewModel>> ListarTodosAsync();

        Task<LaarResponseViewModel?> BuscarPorIdAsync(int id);
        Task<LaarResponseViewModel> CadastrarAsync(LaarRequestViewModel laar);
        Task<bool> AtualizarAsync(int id, LaarRequestViewModel laar);
        Task<bool> RemoverAsync(int id);
    }
}
