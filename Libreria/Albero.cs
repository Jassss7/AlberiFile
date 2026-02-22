using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria
{
    public class Albero
    {
        public Nodo Radice;

        public Nodo Inserisci(Nodo nodo, long valore)
        {
            if (nodo == null)
                return new Nodo(valore);

            if (valore <= nodo.Value)
                nodo.Left = Inserisci(nodo.Left, valore);
            else
                nodo.Right = Inserisci(nodo.Right, valore);

            return nodo;
        }

        public long CalcolaPesoTotale(Nodo nodo)
        {
            if (nodo == null)
                return 0;

            return nodo.Value + CalcolaPesoTotale(nodo.Left) + CalcolaPesoTotale(nodo.Right);
        }
    }

}
