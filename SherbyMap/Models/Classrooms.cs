using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SherbyMap.Models
{
    public class Classrooms : ISujet<IEnumerable<string>>
    {
        private readonly List<IObservateur<IEnumerable<string>>> _observers
            = new List<IObservateur<IEnumerable<string>>>();

        public string[] classRooms = { "D3-2021", "D3-2022", "D3-2013", "D4-2024", "D4-2011", "D4-2012" };

        private List<string> _resultats = new List<string>();

        // Recherche les salles correspondant au texte de la recherche et notifie les observateurs
        public void RechercherSalles(string texte)
        {
            if (string.IsNullOrWhiteSpace(texte))
                _resultats = classRooms.ToList();
            else
                _resultats = classRooms
                    .Where(s => s.IndexOf(texte, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();

            Notify();
        }

        public void Subscribe(IObservateur<IEnumerable<string>> observer) => _observers.Add(observer);
        public void Unsubscribe(IObservateur<IEnumerable<string>> observer) => _observers.Remove(observer);

        public void Notify()
        {
            foreach (var observer in _observers)
                observer.Update(_resultats);
        }
    }
}
