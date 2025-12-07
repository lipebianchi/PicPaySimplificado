using Microsoft.EntityFrameworkCore;
using PicPaySimplificado.Models;
using PicPaySimplificado.ValueObjects;

namespace PicPaySimplificado.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


        public DbSet<WalletEntity> Wallets { get; set; }
        public DbSet<TransactionEntity> Transactions { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<WalletEntity>(entity =>
            {
                entity.ToTable("Wallets");

                entity.HasKey(x => x.Id);


                entity.Property(w => w.Cpf)
                    .HasConversion(
                        cpf => cpf.Value,
                        value => new Cpf(value)
                    )
                    .HasColumnName("cpf")
                    .IsRequired()
                    .HasMaxLength(11);

                entity.HasIndex(w => w.Cpf).IsUnique();


                entity.Property(w => w.Email)
                    .HasConversion(
                        email => email.Address,
                        address => new Email(address)
                    )
                    .HasColumnName("email")
                    .IsRequired();

                entity.HasIndex(w => w.Email).IsUnique();

                entity.Property(w => w.PasswordHash)
                    .HasColumnName("password")
                    .IsRequired();

                entity.Property(w => w.FullName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(w => w.Type)
                    .HasConversion<string>()
                    .IsRequired();

                entity.Property(w => w.Balance)
                    .HasColumnType("decimal(18,2)")
                    .HasDefaultValue(0);
            });

            modelBuilder.Entity<TransactionEntity>(entity =>
            {
                entity.ToTable("Transactions");

                entity.HasKey(t => t.Id);

                entity.Property(t => t.Value)
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

                entity.Property(t => t.CreationDate)
                    .IsRequired();

                entity.HasOne<WalletEntity>()
                    .WithMany()
                    .HasForeignKey(t => t.PayerId)
                    .OnDelete(DeleteBehavior.Restrict);


                entity.HasOne<WalletEntity>()
                    .WithMany() 
                    .HasForeignKey(t => t.PayeeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
