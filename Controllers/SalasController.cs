using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace CinemaApi;
[ApiController]
[Route("api/[controller]")]
public class SalasController : ControllerBase{
    private readonly AppDbContext _context;

    public SalasController(AppDbContext context){
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Sala>>> GetAllAsync(){
        var salas = await _context.Salas.AsNoTracking().ToListAsync();
        return Ok(salas);
    }

    [HttpGet("{id:int}", Name = "GetSalaByID")]
    public async Task<ActionResult<Sala>> GetByIdAsync(int id){
        var sala = await _context.Salas.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);

        if (sala is null){
            return NotFound();
        }

        return Ok(sala);
    }

    [HttpPost]
    public async Task<ActionResult<Sala>> CreateAsync(Sala sala)
    {
        _context.Salas.Add(sala);
        await _context.SaveChangesAsync();

        return CreatedAtRoute("GetSalaByID", new { id = sala.Id }, sala);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, Sala sala)
    {
        if (id != sala.Id) return BadRequest();

        var existe = await _context.Salas.FindAsync(id);
        if (existe is null) return NotFound();

        existe.Nome = sala.Nome;
        existe.Capacidade = sala.Capacidade;
        existe.Tipo = sala.Tipo;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteAsync(int id)
    {
        var Sala = await _context.Salas.FindAsync(id);
        if (Sala is null) return NotFound();

        _context.Salas.Remove(Sala);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
