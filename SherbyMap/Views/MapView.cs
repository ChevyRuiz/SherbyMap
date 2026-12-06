using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace SherbyMap.Views
{
    public partial class MapView : UserControl
    {
        public MapView()
        {
            InitializeComponent();
            RendreCirculaire(button8);
            RendreCirculaire(button4);
            RendreCirculaire(button5);
            RendreCirculaire(button1);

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
        private void RendreCirculaire(Button bouton)
        {
            bouton.FlatStyle = FlatStyle.Flat;
            bouton.FlatAppearance.BorderSize = 0;

            using (GraphicsPath chemin = new GraphicsPath())
            {
                chemin.AddEllipse(0, 0, bouton.Width - 1, bouton.Height - 1);
                bouton.Region = new Region(chemin);
            }
        }
    }
}
