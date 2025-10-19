using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica1._5.Models
{
    public class IBiblioteca
    {
        public string Titulo_libro { get; set; }
        public double Precio_Libro { get; set; }

        public IBiblioteca(string Titulo, double Precio)
        {
            Titulo_libro = Titulo;
            Precio_Libro = Precio;

        }
    }
}
