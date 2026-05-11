using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("teste")]
    public class Teste
    {
        [HttpGet(Name = "123")]
        public string Get()
        {
            return "Teste 123";
        }

    }
}
