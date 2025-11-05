using Microsoft.EntityFrameworkCore;

namespace DesafioMinimalAPI.Data
{
    // Esta classe gerencia a conexão com o banco e mapeia a classe Tarefa para uma tabela
    public class AppDbContext : DbContext
    {
        // Construtor necessário para o EF Core
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Define que teremos uma tabela chamada "Tarefas" baseada no modelo "Tarefa"
        public DbSet<Tarefa> Tarefas { get; set; }
    }
}