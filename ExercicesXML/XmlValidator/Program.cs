using System;
using System.Xml.Linq;
using System.Xml.Schema;

namespace XmlValidator
{
   class Program
   {
      static void Main(string[] args)
      {
         Uri XML_FILE = new Uri(@"..\..\..\Commandes.xml");
         Uri XSL_FILE = new Uri(@"..\..\..\Commandes.xsl");

         ValidateXML(XML_FILE, XSL_FILE);
         Console.ReadKey();
      }

      private static void ValidateXML(Uri xmlFile, Uri xsdFile)
      {
         XmlSchemaSet schemas = new XmlSchemaSet();
         schemas.Add(null, xsdFile.AbsolutePath);

         // Charge le fichier xml à valider dans un XDocument
         XDocument doc = XDocument.Load(xmlFile.AbsolutePath);

         // Valide le document xml par rapport au schéma défini,
         // et en cas d'erreur exécute une méthode annonyme qui construit un message
         // d'erreur, qui est ensuite affiché dans la console
         string msg = "";
         doc.Validate(schemas, (o, e) => {
            msg += e.Message + Environment.NewLine;
         });

         Console.WriteLine(msg == "" ? "Document is valid" : "Document invalid: " + msg);

      }
   }
}
