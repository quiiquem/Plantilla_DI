using DI_Repaso_Filtros.Backend.Modelo;
using DI_Repaso_Filtros.Backend.Repositorio;
using DI_Repaso_Filtros.MVVM.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace DI_Repaso_Filtros.MVVM
{
    public class VMTaller : MVBase
    {
        private Mecanico _mecanico;
        private Vehiculo _vehiculo;
        private Reparacione _reparaciones;
        private Cliente _cliente;

        private VehiculoRepository _vehiculorepository;
        private ReparacioneRepository _reparacionrepository;

        private List<Mecanico> _listamecanico;
        private List<Vehiculo> _listavehiculo;
        private List<Reparacione> _listareparaciones;
        private List<Cliente> _listacliente;
        private List<string> _lista_estados;

        public ListCollectionView listaMecanicos_CollectionView { get; set; }
        public ListCollectionView listaClientes_CollectionView { get; set; }

        //Filtros q me hicieron suspender 2 veces :)

        //Poner todos los filtros para cuándo necesitemos poner más de 1 filtro que esta dirigido a los clientes directamente 
        //a la vez, en este caso sería para activar los 2 criterios a la vez, el de fecha y coches.
        private List<Predicate<Cliente>> _criterios_cliente;
        //Predicate para filtro de fecha
        private Predicate<Cliente> _criterioFechaAlta;
        //Predicate para filtrar los clientes q tengan más de 1 coche
        private Predicate<Cliente> _criterioVehiculosPosesion;


        public Mecanico mecanico
        {
            get => _mecanico ??= new Mecanico();
            set => SetProperty(ref _mecanico, value);
        }

        public Vehiculo vehiculo
        {
            get => _vehiculo ??= new Vehiculo();
            set => SetProperty(ref _vehiculo, value);
        }

        public Reparacione reparaciones
        {
            get => _reparaciones ??= new Reparacione();
            set => SetProperty(ref _reparaciones, value);
        }

        public List<Reparacione> listaReparaciones
        {
            get => _listareparaciones ??= new List<Reparacione>();
            set => SetProperty(ref _listareparaciones, value);
        }

        public List<Mecanico> listaMecanicos
        {
            get => _listamecanico ??= new List<Mecanico>();
            set => SetProperty(ref _listamecanico, value);
        }

        public List<Vehiculo> listaVehiculos 
        {
            get => _listavehiculo ??= new List<Vehiculo>();
            set => SetProperty(ref _listavehiculo, value);
        }

        public List<string> listaEstados
        {
            get => _lista_estados ??= _reparacionrepository.getEstado();
            set => SetProperty(ref _lista_estados, value);
        }

        //Declarar propiedades por filtro

        //Checkbox = Booleano (si o no, isi pisi lemon esqüisi)
        public bool FiltrarPorReservas { get; set; } // checkbox

        //Filtro de fechas
        public DateTime? FechaDesde { get; set; }    // datepicker

        //Filtro de búsquedas
        public string? Busqueda { get; set; }  // textbox


        public VMTaller(ReparacioneRepository reparacioneRepository, VehiculoRepository vehiculoRepository)
        {
            _mecanico = new Mecanico();
            _vehiculo = new Vehiculo();
            _reparaciones = new Reparacione();
            _reparacionrepository = reparacioneRepository;
            _vehiculorepository = vehiculoRepository;

            //Los filtros tmb deben estar en el constructor de VM

            _criterios_cliente = new List<Predicate<Cliente>>();
        }

        public async Task Inicializar()
        {
            try
            {
                using (var db = new TallerlocaldbContext())
                {

                    //Inicializar las listas
                    _listacliente = await db.Clientes.Include(c => c.Vehiculos).ToListAsync(); //<- incluir propiedad de otro objeto
                    _listamecanico = await db.Mecanicos.ToListAsync();
                    _listavehiculo = await db.Vehiculos.ToListAsync();
                    _listareparaciones = await db.Reparaciones.ToListAsync();

                    //Repositorios
                    _lista_estados = _reparacionrepository.getEstado();

                    //DataGrids.
                    listaMecanicos_CollectionView = new ListCollectionView(_listamecanico);
                    OnPropertyChanged(nameof(listaMecanicos_CollectionView));

                    listaClientes_CollectionView = new ListCollectionView(_listacliente);
                    OnPropertyChanged(nameof(listaClientes_CollectionView));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

    }
}
