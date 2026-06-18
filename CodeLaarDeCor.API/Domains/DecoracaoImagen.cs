using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CodeLaarDeCor.API.Domains;

public partial class DecoracaoImagen
{
    [Key]
    public int Id { get; set; }

    public int DecoracaoId { get; set; }

    [StringLength(255)]
    public string CaminhoImagem { get; set; } = null!;

    [ForeignKey("DecoracaoId")]
    [InverseProperty("DecoracaoImagens")]
    public virtual Decoracao Decoracao { get; set; } = null!;
}
