using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginMenuApp
{
    public class AccesoDTO
    {
        public int Id { get; set; }
        public int IdPrograma { get; set; }
        public string NombrePrograma { get; set; }
        public string Parametros { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public string NombreProceso { get; set; }
    }
}
