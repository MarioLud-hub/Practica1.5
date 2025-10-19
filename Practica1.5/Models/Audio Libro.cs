using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica1._5.Models
{
    public class Audio_Libro : IBiblioteca
    {

        public int Min_Libro { get; set; }


        public Audio_Libro(string Titulo, double Precio, int Min)
            : base(Titulo, Precio)
        {

            Min_Libro = Min;
        }
        

    }

}
