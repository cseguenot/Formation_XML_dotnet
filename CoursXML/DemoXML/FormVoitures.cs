using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace DemoXML
{
    public partial class FormVoitures : Form
    {
        public FormVoitures()
        {
            InitializeComponent();
            btnLoad.Click += BtnLoad_Click;
        }

        private void BtnLoad_Click(object? sender, EventArgs e)
        {
            dgvVoitures.DataSource = ImporterVoitures();
        }

        private static List<Voiture> ImporterVoitures()
        {
            List<Voiture> list = null!;

            XmlSerializer deserializer = new XmlSerializer(typeof(List<Voiture>),
                new XmlRootAttribute("Voitures"));
            using (var sr = new System.IO.StreamReader(System.IO.Path.Combine(AppContext.BaseDirectory, "Data", "Voitures.xml")))
            {
                // Deserialize renvoie un type object, qu'il faut transtyper 
                list = (List<Voiture>)deserializer.Deserialize(sr)!;
            }

            return list;
        }
    }
}
