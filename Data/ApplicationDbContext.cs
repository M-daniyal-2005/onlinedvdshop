using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Models;

namespace OnlineShopDVD.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<DVD> DVDs { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<Advertisement> Advertisements { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }
        public DbSet<ForumThread> ForumThreads { get; set; }
        public DbSet<ForumPost> ForumPosts { get; set; }
        public DbSet<CollectionItem> CollectionItems { get; set; }
        public DbSet<MediaAsset> MediaAssets { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure Category
            builder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // Configure DVD
            builder.Entity<DVD>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.HasOne(e => e.Category)
                    .WithMany(c => c.DVDs)
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(e => e.Title);
            });

            // Configure Order
            builder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
                entity.HasOne(e => e.User)
                    .WithMany(u => u.Orders)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure OrderItem
            builder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)");
                entity.HasOne(e => e.Order)
                    .WithMany(o => o.OrderItems)
                    .HasForeignKey(e => e.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.DVD)
                    .WithMany(d => d.OrderItems)
                    .HasForeignKey(e => e.DVDId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Review
            builder.Entity<Review>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.DVD)
                    .WithMany()
                    .HasForeignKey(e => e.DVDId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => new { e.DVDId, e.UserId });
            });

            // Configure Promotion
            builder.Entity<Promotion>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DiscountPercent).HasColumnType("decimal(5,2)");
                entity.HasOne(e => e.DVD)
                    .WithMany()
                    .HasForeignKey(e => e.DVDId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Advertisement
            builder.Entity<Advertisement>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.IsActive, e.Placement });
            });

            // Configure Supplier
            builder.Entity<Supplier>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
            });

            // Configure PurchaseInvoice
            builder.Entity<PurchaseInvoice>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Cost).HasColumnType("decimal(18,2)");
                entity.HasOne(e => e.Supplier)
                    .WithMany(s => s.PurchaseInvoices)
                    .HasForeignKey(e => e.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.DVD)
                    .WithMany()
                    .HasForeignKey(e => e.DVDId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure ForumThread
            builder.Entity<ForumThread>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure ForumPost
            builder.Entity<ForumPost>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.ForumThread)
                    .WithMany(t => t.Posts)
                    .HasForeignKey(e => e.ForumThreadId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure CollectionItem
            builder.Entity<CollectionItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.UserId, e.DVDId }).IsUnique();
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.DVD)
                    .WithMany()
                    .HasForeignKey(e => e.DVDId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure MediaAsset
            builder.Entity<MediaAsset>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.DVD)
                    .WithMany()
                    .HasForeignKey(e => e.DVDId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => new { e.DVDId, e.IsPreview });
            });
        }
    }
}
