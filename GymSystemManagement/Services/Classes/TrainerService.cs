using AutoMapper;
using GymSystemManagement.ViewModels.Trainers;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Interfaces;
using GymSystemManagement.Services.Interfaces;

namespace GymSystemManagement.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;
        private readonly ISessionRepository _sessionRepository;
        public TrainerService(ITrainerRepository trainerRpository , IMapper mapper , ISessionRepository sessionRepository)
        {
            _trainerRepository = trainerRpository;
            _mapper = mapper;
            _sessionRepository = sessionRepository;
        }

        
        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllTrainersAsync(ct);
            var trainerViewModel = _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
            return trainerViewModel;
        }

        public async Task<TrainerViewModel?> GetTrainerDetails(int Id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetTrainerById(Id, ct);
            if(trainer is null) return null;
            var trainerViewModel =  _mapper.Map<TrainerViewModel>(trainer);
            return trainerViewModel;
        }

        public async Task<bool> AddAsync(CreateTrainerViewModel trainerViewModel, CancellationToken ct = default)
        {
            if(await _trainerRepository.AnyAsync(d => d.Email == trainerViewModel.Email, ct))
            {
                return false;
            }
            if(await _trainerRepository.AnyAsync(d => d.Phone == trainerViewModel.Phone, ct))
            {
                return false;
            }
            var trainer = _mapper.Map<Trainer>(trainerViewModel);
            return await _trainerRepository.AddAsync(trainer, ct) > 0;
            
        }
        
        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdate(int Id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetFirstOrDefault(d => d.Id == Id, ct);
            if (trainer is null) return null;
            var trainerViewModel = _mapper.Map<TrainerToUpdateViewModel>(trainer);
            return trainerViewModel;
        }

        public async Task<bool> UpdateAsync(int Id, TrainerToUpdateViewModel trainerViewModel, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetFirstOrDefault(d => d.Id == Id, ct);
            if (trainer == null) return false;
            if(await _trainerRepository.AnyAsync(d => d.Email == trainerViewModel.Email && d.Id != Id, ct))
            {
                return false;
            }
            if(await _trainerRepository.AnyAsync(d => d.Phone == trainerViewModel.Phone && d.Id != Id, ct))
            {
                return false;
            }

            _mapper.Map(trainerViewModel, trainer);
            var result = await _trainerRepository.UpdateAsync(ct);
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int Id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetFirstOrDefault(d => d.Id == Id, ct);
            if (trainer is null) return false;
            if( await _sessionRepository.AnyAsync(d => d.TrainerId == Id, ct)) return false;
            var result = await _trainerRepository.DeleteAsyc(trainer, ct);
            return result > 0;
        }
    }
}
