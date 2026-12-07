using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SherbyMap.Models;
using SherbyMap.Views.Interfaces;

namespace SherbyMap.Controllers
{
    public class MapController
    {
        private readonly IMapView _mapView;
        private readonly Floors _floors;
        public event EventHandler SearchClicked;

        public MapController(IMapView mapView, Floors floors)
        {
            _mapView = mapView;
            _floors = floors;
            // Quoi faire quand l'utilisateur change d'étage
            _mapView.EtageChanged += (s, etage) =>
            {
                _floors.currentFloor = etage; 
                if(_floors.currentFloor == _floors.floorWithChemin)
                {
                    _mapView.ShowPerson();
                    if (_mapView.cheminActive)
                    {
                        _mapView.AfficherChemin();
                    }
                } else
                {
                    _mapView.HidePerson();
                    _mapView.HideChemin();
                }
                _mapView.AfficherEtage(_floors.floorFileNames[_floors.currentFloor - 1]);
            };
            _mapView.SearchClicked += (s, e) => SearchClicked?.Invoke(this, EventArgs.Empty);
            // Quoi faire quand l'utilisateur clique sur le bouton avec un X
            _mapView.ClearClicked += (s, e) =>
            {
                _mapView.cheminActive = false;
                _mapView.HideChemin();
            };
            // Quoi faire quand l'utilisateur clique sur le bouton avec le triangle
            _mapView.PositionClicked += (s, e) =>
            {
                _floors.currentFloor = _floors.floorWithChemin;
                _mapView.ShowPerson();
                _mapView.AfficherEtage(_floors.floorFileNames[_floors.currentFloor - 1]);
                if (_mapView.cheminActive)
                {
                    _mapView.AfficherChemin();
                }
            };
 
        }

        // Affiche le chemin rouge sur la carte
        public void AfficherChemin()
        {
            _floors.currentFloor = _floors.floorWithChemin;
            _mapView.AfficherEtage(_floors.floorFileNames[_floors.currentFloor - 1]);
            _mapView.AfficherChemin();
            _mapView.ResetButtons();
        }
    }
}
