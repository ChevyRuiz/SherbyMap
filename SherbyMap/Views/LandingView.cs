using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SherbyMap.Views
{
    public partial class LandingView : UserControl
    {
        public LandingView()
        {
            InitializeComponent();
        }

        private void LandingView_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Control panel = this.Parent;

            MapBeforeSearchView vue = new MapBeforeSearchView();
            vue.Dock = DockStyle.Fill;

            panel.Controls.Clear();
            panel.Controls.Add(vue);
        }

       
    }
}
