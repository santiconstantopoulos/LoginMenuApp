using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos.Transaccionable
{
    public interface ITransaccionable<T>
    {
        int Agregar(T entidad);
        void Actualizar(T entidad);
        void Eliminar(T entidad);
    }
}
