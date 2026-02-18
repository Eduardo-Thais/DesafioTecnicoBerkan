using System.ComponentModel.DataAnnotations;

namespace DesafioTecnicoBerkan.Model
{
    public class Products
    {
        [Key]
        [Required]
        public int Id { get; set; }
        public string Nome { get; set; }
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser um valor positivo.")]
        public decimal Preco { get; set; }
        public string Descricao { get; set; }

        public string Categoria { get; set; }


    }
}
