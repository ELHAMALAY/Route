using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Application.Interfaces.Services;
using GymManagementSystem.Application.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Web.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;
        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _planService.GetAllAsync();

            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var plan = await _planService.GetByIdAsync(id);

            if(plan == null)
            {
                return NotFound();
            }

            var editPlanViewModel = new EditPlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description
            };

            return View(editPlanViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditPlanViewModel editPlanViewModel)
        {
            if(!ModelState.IsValid)
            {
                return View(editPlanViewModel);
            }

            var plan = await _planService.GetByIdAsync(editPlanViewModel.Id);

            var result = await _planService.UpdateAsync(editPlanViewModel);
            
            if(!result)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate (int id)
        {
            var result = await _planService.ActivateAsync(id);

            if (!result)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Plan activated successfully";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _planService.DeactivateAsync(id);
            if (!result)
            {
                TempData["ErrorMessage"] = "Cannot deactivate plan with active memberships or plan not found.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Plan deactivated successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
