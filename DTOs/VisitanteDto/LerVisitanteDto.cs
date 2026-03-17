namespace EventosAPI.DTOs.UsuarioDto
{
    public class LerVisitanteDto
    {
        public int VisitanteID { get; set; }

        public string Nome { get; set; } = null!;

        public string Email { get; set; } = null!;
        
        public bool StatusUsuario {  get; set; }
    }
}
