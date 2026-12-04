using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Application.ViewModels.Members;
using GymManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;

namespace GymManagementSystem.Application.Services
{
    public class MemberService : IMemberService
    {
        public readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateAsync(CreateMemberViewModel model)
        {
            if(await _memberRepository.EmailExistsAsync(model.Email))
            {
                return false;
            }

            if(await _memberRepository.PhoneExistsAsync(model.Phone))
            {
                return false;
            }

            var member = _mapper.Map<Member>(model);

            member.JoinDate = DateTime.Now;

            await _memberRepository.AddAsync(member);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var member = await _memberRepository.GetByIdAsync(id);

            if(member == null)
            {
                return false;
            }

            if (member.Memberships.Any())
            {
                return false;
            }

            await _memberRepository.DeleteAsync(member);

            return true;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllAsync()
        {
            var members = await _memberRepository.GetAllMembersAsync();

            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetByIdAsync(int id)
        {
            var member = await _memberRepository.GetByIdAsync(id);

            if (member == null)
            {
                return null;
            }

            var membership = member.Memberships
                .OrderByDescending(m => m.StartDate)
                .FirstOrDefault();

            var memberDetailsViewModel = new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),

                DateOfBirth = member.DateOfBirth.ToString("dd/MM/yyyy"),

                Address = $"{member.Address.BuildingNumber}, {member.Address.Street}, {member.Address.City}",

                PlanName = membership?.Plan?.Name,

                MembershipStatus = membership == null
                    ? null
                    : membership.StartDate > DateTime.Now
                        ? "Upcoming"
                        : membership.EndDate > DateTime.Now
                            ? "Active"
                            : "Expired",

                MembershipStartDate = membership?.StartDate.ToString("dd/MM/yyyy"),

                MembershipEndDate = membership?.EndDate.ToString("dd/MM/yyyy")
            };

            return memberDetailsViewModel;
        }

        public async Task<UpdateMemberViewModel?> GetForUpdateAsync(int id)
        {
            var member = await _memberRepository.GetByIdAsync(id);

            if(member == null)
            {
                return null;
            }

            return _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateAsync(UpdateMemberViewModel model)
        {
            var member = await _memberRepository.GetByIdAsync(model.Id);

            if (member == null)
            {
                return false;
            }

            if(await _memberRepository.EmailExistsAsync(model.Email, model.Id))
            {
                return false;
            }

            if(await _memberRepository.PhoneExistsAsync(model.Phone, model.Id))
            {
                return false;
            }

            model.Name = member.Name;
            model.DateOfBirth = DateOnly.FromDateTime(member.DateOfBirth);
            model.Gender = member.Gender;

            _mapper.Map(model, member);

            await _memberRepository.UpdateAsync(member);

            return true;
        }
    }
}
