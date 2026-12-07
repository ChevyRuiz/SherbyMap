using SherbyMap.Views.Interfaces;
using SherbyMap.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SherbyMap.Controllers
{
    public class AppController
    {
        private readonly ILandingView _landingView;
        private readonly IMapView _mapView;
        private readonly ISearchView _searchView;

        public AppController(ILandingView landingView, IMapView mapView, ISearchView searchView,
                             Floors floors, Classrooms classrooms)
        {
            _landingView = landingView;
            _mapView = mapView;
            _searchView = searchView;

            var landingController = new LandingController(landingView);
            var mapController = new MapController(mapView, floors);
            var searchController = new SearchController(searchView, classrooms);

            landingController.AccederClicked += (s, e) => ShowOnly(_mapView);

            mapController.SearchClicked += (s, e) => ShowOnly(_searchView);

            searchController.ExitClicked += (s, e) => ShowOnly(_mapView);

            searchController.ClassRoomClicked += (s, classroomId) =>
            {
                mapController.AfficherChemin();
                ShowOnly(_mapView);
            };

            ShowOnly(_landingView);
        }

        private void ShowOnly(IView view)
        {
            _landingView.Hide();
            _mapView.Hide();
            _searchView.Hide();
            view.Show();
        }
    }
}
