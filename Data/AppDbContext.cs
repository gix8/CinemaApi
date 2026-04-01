using Microsoft.EntityFrameworkCore; 

namespace CinemaApi;

public class AppDbContext : DbContext{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}

    public DbSet<Filme> Filmes => Set<Filme>();
    public DbSet<Sala> Salas => Set<Sala>();
    public DbSet<Sessao> Sessoes => Set<Sessao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder){
        var filme = modelBuilder.Entity<Filme>();
        filme
            .Property(f => f.Titulo)
            .HasMaxLength(200)
            .IsRequired();

        filme
            .Property(f => f.Genero)
            .HasMaxLength(50)
            .IsRequired();

        filme
            .Property(f => f.ClassificacaoIndicativa)
            .HasPrecision(4, 1);

        var sala = modelBuilder.Entity<Sala>();
        sala
            .Property(s => s.Nome)
            .HasMaxLength(50)
            .IsRequired();

        sala
            .Property(s => s.Tipo)
            .HasMaxLength(30)
            .IsRequired();

        var sessao = modelBuilder.Entity<Sessao>();
        sessao
            .Property(s => s.Preco)
            .HasPrecision(18, 2)
            .IsRequired();

        sessao
            .Property(s => s.DataHora)
            .IsRequired();
    }
}
