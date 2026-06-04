using DI_Repaso_Filtros.Frontend.ControlUsuario;
using DI_Repaso_Filtros.MVVM;
using MahApps.Metro.Controls;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DI_Repaso_Filtros
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : MetroWindow
    {

        private readonly VMTaller _VMTaller;
        private UCCliente _UCCliente; // <- declarar usercontrol en el .cs de la ventana q queramos mostrarlo
        private TreeViewMecanica _TreeView; // <- declarar treeview, igual q el UC

        public MainWindow(VMTaller vmTaller, UCCliente ucCliente, TreeViewMecanica treeview)
        {
            InitializeComponent();
            _VMTaller  = vmTaller;
            _UCCliente = ucCliente;
            _TreeView = treeview;
            DataContext = _VMTaller;
        }

        private async void listar_clientes(object sender, RoutedEventArgs e)
        {
            ContenedorDerecho.Children.Clear();
            ContenedorDerecho.Children.Add(_UCCliente);
        }

        private void listar_vehiculos(object sender, RoutedEventArgs e)
        {
        }

        private void listar_reparaciones(object sender, RoutedEventArgs e)
        {
            ContenedorDerecho.Children.Clear();
            ContenedorDerecho.Children.Add(_TreeView);
        }

        private void crear_mecanico(object sender, RoutedEventArgs e)
        {
        }

        private void crear_vehiculo(object sender, RoutedEventArgs e)
        {
        }

        private void crear_cliente(object sender, RoutedEventArgs e)
        {
        }
    }
}