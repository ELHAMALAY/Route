using GymManagementSystem.Application.ViewModels.Members;
using GymManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.Application.Interfaces.Services
{
    public interface IPlanService
    {
        Task<IEnumerable<Plan>> GetAllAsync();

        Task<Plan?> GetByIdAsync(int id);

        Task<bool> UpdateAsync(EditPlanViewModel model);

        Task<bool> ActivateAsync(int id);

        Task<bool> DeactivateAsync(int id);
    }
}
