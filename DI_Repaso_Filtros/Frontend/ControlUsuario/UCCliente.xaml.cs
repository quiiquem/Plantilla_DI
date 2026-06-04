using DI_Repaso_Filtros.MVVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DI_Repaso_Filtros.Frontend.ControlUsuario
{
    /// <summary>
    /// Lógica de interacción para UCCliente.xaml
    /// </summary>
    public partial class UCCliente : UserControl
    {
        private readonly VMTaller _vmTaller;
        public UCCliente(VMTaller vmTaller)
        {
            InitializeComponent();
            _vmTaller = vmTaller;
        }

        private async void ClientesControl_Loaded(object sender, RoutedEventArgs e)
        {
            await _vmTaller.Inicializar();
            DataContext = _vmTaller;
        }

        public async void poner_filtros(object sender, RoutedEventArgs e)
        {

        }

        public async void limpiar_filtros(object sender, RoutedEventArgs e)
        {

        }

    }
}
