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
using SherbyMap.Views.Interfaces;
using System.IO;

namespace SherbyMap.Views
{
    public partial class MapView : UserControl, IMapView
    {
        public MapView()
        {
            InitializeComponent();
            RendreCirculaire(button8);
            RendreCirculaire(button4);
            RendreCirculaire(button5);
            RendreCirculaire(button1);

        }

        public bool cheminActive { get; set; } = false;

        public event EventHandler<int> EtageChanged;
        public event EventHandler SearchClicked;
        public event EventHandler ClearClicked;
        public event EventHandler PositionClicked;

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SearchClicked.Invoke(this, EventArgs.Empty);
        }

        private void MapBeforeSearchView_Load(object sender, EventArgs e)
        {
            
        }

        // Le button pour l'etage 1
        private void button8_Click(object sender, EventArgs e)
        {
            button8.BackColor = Color.Gold;
            button4.BackColor = Color.Gold;
            button5.BackColor = Color.Gold;

            button8.BackColor = Color.DarkSeaGreen;

            EtageChanged?.Invoke(this, 1);
        }
        // Le button pour l'etage 2
        private void button4_Click(object sender, EventArgs e)
        {
            button8.BackColor = Color.Gold;
            button4.BackColor = Color.Gold;
            button5.BackColor = Color.Gold;

            button4.BackColor = Color.DarkSeaGreen;

            EtageChanged?.Invoke(this, 2);
        }

        // Le button pour l'etage 3
        private void button5_Click(object sender, EventArgs e)
        {
            button8.BackColor = Color.Gold;
            button4.BackColor = Color.Gold;
            button5.BackColor = Color.Gold;

            button5.BackColor = Color.DarkSeaGreen;
            EtageChanged?.Invoke(this, 3);
        }

        // Quand l'utilisateur clique sur le bouton avec un X, on déclenche l'événement ClearClicked
        private void button3_Click(object sender, EventArgs e)
        {
            ClearClicked?.Invoke(this, EventArgs.Empty);
        }

        // Quand l'utilisateur clique sur le bouton avec le triangle, on déclenche l'événement PositionClicked
        private void button2_Click(object sender, EventArgs e)
        {
            button8.BackColor = Color.Gold;
            button4.BackColor = Color.Gold;
            button5.BackColor = Color.Gold;

            button8.BackColor = Color.DarkSeaGreen;
            PositionClicked?.Invoke(this, EventArgs.Empty);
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
        // Affiche l'image de l'étage correspondant au nom de fichier donné
        public void AfficherEtage(string nomFichier)
        {
            string chemin = Path.Combine(Application.StartupPath, "Models", nomFichier);
            this.BackgroundImage = Image.FromFile(chemin);
        }

        public void AfficherZoom(int niveau)
        {
            throw new NotImplementedException();
        }
        // Affiche le chemin rouge sur la carte
        public void AfficherChemin()
        {
            panel2.Visible = true;
            panel3.Visible = true;
            panel4.Visible = true;
            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
            cheminActive = true;
        }

        public void HideChemin()
        {
            panel2.Visible = false;
            panel3.Visible = false;
            panel4.Visible = false;
            pictureBox2.Visible = false;

        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        // Montrer ou cacher la personne sur la carte
        public void HidePerson()
        {
            pictureBox1.Visible = false;
        }

        public void ShowPerson()
        {
            pictureBox1.Visible = true;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        // Réinitialise les couleurs des boutons d'étage
        public void ResetButtons()
        {
            button8.BackColor = Color.Gold;
            button4.BackColor = Color.Gold;
            button5.BackColor = Color.Gold;

            button8.BackColor = Color.DarkSeaGreen;
        }

    }
}
