using GymSystemManagement.Repositories.Classes;
using GymSystemManagement.Repositories.Interfaces;
using GymSystemManagement.Services.Interfaces;
using GymSystemManagement.ViewModels.Plan;

namespace GymSystemManagement.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanService(IPlanRepository planRepository , IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllPlanAsync();
            var PlanViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
            return (PlanViewModels);
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int Id, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(Id, ct);
            if(plan is null || !plan.IsActive)
            {
                return null;
            }
            var HasMemberShip = await _memberShipRepository.AnyAsync(m => m.PlanId == Id && m.EndDate > DateTime.Now, ct);
            if (HasMemberShip)
            {
                return null;
            }
            EditPlanViewModel planVM = new EditPlanViewModel
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays
            };
            return planVM;
        }

        public async Task<bool> UpdatePlanAsync(int Id, EditPlanViewModel PlanVM, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(Id, ct);
            if (plan is null || !plan.IsActive)
            {
                return false;
            }
            var HasMemberShip = await _memberShipRepository.AnyAsync(m => m.PlanId == Id && m.EndDate > DateTime.Now, ct);
            if (HasMemberShip)
            {
                return false;
            }

            plan.Price = PlanVM.Price;
            plan.Description = PlanVM.Description;
            plan.DurationDays = PlanVM.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct);
            return result > 0;
        }

        public async Task<bool> TogglePlanStatusAsync(int Id, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(Id, ct);
            if(plan is null ) return false;
            
            var HasMemberShip = await _memberShipRepository.AnyAsync(m => m.PlanId == Id && m.EndDate > DateTime.Now, ct);
            if (HasMemberShip) return false;
            
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct);
            return result > 0;
        }
    }
}
