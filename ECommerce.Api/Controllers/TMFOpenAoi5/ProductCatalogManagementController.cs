// Controllers/ProductCatalogManagementController.cs
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Api.Models.TMFOpenApi5;
using MediatR;
using ECommerce.Service.Features.Commands;
using ECommerce.Service.Features.Queries;
using ECommerce.Api.Extensions;

[ApiController]
[Route("api/v5/productCatalogManagement")]
[Produces("application/json")]
public class ProductSpecificationController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public ProductSpecificationController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProductSpecificationModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateProductSpecification(
        [FromBody] ProductSpecificationCreateModel model,
        CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        // 1. Model → Command
        var command = _mapper.Map<CreateProductSpecificationCommand>(model);

        // 2. MediatR ile gönder
        var result = await _mediator.Send(command, ct);

        // 3. Command sonucu → Response Model
        var responseModel = _mapper.Map<ProductSpecificationModel>(result);
        responseModel.Href = Url.BuildHref(responseModel.Id, nameof(GetProductSpecification));

        // 5. 201 Created + Location header
        return CreatedAtRoute(
            routeName: "GetProductSpecification",
            routeValues: new { id = responseModel.Id },
            value: responseModel);
    }

    // GET için route name tanımlı olmalı
    [HttpGet("{id}", Name = "GetProductSpecification")]
    public async Task<IActionResult> GetProductSpecification(long id, CancellationToken ct = default)
    {
        var result = await _mediator.Send(new GetProductSpecificationQuery { Id = id }, ct);
        var model = _mapper.Map<ProductSpecificationModel>(result);        
        model.Href = Url.BuildHref(model.Id, nameof(GetProductSpecification));
        return Ok(model);
    }
}