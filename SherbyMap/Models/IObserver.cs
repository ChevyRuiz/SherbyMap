using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SherbyMap.Models
{
    // Patron Observer pour la recherche de salles
    public interface IObservateur<T>
    {
        void Update(T data);
    }

    public interface ISujet<T>
    {
        void Subscribe(IObservateur<T> observer);
        void Unsubscribe(IObservateur<T> observer);
        void Notify();
    }
}
