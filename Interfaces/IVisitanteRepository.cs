using EventosAPI.Domains;

namespace EventosAPI.Interfaces
{
    public interface IVisitanteRepository
    {
        List<Visitante> Listar();

        // pode ser que não venha nenhum usuário na busca, 
        // então colocamos "?"
        Visitante? ObterPorId(int id);

        Visitante? ObterPorEmail(string email);

        bool EmailExiste(string email);

        void Adicionar(Visitante visitante);

        void Atualizar(Visitante visitante);

        void Remover(int id);


    }
}
