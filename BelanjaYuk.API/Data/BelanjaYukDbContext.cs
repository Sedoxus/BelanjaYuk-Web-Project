using BelanjaYuk.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.API.Data
{
    public class BelanjaYukContext : DbContext
    {
        public BelanjaYukContext(DbContextOptions<BelanjaYukContext> options)
            : base(options)
        {
        }

      
        public DbSet<LtCategory> LtCategories { get; set; }
        public DbSet<LtGender> LtGenders { get; set; }
        public DbSet<LtPayment> LtPayments { get; set; }

     
        public DbSet<MsUser> MsUsers { get; set; }
        public DbSet<MsUserPassword> MsUserPasswords { get; set; }
        public DbSet<MsUserSeller> MsUserSellers { get; set; }
        public DbSet<MsProduct> MsProducts { get; set; }

        public DbSet<TrHomeAddress> TrHomeAddresses { get; set; }
        public DbSet<TrBuyerCart> TrBuyerCarts { get; set; }
        public DbSet<TrBuyerTransaction> TrBuyerTransactions { get; set; }
        public DbSet<TrBuyerTransactionDetail> TrBuyerTransactionDetails { get; set; }
        public DbSet<TrProductImages> TrProductImages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LtCategory>().ToTable("LtCategory");
            modelBuilder.Entity<LtGender>().ToTable("LtGender");
            modelBuilder.Entity<LtPayment>().ToTable("LtPayment");
            modelBuilder.Entity<MsUser>().ToTable("MsUser");
            modelBuilder.Entity<MsUserPassword>().ToTable("MsUserPassword");
            modelBuilder.Entity<MsUserSeller>().ToTable("MsUserSeller");
            modelBuilder.Entity<MsProduct>().ToTable("MsProduct");
            modelBuilder.Entity<TrHomeAddress>().ToTable("TrHomeAddress");
            modelBuilder.Entity<TrBuyerCart>().ToTable("TrBuyerCart");
            modelBuilder.Entity<TrBuyerTransaction>().ToTable("TrBuyerTransaction");
            modelBuilder.Entity<TrBuyerTransactionDetail>().ToTable("TrBuyerTransactionDetail");
            modelBuilder.Entity<TrProductImages>().ToTable("TrProductImages");

            modelBuilder.Entity<MsUser>()
                .HasIndex(u => u.IdGender)
                .HasDatabaseName("IX_MsUser_IdGender");

            modelBuilder.Entity<MsUserPassword>()
                .HasIndex(up => up.IdUser)
                .HasDatabaseName("IX_MsUserPassword_IdUser");

            modelBuilder.Entity<MsUserSeller>()
                .HasIndex(us => us.IdUser)
                .HasDatabaseName("IX_MsUserSeller_IdUser");

            modelBuilder.Entity<MsProduct>()
                .HasIndex(p => p.IdCategory)
                .HasDatabaseName("IX_MsProduct_IdCategory");

            modelBuilder.Entity<MsProduct>()
                .HasIndex(p => p.IdUserSeller)
                .HasDatabaseName("IX_MsProduct_IdUserSeller");

            modelBuilder.Entity<TrHomeAddress>()
                .HasIndex(ha => ha.IdUser)
                .HasDatabaseName("IX_TrHomeAddress_IdUser");

            modelBuilder.Entity<TrBuyerCart>()
                .HasIndex(bc => bc.IdUser)
                .HasDatabaseName("IX_TrBuyerCart_IdUser");

            modelBuilder.Entity<TrBuyerCart>()
                .HasIndex(bc => bc.IdProduct)
                .HasDatabaseName("IX_TrBuyerCart_IdProduct");

            modelBuilder.Entity<TrBuyerTransaction>()
                .HasIndex(bt => bt.IdUser)
                .HasDatabaseName("IX_TrBuyerTransaction_IdUser");

            modelBuilder.Entity<TrBuyerTransaction>()
                .HasIndex(bt => bt.IdPayment)
                .HasDatabaseName("IX_TrBuyerTransaction_IdPayment");

            modelBuilder.Entity<TrBuyerTransactionDetail>()
                .HasIndex(btd => btd.IdBuyerTransaction)
                .HasDatabaseName("IX_TrBTD_IdBuyerTransaction");

            modelBuilder.Entity<TrBuyerTransactionDetail>()
                .HasIndex(btd => btd.IdProduct)
                .HasDatabaseName("IX_TrBTD_IdProduct");

            modelBuilder.Entity<TrProductImages>()
                .HasIndex(pi => pi.IdProduct)
                .HasDatabaseName("IX_TrProductImages_IdProduct");

            modelBuilder.Entity<MsUser>()
                .HasOne(u => u.Gender)
                .WithMany(g => g.Users)
                .HasForeignKey(u => u.IdGender)
                .HasConstraintName("FK_MsUser_LtGender");

            modelBuilder.Entity<MsUserPassword>()
                .HasOne(up => up.User)
                .WithOne(u => u.UserPassword)
                .HasForeignKey<MsUserPassword>(up => up.IdUser)
                .HasConstraintName("FK_MsUserPassword_MsUser");

            modelBuilder.Entity<MsUserSeller>()
                .HasOne(us => us.User)
                .WithOne(u => u.UserSeller)
                .HasForeignKey<MsUserSeller>(us => us.IdUser)
                .HasConstraintName("FK_MsUserSeller_MsUser");

            modelBuilder.Entity<MsProduct>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.IdCategory)
                .HasConstraintName("FK_MsProduct_LtCategory");

            modelBuilder.Entity<MsProduct>()
                .HasOne(p => p.UserSeller)
                .WithMany(us => us.Products)
                .HasForeignKey(p => p.IdUserSeller)
                .HasConstraintName("FK_MsProduct_MsUserSeller");

            modelBuilder.Entity<TrHomeAddress>()
                .HasOne(ha => ha.User)
                .WithMany(u => u.HomeAddresses)
                .HasForeignKey(ha => ha.IdUser)
                .HasConstraintName("FK_TrHomeAddress_MsUser");

            modelBuilder.Entity<TrBuyerCart>()
                .HasOne(bc => bc.User)
                .WithMany(u => u.BuyerCarts)
                .HasForeignKey(bc => bc.IdUser)
                .HasConstraintName("FK_TrBuyerCart_MsUser");

            modelBuilder.Entity<TrBuyerCart>()
                .HasOne(bc => bc.Product)
                .WithMany(p => p.BuyerCarts)
                .HasForeignKey(bc => bc.IdProduct)
                .HasConstraintName("FK_TrBuyerCart_MsProduct");

            modelBuilder.Entity<TrBuyerTransaction>()
                .HasOne(bt => bt.User)
                .WithMany(u => u.BuyerTransactions)
                .HasForeignKey(bt => bt.IdUser)
                .HasConstraintName("FK_TrBuyerTransaction_MsUser");

            modelBuilder.Entity<TrBuyerTransaction>()
                .HasOne(bt => bt.Payment)
                .WithMany(p => p.BuyerTransactions)
                .HasForeignKey(bt => bt.IdPayment)
                .HasConstraintName("FK_TrBuyerTransaction_LtPayment");

            modelBuilder.Entity<TrBuyerTransactionDetail>()
                .HasOne(btd => btd.BuyerTransaction)
                .WithMany(bt => bt.TransactionDetails)
                .HasForeignKey(btd => btd.IdBuyerTransaction)
                .HasConstraintName("FK_TrBTD_TrBuyerTransaction");

            modelBuilder.Entity<TrBuyerTransactionDetail>()
                .HasOne(btd => btd.Product)
                .WithMany(p => p.TransactionDetails)
                .HasForeignKey(btd => btd.IdProduct)
                .HasConstraintName("FK_TrBTD_MsProduct");

            modelBuilder.Entity<TrProductImages>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.ProductImages)
                .HasForeignKey(pi => pi.IdProduct)
                .HasConstraintName("FK_TrProductImages_MsProduct");
        }
    }
}
