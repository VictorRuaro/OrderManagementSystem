
using Catalog.Application.DTOs;
using Catalog.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(
    ProductService productService)
    : ControllerBase
{
        [HttpGet]
        public async Task<ActionResult<PagedResult<ProductResponse>>>
            GetAll(
                [FromQuery] int page = 1,
                [FromQuery] int pageSize = 20,
                [FromQuery] Guid? categoryId = null,
                [FromQuery] string? search = null,
                [FromQuery] decimal? minPrice = null,
                [FromQuery] decimal? maxPrice = null,
                CancellationToken cancellationToken = default)
    {
        var result = await productService.GetPagedAsync(
            page,
            pageSize,
            categoryId,
            search,
            minPrice,
            maxPrice,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var product = await productService.GetByIdAsync(
            id,
            cancellationToken);

        return Ok(product);
    }

    [HttpGet("price-range")]
    public async Task<ActionResult<PagedResult<ProductResponse>>> GetByPriceRange(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        CancellationToken cancellationToken = default)
    {
        var product = await productService.GetByPriceRangeAsync(
            page,
            pageSize,
            minPrice,
            maxPrice,
            cancellationToken);

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(
        CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = await productService.CreateAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            product);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> Update(
        Guid id,
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = await productService.UpdateAsync(
            id,
            request,
            cancellationToken);

        return Ok(product);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        await productService.DeleteAsync(
            id,
            cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id:guid}/activate")]
    public async Task<IActionResult> Activate(
        Guid id,
        CancellationToken cancellationToken)
    {
        await productService.ActivateAsync(
            id,
            cancellationToken);

        return NoContent();
    }
}
