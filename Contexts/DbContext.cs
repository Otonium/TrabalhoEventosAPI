namespace EventosAPI.Contexts
{
    public class DbContext
    {
        private DbContextOptions<EventosAPIContext> options;

        public DbContext(DbContextOptions<EventosAPIContext> options)
        {
            this.options = options;
        }
    }
}