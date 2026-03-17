using EventosAPI.Contexts;
using EventosAPI.Domains;
using EventosAPI.Interfaces;
using EventosAPI.Domains;

namespace EventosAPI.Repositories
{
    public class VisitanteRepository : IVisitanteRepository
    {
        private readonly EventosAPIContext _context;

        public VisitanteRepository(EventosAPIContext context)
        {
            _context = context;
        }

        public List<Visitante> Listar()
        {
            return _context.Visitante.ToList();
        }

        public Visitante? ObterPorId(int id)
        {
            // find performa melhor com chave primária
            return _context.Visitante.Find(id);
        }

        public Visitante? ObterPorEmail(string email)
        {
            // FirstOrDefault -> retorna nosso usuário do banco
            return _context.Visitante.FirstOrDefault(usuario => usuario.Email == email);
        }

        public bool EmailExiste(string email)
        {
            // Any -> retorna um true ou false para validar se 
            // existe ALGUM usuário com esse e-mail
            return _context.Visitante.Any(usuario => usuario.Email == email);
        }

        public void Adicionar(Visitante usuario)
        {
            _context.Visitante.Add(usuario);
            _context.SaveChanges();
        }

        public void Atualizar(Visitante usuario)
        {
            Visitante? usuarioBanco =
                _context.Visitante.FirstOrDefault(usuarioAux => usuarioAux.UsuarioID == usuario.VisitanteID);

            if (usuarioBanco == null)
            {
                return;
            }

            usuarioBanco.Nome = usuario.Nome;
            usuarioBanco.Email = usuario.Email;
            usuarioBanco.Senha = usuario.Senha;

            _context.SaveChanges();
        }

        public void Remover(int id)
        {
            Visitante? usuario =
                _context.Visitante.FirstOrDefault(usuarioAux => usuarioAux.UsuarioID == id);

            if (usuario == null)
            {
                return;
            }

            _context.Visitante.Remove(usuario);
            _context.SaveChanges();
        }

    }
}