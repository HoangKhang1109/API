using System.Reflection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using InteractHub.Domain.Entities;
using InteractHub.Domain.Core.Models;
using InteractHub.Domain.Enums;

namespace InteractHub.Infrastructure.Data
{
    public class InteractHubDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public InteractHubDbContext(DbContextOptions<InteractHubDbContext> options) : base(options)
        { }

        public DbSet<Post> Posts => Set<Post>();
        public DbSet<PostLike> PostLikes => Set<PostLike>();
        public DbSet<FriendRequest> FriendRequests => Set<FriendRequest>();
        public DbSet<Friendship> Friendships => Set<Friendship>();
        public DbSet<UserFollow> UserFollows => Set<UserFollow>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<PostReport> PostReports => Set<PostReport>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>(e =>
            {
                e.Property(u => u.FirstName).HasMaxLength(256);
                e.Property(u => u.LastName).HasMaxLength(256);
                e.Property(u => u.AvatarUrl).HasMaxLength(2000);
                e.Property(u => u.Bio).HasMaxLength(1000);
                e.Property(u => u.Gender).HasMaxLength(50);
                e.Property(u => u.Address).HasMaxLength(500);
                e.Property(u => u.Status).HasDefaultValue(UserStatus.Active);
                e.Property(u => u.IsDeleted).HasDefaultValue(false);
            });

            builder.Entity<Post>(e =>
            {
                e.Property(p => p.Content).HasMaxLength(3000).IsRequired();
                e.Property(p => p.ImageUrl).HasMaxLength(2000);
                e.Property(p => p.LikeCount).HasDefaultValue(0);
                e.Property(p => p.CommentCount).HasDefaultValue(0);
                e.Property(p => p.IsDeleted).HasDefaultValue(false);

                e.HasOne(p => p.User)
                    .WithMany()
                    .HasForeignKey(p => p.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<PostLike>(e =>
            {
                e.Property(p => p.CreatedOn).HasDefaultValueSql("NOW()");
                e.HasIndex(p => new { p.PostId, p.UserId }).IsUnique();

                e.HasOne(p => p.Post)
                    .WithMany(x => x.Likes)
                    .HasForeignKey(p => p.PostId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(p => p.User)
                    .WithMany()
                    .HasForeignKey(p => p.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<FriendRequest>(e =>
            {
                e.Property(x => x.Status).HasDefaultValue(FriendRequestStatus.Pending);
                e.Property(x => x.CreatedOn).HasDefaultValueSql("NOW()");
                e.HasIndex(x => new { x.RequesterId, x.AddresseeId, x.Status });

                e.HasOne(x => x.Requester)
                    .WithMany()
                    .HasForeignKey(x => x.RequesterId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Addressee)
                    .WithMany()
                    .HasForeignKey(x => x.AddresseeId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Friendship>(e =>
            {
                e.Property(x => x.CreatedOn).HasDefaultValueSql("NOW()");
                e.HasIndex(x => new { x.UserId, x.FriendUserId }).IsUnique();

                e.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.FriendUser)
                    .WithMany()
                    .HasForeignKey(x => x.FriendUserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<UserFollow>(e =>
            {
                e.Property(x => x.CreatedOn).HasDefaultValueSql("NOW()");
                e.HasIndex(x => new { x.FollowerId, x.FollowingId }).IsUnique();

                e.HasOne(x => x.Follower)
                    .WithMany()
                    .HasForeignKey(x => x.FollowerId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Following)
                    .WithMany()
                    .HasForeignKey(x => x.FollowingId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Notification>(e =>
            {
                e.Property(x => x.Message).HasMaxLength(1000).IsRequired();
                e.Property(x => x.Url).HasMaxLength(500);
                e.Property(x => x.Type).HasDefaultValue(NotificationType.System);
                e.Property(x => x.IsRead).HasDefaultValue(false);
                e.Property(x => x.CreatedOn).HasDefaultValueSql("NOW()");
                e.HasIndex(x => new { x.RecipientId, x.IsRead, x.CreatedOn });

                e.HasOne(x => x.Recipient)
                    .WithMany()
                    .HasForeignKey(x => x.RecipientId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Sender)
                    .WithMany()
                    .HasForeignKey(x => x.SenderId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<PostReport>(e =>
            {
                e.Property(x => x.Reason).HasMaxLength(500).IsRequired();
                e.Property(x => x.Description).HasMaxLength(3000);
                e.Property(x => x.ResolutionNote).HasMaxLength(3000);
                e.Property(x => x.Status).HasDefaultValue(ReportStatus.Pending);
                e.Property(x => x.CreatedOn).HasDefaultValueSql("NOW()");
                e.HasIndex(x => new { x.PostId, x.Status, x.CreatedOn });
                e.HasIndex(x => new { x.ReporterId, x.CreatedOn });

                e.HasOne(x => x.Reporter)
                    .WithMany()
                    .HasForeignKey(x => x.ReporterId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Processor)
                    .WithMany()
                    .HasForeignKey(x => x.ProcessedBy)
                    .OnDelete(DeleteBehavior.SetNull);

                e.HasOne(x => x.Post)
                    .WithMany()
                    .HasForeignKey(x => x.PostId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            ApplySoftDeleteQueryFilters(builder);
        }

        private static void ApplySoftDeleteQueryFilters(ModelBuilder builder)
        {
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                var clrType = entityType.ClrType;
                if (clrType == null || !typeof(ISoftDeleteEntity).IsAssignableFrom(clrType) || clrType.IsAbstract)
                    continue;

                var method = typeof(InteractHubDbContext).GetMethod(
                    nameof(SetSoftDeleteQueryFilter),
                    BindingFlags.NonPublic | BindingFlags.Static);
                var generic = method!.MakeGenericMethod(clrType);
                generic.Invoke(null, new object[] { builder });
            }
        }

        private static void SetSoftDeleteQueryFilter<TEntity>(ModelBuilder builder)
            where TEntity : class, ISoftDeleteEntity
        {
            builder.Entity<TEntity>().HasQueryFilter(e => !e.IsDeleted);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedOn = DateTimeOffset.UtcNow;
                        break;
                    case EntityState.Modified:
                        entry.Entity.LastModifiedOn = DateTimeOffset.UtcNow;
                        break;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
