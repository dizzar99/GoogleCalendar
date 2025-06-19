using Authorization.Application.Services;
using Authorization.Domain.Abstractions;
using Authorization.Domain.AggregateModels;
using Authorization.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Authorization.Infrastructure
{
	public class AppDbContext : DbContext, IUnitOfWork
	{
		private readonly IDomainEventPublisher _domainEventPublisher;
		public DbSet<User> Users { get; set; }

		public AppDbContext(DbContextOptions options, IDomainEventPublisher domainEventPublisher) : base(options)
		{
			_domainEventPublisher = domainEventPublisher;
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<User>(entity =>
			{
				entity.HasKey(u => u.Id);
				entity.Property(u => u.Id).IsRequired();
				entity.Property(u => u.GoogleAccountLinked).IsRequired();

				entity.OwnsOne(u => u.Tokens, tokens =>
				{
					tokens.Property(t => t.AccessToken).IsRequired();
					tokens.Property(t => t.RefreshToken).IsRequired();
					tokens.Property(t => t.ExpiresAt).IsRequired();
				});
			});

			base.OnModelCreating(modelBuilder);
		}

		public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			await PublishDomainEvents();

			return await base.SaveChangesAsync(cancellationToken);
		}

		private async Task PublishDomainEvents()
		{
			var entitiesWithEvents = ChangeTracker
				.Entries<Entity>()
				.Where(e => e.Entity.DomainEvents != null && e.Entity.DomainEvents.Any())
				.Select(e => e.Entity)
				.ToList();

			foreach (var entity in entitiesWithEvents)
			{
				foreach (var domainEvent in entity.DomainEvents)
				{
					await _domainEventPublisher.Publish(domainEvent);
				}

				entity.ClearDomainEvents();
			}
		}

		public Task SaveEntitiesAsync()
		{
			return SaveChangesAsync();
		}
	}
}
