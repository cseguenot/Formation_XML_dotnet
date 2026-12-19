using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Xsl;

namespace DemoXSLT
{
	class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Appuyer sur une touche pour transformer le fichier CollectionsBD.xml");
			Console.ReadKey();

			// Répertoire de sortie de l'application (bin\Debug\net11.0\)
			// Les fichiers xml/xsl sont automatiquement copiés dans ce répertoire par la build
			string baseDir = AppContext.BaseDirectory;

			XslCompiledTransform trans = new XslCompiledTransform();
			trans.Load(Path.Combine(baseDir, "TransfoXML.xsl"));
			trans.Transform(Path.Combine(baseDir, "CollectionsBD.xml"), Path.Combine(baseDir, "Resultat.xml"));

			Console.WriteLine("Opération terminée. Consulter le fichier Resultat.xml");
			Console.ReadKey();
		}
	}
}
