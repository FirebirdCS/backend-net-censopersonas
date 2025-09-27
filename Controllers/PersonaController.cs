using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi.Entities;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("Censo/[controller]")]
    public class PersonaController : ControllerBase
    {
        private readonly CensoDbContext DbContext;
        public PersonaController(CensoDbContext _DbContext)
        {
            this.DbContext = _DbContext;
        }
        [HttpGet]
        public ActionResult<List<Persona>> Get()
        {
            var lista = DbContext.Persona.ToList();
            if (lista == null || lista.Count == 0)
            {
                return new NoContentResult();
            }
            return Ok(lista);
        }

        [HttpGet("{id}", Name = "GetPersona")]
        public async Task<ActionResult<Persona>> GetPersona(int id)
        {
            var persona = await DbContext.Persona.FirstOrDefaultAsync(p => p.PersonaId == id);
            if (persona == null)
            {
                return new NoContentResult();
            }
            return Ok(persona);
        }


        [HttpPost]
        public async Task<ActionResult<Persona>> Post([FromBody] Persona value)
        {
            DbContext.Persona.Add(value);
            await DbContext.SaveChangesAsync();
            return new CreatedAtRouteResult("GetPersona", new { id = value.PersonaId }, value);
        }

       
    }
}