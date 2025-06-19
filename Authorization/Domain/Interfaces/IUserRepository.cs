using Authorization.Domain.AggregateModels;

namespace Authorization.Domain.Interfaces
{
	public interface IUserRepository : IRepository
	{
		Task<User> GetByIdAsync(string userId);
		Task AddAsync(User user);
		Task UpdateAsync(User user);
		Task DeleteAsync(string userId);
	}
}
