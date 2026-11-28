using AutoMapper;
using ECommerce.Core.Exceptions;
using ECommerce.Core.Model;
using ECommerce.Core.Repository;
using ECommerce.Service.Features.Common.Queries;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

public sealed class CreateCredentialCommandHandler
    : IRequestHandler<CreateCredentialCommand, int>
{
    private readonly IRepository<ApplicationUser> _userRepository;
    private readonly IMapper _mapper;
    private readonly IMediator _mediator;
    private readonly IPasswordHasher<ApplicationUser> _passwordHasher;
    private readonly ILogger<CreateCredentialCommandHandler> _logger;

    public CreateCredentialCommandHandler(
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IMediator mediator,
        IPasswordHasher<ApplicationUser> passwordHasher,
        ILogger<CreateCredentialCommandHandler> logger)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _mediator = mediator;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<int> Handle(CreateCredentialCommand request, CancellationToken ct)
    {
        // Aynı login varsa hata ver (opsiyonel ama önerilir)
        var exists = await _mediator.Send(new EntityExistsQuery<ApplicationUser>(u => u.OrganizationId == request.OrganizationId && u.EMail == request.Login && u.PartyRole.PartyRoleTypeId == 4), ct);
        if (exists)
            throw new ConflictException($"Login '{request.Login}' zaten kullanılıyor.");

        var user = _mapper.Map<ApplicationUser>(request);

        // Password hash’leme (Identity’nin hasher’ı)
        user.Password = _passwordHasher.HashPassword(user, request.Password);

        await _userRepository.AddAsync(user, ct);

        _logger.LogInformation("ApplicationUser oluşturuldu → Id: {Id}, Login: {Login}", user.Id, request.Login);

        return user.Id;
    }
}