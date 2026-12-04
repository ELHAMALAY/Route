using GymManagementSystem.Application.ViewModels.Members;
using GymManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.Application.Interfaces.Services
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel?>> GetAllAsync();

        Task<MemberDetailsViewModel?> GetByIdAsync(int id);

        Task<bool> CreateAsync(CreateMemberViewModel model);

        Task<bool> UpdateAsync(UpdateMemberViewModel model);

        Task<UpdateMemberViewModel?> GetForUpdateAsync(int id);

        Task<bool> DeleteAsync(int id);
    }
}
