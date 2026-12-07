using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SherbyMap.Views.Interfaces
{
    public interface ILandingView : IView
    {
        event EventHandler AccederClicked;
    }
}
