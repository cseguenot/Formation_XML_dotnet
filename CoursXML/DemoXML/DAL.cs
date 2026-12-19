using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace DemoXML
{
   public static class DAL
   {
      // Répertoire de sortie de l'application (bin\Debug\net11.0\)
      // Les fichiers xml sont automatiquement copiés dans ce répertoire par la build
      // (voir les éléments None avec CopyToOutputDirectory dans le fichier csproj)
      private static readonly string _baseDir = AppContext.BaseDirectory;

      #region Désérialisation avec XmlSerializer
      // Chargement du contenu d'un fichier xml dans un objet (= désérialisation)
      public static List<CollectionBD> ImporterXml()
      {
         List<CollectionBD> listCol = null!;

         XmlSerializer deserializer = new XmlSerializer(typeof(List<CollectionBD>),
            new XmlRootAttribute("CollectionsBD"));
         using (var sr = new StreamReader(Path.Combine(_baseDir, "Data", "CollectionsBD.xml")))
         {
            // Deserialize renvoie un type object, qu'il faut transtyper 
            listCol = (List<CollectionBD>)deserializer.Deserialize(sr)!;
         }

         return listCol;
      }
      #endregion

      #region Sérialisation avec XmlSerializer
      // Exportation d'un objet en fichier xml (= sérialisation)
      public static void SérialiserAvecSerializer(List<CollectionBD> listCol)
      {
         // On crée un sérialiseur, en spécifiant le type de l'objet à sérialiser
         // et le nom de l'élément xml racine
         XmlSerializer serializer = new XmlSerializer(typeof(List<CollectionBD>),
                                    new XmlRootAttribute("CollectionsBD"));

         // On sérialise l'objet (ici, la liste passée en paramètre) à l'aide d'un StreamWriter
         using (var sw = new StreamWriter(Path.Combine(_baseDir, "CollectionsBD_Serializer.xml")))
         {
            serializer.Serialize(sw, listCol);
         }
      }
      #endregion

      #region recherche et mmodif avec LINQ
      public static void ExemplesLINQtoXML()
      {
         // Chargement du fichier xml en mémoire
         XDocument doc = XDocument.Load(Path.Combine(_baseDir, "Data", "CollectionsBD.xml"));

         // Récupération de tous les titres d'albums
         var titres = doc.Descendants("Album").Attributes("Titre").Select(t => t.Value);

         // Récupération de l'album dont le titre est "Le Lotus bleu"
         var al = doc.Descendants("Album").Where(a => a.Attribute("Titre")!.Value == "Le Lotus bleu").FirstOrDefault()!;

         //...puis modification de son année de sortie
         al.Attribute("Année")!.Value = "1937";

         // Titres des albums sortis dans les années 60
         var albums60 = doc.Descendants("Album").Where(a => a.Attribute("Année")!.Value.StartsWith("196")).Attributes("Titre").Select(t => t.Value).ToList();

         // Ajout de l'auteur Pascal Dabère dans les auteurs de lucky Luke
         var colLuckyluke = doc.Descendants("CollectionBD").Where(c => c.Attribute("Nom")!.Value == "Lucky Luke").FirstOrDefault()!;

         colLuckyluke.Elements("Auteurs").FirstOrDefault()!.Add(new XElement("Auteur", "Pascal Dabère"));

         // Ajout à la collection Lucky Luke de l'album "Le pont sur le Mississippi", écrit par Morris et sorti en 1994
         // on obtient au préalable l'Id du dernier album
         var id = colLuckyluke.Descendants("Album").Attributes("Id").Max(a => (int)a);

         colLuckyluke.Elements("Albums").FirstOrDefault()!.Add(
                     new XElement("Album", new XAttribute("Id", ++id),
                                           new XAttribute("Titre", "Le pont sur le Mississippi"),
                                           new XAttribute("Année", "1994")));

         // Mise en majuscules du titre de l’album N° 15 d’Astérix
         var titre = doc.Descendants("CollectionBD").Where(c => c.Attribute("Nom")!.Value == "Astérix").
                                 Descendants("Album").Where(a => a.Attribute("Id")!.Value == "15").Attributes("Titre").FirstOrDefault()!;
         titre.Value = titre.Value.ToUpper();

         //... et enregistrement du fichier
         doc.Save(Path.Combine(_baseDir, "CollectionsBDModifié.xml"));
      }
      #endregion

      #region Sérialisation avec LINQ
      public static void SérialiserAvecLINQ(List<CollectionBD> listCol)
      {
         XDocument doc = new XDocument(SerialiserCollections(listCol));
         using (var sw = new StreamWriter(Path.Combine(_baseDir, "CollectionsBD_LINQ.xml")))
         {
            doc.Save(sw);
         }
      }

      private static XElement SerialiserCollections(List<CollectionBD> listCollections)
      {
         XElement elt = new XElement("CollectionsBD");
         foreach (var c in listCollections)
            elt.Add(new XElement("CollectionBD", new XAttribute("Nom", c.Name),
                        SerialiserAuteurs(c.Authors),
                        SerialiserGenres(c.Genres),
                        SerialiserAlbums(c.ComicBooks)));

         return elt;
      }

      private static XElement SerialiserAuteurs(List<string> listAuteurs)
      {
         XElement elt = new XElement("Auteurs");
         foreach (var a in listAuteurs)
            elt.Add(new XElement("Auteur", a));

         return elt;
      }

      private static XElement SerialiserGenres(List<string> listGenres)
      {
         XElement elt = new XElement("Genres");
         foreach (var g in listGenres)
            elt.Add(new XElement("Genre", g));

         return elt;
      }

      private static XElement SerialiserAlbums(List<ComicBook> listAlbums)
      {
         XElement elt = new XElement("Albums");
         foreach (var a in listAlbums)
            elt.Add(new XElement("Album",
                  new XAttribute("Id", a.Id),
                  new XAttribute("Titre", a.Title),
                  new XAttribute("Année", a.Year)));

         return elt;
      }
      #endregion

      #region Désérialisation avec LINQ
      public static List<CollectionBD> ImporterXml_LINQ()
      {
         List<CollectionBD> lisCol = new List<CollectionBD>();

         // Chargement du fichier xml en mémoire
         XDocument doc = XDocument.Load(Path.Combine(_baseDir, "Data", "CollectionsBD.xml"));

         // Récupération de la liste des collections
         var cols = doc.Descendants("CollectionBD");

         foreach (var col in cols)
         {
            var c = new CollectionBD();
            c.Name = col.Attribute("Nom")!.Value;

            // Liste des auteurs de la collection
            c.Authors = new List<string>();
            foreach (var a in col.Descendants("Auteur"))
            {
               c.Authors.Add(a.Value);
            }

            // Liste des genres de la collection
            c.Genres = new List<string>();
            foreach (var a in col.Descendants("Genre"))
            {
               c.Genres.Add(a.Value);
            }

            // Liste des albums de la collection
            c.ComicBooks = new List<ComicBook>();
            foreach (var a in col.Descendants("Album"))
            {
               var al = new ComicBook();
               al.Id = int.Parse(a.Attribute("Id")!.Value);
               al.Title = a.Attribute("Titre")!.Value;
               al.Year = int.Parse(a.Attribute("Année")!.Value);

               c.ComicBooks.Add(al);
            }

            // Ajout de la collection de BD à la liste des collections
            lisCol.Add(c);
         }
         return lisCol;
      }
      #endregion

      #region sérialisation avec XMLWriter
      public static void SérialiserAvecWriter(List<CollectionBD> listCol)
      {
         // Définit les paramètres pour l'indentation du flux xml généré
         XmlWriterSettings settings = new XmlWriterSettings();
         settings.Indent = true;
         settings.IndentChars = "\t";

         // Utilisation d'un XmlWriter avec les paramètres définis précédemment
         // pour écrire un fichier CollectionsBD_Writer.xml
         using (XmlWriter writer = XmlWriter.Create(Path.Combine(_baseDir, "CollectionsBD_Writer.xml"), settings))
         {
            // Ecriture du prologue
            writer.WriteStartDocument();

            // Ecriture de l'élément racine
            writer.WriteStartElement("AlbumsBD");

            // Ecriture du contenu interne, avec une structure différente
            // de celle de la collection d'objets passée en paramètre
            foreach (CollectionBD col in listCol)
            {
               foreach (ComicBook a in col.ComicBooks)
               {
                  writer.WriteStartElement("Album");
                  writer.WriteAttributeString("Id", Guid.NewGuid().ToString());
                  writer.WriteAttributeString("Year", a.Year.ToString());
                  writer.WriteString(a.Title);
                  writer.WriteEndElement();
               }
            }

            // Ecriture de la balise fermante de l'élément racine et fin du document
            writer.WriteEndElement();
            writer.WriteEndDocument();
         }
      }
      #endregion

      #region Désérialisation avec XmlReader

      #endregion
   }
}
