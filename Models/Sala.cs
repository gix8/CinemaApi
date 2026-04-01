using System.ComponentModel.DataAnnotations;

namespace CinemaApi;

public class Sala{
    public int Id {get; set;}

    [Required(ErrorMessage = "O nome da sala é obrigatório")]
    [MaxLength(50, ErrorMessage = "O nome da sala não pode ter mais de 50 caracteres")]
    public string Nome {get; set;} = string.Empty;

    [Range(1, 1000, ErrorMessage = "A capacidade deve ser entre 1 e 1000 lugares")]
    public int Capacidade {get; set;}

    [Required(ErrorMessage = "O tipo da sala é obrigatório")]
    [MaxLength(30, ErrorMessage = "O tipo não pode ter mais de 30 caracteres")]
    public string Tipo {get; set;} = string.Empty;
}
