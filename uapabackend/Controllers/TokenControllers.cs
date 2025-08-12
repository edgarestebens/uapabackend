using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using uapabackend.DTOs;

namespace uapabackend.Controllers
{
    [Route("api/token")]
    [ApiController]
    public class TokenControllers : ControllerBase
    {
        private readonly IConfiguration configuration;

        public TokenControllers(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        [HttpGet("generar-token")]
        public async Task<ActionResult<RespuestaAutenticacionDTO>> GeneraToken()
        {
            var respuestaAutenticacion = await ConstruirToken();
            return respuestaAutenticacion;

        }

        private async Task<RespuestaAutenticacionDTO> ConstruirToken()
        {
            var claims = new List<Claim>
            {
                new Claim("tipo de proyecto", "prueba tecnica"),
            };


            var llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["llavejwt"]!));
            var credenciales = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256);

            var expiracion = DateTime.UtcNow.AddYears(1);

            var tokenDeSeguridad = new JwtSecurityToken(
                issuer: null,
                audience: null,
                claims: claims,
                expires: expiracion,
                signingCredentials: credenciales
            );

            var token = new JwtSecurityTokenHandler().WriteToken(tokenDeSeguridad);

            return new RespuestaAutenticacionDTO
            {
                Token = token,
                Expiracion = expiracion
            };
        }
    }
}
