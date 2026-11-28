// ECommerce.Service/Features/ProductSpecification/Commands/AddCharacteristicToProductSpecCommand.cs
using Ecommerce.Core.Common.Behaviors;
using ECommerce.Service.Features.Shared;
using MediatR;

namespace ECommerce.Service.Features.Commands;

public record AddCharacteristicCommand(
    long OrganizationId,
    string CharSpecCd,
    string CharSpecCategoryCd,
    string CharSpecDataTypeCd,
    string CharSpecTypeCd,
    string Name,
    string? Description,
    int Configurable,
    int MinCardinality,
    int MaxCardinality,
    int IsUnique,
    List<CharacteristicRelationshipModel> CharSpecRelationship,
    List<CharacteristicValueModel> CharacteristicValueSpecification
) : IRequest<Unit>, ITransactionalRequest;