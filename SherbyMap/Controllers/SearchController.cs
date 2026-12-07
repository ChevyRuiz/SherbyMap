using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SherbyMap.Models;
using SherbyMap.Views.Interfaces;

namespace SherbyMap.Controllers
{
    public class SearchController
    {
        private readonly ISearchView _searchView;
        private readonly Classrooms _classrooms;

        public EventHandler<string> ClassRoomClicked;
        public event EventHandler ExitClicked;

        public SearchController(ISearchView searchView, Classrooms classrooms)
        {
            _searchView = searchView;
            _classrooms = classrooms;
            _searchView.SearchTextChanged += (s, e) => UpdateSearchResults();
            _searchView.ClassRoomClicked += (s, classroomId) => ClassRoomClicked?.Invoke(this, classroomId);
            _searchView.ExitClicked += (s, e) => ExitClicked?.Invoke(this, EventArgs.Empty);
            UpdateSearchResults();
        }

        private void UpdateSearchResults()
        {
            var searchText = _searchView.SearchText;
            var results = _classrooms.RechercherSalles(searchText);
            _searchView.AfficherResultats(results);
        }

    }
}
