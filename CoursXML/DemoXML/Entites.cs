using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace DemoXML
{
   public class CollectionBD
   {
      // Par défaut les propriétés sont sérialisées en éléments xml
      // Pour les sérialiser en attributs, il faut les décorer de [XmlAttribute]
      // On précise le nom de l'attribut XML entre parenthèses. Si on ne le fait pas,
      // le nom de la propriété est utilisé comme nom d'attribut XML
      [XmlAttribute("Nom")]
      public string Name { get; set; }

      // L'attribut [XmlArray] permet de définir le nom d'un élement de type collection
      // L'attribut [XmlArrayItem] permet de définir le nom des élements fils de la collection
      // Il est indispensable quand les éléments fils sont de type simple (ici : string)
      [XmlArray("Auteurs")]
      [XmlArrayItem("Auteur")]   // Arborescence obtenue : <Auteurs><Auteur>....</Auteur></Auteurs>
      public List<string> Authors { get; set; }

      [XmlArrayItem("Genre")] // Arborescence obtenue : <Genres><Genre>....</Genre></Genres>
      public List<string> Genres { get; set; }

      [XmlArray("Albums")]
      [XmlArrayItem("Album")]   // Arborescence obtenue : <Albums><Album>....</Album></Albums>
      public List<ComicBook> ComicBooks { get; set; }
   }

   public class ComicBook
   {
      [XmlAttribute]
      public int Id { get; set; }

      [XmlAttribute("Titre")]
      public string Title { get; set; }

      [XmlAttribute("Année")]
      public int Year { get; set; }

      [XmlIgnore] // Propriété ignorée lors de la sérialisation
      public string Summary { get; set; }
   }

   public class Voiture
   {
      [XmlAttribute("Id")]
      public string Id { get; set; }

      [XmlElement("Marque")]
      public string Marque { get; set; }

      [XmlElement("Modele")]
      public string Modèle { get; set; }

      [XmlElement("Annee")]
      public int Année { get; set; }
   }

}
