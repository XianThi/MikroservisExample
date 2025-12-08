using Microsoft.EntityFrameworkCore;
using PaymentService.Entities;

namespace PaymentService.Data
{
    public class PaymentDbContext : DbContext
    {
        public PaymentDbContext(DbContextOptions<PaymentDbContext> options)
            : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Payment>(entity => { 
                entity.HasKey(p => p.Id);
                entity.ToTable("payments");
                entity.Property(e => e.OrderId).IsRequired().HasColumnName("orderid");
                entity.Property(e => e.CustomerId).IsRequired().HasColumnName("customerid");
                entity.Property(e => e.TotalAmount).IsRequired().HasColumnName("totalamount").HasColumnType("decimal(18,2)");
                entity.Property(e => e.PaymentDate).IsRequired().HasColumnName("paymentdate").HasColumnType("timestamp");
                entity.Property(e => e.IsSuccessful).IsRequired().HasColumnName("issuccessful");
                entity.Property(e => e.FailureReason).HasColumnName("failurereason");
            });

        }
    }
}
