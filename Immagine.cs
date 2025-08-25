using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
namespace Reti_Neurali
{
    internal class Immagine
    {
        private Bitmap BM;
        private Tensore T;
        private NeoTensore NeoT;
        public Immagine(string percorso)
        {
            BM = new Bitmap(percorso);
            T = new Tensore(new int[] { BM.Width, BM.Height, 3 });
            for (int i = 0; i < T.GetDimensione(0); i++)
            {
                for (int j = 0; j < T.GetDimensione(1); j++)
                {
                    T[new int[] {i,j,0}] = BM.GetPixel(i,j).R;
                    T[new int[] { i, j, 1 }] = BM.GetPixel(i, j).G;
                    T[new int[] { i, j, 2 }] = BM.GetPixel(i, j).B;
                }
            }
            NeoT = new NeoTensore(T, 1);
        } 
        public Tensore GetTensore() { return T; }
        public NeoTensore GetNeoTensore() { return NeoT; }
    }
    internal class Immagine1C
    {
        private Bitmap BM;
        private Tensore T;
        private NeoTensore NeoT;
        public Immagine1C(string percorso)
        {
            BM = new Bitmap(percorso);
            T = new Tensore(new int[] { BM.Width, BM.Height });
            for (int i = 0; i < T.GetDimensione(0); i++)
            {
                for (int j = 0; j < T.GetDimensione(1); j++)
                {
                    T[new int[] { i, j}] = BM.GetPixel(i, j).R;
                    
                }
            }
            NeoT = new NeoTensore(T, 1);
        }
        public Tensore GetTensore() { return T; }
        public NeoTensore GetNeoTensore() { return NeoT; }
    }
}
