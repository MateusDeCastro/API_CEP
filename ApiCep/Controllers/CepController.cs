using ApiCep.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiCep.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CepController : ControllerBase
    {
        private readonly CepServices _cepServices;
        public CepController(CepServices cepServices)
        {
             _cepServices = cepServices;
        }
        [HttpGet("{cep}")]
        public async Task<IActionResult> GetCep(string cep)
        {
            var result = await _cepServices.SearchCep(cep);
            if (result == null)
                return NotFound("CEP não encontrado");

            return Ok(result);
        }
    }
}
