using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using uapabackend.DTOs;
using uapabackend.Entidades;
using uapabackend.Repositorios;

namespace uapabackend.Controllers
{
    [Route("api/lugares")]
    [ApiController]
    [Authorize]
    public class LugaresControllers : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ILugarRepository _lugarRepository;

        public LugaresControllers(IMapper mapper, ILugarRepository lugarRepository)
        {
            _mapper = mapper;
            _lugarRepository = lugarRepository;
        }

        [HttpGet("departamentos")]
        public async Task<List<TlugarDTO>> GetDepartamentos()
        {
            var departamentos = await _lugarRepository.ObtenerDepartamentosAsync();
            return _mapper.Map<List<TlugarDTO>>(departamentos);
        }

        [HttpGet("municipios")]
        public async Task<List<TlugarDTO>> GetMunicipios(string departamentoId)
        {
            var municipios = await _lugarRepository.ObtenerMunicipiosPorDepartamentoAsync(departamentoId);
            return _mapper.Map<List<TlugarDTO>>(municipios);
        }

        [HttpPost("cargar-excel")]
        public async Task<IActionResult> CargarExcel([FromForm] IFormFile file)
        {
            try
            {
                var resultado = await _lugarRepository.CargarDesdeExcelAsync(file);
                return Ok(new { mensaje = resultado });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

       
    }
}
