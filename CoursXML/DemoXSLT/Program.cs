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

			XslCompiledTransform trans = new XslCompiledTransform();
			trans.Load(@"..\..\TransfoXML.xsl");
			trans.Transform(@"..\..\CollectionsBD.xml", @"..\..\Resultat.xml");

			Console.WriteLine("Opération terminée. Consulter le fichier Resultat.xml");
			Console.ReadKey();
		}
	}
}
