using System;
using System.ComponentModel.DataAnnotations;


namespace T2_Aguilar_Sebastian.Models
{
    public class Distribuidor
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del distribuidor es obligatorio")]
        [Display(Name = "Nombre del Distribuidor")]
        [StringLength(100)]
        public string NombreDistribuidor { get; set; }

        [Required(ErrorMessage = "La razón social es obligatoria")]
        [Display(Name = "Razón Social")]
        [StringLength(150)]
        public string RazonSocial { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [Display(Name = "Teléfono")]
        [StringLength(15)]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El año de inicio es obligatorio")]
        [Range(1900, 3000, ErrorMessage = "El año debe estar entre 1900 y 3000")]
        [Display(Name = "Año de Inicio de Operación")]
        public int AnioInicioOperacion { get; set; }

        [Required(ErrorMessage = "El contacto es obligatorio")]
        [StringLength(100)]
        public string Contacto { get; set; }
    }
}
