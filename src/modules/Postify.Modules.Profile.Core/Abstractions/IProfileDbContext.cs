namespace Postify.Modules.Profile.Core.Abstractions
{
    public interface IProfileDbContext
    {

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
