using System.ComponentModel.DataAnnotations;
using WebApp.Models;

namespace WebApp.Models
{
    public class Periodo
    {
        [Key]
        public int idPeriodo { get; set; }
        public DateTime fecha { get; set; }
        public string periodo { get; set; }

        //Relacion con la tabla matricula
        public ICollection<Matricula> Matriculas { get; set; }
    }
}