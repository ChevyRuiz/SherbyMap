using SherbyMap.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SherbyMap
{
    public partial class FenetrePricipale : Form
    {
        public FenetrePricipale()
        {
            InitializeComponent();
        }


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        public void AddView(UserControl vue)
        {
            vue.Dock = DockStyle.Fill;
            panel1.Controls.Add(vue);
        }
    }
}
