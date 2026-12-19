using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.Entidad
{
    public class UsuarioConAccesos
    {
        public Usuario Usuario { get; set; }
        public List<Acceso> Accesos { get; set; }
    }
}
