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
    public partial class SearchView : UserControl
    {
        public SearchView()
        {
            InitializeComponent();
        }

        private void SearchView_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Control panel = this.Parent;

            MapAfterSearchView vue = new MapAfterSearchView();
            vue.Dock = DockStyle.Fill;

            panel.Controls.Clear();
            panel.Controls.Add(vue);
        }
    }
}
