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
    /// Lógica de interacción para TreeViewMecanica.xaml
    /// </summary>
    public partial class TreeViewMecanica : UserControl
    {
        private readonly VMTaller _vmTaller;
        public TreeViewMecanica(VMTaller vmTaller)
        {
            InitializeComponent();
            _vmTaller = vmTaller;
        }

        private async void TreeView_Loaded(object sender, RoutedEventArgs e)
        {
            await _vmTaller.Inicializar();
            DataContext = _vmTaller;
        }

        public void Filtrar_TreeView(object sender, RoutedEventArgs e)
        {

        }
    }
}