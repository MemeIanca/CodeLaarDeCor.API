using CodeLaarDeCor.API.Context;
using CodeLaarDeCor.API.Domains;
using CodeLaarDeCor.API.Interfaces;
using CodeLaarDeCor.API.ViewModels;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;

namespace CodeLaarDeCor.API.Repositories
{
    public class LaarRepository : ILaarRepository
    {
        // injetando LaarDeCorContext com um método construtor
        private readonly LaarDeCorContext _context;

        public LaarRepository(LaarDeCorContext context)
        {
            _context = context;
        }

        public async Task<bool> AtualizarAsync(int id, LaarRequestViewModel decoracaoAtualizado)
        {
            var decoracao = await _context.Decoracaos
                .Include(d => d.Categoria)
                .Include(d => d.DecoracaoImagens)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (decoracao == null)
                throw new KeyNotFoundException("Decoração não encontrada");

            decoracao.Nome = decoracaoAtualizado.Nome ?? decoracao.Nome;
            decoracao.Descricao = decoracaoAtualizado.Descricao;
            decoracao.Preco = decoracaoAtualizado.Preco;
           // decoracao.Peso = decoracaoAtualizado.Peso;

            decoracao.Categoria.Clear();

            var categorias = await ObterCategoriasAsync(decoracaoAtualizado.Categorias);

            foreach (var categoria in categorias)
            {
                decoracao.Categoria.Add(categoria);
            }

            if (decoracao.DecoracaoImagens.Any())
            {
                _context.DecoracaoImagens.RemoveRange(decoracao.DecoracaoImagens);
                decoracao.DecoracaoImagens.Clear();
            }

            if (decoracaoAtualizado.Imagens != null)
            {
                foreach (var imagem in decoracaoAtualizado.Imagens)
                {
                    decoracao.DecoracaoImagens.Add(new DecoracaoImagen
                    {
                        CaminhoImagem = imagem,
                    });
                }
            }

            await _context.SaveChangesAsync();

            return true;
        }

        
        public async Task<LaarResponseViewModel?> BuscarPorIdAsync(int id)
        {
            var decoracao = await _context.Decoracaos
                .Include(d => d.Categoria)
                .Include(d => d.DecoracaoImagens)
                .FirstOrDefaultAsync(d => d.Id == id);

            return decoracao == null ? null : MapToResponse(decoracao);
        }

        public async Task<LaarResponseViewModel> CadastrarAsync(LaarRequestViewModel laar)
        {
            var novoDecoracao = new Decoracao
            {
                Nome = laar.Nome,
                Descricao = laar.Descricao,
                Preco = laar.Preco,
                // Peso = laar.Peso, - o nosso não tem peso, mas se tivesse, seria mapeado aqui
            };

            novoDecoracao.Categoria = await ObterCategoriasAsync(laar.Categorias);
            novoDecoracao.DecoracaoImagens = laar.Imagens?
                .Select(i => new DecoracaoImagen { CaminhoImagem = i })
                .ToList() ?? new List<DecoracaoImagen>();

            _context.Decoracaos.Add(novoDecoracao);
            await _context.SaveChangesAsync();

            return MapToResponse(novoDecoracao);

        }

        

        public async Task<IEnumerable<LaarResponseViewModel>> ListarTodosAsync()
        {
            var decoracoes = await _context.Decoracaos
                .Include(d => d.Categoria)
                .Include(d => d.DecoracaoImagens)
                .ToListAsync();

            return decoracoes.Select(MapToResponse);

        }

        public async Task<bool> RemoverAsync(int id)
        {
            var decoracao = await _context.Decoracaos
                .Include(d => d.Categoria)
                .Include(d => d.DecoracaoImagens)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (decoracao == null)
                throw new KeyNotFoundException("Decoração não encontrada");

            if (decoracao.DecoracaoImagens.Any())
                _context.DecoracaoImagens.RemoveRange(decoracao.DecoracaoImagens);

            if (decoracao.Categoria.Any())
                decoracao.Categoria.Clear();

            _context.Decoracaos.Remove(decoracao);
            await _context.SaveChangesAsync();

            return true;

        }

        private static LaarResponseViewModel MapToResponse(Decoracao decoracao)
        {
            return new LaarResponseViewModel
            {
                Id = decoracao.Id,
                Nome = decoracao.Nome,
                Descricao = decoracao.Descricao,
                Preco = decoracao.Preco,
                // Peso = decoracao.Peso, - o nosso não tem peso, mas se tivesse, seria mapeado aqui
                Categorias = decoracao.Categoria.Select(c => c.Nome).ToList(),
                Imagens = decoracao.DecoracaoImagens.Select(i => i.CaminhoImagem).ToList(),
            };

        }

        private async Task<ICollection<Categoria>> ObterCategoriasAsync(List<string> categorias)
        {
            throw new NotImplementedException();
        }
    }
}
