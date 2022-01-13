namespace DemoXML
{
	partial class FormXML
	{
		/// <summary>
		/// Variable nécessaire au concepteur.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Nettoyage des ressources utilisées.
		/// </summary>
		/// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Code généré par le Concepteur Windows Form

		/// <summary>
		/// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
		/// le contenu de cette méthode avec l'éditeur de code.
		/// </summary>
		private void InitializeComponent()
		{
            this.dgvAlbums = new System.Windows.Forms.DataGridView();
            this.lbCollections = new System.Windows.Forms.ListBox();
            this.lbAuteurs = new System.Windows.Forms.ListBox();
            this.lbGenres = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblCptAlbums = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnLoadWithLinq = new System.Windows.Forms.Button();
            this.btnLoadwithSerializer = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnWriteWithWriter = new System.Windows.Forms.Button();
            this.btnWriteWithLinq = new System.Windows.Forms.Button();
            this.btnWriteWithSerializer = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.label3 = new System.Windows.Forms.Label();
            this.btnExecuteQueries = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlbums)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvAlbums
            // 
            this.dgvAlbums.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgvAlbums.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvAlbums.Location = new System.Drawing.Point(378, 144);
            this.dgvAlbums.Margin = new System.Windows.Forms.Padding(6);
            this.dgvAlbums.Name = "dgvAlbums";
            this.dgvAlbums.Size = new System.Drawing.Size(1016, 776);
            this.dgvAlbums.TabIndex = 0;
            // 
            // lbCollections
            // 
            this.lbCollections.FormattingEnabled = true;
            this.lbCollections.ItemHeight = 25;
            this.lbCollections.Location = new System.Drawing.Point(15, 144);
            this.lbCollections.Margin = new System.Windows.Forms.Padding(6);
            this.lbCollections.Name = "lbCollections";
            this.lbCollections.Size = new System.Drawing.Size(350, 229);
            this.lbCollections.TabIndex = 2;
            // 
            // lbAuteurs
            // 
            this.lbAuteurs.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbAuteurs.FormattingEnabled = true;
            this.lbAuteurs.ItemHeight = 25;
            this.lbAuteurs.Location = new System.Drawing.Point(15, 457);
            this.lbAuteurs.Margin = new System.Windows.Forms.Padding(6);
            this.lbAuteurs.Name = "lbAuteurs";
            this.lbAuteurs.Size = new System.Drawing.Size(350, 179);
            this.lbAuteurs.TabIndex = 3;
            // 
            // lbGenres
            // 
            this.lbGenres.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbGenres.FormattingEnabled = true;
            this.lbGenres.ItemHeight = 25;
            this.lbGenres.Location = new System.Drawing.Point(15, 723);
            this.lbGenres.Margin = new System.Windows.Forms.Padding(6);
            this.lbGenres.Name = "lbGenres";
            this.lbGenres.Size = new System.Drawing.Size(350, 179);
            this.lbGenres.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(14, 407);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 31);
            this.label1.TabIndex = 5;
            this.label1.Text = "Auteurs";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(14, 677);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 31);
            this.label2.TabIndex = 5;
            this.label2.Text = "Genres";
            // 
            // lblCptAlbums
            // 
            this.lblCptAlbums.AutoSize = true;
            this.lblCptAlbums.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCptAlbums.Location = new System.Drawing.Point(386, 90);
            this.lblCptAlbums.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCptAlbums.Name = "lblCptAlbums";
            this.lblCptAlbums.Size = new System.Drawing.Size(29, 31);
            this.lblCptAlbums.TabIndex = 5;
            this.lblCptAlbums.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(14, 90);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(148, 31);
            this.label4.TabIndex = 5;
            this.label4.Text = "Collections";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(427, 90);
            this.label5.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(104, 31);
            this.label5.TabIndex = 5;
            this.label5.Text = "Albums";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1429, 989);
            this.tabControl1.TabIndex = 9;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnLoadWithLinq);
            this.tabPage1.Controls.Add(this.btnLoadwithSerializer);
            this.tabPage1.Controls.Add(this.lbAuteurs);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.lbCollections);
            this.tabPage1.Controls.Add(this.lbGenres);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.lblCptAlbums);
            this.tabPage1.Controls.Add(this.dgvAlbums);
            this.tabPage1.Location = new System.Drawing.Point(8, 39);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1413, 942);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Désérialisation";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnLoadWithLinq
            // 
            this.btnLoadWithLinq.Location = new System.Drawing.Point(710, 27);
            this.btnLoadWithLinq.Name = "btnLoadWithLinq";
            this.btnLoadWithLinq.Size = new System.Drawing.Size(292, 44);
            this.btnLoadWithLinq.TabIndex = 7;
            this.btnLoadWithLinq.Text = "Charger avec LinqToXML";
            this.btnLoadWithLinq.UseVisualStyleBackColor = true;
            // 
            // btnLoadwithSerializer
            // 
            this.btnLoadwithSerializer.Location = new System.Drawing.Point(378, 27);
            this.btnLoadwithSerializer.Name = "btnLoadwithSerializer";
            this.btnLoadwithSerializer.Size = new System.Drawing.Size(315, 44);
            this.btnLoadwithSerializer.TabIndex = 6;
            this.btnLoadwithSerializer.Text = "Charger avec XMLSerializer";
            this.btnLoadwithSerializer.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnWriteWithWriter);
            this.tabPage2.Controls.Add(this.btnWriteWithLinq);
            this.tabPage2.Controls.Add(this.btnWriteWithSerializer);
            this.tabPage2.Location = new System.Drawing.Point(8, 39);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1379, 906);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Sérialisation";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnWriteWithWriter
            // 
            this.btnWriteWithWriter.Location = new System.Drawing.Point(28, 217);
            this.btnWriteWithWriter.Name = "btnWriteWithWriter";
            this.btnWriteWithWriter.Size = new System.Drawing.Size(306, 44);
            this.btnWriteWithWriter.TabIndex = 2;
            this.btnWriteWithWriter.Text = "Sérialiser avec XmlWriter";
            this.btnWriteWithWriter.UseVisualStyleBackColor = true;
            // 
            // btnWriteWithLinq
            // 
            this.btnWriteWithLinq.Location = new System.Drawing.Point(28, 124);
            this.btnWriteWithLinq.Name = "btnWriteWithLinq";
            this.btnWriteWithLinq.Size = new System.Drawing.Size(306, 44);
            this.btnWriteWithLinq.TabIndex = 1;
            this.btnWriteWithLinq.Text = "Sérialiser avec LinqToXML";
            this.btnWriteWithLinq.UseVisualStyleBackColor = true;
            // 
            // btnWriteWithSerializer
            // 
            this.btnWriteWithSerializer.Location = new System.Drawing.Point(28, 37);
            this.btnWriteWithSerializer.Name = "btnWriteWithSerializer";
            this.btnWriteWithSerializer.Size = new System.Drawing.Size(306, 44);
            this.btnWriteWithSerializer.TabIndex = 0;
            this.btnWriteWithSerializer.Text = "Sérialiser avec XmlSerializer";
            this.btnWriteWithSerializer.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.label3);
            this.tabPage3.Controls.Add(this.btnExecuteQueries);
            this.tabPage3.Location = new System.Drawing.Point(8, 39);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(1379, 906);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "LinqToXML";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 117);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(570, 25);
            this.label3.TabIndex = 1;
            this.label3.Text = "Vérifier le résultat dans le fichier CollectionsBDModifié.xml";
            // 
            // btnExecuteQueries
            // 
            this.btnExecuteQueries.Location = new System.Drawing.Point(26, 31);
            this.btnExecuteQueries.Name = "btnExecuteQueries";
            this.btnExecuteQueries.Size = new System.Drawing.Size(279, 43);
            this.btnExecuteQueries.TabIndex = 0;
            this.btnExecuteQueries.Text = "Exécuter les requêtes";
            this.btnExecuteQueries.UseVisualStyleBackColor = true;
            // 
            // FormXML
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1429, 989);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "FormXML";
            this.Text = "Démo XML";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlbums)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.DataGridView dgvAlbums;
		private System.Windows.Forms.ListBox lbCollections;
		private System.Windows.Forms.ListBox lbAuteurs;
		private System.Windows.Forms.ListBox lbGenres;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label lblCptAlbums;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button btnExecuteQueries;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnLoadWithLinq;
        private System.Windows.Forms.Button btnLoadwithSerializer;
        private System.Windows.Forms.Button btnWriteWithLinq;
        private System.Windows.Forms.Button btnWriteWithSerializer;
        private System.Windows.Forms.Button btnWriteWithWriter;
    }
}

