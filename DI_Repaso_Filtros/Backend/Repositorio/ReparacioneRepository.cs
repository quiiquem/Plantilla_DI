using DI_Repaso_Filtros.Backend.Modelo;
using Microsoft.EntityFrameworkCore;

namespace DI_Repaso_Filtros.Backend.Repositorio
{
    public class ReparacioneRepository : GenericRepository<Reparacione>, IReparacioneRepository
    {
        private TallerlocaldbContext contexto;

        public ReparacioneRepository(TallerlocaldbContext context) : base(context)
        {
            contexto = context;
        }

        public List<string> getEstado()
        {
            var confs = from eq in contexto.Reparaciones
                        group eq by eq.Estado into c
                        select c.Key;
            return confs.ToList();
        }
    }
}