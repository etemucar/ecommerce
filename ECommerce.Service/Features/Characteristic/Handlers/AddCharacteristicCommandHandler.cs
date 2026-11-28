using AutoMapper;
using ECommerce.Core.Data;
using ECommerce.Core.Model;
using ECommerce.Core.Repository;
using ECommerce.Service.Features.Commands;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ECommerce.Service.Features.Handlers; 

public class AddCharacteristicCommandHandler : IRequestHandler<AddCharacteristicCommand, Unit>
{
    private readonly IRepository<CharSpec> _charSpecRepository;
    private readonly IRepository<CharSpecValue> _charSpecValueRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;
    private readonly ILogger<AddCharacteristicCommandHandler> _logger;

    public AddCharacteristicCommandHandler(
        IRepository<CharSpec> charSpecRepository,
        IRepository<CharSpecValue> charSpecValueRepository,
        IUnitOfWork unitOfWork,
        IMediator mediator,
        IMapper mapper,
        ILogger<AddCharacteristicCommandHandler> logger)
    {
        _charSpecRepository = charSpecRepository;
        _charSpecValueRepository = charSpecValueRepository;
        _unitOfWork = unitOfWork;
        _mediator = mediator;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Unit> Handle(AddCharacteristicCommand request, CancellationToken ct)
    {

        var existingCharSpec = await _charSpecRepository.FindOneAsync(
            c => c.Name == request.Name && 
                c.OrganizationId == request.OrganizationId, 
            asNoTracking: true, ct: ct);

        long charSpecId;
        if (existingCharSpec != null)
        {
            _logger.LogInformation("Characteristic reuse edildi: {Name} (Id: {Id})", request.Name, existingCharSpec.Id);
            
            charSpecId = existingCharSpec.Id;
        }
        else
        {
            var charSpec = _mapper.Map<CharSpec>(request);
            await _charSpecRepository.AddAsync(charSpec, ct : ct);
            charSpecId = charSpec.Id; 
            _logger.LogInformation("Yeni characteristic oluşturuldu: {Name}", request.Name);
        }

        if (request.CharacteristicValueSpecification?.Any() == true)
        {
            foreach (var valueModel in request.CharacteristicValueSpecification)
            {
                var addValueCommand = _mapper.Map<AddCharacteristicValueCommand>(valueModel)
                    with { CharSpecId = charSpecId };
                await _mediator.Send(addValueCommand, ct);
            }
        }

        return Unit.Value;
    }
}
