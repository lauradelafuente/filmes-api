using System.ComponentModel.DataAnnotations;

namespace FilmesApi.Models;

public class Filme
{
    public int Id { get; set; }
    [Required(ErrorMessage = "O titulo do filme é obrigatório")]
    public string Titulo { get; set; }
    [Required(ErrorMessage = "O genero do filme é obrigatório")]
    [MaxLength(50, ErrorMessage = "O tamanho do genero nao pode ser superior a 50 caracteres")]
    public string Genero { get; set; }
    [Required(ErrorMessage = "A duracao do filme é obrigatória")]
    //define que a duracao deve estar entre 70 e 600 minutos e traz a mensagem de erro caso nao esteja
    [Range(70, 600, ErrorMessage = "A duracao deve ter entre 70 e 600")]
    public int Duracao { get; set; }
}
