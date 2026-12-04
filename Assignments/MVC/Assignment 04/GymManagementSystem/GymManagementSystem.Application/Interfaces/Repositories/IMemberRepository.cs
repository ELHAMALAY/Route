using GymManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.Application.Interfaces.Repositories
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync();

        Task<Member?> GetByIdAsync(int id);

        Task AddAsync(Member member);

        Task<bool> EmailExistsAsync(string email);
        Task<bool> EmailExistsAsync(string email, int excludedMemberId);

        Task<bool> PhoneExistsAsync(string phone);
        Task<bool> PhoneExistsAsync(string phone, int excludedMemberId);

        Task UpdateAsync(Member member);

        Task DeleteAsync(Member member);
    }
}
