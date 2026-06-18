using CodeLaarDeCor.API.Context;
using CodeLaarDeCor.API.Domains;
using CodeLaarDeCor.API.Interfaces;
using CodeLaarDeCor.API.Utils;
using CodeLaarDeCor.API.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CodeLaarDeCor.API.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly LaarDeCorContext _context;

        public UsuarioRepository(LaarDeCorContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> ValidarEmailESenhaAsync(LoginViewModel login)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == login.Email);

            if (usuario == null)
                return null;

            if (SenhaUtils.EstaHashada(usuario.Senha))
            {
                if (SenhaUtils.VerificarSenha(login.Senha, usuario.Senha))
                    return usuario;

                return null;

            }
            else
            {
                if (usuario.Senha == login.Senha)
                {
                    usuario.Senha = SenhaUtils.HashSenha(login.Senha);
                    await _context.SaveChangesAsync();
                    return usuario;
                }

                return null;
            }
        }
    }
}
