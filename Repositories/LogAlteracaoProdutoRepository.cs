using EventosAPI.Contexts;
using EventosAPI.Domains;
using EventosAPI.Interfaces;

namespace EventosAPI.Repositories
{
    public class LogAlteracaoProdutoRepository : ILogAlteracaoProdutoRepository
    {
        private readonly EventosAPIContext _context;

        public LogAlteracaoProdutoRepository(EventosAPIContext context)
        {
            _context = context;
        }

        public List<Log_AlteracaoProduto> Listar()
        {
            // OrderByDescending -> Ordenar por data
            List<Log_AlteracaoProduto> log = _context.Log_AlteracaoProduto.OrderByDescending(l => l.DataAlteracao).ToList();

            return log;
        }

        public List<Log_AlteracaoProduto> ListarPorProduto(int produtoId)
        {
            List<Log_AlteracaoProduto> AlteracoesProduto = _context.Log_AlteracaoProduto
                .Where(log => log.ProdutoID == produtoId)
                .OrderByDescending(log => log.DataAlteracao)
                .ToList();

            return AlteracoesProduto;
        }
    }
}
