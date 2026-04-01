using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace CinemaApi;
[ApiController]
[Route("api/[controller]")]
public class FilmesController : ControllerBase{
    private readonly AppDbContext _context;

    public FilmesController(AppDbContext context){
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Filme>>> GetAllAsync(){
        var filmes = await _context.Filmes.AsNoTracking().ToListAsync();
        return Ok(filmes);
    }

    [HttpGet("{id:int}", Name = "GetFilmeByID")]
    public async Task<ActionResult<Filme>> GetByIdAsync(int id){
        var filme = await _context.Filmes.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id);

        if (filme is null){
            return NotFound();
        }

        return Ok(filme);
    }

    [HttpPost]
    public async Task<ActionResult<Filme>> CreateAsync(Filme filme)
    {
        _context.Filmes.Add(filme);
        await _context.SaveChangesAsync();

        return CreatedAtRoute("GetFilmeByID", new { id = filme.Id }, filme);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, Filme filme)
    {
        if (id != filme.Id) return BadRequest();

        var existe = await _context.Filmes.FindAsync(id);
        if (existe is null) return NotFound();

        existe.Titulo = filme.Titulo;
        existe.Genero = filme.Genero;
        existe.DuracaoMinutos = filme.DuracaoMinutos;
        existe.ClassificacaoIndicativa = filme.ClassificacaoIndicativa;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteAsync(int id)
    {
        var Filme = await _context.Filmes.FindAsync(id);
        if (Filme is null) return NotFound();

        _context.Filmes.Remove(Filme);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
