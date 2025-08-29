using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Questao2.Models;

namespace Questao2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FreteController : ControllerBase
    {


        [HttpPost("calcular-frete")]
        public IActionResult CalcularFrete([FromBody] Frete frete)
        {
            var nome = frete.nome;
            var pesoProd = frete.pesoProd;
            var altProd = frete.altProd * 100;
            var largProd = frete.largProd * 100;
            var compProd = frete.compProd * 100;
            var estado = frete.estado;


            var tabelaFrete = new
            {
                SP = 50.00,
                RJ = 60.00,
                MG = 55.00,
                Outros = 70.00
            };

            var volume = altProd * largProd * compProd;

            var taxaCmCub = 0.01;

            var valorFrete = volume * taxaCmCub;

            if (estado == "SP")
            {
                valorFrete += tabelaFrete.SP;
            }
            else if (estado == "RJ")
            {
                valorFrete += tabelaFrete.RJ;
            }
            else if (estado == "MG")
            {
                valorFrete += tabelaFrete.MG;
            }
            else
            {
                valorFrete += tabelaFrete.Outros;
            }

            return Ok($"Olá {nome}, o valor do frete para o produto é de R$ {valorFrete:F2}.");
        }
    }
}