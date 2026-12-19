using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.Entidad
{
    public class Usuario
    {
        public int Id { get; set; }
        public string DNI { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Apodo { get; set; }
        public string Contraseña { get; set; }
        public bool Bloqueado { get; set; }
        public string DirectorioInicio { get; set; }
        public int IdSector { get; set; }
        public Sector Sector { get; set; }
    }
}
