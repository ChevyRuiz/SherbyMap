using SherbyMap.Views.Interfaces;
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
    public partial class SearchView : UserControl, ISearchView
    {
        public string SearchText { get; set; } = string.Empty;

        public Button[] buttons => new Button[] { btn_D4_2021, btn_D4_2022, btn_D4_2023, btn_D4_2024, btn_D4_2025, btn_D4_2026 };

        public SearchView()
        {
            InitializeComponent();
        }

        public event EventHandler ExitClicked;
        public event EventHandler SearchTextChanged;
        public event EventHandler<string> ClassRoomClicked;

        private void SearchView_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        public void AfficherResultats(IEnumerable<string> salles)
        {
            for(int i = 0; i < buttons.Length; i++)
            {
                if (i < salles.Count())
                {
                    buttons[i].Text = salles.ElementAt(i);
                    buttons[i].Visible = true;
                }
                else
                {
                    buttons[i].Visible = false;
                }
            }
        }

        private void gbtn_X_Click(object sender, EventArgs e)
        {
            ExitClicked?.Invoke(this, EventArgs.Empty);
        }

        private void gtxt_recherche_TextChanged(object sender, EventArgs e)
        {
            SearchText = gtxt_recherche.Text;
            SearchTextChanged?.Invoke(this, EventArgs.Empty);
        }

        private void btn_D4_2021_Click(object sender, EventArgs e)
        {
            ClassRoomClicked?.Invoke(this, "x");
        }

        private void btn_D4_2022_Click(object sender, EventArgs e)
        {
            ClassRoomClicked?.Invoke(this, "x");
        }

        private void btn_D4_2023_Click(object sender, EventArgs e)
        {
            ClassRoomClicked?.Invoke(this, "x");
        }

        private void btn_D4_2024_Click(object sender, EventArgs e)
        {
            ClassRoomClicked?.Invoke(this, "x");
        }

        private void btn_D4_2025_Click(object sender, EventArgs e)
        {
            ClassRoomClicked?.Invoke(this, "x");
        }

        private void btn_D4_2026_Click(object sender, EventArgs e)
        {
            ClassRoomClicked?.Invoke(this, "x");
        }
    }
}
