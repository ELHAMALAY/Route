using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Application.ViewModels.Members;
using GymManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.Application.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        public PlanService(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public async Task<bool> ActivateAsync(int id)
        {
            var plan = await _planRepository.GetByIdAsync(id);

            if(plan == null)
            {
                return false;
            }

            plan.IsActive = true;

            await _planRepository.UpdateAsync(plan);

            return true;

        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var plan = await _planRepository.GetByIdAsync(id);

            if(plan == null)
            {
                return false;
            }

            var hasActiveMemberships = await _planRepository.HasActiveMembershipsAsync(id);

            if(hasActiveMemberships)
            {
                return false;
            }

            plan.IsActive = false;

            await _planRepository.UpdateAsync(plan);

            return true;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync()
        {
            return await _planRepository.GetAllPlansAsync();
        }

        public async Task<Plan?> GetByIdAsync(int id)
        {
            return await _planRepository.GetByIdAsync(id);
        }

        public async Task<bool> UpdateAsync(EditPlanViewModel model)
        {
            var plan = await _planRepository.GetByIdAsync(model.Id);

            if(plan == null)
            {
                return false;
            }

            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.Description = model.Description;

            await _planRepository.UpdateAsync(plan);

            return true;
        }
    }
}
