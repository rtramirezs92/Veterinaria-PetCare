using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
namespace Veterinaria_PetCare.Models
{
    public class Mascota
    { 
    public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(3, ErrorMessage = "Maximo 60 caracteres")]
        
    public string Nombre_Mascota { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(60, ErrorMessage = "Maximo 60 caracteres")]

    public string Especie { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(40, ErrorMessage = "Maximo 60 caracteres")]

    public string Raza {  get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [Range(0, 25, ErrorMessage = "Edad tiene que ser entre 0 y 25 años")]

        public int Edad { get; set; }

    public string Nombre_Dueño {  get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [Range(8, 15, ErrorMessage = "Edad tiene que ser entre 0 y 25 años")]

    public int Telefono { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [Range(8, 15, ErrorMessage = "Edad tiene que ser entre 0 y 25 años")]

        public DateTime Fecha { get; set; }





    }
}
