using Domain.Entity;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContext;

        public AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor httpContext)
            : base(options)
        {
            _httpContext = httpContext;
        }

        public DbSet<Room> Rooms { get; set; } = null!;
        public DbSet<Booking> Bookings { get; set; } = null!;
        public DbSet<BookingService> BookingServices { get; set; } = null!;
        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Staff> Staffs { get; set; } = null!;
        public DbSet<Invoice> Invoices { get; set; } = null!;
        public DbSet<HService> Services { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; } = null!;
        public DbSet<Banner> Banners { get; set; } = null!;
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;
        public DbSet<ExternalLogin> ExternalLogins { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Booking>(entity =>
            {
                entity.ToTable("Bookings");
                entity.HasKey(b => b.Id);
                entity.Property(b => b.CheckinDate).IsRequired();
                entity.Property(b => b.CheckoutDate).IsRequired();
                entity.Property(b => b.NumberOfGuest).IsRequired();
                entity.Property(b => b.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.HasOne(b => b.Room).WithMany(r => r.Bookings).HasForeignKey(b => b.RoomId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(b => b.Customer).WithMany(c => c.Bookings).HasForeignKey(b => b.CustomerId).OnDelete(DeleteBehavior.Restrict);
                entity.HasQueryFilter(b => !b.IsDeleted);
            });

            modelBuilder.Entity<BookingService>(entity =>
            {
                entity.ToTable("BookingServices");
                entity.HasKey(bs => bs.Id);
                entity.Property(bs => bs.Quantity).IsRequired().HasDefaultValue(1);
                entity.HasOne(bs => bs.Booking).WithMany(b => b.BookingServices).HasForeignKey(bs => bs.BookingId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(bs => bs.Service).WithMany().HasForeignKey(bs => bs.ServiceId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customers");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.FullName).IsRequired().HasMaxLength(100);
                entity.Property(c => c.IdentityNumber).IsRequired().HasMaxLength(12);
                entity.Property(c => c.PhoneNumber).IsRequired().HasMaxLength(20);
                entity.Property(c => c.Email).IsRequired().HasMaxLength(100);
                entity.HasIndex(c => c.IdentityNumber).IsUnique();
                entity.HasIndex(c => c.PhoneNumber).IsUnique();
                entity.Property(c => c.IsDeleted).HasDefaultValue(false).IsRequired();
                entity.HasOne(c => c.User).WithOne().HasForeignKey<Customer>(c => c.UserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasQueryFilter(c => !c.IsDeleted);
            });

            modelBuilder.Entity<Staff>(entity =>
            {
                entity.ToTable("Staffs");
                entity.HasKey(s => s.Id);
                entity.Property(s => s.StaffCode).IsRequired().HasMaxLength(10);
                entity.Property(s => s.FullName).IsRequired().HasMaxLength(100);
                entity.Property(s => s.PhoneNumber).IsRequired().HasMaxLength(20);
                entity.Property(s => s.Email).HasMaxLength(100);
                entity.Property(s => s.IsActive).HasDefaultValue(true);
                entity.HasIndex(s => s.StaffCode).IsUnique();
                entity.HasOne(s => s.User).WithOne().HasForeignKey<Staff>(s => s.UserId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.ToTable("Invoices");
                entity.HasKey(i => i.Id);
                entity.Property(i => i.TotalAmount).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(i => i.IsPaid).HasDefaultValue(false);
                entity.Property(i => i.PaidDate).IsRequired(false);
                entity.Property(i => i.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.HasOne(i => i.Booking).WithMany(b => b.Invoices).HasForeignKey(i => i.BookingId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(i => i.Staff).WithMany().HasForeignKey(i => i.StaffId).OnDelete(DeleteBehavior.Restrict);
                entity.HasMany(i => i.BookingServices).WithOne(bs => bs.Invoice).HasForeignKey(bs => bs.InvoiceId).OnDelete(DeleteBehavior.SetNull);
                entity.HasQueryFilter(i => !i.IsDeleted);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.Property(u => u.Username)
                      .IsRequired()
                      .HasMaxLength(100);
                entity.Property(u => u.Password)
                      .IsRequired()
                      .HasMaxLength(100);
                entity.Property(u => u.Email)
                      .IsRequired()
                      .HasMaxLength(255);
                entity.Property(u => u.Avatar)
                      .HasMaxLength(255);
                entity.Property(u => u.Role)
                      .HasConversion<string>()
                      .HasMaxLength(20);
                entity.HasIndex(u => u.Username).IsUnique();
                entity.HasQueryFilter(u => !u.IsDeleted);
            });
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.ToTable("Payments");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Amount).HasColumnType("decimal(18,2)");
                entity.HasOne(p => p.Invoice).WithMany().HasForeignKey(p => p.InvoiceId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<HService>(entity =>
            {
                entity.ToTable("HServices");
                entity.HasKey(s => s.Id);
                entity.Property(s => s.ServiceName).IsRequired().HasMaxLength(200);
                entity.Property(s => s.Price).HasColumnType("decimal(18,2)");
                entity.Property(s => s.IsActive).HasDefaultValue(true);
                entity.Property(s => s.IsDeleted).HasDefaultValue(false);
                entity.HasQueryFilter(s => !s.IsDeleted);
            });

            modelBuilder.Entity<Room>(entity =>
            {
                entity.ToTable("Rooms");
                entity.HasQueryFilter(r => !r.IsDeleted);
            });

            modelBuilder.Entity<PasswordResetToken>(entity =>
            {
                entity.ToTable("PasswordResetTokens");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Token).IsRequired().HasMaxLength(255);
                entity.Property(e => e.ExpiryTime).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.IsUsed).HasDefaultValue(false);
                entity.HasIndex(e => new { e.Email, e.Token });
            });

            modelBuilder.Entity<Banner>(entity =>
            {
                entity.ToTable("Banners");
                entity.HasKey(b => b.Id);
                entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
                entity.Property(b => b.Subtitle).HasMaxLength(300);
                entity.Property(b => b.Image).IsRequired().HasMaxLength(255);
                entity.Property(b => b.Link).HasMaxLength(255);
                entity.Property(b => b.Position).HasDefaultValue(BannerPosition.Hero);
                entity.Property(b => b.IsActive).HasDefaultValue(true);
                entity.Property(b => b.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.ToTable("AuditLogs");
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Action).HasMaxLength(50);
                entity.Property(a => a.EntityName).HasMaxLength(100);
                entity.Property(a => a.EntityId).HasMaxLength(50);
            });
            modelBuilder.Entity<ExternalLogin>(entity =>
            {
                entity.ToTable("ExternalLogins");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Provider)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.ProviderKey)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(e => e.User)
                    .WithMany(u => u.ExternalLogins)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.Provider, e.ProviderKey })
                    .IsUnique();
            });

        }


        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var logs = PrepareAuditLogs();
            var result = await base.SaveChangesAsync(cancellationToken);
            if (logs.Any())
            {
                AuditLogs.AddRange(logs);
                await base.SaveChangesAsync(cancellationToken);
            }
            return result;
        }

        private List<AuditLog> PrepareAuditLogs()
        {
            ChangeTracker.DetectChanges();
            var result = new List<AuditLog>();

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is AuditLog || entry.State == EntityState.Unchanged || entry.State == EntityState.Detached)
                    continue;

                var log = new AuditLog
                {
                    Action = entry.State.ToString(),
                    EntityName = entry.Entity.GetType().Name,
                    UserId = int.TryParse(_httpContext.HttpContext?.Items["AuditUserId"]?.ToString(), out var uid) ? uid : null,
                    Username = _httpContext.HttpContext?.Items["AuditUsername"]?.ToString(),
                    IpAddress = _httpContext.HttpContext?.Items["AuditIp"]?.ToString(),
                    UserAgent = _httpContext.HttpContext?.Items["AuditAgent"]?.ToString()
                };

                var key = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey());
                log.EntityId = key?.CurrentValue?.ToString();

                if (entry.State == EntityState.Added)
                    log.NewValues = JsonSerializer.Serialize(entry.CurrentValues.ToObject());

                if (entry.State == EntityState.Modified)
                {
                    log.OldValues = JsonSerializer.Serialize(entry.Properties.Where(p => p.IsModified).ToDictionary(p => p.Metadata.Name, p => p.OriginalValue));
                    log.NewValues = JsonSerializer.Serialize(entry.Properties.Where(p => p.IsModified).ToDictionary(p => p.Metadata.Name, p => p.CurrentValue));
                }

                if (entry.State == EntityState.Deleted)
                    log.OldValues = JsonSerializer.Serialize(entry.OriginalValues.ToObject());

                result.Add(log);
            }

            return result;
        }
    }
}
