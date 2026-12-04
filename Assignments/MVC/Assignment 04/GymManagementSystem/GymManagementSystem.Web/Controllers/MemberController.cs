using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Application.ViewModels.Members;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagementSystem.Web.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public async Task<IActionResult> Index()
        {
            var members = await _memberService.GetAllAsync();

            return View(members);
        }

        public async Task<IActionResult> Details(int id)
        {
            var member = await _memberService.GetByIdAsync(id);

            if(member == null)
            {
                return NotFound();
            }

            return View(member);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model)
        {
            if(!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _memberService.CreateAsync(model);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Email or Phone is already registered.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var member = await _memberService.GetForUpdateAsync(id);

            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateMemberViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _memberService.UpdateAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Email or Phone is already registered."
                );

                return View(model);
            }

            TempData["SuccessMessage"] = "Member updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var member = await _memberService.GetByIdAsync(id);

            if(member == null)
            {
                return NotFound();
            }

            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _memberService.DeleteAsync(id);

            if (!result)
            {
                TempData["ErrorMessage"] = "Member cannot be deleted because it does not exist or has membership history.";

                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Member deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
