// ECommerce.Service/Features/ProductSpecification/Commands/AddCharacteristicToProductSpecCommand.cs
using Ecommerce.Core.Common.Behaviors;
using ECommerce.Service.Features.Shared;
using MediatR;

namespace ECommerce.Service.Features.Commands;

public record AddCharacteristicValueCommand(
    long CharSpecId,
    bool IsDefault,
    string Value,
    string ValueType,
    string? UnitOfMeasure = null,
    string? ValueFrom = null,
    string? ValueTo = null,
    TimePeriodModel? ValidFor = null
) : IRequest<Unit>, ITransactionalRequest;