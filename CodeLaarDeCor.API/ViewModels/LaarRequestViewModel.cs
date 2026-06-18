using System.ComponentModel.DataAnnotations;

namespace CodeLaarDeCor.API.ViewModels
{
    public class LaarRequestViewModel
    {
        [Required(ErrorMessage = "O nome da decoração é obrigatório")]
        public required string Nome { get; set; }
        public string? Descricao { get; set; }
        [Required(ErrorMessage = "O preço da decoração é obrigatório")]
        public required decimal Preco { get; set; }
        public decimal? Peso { get; set; }
        [Required(ErrorMessage = "Insira ao menos uma categoria")]
        public required List<string> Categorias { get; set; } = new();
        public List<string>? Imagens { get; set; } = new();
    }
}
