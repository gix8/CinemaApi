using System.ComponentModel.DataAnnotations;

namespace CinemaApi;

public class Sessao{
    public int Id {get; set;}

    [Required(ErrorMessage = "O ID do filme é obrigatório")]
    public int FilmeId {get; set;}

    [Required(ErrorMessage = "O ID da sala é obrigatório")]
    public int SalaId {get; set;}

    [Required(ErrorMessage = "A data e hora são obrigatórias")]
    public DateTime DataHora {get; set;}

    [Range(typeof(decimal), "0", "9999,99", ErrorMessage = "O preço não pode ser negativo")]
    public decimal Preco {get; set;}
}
