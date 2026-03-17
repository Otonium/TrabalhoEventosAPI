using System;
using System.Collections.Generic;

namespace EventosAPI.Domains;

public partial class Visitante
{
    public int VisitanteID { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public byte[] Senha { get; set; } = null!;

    public bool? StatusVisitante { get; set; }

    public virtual ICollection<Produto> Produto { get; set; } = new List<Produto>();
    public object? UsuarioID { get; internal set; }
}
