using CodeLaarDeCor.API.Domains;
using CodeLaarDeCor.API.ViewModels;

namespace CodeLaarDeCor.API.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ValidarEmailESenhaAsync(LoginViewModel login);
    }
}
