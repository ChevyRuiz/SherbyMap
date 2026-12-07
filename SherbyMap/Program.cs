using SherbyMap.Controllers;
using SherbyMap.Models;
using SherbyMap.Views.Interfaces;
using SherbyMap.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SherbyMap
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            ILandingView landingView = new LandingView();
            IMapView mapView = new MapView();
            ISearchView searchView = new SearchView();
            Classrooms classrooms = new Classrooms();
            Floors floors = new Floors();

            var fenetre = new FenetrePricipale();
            fenetre.AddView((UserControl)landingView);
            fenetre.AddView((UserControl)mapView);
            fenetre.AddView((UserControl)searchView);

            mapView.Hide();
            searchView.Hide();

            AppController appController = new AppController(landingView, mapView, searchView, floors, classrooms);

            Application.Run(fenetre);
        }
    }
}
