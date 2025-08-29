using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Questão1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PessoaController : ControllerBase
    {
        [HttpGet("calcular-imc")]
        public IActionResult CalcularImc(string nome, int peso, double altura)
        {
            var nomeUsuario = nome;
            var pesoUsuario = peso;
            var alturaUsuario = altura;

            var imc = pesoUsuario / (alturaUsuario * alturaUsuario);

            return Ok($"{nomeUsuario}, seu IMC é {imc:F2}.");
        }

        [HttpGet("tabela-imc")]
        public IActionResult TabelaImc(double imc)
        {
            var imcUsuario = imc;
            var tabelaImc = new
            {
                abaixopeso = 18.5,
                pesoNormal = 24.9,
                acimaDoPeso = 29.9,
                obesidade = 30.0
            };
            if (imcUsuario < tabelaImc.abaixopeso)
            {
                return Ok($"Seu IMC é {imcUsuario:F2}, você está abaixo do peso.");
            }
            else if (imcUsuario >= tabelaImc.abaixopeso && imcUsuario <= tabelaImc.pesoNormal)
            {
                return Ok($"Seu IMC é {imcUsuario:F2}, você está com o peso normal.");
            }
            else if (imcUsuario > tabelaImc.pesoNormal && imcUsuario <= tabelaImc.acimaDoPeso)
            {
                return Ok($"Seu IMC é {imcUsuario:F2}, você está acima do peso.");
            }
            else
            {
                return Ok($"Seu IMC é {imcUsuario:F2}, você está com obesidade.");
            }
        }
    }
}