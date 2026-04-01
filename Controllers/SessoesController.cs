using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace CinemaApi;
[ApiController]
[Route("api/[controller]")]
public class SessoesController : ControllerBase{
    private readonly AppDbContext _context;

    public SessoesController(AppDbContext context){
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Sessao>>> GetAllAsync(){
        var sessoes = await _context.Sessoes.AsNoTracking().ToListAsync();
        return Ok(sessoes);
    }

    [HttpGet("{id:int}", Name = "GetSessaoByID")]
    public async Task<ActionResult<Sessao>> GetByIdAsync(int id){
        var sessao = await _context.Sessoes.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);

        if (sessao is null){
            return NotFound();
        }

        return Ok(sessao);
    }

    [HttpPost]
    public async Task<ActionResult<Sessao>> CreateAsync(Sessao sessao)
    {
        _context.Sessoes.Add(sessao);
        await _context.SaveChangesAsync();

        return CreatedAtRoute("GetSessaoByID", new { id = sessao.Id }, sessao);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, Sessao sessao)
    {
        if (id != sessao.Id) return BadRequest();

        var existe = await _context.Sessoes.FindAsync(id);
        if (existe is null) return NotFound();

        existe.FilmeId = sessao.FilmeId;
        existe.SalaId = sessao.SalaId;
        existe.DataHora = sessao.DataHora;
        existe.Preco = sessao.Preco;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteAsync(int id)
    {
        var Sessao = await _context.Sessoes.FindAsync(id);
        if (Sessao is null) return NotFound();

        _context.Sessoes.Remove(Sessao);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
