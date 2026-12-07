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

        // 6 buttons pour les resultats de recherche
        public Button[] _buttons => new Button[] { btn_D4_2021, btn_D4_2022, btn_D4_2023, btn_D4_2024, btn_D4_2025, btn_D4_2026 };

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

        // Met à jour les boutons avec les résultats de recherche
        public void Update(IEnumerable<string> salles)
        {
            var liste = salles.ToList();
            for (int i = 0; i < _buttons.Length; i++)
            {
                _buttons[i].Visible = i < liste.Count;
                if (i < liste.Count)
                    _buttons[i].Text = liste[i];
            }
        }

        // Quand l'utilisateur clique sur le bouton avec un X, on déclenche l'événement ExitClicked
        private void gbtn_X_Click(object sender, EventArgs e)
        {
            ExitClicked?.Invoke(this, EventArgs.Empty);
        }

        // Quand l'utilisateur change le texte de recherche, on déclenche l'événement SearchTextChanged
        private void gtxt_recherche_TextChanged(object sender, EventArgs e)
        {
            SearchText = gtxt_recherche.Text;
            SearchTextChanged?.Invoke(this, EventArgs.Empty);
        }

        // Quand l'utilisateur clique sur un bouton de salle, on déclenche l'événement ClassRoomClicked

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
