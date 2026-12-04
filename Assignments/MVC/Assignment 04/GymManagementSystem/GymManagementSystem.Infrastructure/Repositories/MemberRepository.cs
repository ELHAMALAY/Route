using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Domain.Entities;
using GymManagementSystem.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Infrastructure.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _context;
        public MemberRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Member member)
        {
            await _context.Members.AddAsync(member);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Member member)
        {
            _context.Members.Remove(member);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Members.AnyAsync(m => m.Email == email);
        }

        public async Task<bool> EmailExistsAsync(string email, int excludedMemberId)
        {
            return await _context.Members.AnyAsync(m => m.Email == email && m.Id != excludedMemberId);
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync() => await _context.Members.ToListAsync();

        public async Task<Member?> GetByIdAsync(int id)
        {
            return await _context.Members
                  .Include(m => m.Memberships)
                  .ThenInclude(m => m.Plan)
                  .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<bool> PhoneExistsAsync(string phone)
        {
            return await _context.Members.AnyAsync(m => m.Phone == phone);
        }

        public async Task<bool> PhoneExistsAsync(string phone, int excludedMemberId)
        {
            return await _context.Members.AnyAsync(m => m.Phone == phone && m.Id != excludedMemberId);
        }

        public async Task UpdateAsync(Member member)
        {
            _context.Members.Update(member);
            await _context.SaveChangesAsync();
        }
    }
}
