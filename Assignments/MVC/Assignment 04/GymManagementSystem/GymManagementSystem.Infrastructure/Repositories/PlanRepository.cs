using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.Infrastructure.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _context;
        public PlanRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync()
        {
            return await _context.Plans.ToListAsync();
        }

        public async Task<Plan?> GetByIdAsync(int id)
        {
            return await _context.Plans.FindAsync(id);
        }

        public async Task<bool> HasActiveMembershipsAsync(int planId)
        {
            return await _context.Memberships.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now);
        }

        public async Task UpdateAsync(Plan plan)
        {
            _context.Plans.Update(plan);

            await _context.SaveChangesAsync();
        }
    }
}
