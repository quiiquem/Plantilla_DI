using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DI_Repaso_Filtros.Backend.Repositorio
{
    public interface IVehiculoRepository
    {
        public List<int> getAnyo();
    }
}
