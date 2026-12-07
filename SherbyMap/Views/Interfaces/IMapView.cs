using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SherbyMap.Views.Interfaces
{
    public interface IMapView : IView
    {
        event EventHandler<int> EtageChanged;
        event EventHandler SearchClicked;
        event EventHandler ClearClicked;
        event EventHandler PositionClicked;

        bool cheminActive { get; set; }

        void AfficherEtage(string nomFichier);

        void ResetButtons();
        void AfficherZoom(int niveau);

        void HidePerson();

        void ShowPerson();
        void AfficherChemin();

        void HideChemin();
    }
}
