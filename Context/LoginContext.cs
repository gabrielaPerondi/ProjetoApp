using Microsoft.EntityFrameworkCore;
using TrabalhoElvis2.Models;
using TrabalhoElvis2.Models;

namespace TrabalhoElvis2.Context
{
    public class LoginContext : DbContext
    {
        public LoginContext(DbContextOptions<LoginContext> options) : base(options) { }

        public DbSet<Contrato> Contratos { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Condominio> Condominios { get; set; } // se já existir no teu projeto
        public DbSet<Condomino> Condominos { get; set; }
        public DbSet<Imovel> Imoveis { get; set; }
        public DbSet<Funcionario> Funcionarios { get; set; }
        public DbSet<Boleto> Boletos { get; set; }
        public DbSet<ChecklistVistoria> ChecklistsVistorias { get; set; }
        public DbSet<Vistoria> Vistorias { get; set; }
        public DbSet<VistoriaFoto> VistoriaFotos { get; set; }

    }
}