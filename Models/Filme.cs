using System.ComponentModel.DataAnnotations;

namespace CinemaApi;

public class Filme{
    public int Id {get; set;}

    [Required(ErrorMessage = "O título é obrigatório")]
    [MaxLength(200, ErrorMessage = "O título não pode ter mais de 200 caracteres")]
    public string Titulo {get; set;} = string.Empty;

    [Required(ErrorMessage = "O gênero é obrigatório")]
    [MaxLength(50, ErrorMessage = "O gênero não pode ter mais de 50 caracteres")]
    public string Genero {get; set;} = string.Empty;

    [Range(1, 600, ErrorMessage = "A duração deve ser entre 1 e 600 minutos")]
    public int DuracaoMinutos {get; set;}

    [Range(typeof(decimal), "0", "999,99", ErrorMessage = "A classificação indicativa deve ser um valor válido")]
    public decimal ClassificacaoIndicativa {get; set;}
}
