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
    public partial class MapBeforeSearchView : UserControl
    {
        public MapBeforeSearchView()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Control panel = this.Parent;

            SearchView vue = new SearchView();
            vue.Dock = DockStyle.Fill;

            panel.Controls.Clear();
            panel.Controls.Add(vue);
        }

        private void MapBeforeSearchView_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
