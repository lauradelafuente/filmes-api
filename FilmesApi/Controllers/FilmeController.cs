using FilmesApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace FilmesApi.Controllers;

[ApiController]
[Route("[controller]")]
public class FilmeController : ControllerBase
{
    private static List<Filme> filmes = new List<Filme>();
    private static int id = 0;

    [HttpPost]
    //envia a requisicao atraves do corpo da requisicao (FromBody)
    public void AdicionaFilme([FromBody] Filme filme)
    {
        filme.Id = id++;
        filmes.Add(filme);
        Console.WriteLine(filme.Titulo);
        Console.WriteLine(filme.Genero);
    }

    [HttpGet]
    //retorna um enumerado de filmes, usado para substituir o List<Filme>, caso a lista de filme mude a implementacao (sem ser uma lista por exemplo) estara dentro do que implementar a interface IEnumerable
    //skip e take servem para paginação, skip pula os primeiros n registros e take pega os proximos n registros. ambos os parametros sao opcionais e passados via query string na requisicao
    public IEnumerable<Filme> RecuperaFilmes([FromQuery] int skip = 0, [FromQuery] int take = 50)
    {
        return filmes.Skip(skip).Take(take);
        //no java seria algo como 
        //List<Filme> resultado = filmes.stream()
        //.skip(skip)   
        //.limit(take)  
        //.collect(Collectors.toList());
    }

    [HttpGet("{id}")]
    //? indica que o retorno pode ser nulo
    public Filme? RecuperaFilmePorId(int id)
    {
        //para cada elemento da lista de filmes o filme que estou buscando deve ter o id igual ao id que estou passando na busca
        //se percorrer toda a lista e nao encontrar o filme com o id buscado, retorna null (valor default)
        return filmes.FirstOrDefault(filme => filme.Id == id);
    }
}
