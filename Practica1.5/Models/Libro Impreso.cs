using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica1._5.Models
{
    public class Libro_Impreso : IBiblioteca
    {

        public int Num_Pag { get; set; }

        public Libro_Impreso(string Titulo, double Precio, int pag)
            : base(Titulo, Precio)
        {
            int Num_Pag = pag;
        }
        

    }
}
