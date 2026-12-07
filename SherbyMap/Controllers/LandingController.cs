using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SherbyMap.Models;
using SherbyMap.Views.Interfaces;

namespace SherbyMap.Controllers
{
    public class LandingController
    {
        private readonly ILandingView _landingView;

        public event EventHandler AccederClicked;

        public LandingController(ILandingView landingView)
        {
            _landingView = landingView;
            _landingView.AccederClicked += OnAccederClicked;
        }

        // Go to the next view when the "Acceder" button is clicked
        private void OnAccederClicked(object sender, EventArgs e)
        {
            AccederClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
