using Authorization.Domain.AggregateModels;
using Authorization.Domain.Interfaces;

namespace Authorization.Infrastructure
{
	public class UserRepository(AppDbContext _context) : IUserRepository
	{
		public IUnitOfWork UnitOfWork => _context;

		public Task AddAsync(User user)
		{
			_context.Users.Add(user);
			return Task.CompletedTask;
		}

		public async Task DeleteAsync(string userId)
		{
			var user = await GetByIdAsync(userId);

			if (user != null)
			{
				_context.Users.Remove(user);
			}
		}

		public async Task<User> GetByIdAsync(string userId)
		{
			return await _context.Users.FindAsync(userId);
		}

		public Task UpdateAsync(User user)
		{
			_context.Users.Update(user);
			return Task.CompletedTask;
		}
	}
}
