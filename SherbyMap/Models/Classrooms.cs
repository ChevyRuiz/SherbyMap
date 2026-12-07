using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SherbyMap.Models
{
    public class Classrooms
    {
        public string[] classRooms = new string[] { "D3-2021", "D3-2022", "D3-2013", "D4-2024", "D4-2011", "D4-2012" };

        public IEnumerable<string> RechercherSalles(string texte)
        {
            if (string.IsNullOrWhiteSpace(texte))
                return classRooms;

            return classRooms.Where(s => s.IndexOf(texte, StringComparison.OrdinalIgnoreCase) >= 0);
        }
    }


}
