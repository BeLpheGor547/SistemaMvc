using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SisremaPrueba.Models
{
    public class Matricula
    {
        [Key]
        public int IDMATRICULA { get; set; }

        [DisplayName("Periodos")]
        [Required]
        public int IDPERIODO { get; set; }//Fk
        public Periodo? PERIODO { get; set; }

        [DataType(DataType.Date)]

        [Required(ErrorMessage = "La fecha Inicio.")]

        public DateTime? FECHAINICIO { get; set; } //

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "La fecha Fin.")]

        public DateTime? FECHAFIN { get; set; } //

      
        

        [DisplayName("Grado")]
        [Required]
        public byte IDGRADO { get; set; }//Fk
     
        public Grado? GRADO { get; set; }

        [DisplayName("Seccion")]
        [Required]
        public int? IDSECCION { get; set; }//Fk
        public Seccion? SECCION { get; set; }

        [DisplayName("Alumno")]
        [Required]
        public int? IIDALUMNO { get; set; }//Fk
        public Alumno? ALUMNO { get; set; }






    }
}
