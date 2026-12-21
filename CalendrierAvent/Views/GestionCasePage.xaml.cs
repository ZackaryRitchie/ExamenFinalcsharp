using CalendrierAvent.Data.Data;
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
using CalendrierAvent.Data;
using CalendrierAvent.Data.Data;
using CalendrierAvent.ViewModels.Pages;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CalendrierAvent.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class GestionCasePage : Page
    {
        private readonly CalendrierAventDbContext _context;
        GestionCaseViewModel ViewModel { get; set; }

        public GestionCasePage()
        {
            _context = new CalendrierAventDbContext();
            ViewModel = new GestionCaseViewModel(new CaseDataProvider(_context));

            InitializeComponent();
        }

        private void btnAjouteCase_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(FormulaireCasePage));
        }
    }
}
