using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Xml;
using System.Data;


namespace ArchivosXML
{
    public partial class Form1 : Form
    {
        string rutaXML = "";
        DataTable tabla = new DataTable();

        public Form1()
        {
            InitializeComponent();
            tabla.Columns.Add("Archivo");
            tabla.Columns.Add("ID");
            tabla.Columns.Add("Nombre");
            tabla.Columns.Add("Edad");

            dataGridView1.DataSource = tabla;
        }

        private void btnCargarXML_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrir = new OpenFileDialog();
            abrir.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            abrir.Filter = "Archivos XML (*.xml)|*.xml";

            if (abrir.ShowDialog() == DialogResult.OK)
            {
                rutaXML = abrir.FileName;

                tabla.Clear();
                tabla.Columns.Clear();

                tabla.Columns.Add("ID");
                tabla.Columns.Add("Nombre");
                tabla.Columns.Add("Edad");

                XmlDocument doc = new XmlDocument();
                doc.Load(rutaXML);

                XmlNodeList personas = doc.SelectNodes("//Persona");

                foreach (XmlNode persona in personas)
                {
                    tabla.Rows.Add(
                        persona["ID"].InnerText,
                        persona["Nombre"].InnerText,
                        persona["Edad"].InnerText
                    );
                }

                dataGridView1.DataSource = tabla;
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtID.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtNombre.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtEdad.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.CurrentRow.Cells[0].Value = txtID.Text;
                dataGridView1.CurrentRow.Cells[1].Value = txtNombre.Text;
                dataGridView1.CurrentRow.Cells[2].Value = txtEdad.Text;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(rutaXML))
            {
                MessageBox.Show("Primero carga un archivo XML");
                return;
            }

            XmlDocument doc = new XmlDocument();
            XmlElement raiz = doc.CreateElement("Personas");
            doc.AppendChild(raiz);

            foreach (DataRow fila in tabla.Rows)
            {
                XmlElement persona = doc.CreateElement("Persona");

                XmlElement id = doc.CreateElement("ID");
                id.InnerText = fila["ID"].ToString();

                XmlElement nombre = doc.CreateElement("Nombre");
                nombre.InnerText = fila["Nombre"].ToString();

                XmlElement edad = doc.CreateElement("Edad");
                edad.InnerText = fila["Edad"].ToString();

                persona.AppendChild(id);
                persona.AppendChild(nombre);
                persona.AppendChild(edad);

                raiz.AppendChild(persona);
            }

            doc.Save(rutaXML);
            MessageBox.Show("Archivo XML actualizado correctamente");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.Replace("'", "''");

            if (string.IsNullOrWhiteSpace(texto))
            {
                tabla.DefaultView.RowFilter = "";
                return;
            }

            tabla.DefaultView.RowFilter =
                $"Convert(ID, 'System.String') LIKE '%{texto}%' OR Nombre LIKE '%{texto}%'";
        }

        private void btnCargarCarpeta_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog carpeta = new FolderBrowserDialog();

            if (carpeta.ShowDialog() == DialogResult.OK)
            {
                tabla.Rows.Clear();

                string[] archivosXML = Directory.GetFiles(carpeta.SelectedPath, "*.xml");

                foreach (string archivo in archivosXML)
                {
                    LeerXML(archivo);
                }

                MessageBox.Show("Archivos XML cargados correctamente");
            }

        }
        private void LeerXML(string ruta)
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(ruta);

            XmlNodeList personas = doc.SelectNodes("//Persona");

            foreach (XmlNode persona in personas)
            {
                tabla.Rows.Add(
                    Path.GetFileName(ruta),
                    persona["ID"]?.InnerText,
                    persona["Nombre"]?.InnerText,
                    persona["Edad"]?.InnerText
                );
            }
        }

    }
}
