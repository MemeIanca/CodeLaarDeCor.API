using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CodeLaarDeCor.API.Domains;

[Table("Decoracao")]
public partial class Decoracao
{
    [Key]
    public int Id { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [StringLength(300)]
    [Unicode(false)]
    public string? Descricao { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Preco { get; set; }

    [InverseProperty("Decoracao")]
    public virtual ICollection<DecoracaoImagen> DecoracaoImagens { get; set; } = new List<DecoracaoImagen>();

    [ForeignKey("DecoracaoId")]
    [InverseProperty("Decoracaos")]
    public virtual ICollection<Categoria> Categoria { get; set; } = new List<Categoria>();
}
