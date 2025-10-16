using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SisremaPrueba.Models
{
    public class Periodo
    {
        [Key]
        [DisplayName("Periodo ")]
        public int IDPERIODO { get; set; }
        [Required, StringLength(20)]
        public string NOMBRE { get; set; } = string.Empty;
 
  
}
    public class Grado
    {
        [Key]
        public byte IDGRADO { get; set; }
        [Required, StringLength(20)]
        public string NOMBRE { get; set; } = string.Empty;
    }
  public  class Seccion
    {
        [Key]
        public int IDSECCION { get; set; }
        [Required, StringLength(20)]
        public string NOMBRE { get; set; }= string.Empty;
 
}

}
