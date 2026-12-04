using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Application.Mapping;
using GymManagementSystem.Application.Services;
using GymManagementSystem.Infrastructure.Persistence.Context;
using GymManagementSystem.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GymManagementSystem.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<GymDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IPlanRepository, PlanRepository>();
            services.AddScoped<IPlanService, PlanService>();

            services.AddScoped<IMemberRepository, MemberRepository>();
            services.AddScoped<IMemberService, MemberService>();

            services.AddAutoMapper(cfg => { }, typeof(MemberProfile));

            return services;
        }
    }
}