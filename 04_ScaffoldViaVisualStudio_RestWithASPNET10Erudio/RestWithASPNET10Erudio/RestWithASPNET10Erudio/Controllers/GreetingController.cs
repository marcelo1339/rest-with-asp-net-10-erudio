using Microsoft.AspNetCore.Mvc;

namespace RestWithASPNET10Erudio.Controllers
{   
    // Annotation que define que a classe é um controller e que ela vai responder a requisições HTTP
    [ApiController]
    [Route("[controller]")]
    public class GreetingController : ControllerBase  // Controller de API, ControllerBase retorna JSON
    {

        private static long _counter = 0;

        private static readonly string _template = "Hello, {0}!";

        [HttpGet]
        public Greeting Get([FromQuery] string nome = "World")  // Tenta pegar o parâmetro "nome" da query string, se não existir, usa "World" como padrão
        {
            // Simulando o incremento de um ID
            var id = Interlocked.Increment(ref _counter);

            var content = string.Format(_template, nome);
            return new Greeting(id, content);
        }
    }   
}
