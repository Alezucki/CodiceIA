using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Reti_Neurali
{
    public class Nodo
    {
        public int indicefinale;
        public double valore;
        
        public Nodo(int indicefinale, double valore)
        {
            this.indicefinale = indicefinale;
            this.valore = valore;
        }
        public override bool Equals(object? obj)
        {
            return ((Nodo)obj).indicefinale == indicefinale && ((Nodo)obj).valore == valore;
        }
        public Nodo Copia()
        {
            Nodo N = new Nodo(indicefinale, valore);
            return N;
        }
        public override string ToString() {
            return "NODO - indicefinale: " + indicefinale + " - valore: " + valore;
        }
    }
    public class Vettore
    {
        List<Nodo> L;
        private int tassocompressione = 0;
        private static int AttesaCompressione = 10;
        public int precisione;
        public Vettore(List<Nodo> L, int precisione = 1)
        {
            this.precisione = precisione;
            this.L = new List<Nodo>();
            foreach (Nodo nodo in L)
            {
                this.L.Add(new Nodo(nodo.indicefinale, Arrotonda(nodo.valore, this.precisione)));
            }
        }
        
        public Vettore(Vettore V)
        {
            precisione = V.precisione;
            this.L = new List<Nodo>();
             foreach (Nodo nodo in V.L)
            {
                this.L.Add(new Nodo(nodo.indicefinale, nodo.valore));
            }
        }
        public Vettore(double [] array, int precisione = 1)
        {
            this.precisione = precisione;
            this.L = new List<Nodo>();
            int k = 0;
            for (int i = 0;i < array.Length; i++)
            {
                if (L.Count == 0) L.Add(new Nodo(1, array[i]));
                else if (L[k].valore == array[i]) L[k].indicefinale++;
                else { int indiceprec = L[k].indicefinale; k++; L.Add(new Nodo(indiceprec + 1, array[i])); }
            }
        }
        public Vettore()
        {
            precisione = 1;
            L = new List<Nodo>();
        }
        public Vettore(Vettore V, double d, int precisione)
        {
            this.precisione = precisione;
            this.L = new List<Nodo>();
            if (V == null) throw new ArgumentException("V non può essere null");
            L.Add(new Nodo(V.L.Last().indicefinale, Arrotonda(d, this.precisione)));
        }
        public Vettore(int n, double d, int precisione)
        {
            this.precisione = precisione;
            this.L = new List<Nodo>();
            L.Add(new Nodo(n, Arrotonda(d, this.precisione)));
        }
        public Vettore(int n, double d)
        {
            precisione = 1;
            this.L = new List<Nodo>();
            L.Add(new Nodo(n, Arrotonda(d, precisione)));
        }
        public Vettore(int n, int precisione)
        {
            this.precisione = precisione;
            this.L = new List<Nodo>();
            L.Add(new Nodo(n, Arrotonda(0, this.precisione)));
        }

        /*private double GetValore(int i)
        {
            if (i < 0) throw new ArgumentException("indice negativo");
            foreach (Nodo nodo in this.L)
            {
                if (i < nodo.indicefinale)
                {
                    return nodo.valore;
                }
            }
            throw new ArgumentException("indice fuori dai bordi");
        }*/
        public static double Arrotonda(double d, int cifradecimale) //ogni modifica/creazione del Vettore che non avviene per uguaglianza o copiatura con altri "Vettore" necessita di arrotondamento del double
        {
            d*=Math.Pow(10, cifradecimale);
            d=Math.Round(d);
            d/= Math.Pow(10, cifradecimale);
            return d;
        }
        public int GetDimensione()
        {
            if (L.Count == 0) return 0;
            return L.Last<Nodo>().indicefinale;
        }
        public List<Nodo> GetL()
        {
            return L;
        }
        private double GetValore(int i)
        {
            return L[GetIndiceEFF(i)].valore;
        }
        private int GetIndiceEFFRic(int inizio, int fine, int i)
        {
            int k = (inizio + fine) / 2;
            Nodo nodo = L[k];
            if (k + 1 == L.Count) return k;
            Nodo nodo_succ = L[k + 1];
            if (i < nodo_succ.indicefinale)
            {
                if (nodo.indicefinale <= i) return k+1;
                fine = k;
                return GetIndiceEFFRic(inizio, fine, i);
            }
            else
            {
                inizio = k + 1;
                return GetIndiceEFFRic(inizio, fine, i);
            }

        }

        private int GetIndiceEFF(int i) //converte un indice in un indice della lista
        {
            if (this.L == null || L.Count == 0) throw new Exception("array vuoto");
            while (i < 0) i = GetDimensione() + i;
            if (i >= GetDimensione()) throw new ArgumentException("indice oltre i limiti");
            if (i < L[0].indicefinale) return 0;
            if ((GetDimensione() - L.Count) <= 12)
            {
                int k;
                if (i > L.Count) k = L.Count - 1;
                else k = i;
                while (i < L[k - 1].indicefinale) k--;
                return k;
            }
            return GetIndiceEFFRic(0, L.Count, i);
        }

        public void SetValore(int i, double d)
        {
            d = Arrotonda(d, precisione);
            while (i < 0) i = GetDimensione() + i;
            if (i >= L.Last<Nodo>().indicefinale) throw new ArgumentException("indice oltre i limiti");
            int indice_eff = GetIndiceEFF(i);
            Nodo nodo = L[indice_eff]; 
            
            if (nodo.valore == d) return;
            if (i == L.Last<Nodo>().indicefinale - 1)
            {
                Nodo N1 = new Nodo(i+1, d);
                L.Last<Nodo>().indicefinale--;
                L.Add(N1);
                
                return;
            }
            else
            {
                Nodo N1 = new Nodo(i, nodo.valore);
                Nodo N2 = new Nodo(i + 1, d);
                L.Insert(indice_eff, N2);
                L.Insert(indice_eff, N1);
                
            }
            ComprimiConTasso();
        }
        public double this[int i]
        {
            get { return GetValore(i); }
            set { SetValore(i, value); }
        }
        public void Comprimi()
        {
            while (L[0].indicefinale==0) L.RemoveAt(0);
            int k = 1;
            
            while (k < L.Count) {

                if (L[k - 1].valore == L[k].valore || L[k - 1].indicefinale == L[k].indicefinale)
                {
                    L[k - 1].indicefinale = L[k].indicefinale;
                    L.RemoveAt(k);
                    
                }
                else { k++; }
            }
        }
        public void ComprimiIntervallo(int a, int b)
        {
            
            
            a = Math.Max(0, a); b = Math.Min(L.Count-1, b);
            int k = a + 1;
            while (k<=b)
            {

                if (L[k - 1].valore == L[k].valore || L[k - 1].indicefinale == L[k].indicefinale)
                {
                    L[k - 1].indicefinale = L[k].indicefinale;
                    L.RemoveAt(k);
                    b--;
                }
                else { k++; }
            }
        }
        public void SuperComprimi(double errore)
        {
            while (L[0].indicefinale == 0) L.RemoveAt(0);
            int k = 1;

            while (k < L.Count)
            {
                
                if (Math.Abs(L[k - 1].valore - L[k].valore)<errore || L[k - 1].indicefinale == L[k].indicefinale)
                {
                    L[k - 1].indicefinale = L[k].indicefinale;
                    L[k - 1].valore = Arrotonda((L[k - 1].valore + L[k].valore) / 2,precisione);
                    L.RemoveAt(k);

                }
                else { k++; }
            }
        }
        public void ComprimiConTasso()
        {

            tassocompressione++;
            if(tassocompressione < AttesaCompressione)
            {
                Comprimi();
                tassocompressione = 0;
            }
        }
        public static void Spezza(Vettore V1, Vettore V2)
        {
            int indicefinale = Math.Min(V1.GetDimensione(), V2.GetDimensione());
            int k = 0;
            while (k<V1.L.Count+V2.L.Count)
            {
                if (V1.L[k].indicefinale > V2.L[k].indicefinale) V1.L.Insert(k, new Nodo(V2.L[k].indicefinale, V1.L[k].valore));
                else if (V1.L[k].indicefinale < V2.L[k].indicefinale) V2.L.Insert(k, new Nodo(V1.L[k].indicefinale, V2.L[k].valore));
                if (V1.L[k].indicefinale == V1.GetDimensione() || V2.L[k].indicefinale == V2.GetDimensione()) break; //dopo aver spezzato se siamo all'ultimo elemento di una delle due liste ci fermiamo
                k++;
            }
            
        }
        public static Vettore operator *(Vettore V1, Vettore V2)
        {
            Vettore RIS = new Vettore();
            RIS.precisione = Math.Max(V1.precisione,V2.precisione);
            if (V1.GetDimensione() != V2.GetDimensione()) throw new ArgumentException("Le dimensioni dei due vettori devono essere uguali");
            int k1 = 0;
            int k2 = 0;
            while (k1+k2 < V1.L.Count + V2.L.Count) //sfrutto il fatto che hanno egual dimensione, se ad esempio sono all'ultimo nodo "N1" di V1, tutti i nodi di V2 prima di quello finale avranno indicefinale "<" di quello di N1 e infatti per gli if che ho messo scorrerò V2
            {
                if (V1.L[k1].indicefinale > V2.L[k2].indicefinale)
                {
                    RIS.L.Add(new Nodo(V2.L[k2].indicefinale, V1.L[k1].valore* V2.L[k2].valore));
                    k2++;
                    
                }
                else if (V1.L[k1].indicefinale < V2.L[k2].indicefinale)
                    {
                        RIS.L.Add(new Nodo(V1.L[k1].indicefinale, V1.L[k1].valore * V2.L[k2].valore));
                        k1++;
                    }
                else
                {
                    RIS.L.Add(new Nodo(V1.L[k1].indicefinale, V1.L[k1].valore * V2.L[k2].valore));
                    k1++;
                    k2++;
                }
            }
            RIS.Comprimi();
            return RIS;
        }
        public static Vettore operator +(Vettore V1, Vettore V2)
        {
            Vettore RIS = new Vettore();
            RIS.precisione = Math.Max(V1.precisione, V2.precisione);
            if (V1.GetDimensione() != V2.GetDimensione()) throw new ArgumentException("Le dimensioni dei due vettori devono essere uguali");
            int k1 = 0;
            int k2 = 0;
            while (k1 + k2 < V1.L.Count + V2.L.Count) //sfrutto il fatto che hanno egual dimensione, se ad esempio sono all'ultimo nodo "N1" di V1, tutti i nodi di V2 prima di quello finale avranno indicefinale "<" di quello di N1 e infatti per gli if che ho messo scorrerò V2
            {
                if (V1.L[k1].indicefinale > V2.L[k2].indicefinale)
                {
                    RIS.L.Add(new Nodo(V2.L[k2].indicefinale, V1.L[k1].valore + V2.L[k2].valore));
                    k2++;

                }
                else if (V1.L[k1].indicefinale < V2.L[k2].indicefinale)
                {
                    RIS.L.Add(new Nodo(V1.L[k1].indicefinale, V1.L[k1].valore + V2.L[k2].valore));
                    k1++;
                }
                else
                {
                    RIS.L.Add(new Nodo(V1.L[k1].indicefinale, V1.L[k1].valore + V2.L[k2].valore));
                    k1++;
                    k2++;
                }
            }
            RIS.Comprimi();
            return RIS;
        }
        public static Vettore operator -(Vettore V1, Vettore V2)
        {
            Vettore RIS = new Vettore();
            RIS.precisione = Math.Max(V1.precisione, V2.precisione);
            if (V1.GetDimensione() != V2.GetDimensione()) throw new ArgumentException("Le dimensioni dei due vettori devono essere uguali");
            int k1 = 0;
            int k2 = 0;
            while (k1 + k2 < V1.L.Count + V2.L.Count) //sfrutto il fatto che hanno egual dimensione, se ad esempio sono all'ultimo nodo "N1" di V1, tutti i nodi di V2 prima di quello finale avranno indicefinale "<" di quello di N1 e infatti per gli if che ho messo scorrerò V2
            {
                if (V1.L[k1].indicefinale > V2.L[k2].indicefinale)
                {
                    RIS.L.Add(new Nodo(V2.L[k2].indicefinale, V1.L[k1].valore - V2.L[k2].valore));
                    k2++;

                }
                else if (V1.L[k1].indicefinale < V2.L[k2].indicefinale)
                {
                    RIS.L.Add(new Nodo(V1.L[k1].indicefinale, V1.L[k1].valore - V2.L[k2].valore));
                    k1++;
                }
                else
                {
                    RIS.L.Add(new Nodo(V1.L[k1].indicefinale, V1.L[k1].valore - V2.L[k2].valore));
                    k1++;
                    k2++;
                }
            }
            RIS.Comprimi();
            return RIS;
        }
        public static Vettore operator -(Vettore V)
        {
            Vettore RIS = new Vettore(V);
            foreach(Nodo N in RIS.L)
            {
                N.valore = -N.valore;
            }
            return RIS;
        }
        public static Vettore operator +(Vettore V, double d)
        {
            Vettore RIS = new Vettore(V);
            foreach (Nodo N in RIS.L)
            {
                N.valore = N.valore+d;
            }
            return RIS;
        }
        public static Vettore operator +(double d, Vettore V)
        {
            return V + d;
        }
        public static Vettore operator -(Vettore V, double d)
        {
            Vettore RIS = new Vettore(V);
            foreach (Nodo N in RIS.L)
            {
                N.valore = N.valore - d;
            }
            return RIS;
        }
        public static Vettore operator -(double d, Vettore V)
        {
            return V - d;
        }
        public static Vettore operator *(Vettore V, double d)
        {
            Vettore RIS = new Vettore(V);
            foreach (Nodo N in RIS.L)
            {
                N.valore = Arrotonda(N.valore * d,RIS.precisione);
            }
            return RIS;
        }
        public static Vettore operator *(double d, Vettore V)
        {
            return V * d;
        }
        public static Vettore operator /(Vettore V, double d)
        {
            return V*(1/d);
        }
        public static Vettore operator ^(Vettore V, double d)
        {
            Vettore RIS = new Vettore(V);
            
            foreach (Nodo N in RIS.L)
            {
                N.valore = Arrotonda(Math.Pow(N.valore, d),RIS.precisione);
            }
            return RIS;
        }
        public static Vettore F(Vettore V, Funzioni f)
        {
            Vettore RIS = new Vettore(V);
            
            foreach (Nodo N in RIS.L)
            {
                N.valore = Arrotonda(f.azione(N.valore),RIS.precisione);
            }
            
            return RIS;
        }
        public double SommaInterna()
        {
            double somma = 0;
            int ind_prec = 0;
            foreach (Nodo N in L)
            {
                somma += N.valore*(N.indicefinale-ind_prec);
                ind_prec = N.indicefinale;
            }
            return somma;
        }

        public static Vettore Concatena(Vettore V1, Vettore V2)
        {
            if (V1.GetDimensione() == 0) return new Vettore(V2);
            if (V2.GetDimensione() == 0) return new Vettore(V1);
            Vettore RIS = new Vettore();
            
            for (int i = 0;i<V1.L.Count; i++) RIS.L.Add(V1.L[i]);
            for (int i = 0; i < V2.L.Count; i++) {
                Nodo N = V2.L[i].Copia();
                N.indicefinale += V1.GetDimensione();
                RIS.L.Add(N); 
            }
            RIS.precisione = Math.Max(V1.precisione,V2.precisione);
            RIS.ComprimiIntervallo(V1.L.Count-1, V1.L.Count);
            return RIS;
        }
        public static Vettore Concatena(params Vettore [] V)
        {
            if (V == null || V.Length == 0) return new Vettore();
            if (V.Length == 1) return new Vettore(V[0]);
            Vettore RIS = new Vettore(V[0]);
            for (int i = 1;i<V.Length; i++) RIS = Concatena(RIS, V[i]);
            return RIS;
        }
        public Vettore Slice(int a, int b)
        {
            while (b <= 0) b = GetDimensione() + b;
            while (a < 0) a = GetDimensione() + a;
            if (b > GetDimensione()) throw new ArgumentException("b oltre il limite dell'array");
            if (a + 1 == b) return new Vettore(1, this[a], this.precisione); ;
            if (a >= b) return new Vettore();

            Vettore RIS = new Vettore();
            RIS.precisione = precisione;
            int inizio = GetIndiceEFF(a);
            int fine = GetIndiceEFF(b - 1);
            
            for (int i = inizio; i <= fine; i++)
            {
                Nodo N = L[i].Copia();
                N.indicefinale -= a;
                if (N.indicefinale > b-a) N.indicefinale = b-a;
                RIS.L.Add(N);
            }
            
            return RIS;
        }

        private void Slice(int a, int b, Vettore V)
        {
            while (b <= 0) b = GetDimensione() + b;
            while (a < 0) a = GetDimensione() + a;
            if (V.GetDimensione() != b - a) throw new ArgumentException(" V non ha dimensione pari all'intervallo");
            if (a > b) return;
            if (b == a + 1) { this[a] = Arrotonda(V[0], this.precisione); return; }
            V = Concatena(new Vettore(a,0,1), V);
            Spezza(this, V);
            int inizio = GetIndiceEFF(a);
            int fine = GetIndiceEFF(b-1);
            for (int i = inizio; i<=fine; i++)
            {
                L[i] = V.L[i].Copia();
                L[i].valore = Arrotonda(L[i].valore, precisione);
            }
            ComprimiIntervallo(inizio-1, fine+1);
        }
        public Vettore this[int a, int b]
        {
            get { return Slice(a,b); }
            set { Slice(a,b, value); }
        }
        public override string ToString()
        {
            string s = " [";
            int IndiceAttuale = 0;
            foreach(Nodo nodo in this.L)
            {
                for (int i = 0; i < nodo.indicefinale - IndiceAttuale; i++)
                {
                    s += nodo.valore.ToString() + " ";
                }
                IndiceAttuale = nodo.indicefinale;
            }
            s += "] ";
            return s;
        }
        public string Nodi()
        {
            string s = "";
            foreach(Nodo nodo in this.L)
            {
                s += nodo.ToString() + "\n";
            }
            return s;
        }
        public override bool Equals(object? obj)
        {
            Vettore V = (Vettore)obj;
            if (V == null) return false;
            Comprimi(); V.Comprimi();
            if (V.L.Count != L.Count) return false;
            
            for(int i=0; i<V.L.Count;i++)
            {
                if (V.L[i] != L[i]) return false;
            }
            return true;
        }
        public int ElementiRisparmiati()
        {
            return GetDimensione() - L.Count * 2;
        }
        
    }
}
