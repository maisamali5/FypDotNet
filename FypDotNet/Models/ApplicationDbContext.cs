using FypDotNet.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;
using Npgsql.EntityFrameworkCore.PostgreSQL;


namespace FypDotNet.Models
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        //Adding table   
        public DbSet<User> Users { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<ShoppingSession> ShoppingSessions { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Cartitem> Cartitems { get; set; }
      //  public object CartItems { get; internal set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<SessionEvent> SessionEvents { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        //Adding UserIamge ]
        public DbSet<UserImages> UserImages { get; set; }
        public object Transaction { get; internal set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasPostgresExtension("vector");

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.UserId);
                entity.Property(u => u.FaceEmbadding).HasColumnType("vector(128)");
            });

            modelBuilder.Entity<PaymentMethod>()
                .HasKey(pm => pm.PaymentMethodId);

            modelBuilder.Entity<ShoppingSession>()
                  .HasKey(u => u.SessionId);

            modelBuilder.Entity<ShoppingSession>()
            .Property(s => s.SessionId)
             .ValueGeneratedOnAdd();

            modelBuilder.Entity<ShoppingSession>()
                .Property(s=> s.SessionId)
                .UseIdentityColumn(seed: 1, increment: 1)
                .HasColumnName("SessionId")
                .HasColumnType("int")
                .IsRequired();

            //setting primary key for USermage

            modelBuilder.Entity<UserImages>()
             .HasKey(ui => ui.UserImageId);
            //.ValueGeneratedOnAdd();

            modelBuilder.Entity<UserImages>()
            .Property(s => s.UserImageId)
             .ValueGeneratedOnAdd();


            modelBuilder.Entity<Product>()
                .HasKey(u => u.ProductId);

            modelBuilder.Entity<Inventory>()
               .HasKey(u => u.InventoryId);

            modelBuilder.Entity<Category>()
             .HasKey(u => u.CategoryId);

            modelBuilder.Entity<Cartitem>()
             .HasKey(u => u.CartItemId);

            modelBuilder.Entity<Transaction>()
             .HasKey(u => u.TransactionId);

            modelBuilder.Entity<SessionEvent>()
          .HasKey(u => u.EventId);
            
            modelBuilder.Entity<Receipt>()
          .HasKey(u => u.ReceiptId);

            //relations

            //user and PaymentMethod
            modelBuilder.Entity<PaymentMethod>()
               .HasOne(u=>u.User)
               .WithMany(pm=>pm.PaymentMethods)
              .HasForeignKey(pm => pm.UserId)
               .OnDelete(DeleteBehavior.Restrict);

            //user and ShoppingSession
            modelBuilder.Entity<ShoppingSession>()
            .HasOne(u => u.User)
            .WithMany(ss => ss.ShoppingSessions)
            .HasForeignKey(ss => ss.UserId)
            .OnDelete(DeleteBehavior.Restrict);

            //category and product
            modelBuilder.Entity<Product>()
               .HasOne(u => u.Category)
               .WithMany(p => p.Products)
               .HasForeignKey(p => p.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);

            //product and inventory 
            modelBuilder.Entity<Inventory>()
              .HasOne(u => u.Product)
              .WithMany(i => i.Inventories)
              .HasForeignKey(i =>i.ProductId)
              .OnDelete(DeleteBehavior.Restrict);


            //session and cartitem

            // modelBuilder.Entity<Cartitem>()
            //.HasOne(ss => ss.ShoppingSession)
            //.WithMany( ci => ci.CartItems)
            //.HasForeignKey<ShoppingSession>(ss => ss.SessionId)
            //.OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ShoppingSession>()
                .HasMany(ci => ci.Cartitems)
                .WithOne(ss => ss.ShoppingSession)
                .OnDelete(DeleteBehavior.Restrict);
           


            //product and cartitem

            modelBuilder.Entity<Cartitem>()
                .HasOne(c => c.Product)
                .WithMany(p => p.Cartitems)
                .HasForeignKey(c => c.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            //session and transaction one to one
            modelBuilder.Entity<ShoppingSession>()
            .HasOne(s => s.Transaction)
            .WithOne(t => t.ShoppingSession)
            .HasForeignKey<Transaction>(t => t.SessionId)
            .OnDelete(DeleteBehavior.Restrict);
        



            //payment and transaction one to one 

            //modelBuilder.Entity<Transaction>()
            // .HasOne(ss => ss.PaymentMethod)
            // .WithOne(ci => ci.Transaction)
            // .HasForeignKey<PaymentMethod>(ss => ss.PaymentMethodId)
            // .OnDelete(DeleteBehavior.Restrict);


            // Product and sessionevent one to many
            //modelBuilder.Entity<SessionEvent>()
            //  .HasOne(c => c.Product)
            //  .WithMany(p => p.SessionEvents)
            //  .HasForeignKey(c => c.ProductId)
            //  .OnDelete(DeleteBehavior.Cascade);

            ////shopping session and sessionevent one to many
            //modelBuilder.Entity<SessionEvent>()
            // .HasOne(c => c.ShoppingSession)
            // .WithMany(p => p.SessionEvents)
            // .HasForeignKey(c => c.SessionId)
            // .OnDelete(DeleteBehavior.Cascade);



            //user and receipt one to many
            //modelBuilder.Entity<Receipt>()
            //      .HasOne(c => c.User)
            //      .WithMany(p => p.Receipts)
            //      .HasForeignKey(c => c.UserID)
            //      .OnDelete(DeleteBehavior.Cascade);

            //transaction and receipt 

            modelBuilder.Entity<Receipt>()
              .HasOne(c => c.Transaction)
              .WithMany(p => p.Receipts)
              .HasForeignKey(c => c.TransactionId)
              .OnDelete(DeleteBehavior.Cascade);

            //user and Userimage 

            modelBuilder.Entity<UserImages>()
              .HasOne(ui => ui.User)
             .WithMany(u => u.UserImages)
             .HasForeignKey(ui => ui.UserId)
             .OnDelete(DeleteBehavior.Cascade);

        }



    }
}
