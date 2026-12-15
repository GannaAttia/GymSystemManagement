using AutoMapper;
using GymSystemManagement.Entities;
using GymSystemManagement.Repositories.Interfaces;
using GymSystemManagement.Services.Interfaces;
using GymSystemManagement.ViewModels.Session;

namespace GymSystemManagement.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;
        public SessionService(ISessionRepository sessionRepository , ITrainerRepository trainerRepository , IMapper mapper)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }
        public async Task<bool> CreateAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetTrainerById(model.TrainerId);
            if (trainer is null) return false;
            var session = _mapper.Map<Session>(model);
            return await _sessionRepository.AddAsync(session) > 0;
        }

        public async Task<bool> DeleteAsync(int Id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdWithTrainerAsync(Id, ct);
            if (session is null || session.StartDate <= DateTime.Now) return false;

            return await _sessionRepository.DeleteAsync(session, ct) > 0;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetllWithTrainerAsync(ct);
            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetByIdAsync(int Id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdWithTrainerAsync(Id , ct);
            return session is null ? null : _mapper.Map<SessionViewModel>(session); 
        }

        public async Task<UpdateSessionViewModel?> GetForEditAsync(int Id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdWithTrainerAsync(Id, ct);
            if (session is null || session.StartDate <= DateTime.Now) return null; 
            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainerDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllTrainersAsync(ct);
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }

        public async Task<bool> UpdateAsync(int Id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdWithTrainerAsync(Id, ct);
            if (session is null || session.StartDate <= DateTime.Now) return false;
            var trainer = await _trainerRepository.GetTrainerById(model.TrainerId);
            if (trainer is null) return false;
            _mapper.Map(model, session);
            return await _sessionRepository.UpdateAsync(ct) > 0;

        }
        
    }
}
