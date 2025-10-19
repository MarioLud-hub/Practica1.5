using Practica1._5.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Practica1._5
{
    public partial class Form1 : Form
    {
        public List<Libro_Impreso> Lista_de_libros = new List<Libro_Impreso>();
        public List<Audio_Libro> audio_Libros = new List<Audio_Libro>();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)

            {
                Libro_Impreso libro = new Libro_Impreso
                (
                textTitulo.Text,
                Convert.ToDouble(textPrecio.Text),
                Convert.ToInt16(textNP.Text)
                );
                Lista_de_libros.Add(libro);
                MessageBox.Show("Libro agregado con exito");

                textTitulo.Clear();
                textPrecio.Clear();
                textNP.Clear();
            }
            else if (radioButton2.Checked)
            {
                Audio_Libro CD = new Audio_Libro
               (
               textTitulo.Text,
               Convert.ToDouble(textPrecio.Text),
               Convert.ToInt32(textMin.Text)
               );
                audio_Libros.Add(CD);
                MessageBox.Show("Libro agregado con exito");

                textTitulo.Clear();
                textPrecio.Clear();
                textMin.Clear();
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
           textNP.Enabled = true;
            textMin.Enabled = false;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            textNP.Enabled = false;
            textMin.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string datos = "=== LISTA DE LIBROS ===\n";

            // Recorremos la lista de Libros
            foreach (Libro_Impreso l in Lista_de_libros)
            {
                datos += $"Título: {l.Titulo_libro}\n" +
                         $"Precio: {l.Precio_Libro}\n" +
                         $"Número de páginas: {l.Num_Pag}\n";
            }

            datos += "=== LISTA DE AUDIO-LIBROS (CDs) ===\n";

            // Recorremos la lista de CDs
            foreach (Audio_Libro c in audio_Libros)
            {
                datos += $"Título: {c.Titulo_libro}\n" +
                         $"Precio: {c.Precio_Libro}\n" +
                         $"Tiempo: {c.Min_Libro} minutos\n\n";
            }

            // Mostramos todos los datos en un solo MessageBox
            if (Lista_de_libros.Count == 0 && audio_Libros.Count == 0)
            {
                MessageBox.Show("No hay publicaciones registradas todavía.");
            }
            else
            {
                MessageBox.Show(datos, "Publicaciones registradas");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
