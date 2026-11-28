
using Ecommerce.Core.Common.Behaviors;
using ECommerce.Service.Features.Shared;
using MediatR;

public record CreateCredentialCommand(
    long OrganizationId,
    string Type,
    string Id,
    string Login,
    string Password,
    string State = "Active",
    string TrustLevel = "Low",
    List<ContactMediumModel>? ContactMedium = null   // nullable, çünkü bazen olmayabilir
) : IRequest<int>, ITransactionalRequest;   // dönecek: yeni user Id