using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using ECommerce.Core.Model;
using ECommerce.Core.Repository;
using ECommerce.Core.Data;
using ECommerce.Service.Features.Commands;

namespace ECommerce.Service.Features.Handlers
{
    public class AddCharacteristicValueCommandHandler : IRequestHandler<AddCharacteristicValueCommand, Unit>
    {
        private readonly IRepository<CharSpecValue> _charSpecValueRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<AddCharacteristicValueCommandHandler> _logger;

        public AddCharacteristicValueCommandHandler(
            IRepository<CharSpecValue> charSpecValueRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<AddCharacteristicValueCommandHandler> logger)
        {
            _charSpecValueRepository = charSpecValueRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Unit> Handle(AddCharacteristicValueCommand request, CancellationToken ct)
        {
            var existingValue = await _charSpecValueRepository.FindOneAsync(
                v => v.CharSpecId == request.CharSpecId &&
                    v.Value == request.Value,
                asNoTracking: true,
                ct: ct);

            if (existingValue != null)
            {
                _logger.LogInformation(
                    "CharSpecValue reuse edildi: {Value} (CharSpecId: {CharSpecId})",
                    request.Value, request.CharSpecId);

                return Unit.Value;
            }

            var charSpecValue = _mapper.Map<CharSpecValue>(request);
            await _charSpecValueRepository.AddAsync(charSpecValue, ct: ct);

            _logger.LogInformation(
                "Yeni CharSpecValue eklendi: {Value} (CharSpecId: {CharSpecId})",
                request.Value, request.CharSpecId);

            return Unit.Value;

        }
    }    
}

