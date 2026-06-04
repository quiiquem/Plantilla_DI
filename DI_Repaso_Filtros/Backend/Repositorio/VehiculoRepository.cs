using DI_Repaso_Filtros.Backend.Modelo;
using Microsoft.EntityFrameworkCore;

namespace DI_Repaso_Filtros.Backend.Repositorio
{
    public class VehiculoRepository : GenericRepository<Vehiculo>, IVehiculoRepository
    {
        private TallerlocaldbContext contexto;

        public VehiculoRepository(TallerlocaldbContext context) : base(context)
        {
            contexto = context;
        }

        public List<int> getAnyo()
        {
            var confs = from eq in contexto.Vehiculos
                        group eq by eq.Año into c
                        select c.Key;
            return confs.ToList();
        }
    }
}