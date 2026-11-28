// ECommerce.Service/Features/DigitalIdentity/Handlers/CreateDigitalIdentityCommandHandler.cs
using MediatR;
using Microsoft.Extensions.Logging;
using ECommerce.Service.Contracts;
using ECommerce.Service.Features.Commands;
using ECommerce.Service.Features.Shared;
using ECommerce.Core.Converter;
using ECommerce.Core.Model;
using ECommerce.Core.Exceptions;

namespace ECommerce.Service.Features.DigitalIdentity.Handlers;

public sealed class CreateDigitalIdentityCommandHandler
    : IRequestHandler<CreateDigitalIdentityCommand, DigitalIdentityResponse>
{
    private readonly IMediator _mediator;
    private readonly IPartyRoleService _partyRoleService;
    private readonly IContactMediumService _contactMediumService;
    private readonly IApplicationUserService _applicationUserService;
    private readonly ILogger<CreateDigitalIdentityCommandHandler> _logger;

    public CreateDigitalIdentityCommandHandler(
        IMediator mediator,
        IPartyRoleService partyRoleService,
        IContactMediumService contactMediumService,
        IApplicationUserService applicationUserService,
        ILogger<CreateDigitalIdentityCommandHandler> logger)
    {
        _mediator = mediator;
        _partyRoleService = partyRoleService;
        _contactMediumService = contactMediumService;
        _applicationUserService = applicationUserService;
        _logger = logger;
    }

    public async Task<DigitalIdentityResponse> Handle(
        CreateDigitalIdentityCommand request,
        CancellationToken ct)
    {
        _logger.LogInformation("DigitalIdentity oluşturuluyor → Nickname: {Nickname}", request.Nickname);

        // 1. IndividualIdentified kontrolü
        var partyId = request.IndividualIdentified?.PartyOrPartyRole?.Id
            ?? throw new ArgumentException("individualIdentified with Party ID is required.");

        var partyRoleId = StringExtension.ToInt32(partyId);

        // 2. PartyRole kontrolü
        var partyRole = await _partyRoleService.FindOneAsync(x => x.Id == partyRoleId, ct: ct)
            ?? throw new NotFoundException("Party:008:Customer not found");

        // 3. Tüm ContactMedium’ları topla (null-safe)
        var allContactMediums = request.ContactMedium?.ToList() ?? new();
        foreach (var cred in request.Credential ?? Enumerable.Empty<CredentialModel>())
        {
            if (cred.ContactMedium != null)
                allContactMediums.AddRange(cred.ContactMedium);
        }

        // 4. ContactMedium upsert (hepsi aynı transaction içinde)
        foreach (var cm in allContactMediums)
        {
            await _contactMediumService.UpsertContactMediumAsync(
                partyId: partyRole.PartyId,
                medium: cm,
                isFromCredential: request.Credential?
                    .Any(c => c.ContactMedium?.Contains(cm) == true) == true);
        }

        // 5. Credential işleme (sadece LoginPasswordCredential destekliyoruz)
        int createdUserId = 0;
        foreach (var cred in request.Credential ?? Enumerable.Empty<CredentialModel>())
        {
            if (cred.Type == "LoginPasswordCredential")
            {
                if (string.IsNullOrWhiteSpace(cred.Login) || string.IsNullOrWhiteSpace(cred.Password))
                    throw new ArgumentException("Login ve password gereklidir.");

                createdUserId = await _mediator.Send(new CreateCredentialCommand(
                    Type: cred.Type,
                    Id: cred.Id ?? string.Empty,
                    Login: cred.Login,
                    Password: cred.Password,
                    State: cred.State,
                    TrustLevel: cred.TrustLevel,
                    ContactMedium: cred.ContactMedium
                ), ct);

            }
        }

        // SAVECHANGES + COMMIT YOK!
        // TransactionalBehavior otomatik yapacak
        // Hata olursa otomatik rollback

        _logger.LogInformation("DigitalIdentity başarıyla oluşturuldu → UserId: {UserId}", createdUserId);

        return new DigitalIdentityResponse
        {
            ApplicationUserId = createdUserId,
            PartyRoleId = partyRoleId,
            Description = "Digital identity successfully created."
        };
    }
}