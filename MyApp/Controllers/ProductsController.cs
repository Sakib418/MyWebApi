using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Domain.Entities;
using MyApp.Domain.Interfaces;

namespace MyApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _repo;
        public ProductsController(IProductRepository repo) => _repo = repo;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var p = await _repo.GetByIdAsync(id);
            return p == null ? NotFound() : Ok(p);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDto dto)
        {
            var p = new Product { Id = Guid.NewGuid(), Name = dto.Name, Description = dto.Description, Price = dto.Price };
            await _repo.AddAsync(p);
            return CreatedAtAction(nameof(Get), new { id = p.Id }, p);
        }

        [Authorize]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateProductDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            existing.Name = dto.Name;
            existing.Description = dto.Description;
            existing.Price = dto.Price;
            await _repo.UpdateAsync(existing);
            return NoContent();
        }

        [Authorize]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _repo.DeleteAsync(id);
            return NoContent();
        }
    }

    public record CreateProductDto(string Name, string? Description, decimal Price);
    public record UpdateProductDto(string Name, string? Description, decimal Price);
}
