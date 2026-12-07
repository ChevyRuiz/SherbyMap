using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SherbyMap.Views.Interfaces
{
    public interface ISearchView : IView
    {
        event EventHandler ExitClicked;
        event EventHandler SearchTextChanged;
        event EventHandler<string> ClassRoomClicked;

        string SearchText { get; set; }
        void AfficherResultats(IEnumerable<string> salles);
    }
}
