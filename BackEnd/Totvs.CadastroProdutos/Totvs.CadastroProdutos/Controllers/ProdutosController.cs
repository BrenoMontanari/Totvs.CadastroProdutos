using Microsoft.AspNetCore.Mvc;
using Totvs.CadastroProdutos.Application.Dtos;
using Totvs.CadastroProdutos.Application.Interfaces;

namespace Totvs.CadastroProdutos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoAppService _produtoAppService;

        public ProdutosController(IProdutoAppService produtoAppService)
        {
            _produtoAppService = produtoAppService;
        }

        // GET: api/produtos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProdutoResponse>>> Get()
        {
            var produtos = await _produtoAppService.GetAllAsync();
            return Ok(produtos);
        }

        // GET: api/produtos/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProdutoResponse>> GetById(int id)
        {
            var produto = await _produtoAppService.GetByIdAsync(id);

            if (produto is null)
                return NotFound();

            return Ok(produto);
        }

        // POST: api/produtos
        [HttpPost]
        public async Task<ActionResult<ProdutoResponse>> Post([FromBody] ProdutoRequest request)
        {
            var created = await _produtoAppService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created
            );
        }

        // PUT: api/produtos/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] ProdutoRequest request)
        {
            var sucesso = await _produtoAppService.UpdateAsync(id, request);

            if (!sucesso)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/produtos/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var sucesso = await _produtoAppService.DeleteAsync(id);

            if (!sucesso)
                return NotFound();

            return NoContent();
        }
    }
}
