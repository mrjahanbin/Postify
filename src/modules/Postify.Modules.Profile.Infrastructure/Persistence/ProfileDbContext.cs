using Microsoft.EntityFrameworkCore;
using Postify.Shared.Infrastructure.Persistance;

namespace Postify.Modules.Profile.Infrastructure.Persistence
{
    public class ProfileDbContext : ModuleDbContext
    {
        public ProfileDbContext(DbContextOptions<ModuleDbContext> options) : base(options)
        {
        }

        protected override string Schema => "Profile";
    }
}
