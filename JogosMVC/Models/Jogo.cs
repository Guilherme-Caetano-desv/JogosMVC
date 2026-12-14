using System.ComponentModel.DataAnnotations;

namespace JogosMVC.Models
{
    public class Jogo
    {
        [Key]

        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do jogo é obrigatório")]
        [StringLength(100)]
        public string Nome { get; set; }

        [Required(ErrorMessage = "A plataforma é obrigatória")]
        [StringLength(20)]
        public string Plataforma {  get; set; }
    }
}
