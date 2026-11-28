// Application/DigitalIdentities/Commands/CreateDigitalIdentity/CreateDigitalIdentityCommand.cs
using MediatR;
using ECommerce.Service.Features.Shared;
using Ecommerce.Core.Common.Behaviors;

namespace ECommerce.Service.Features.Commands;

public record CreateDigitalIdentityCommand(
    string? Nickname,
    List<AttachmentModel> Attachments,
    List<ContactMediumModel> ContactMedium,
    List<CredentialModel> Credential,
    RelatedPartyModel IndividualIdentified,
    List<RelatedPartyModel> PartyRoleIdentified,
    List<RelatedPartyModel> RelatedParty,
    TimePeriodModel? ValidFor
) : IRequest<DigitalIdentityResponse>, ITransactionalRequest;