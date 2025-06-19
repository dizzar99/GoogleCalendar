namespace Authorization.Domain.Interfaces
{
	public interface IUnitOfWork
	{
		Task SaveEntitiesAsync();
	}
}
