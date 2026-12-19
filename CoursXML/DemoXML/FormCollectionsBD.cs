using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace DemoXML
{
	public partial class FormXML : Form
	{
		private List<CollectionBD> _listColBD = [];

		public FormXML()
		{
			InitializeComponent();
			lbCollections.SelectedIndexChanged += LbCollections_SelectedIndexChanged;
            btnLoadwithSerializer.Click += BtnLoadwithSerializer_Click;
            btnLoadWithLinq.Click += BtnLoadWithLinq_Click;
            btnWriteWithSerializer.Click += BtnWriteWithSerializer_Click;
            btnWriteWithWriter.Click += BtnWriteWithWriter_Click;
            btnWriteWithLinq.Click += BtnWriteWithLinq_Click;
            btnExecuteQueries.Click += BtnExecuteQueries_Click;
		}

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
        }

        private void BtnLoadwithSerializer_Click(object? sender, EventArgs e)
        {
			// Chargement de l'ensemble des collections de BD et de leur contenu
			// dans une liste
			_listColBD = DAL.ImporterXml();

			// Affichage de la liste des collections dans la ListBox
			lbCollections.DataSource = _listColBD.Select(c => c.Name).Distinct().ToList();
        }

        private void BtnLoadWithLinq_Click(object? sender, EventArgs e)
        {
            _listColBD = DAL.ImporterXml_LINQ();
            lbCollections.DataSource = _listColBD.Select(c => c.Name).Distinct().ToList();
        }

        private void BtnWriteWithSerializer_Click(object? sender, EventArgs e)
        {
            DAL.SérialiserAvecSerializer(_listColBD);
        }

        private void BtnWriteWithWriter_Click(object? sender, EventArgs e)
        {
            DAL.SérialiserAvecWriter(_listColBD);
        }

        private void BtnWriteWithLinq_Click(object? sender, EventArgs e)
        {
            DAL.SérialiserAvecLINQ(_listColBD);
        }

        private void BtnExecuteQueries_Click(object? sender, EventArgs e)
        {
            // Exemples de requêtes LINQ To XML (à exécuter en debug)
            DAL.ExemplesLINQtoXML();
        }

        // Lors de la sélection d'un autre élément dans la liste des collections de BD
        private void LbCollections_SelectedIndexChanged(object? sender, EventArgs e)
		{
			// On récupère le nom de la collection de BD sélectionnée
			string? nomColBD = (string?)lbCollections.SelectedValue;

			// On filtre les listes d'albums, auteurs et genres
			var lstAlbums = _listColBD.Where(c => c.Name == nomColBD).Select(c => c.ComicBooks).First();
			dgvAlbums.DataSource = lstAlbums;
			
			var lstAuteurs = _listColBD.Where(c => c.Name == nomColBD).Select(c => c.Authors).First();
			lbAuteurs.DataSource = lstAuteurs;
			lbAuteurs.DisplayMember = "Nom";

			var lstGenres = _listColBD.Where(c => c.Name == nomColBD).Select(c => c.Genres).First();
			lbGenres.DataSource = lstGenres;
			lbGenres.DisplayMember = "Libelle";

			// On affiche le nombre d'albums
			lblCptAlbums.Text = lstAlbums.Count.ToString();
		}
	}
}
