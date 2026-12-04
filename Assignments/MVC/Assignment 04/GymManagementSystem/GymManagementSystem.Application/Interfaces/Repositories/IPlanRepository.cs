using GymManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.Application.Interfaces.Repositories
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync();

        Task<Plan?> GetByIdAsync(int id);
        Task UpdateAsync(Plan plan);

        Task<bool> HasActiveMembershipsAsync(int planId);
    }
}
