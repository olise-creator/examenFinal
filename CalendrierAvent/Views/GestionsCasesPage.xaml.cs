using CalendrierAvent.Data;
using CalendrierAvent.Data.Data;
using CalendrierAvent.ViewModels.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CalendrierAvent.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class GestionCasesPage : Page

    {
      
        public GestionCasesViewModel ViewModel { get; }
        public GestionCasesPage()
        {

            InitializeComponent();
            ViewModel = new GestionCasesViewModel(new CaseDataProvider(new CalendrierAventDbContext()));
        }

        private void Root_Loaded(object sender, RoutedEventArgs e)
        {
            ViewModel.chargercases();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(FormulaireCasePage));
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }
    }
}
