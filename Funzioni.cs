using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reti_Neurali
{
    public static class Sorte
    {
        private static Random R = new Random();
        public static double ACaso(double min = 0, double max = 10)
        {
            return (R.NextDouble() * (max - min)) + min;
        }
        public static double ACasoXavier(int n_in, int n_out)
        {
            double k = Math.Sqrt(6 / (n_in + n_out));
            return ACaso(-k, k);
        }
        public static bool probabilità(double p) //restituisce treu con probabilità p.
        {
            return R.NextDouble()<p;
        }
    }






    public class Funzioni //componi le funzioni
    {

        public virtual double azione(double d) => throw new NotImplementedException();
        
        public virtual Tensore azione(Tensore T)
        {
            {
                if (T == null)
                {
                    return null;
                }

                Tensore RIS = new Tensore(T); // Corrected: Matrice typo
                for (int i = 0; i < T.GetQuantitàElem(); i++)
                {
              
                        // Call the static RELU method
                        RIS[RIS.Indici(i)] = azione(T[T.Indici(i)]);
                    
                }
                return RIS; // Corrected: Missing return statement
            }
        }
        public virtual NeoTensore azione(NeoTensore T)
        {
            NeoTensore RIS = new NeoTensore(T);
            RIS.array = new Vettore(T.array);

            foreach (Nodo N in RIS.array.GetL())
            {
                N.valore = Vettore.Arrotonda(azione(N.valore), RIS.GetPrecisione());
            }

            return RIS;
        }


        
        public virtual double der(double d) => throw new NotImplementedException();
        public virtual Tensore der(Tensore T)
        {
            {
                if (T == null)
                {
                    return null;
                }

                Tensore RIS = new Tensore(T); // Corrected: Matrice typo
                for (int i = 0; i < T.GetQuantitàElem(); i++)
                {
                    RIS[RIS.Indici(i)] = der(T[T.Indici(i)]);
                }
                return RIS; // Corrected: Missing return statement
            }
        }
        public virtual NeoTensore der(NeoTensore T)
        {
            NeoTensore RIS = new NeoTensore(T);
            RIS.array = new Vettore(T.array);

            foreach (Nodo N in RIS.array.GetL())
            {
                N.valore = Vettore.Arrotonda(der(N.valore), RIS.GetPrecisione());
            }

            return RIS;
        }





    }

    public class NULLA : Funzioni
    {
        public override double azione(double d)
        {
            return d;
        }
        public override double der(double d)
        {
            return 1;
        }


    }

    public class SIGMOIDE : Funzioni
    {
        override public double azione(double d)
        {
            return 1 / (1 + Math.Exp(-d));
        }
        
        override public double der(double d)
        {

            return Math.Pow(azione(d), 2) * Math.Exp(-d);
        }
    }
    public class RELU : Funzioni
    {
        override public double azione(double d)
        {
            if (d < 0)
            {
                d = 0;
            }
            return d;
        }

        override public double der(double d)
        {

            return d > 0 ? 1 : 0;
        }

    }
    public class TANH : Funzioni
    {
        public double costanteMolt = 1;
        public TANH(double d)
        {
            costanteMolt = d;
        }
        public TANH() { costanteMolt = 1; }
        public override double azione(double d)
        {
            return costanteMolt * Math.Tanh(d);
        }
        public override double der(double d)
        {
            return costanteMolt * (1 - Math.Pow(azione(d), 2));
        }
    }

    public class POTENZA : Funzioni
    {
        public int potenza;
        public POTENZA(int potenza)
        {
            this.potenza = potenza;
        }
        public override double azione(double d)
        {
            return Math.Pow(d, potenza);
        }
        public override double der(double d)
        {
            return potenza * Math.Pow(d, potenza-1);
        }
    }
    public class GAUSSIANA : Funzioni
    {
        double costante;
        public GAUSSIANA(int costante)
        {
            this.costante = costante;
        }
        public GAUSSIANA()
        {
            this.costante = 1;
        }
        public override double azione(double d)
        {
            return costante * Math.Pow(Math.E, -Math.Pow(d, 2));
        }
        public override double der(double d)
        {
            return -2 * costante * d * azione(d);
        }
    }



    
    public class NLOGN : Funzioni
    {

        public override double azione(double d)
        {
            if (d < 0) { return 0; }
            return d * Math.Log(d);
        }
        public override double der(double d)
        {
            if (d < 0) return 0;
            return Math.Log(d) + 1;
        }
    }
    public class SOFTMAX : Funzioni
    {
        public override Tensore azione(Tensore T)
        {
            Tensore RIS = Tensore.Copia(T);
            double somma = 0;
            for (int i = 0;i<T.GetQuantitàElem(); i++)
            {
                somma += Math.Exp(T[T.Indici(i)]);
            }
            for (int i = 0; i < T.GetQuantitàElem(); i++)
            {
                RIS[T.Indici(i)] = Math.Exp(T[T.Indici(i)])/somma;
            }
            return RIS;
        }
        public override Tensore der(Tensore T)
        {
            Tensore RIS = Tensore.Copia(T);
            double somma = 0;
            for (int i = 0; i < T.GetQuantitàElem(); i++)
            {
                somma += Math.Exp(T[T.Indici(i)]);
            }
            for (int i = 0; i < T.GetQuantitàElem(); i++)
            {
                RIS[T.Indici(i)] = (Math.Exp(T[T.Indici(i)])*somma-Math.Pow(Math.Exp(T[T.Indici(i)]),2)) / Math.Pow(somma,2);
            }
            return RIS;
        }
    }
}
