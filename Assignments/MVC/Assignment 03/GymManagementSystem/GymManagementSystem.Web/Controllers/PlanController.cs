using GymManagementSystem.Application.Interfaces.Repositories;
using GymManagementSystem.Application.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Web.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        public PlanController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _planRepository.GetAllPlansAsync();
            
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var plan = await _planRepository.GetByIdAsync(id);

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

            var plan = await _planRepository.GetByIdAsync(editPlanViewModel.Id);

            if(plan == null)
            {
                return NotFound();
            }

            plan.Price = editPlanViewModel.Price;
            plan.DurationDays = editPlanViewModel.DurationDays;
            plan.Description = editPlanViewModel.Description;

            await _planRepository.UpdateAsync(plan);
            return RedirectToAction(nameof(Index));
        }
    }
}
