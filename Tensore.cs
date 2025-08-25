using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Reti_Neurali
{

    public class Tensore
    {
        public double[] array;
        public int[] dimensioni;
        

        public Tensore(double[] array, int[] dimensioni)
        {
            this.array = array;
            this.dimensioni = dimensioni;
            
        }
        public Tensore(Tensore T)
        {
            this.array = new double[T.GetQuantitàElem()];
            this.dimensioni = new int[T.dimensioni.Length];
            Array.Copy(T.dimensioni, dimensioni, dimensioni.Length);
            
        }
        public Tensore(int[] dimensioni) {
            this.dimensioni = dimensioni;
            this.array = new double[GetQuantitàElem()];
            
        }
        public int GetQuantitàElem()
        {
            int elementi_totali = 1;
            for (int i = 0; i < dimensioni.Length; i++) { elementi_totali *= dimensioni[i]; }
            return elementi_totali;
        }
        public static int GetQuantitàElem(int[] dimensioni)
        {
            int elementi_totali = 1;
            for (int i = 0; i < dimensioni.Length; i++) { elementi_totali *= dimensioni[i]; }
            return elementi_totali;
        }
        public double[] GetArray() { return array; }
        
        public int[] GetDimensioni() {  return dimensioni; }
        public int[] GetDimensioniEstese(int n) {
            if (n < GetDimensioni().Length) throw new ArgumentException("n deve essere maggiore");
            return Concatena<int>(dimensioni,vettore<int>(n- GetDimensioni().Length,1));
        }

        public int Indice(int[] indici)
        {
            int cumulazione = 1;
            int indice = 0;
            for (int i = dimensioni.Length - 1; i >= 0; i--)
            {
                indice += indici[i] * cumulazione;
                cumulazione *= dimensioni[i];
            }
            return indice;
        }
        private double GetElem(int[] indici) {
            
            return array[Indice(indici)];
        }
        public double this[int[] indici]
        {
            get => GetElem(indici); 
            set => array[Indice(indici)] = value;
        }
        public Tensore this[int[] offset, int[] dim]
        {
            get => Minore(dim, offset);
            set => ModificaMinore(dim,offset,value);
        }
        public Tensore this[int dimensione, int numeroFetta]
        {
            get => Fetta(dimensione,numeroFetta);
            set => ModificaFetta(dimensione, numeroFetta, value);
        }
        public bool FuoriIndice(int[] indici)
        {
            bool fuori = false;
            for (int i = 0;i < dimensioni.Length;i++)
            {
                fuori = fuori || indici[i] >= dimensioni[i] || indici[i]<0;
            }
            return fuori;
        }

        
        public Tensore Minore(int[] dimMinore, int[] offset)
        {
            Tensore MIN = new Tensore(dimMinore);
            int z = 0;
            int[] A = new int[offset.Length];
            Array.Copy(offset, A, offset.Length);
            while (true)
            {
                //if (z>= Indice(dimMinore)) return MIN;
                if (!FuoriIndice(A)) MIN.GetArray()[z] = this[A];
                else MIN.GetArray()[z] = 0;
                int k = Math.Min(dimMinore.Length-1, offset.Length-1);
                while (k >= 0 && A[k] == offset[k] + dimMinore[k] - 1) k--;
                if (k<0) return MIN;
                A[k]++;
                k++;
                while (k<= Math.Min(dimMinore.Length - 1, offset.Length - 1))
                {
                    A[k] = offset[k];
                    k++;
                }
                z++;

            }
        }
        public double Prodotto_Somma_Minore(int[] dimMinore, int[] offset, Tensore TensorePiccolo)
        {
            int z = 0;
            int[] A = new int[offset.Length];
            double somma = 0;
            Array.Copy(offset, A, offset.Length);
            while (true)
            {
                //if (z>= Indice(dimMinore)) return MIN;
                if (!FuoriIndice(A)) somma += TensorePiccolo.array[z] * this[A];
                int k = Math.Min(dimMinore.Length - 1, offset.Length - 1);
                while (k >= 0 && A[k] == offset[k] + dimMinore[k] - 1) k--;
                if (k < 0) return somma;
                A[k]++;
                k++;
                while (k <= Math.Min(dimMinore.Length - 1, offset.Length - 1))
                {
                    A[k] = offset[k];
                    k++;
                }
                z++;

            }
        }

        public Tensore Fetta(int dimensione, int numeroFetta)
        {
            if (dimensione < 0) dimensione = dimensioni.Length - 1;
            if (dimensione == dimensioni.Length) return this;
            int[] offset = vettore<int>(dimensioni.Length, 0); offset[dimensione] = numeroFetta;
            int[] dim = Slice<int>(dimensioni); dim[dimensione] = 1;
            return Minore(dim, offset);
        }
        public void ModificaFetta(int dimensione, int numeroFetta, Tensore T)
        {
            int[] offset = vettore<int>(dimensioni.Length, 0); offset[dimensione] = numeroFetta;
            int[] dim = Slice<int>(dimensioni); dim[dimensione] = 1;
            ModificaMinore(dim, offset, T);
        }
        public Tensore Estrudi(int n)
        {
            Tensore RIS = new Tensore(Concatena<int>(dimensioni, new int[1] { n }));
            for (int i = 0; i < GetQuantitàElem(); i++)
            {
                for (int j=0; j<n; j++)
                {
                    RIS.array[j + i * n] = array[i];
                }
            }
            return RIS;
        }

        public Tensore Estendi(int n, int dim_da_estendere, double d)
        {
            if (n == 0) return Copia(this);
            int[] dimT = Slice<int>(dimensioni);
            if (dim_da_estendere >= dimensioni.Length) dimT = GetDimensioniEstese(dim_da_estendere + 1);
            dimT[dim_da_estendere] = n;
            Tensore T = new Tensore(dimT);
            T.Imposta(d);
            return Estendi(T);
        }


        public Tensore Estendi(int n, Tensore T, int dim_preferenziale = 0)
        {
            Tensore RIS = Copia(this);
            for (int i=0;i<n; i++)
            {
                RIS = RIS.Estendi(T, dim_preferenziale);
            }
            return RIS;
        }
        public Tensore Estendi(Tensore T, int dim_preferenziale = 0)
        {
            int dimensione_discordante = -1;
            int[] nuove_dim = new int[Math.Max(dimensioni.Length, T.dimensioni.Length)];
            for (int i=0;i< nuove_dim.Length; i++)
            {
                if (GetDimensione(i) != T.GetDimensione(i)) {
                    if (dimensione_discordante != -1) throw new ArgumentException("più di una dimensione discordante");
                    dimensione_discordante = i;
                }
            }
            if (dimensione_discordante == -1) dimensione_discordante = dim_preferenziale;
            
            for (int i=0; i< nuove_dim.Length; i++)
            {
                if (i != dimensione_discordante) nuove_dim[i] = GetDimensione(i);
                else nuove_dim[i] = GetDimensione(i)+T.GetDimensione(i);
            }
            Tensore RIS = new Tensore(nuove_dim);
            RIS[vettore<int>(nuove_dim.Length,0), GetDimensioniEstese(nuove_dim.Length)] = Copia(this);
            int[] offset = vettore<int>(nuove_dim.Length,0);
            offset[dimensione_discordante] = GetDimensione(dimensione_discordante);
            RIS[offset, T.GetDimensioniEstese(nuove_dim.Length)] = Copia(T);
            return RIS;
        }

        private void ModificaMinore(int[] dimMinore, int[] offset, Tensore T)
        {
            
            int z = 0;
            int[] A = new int[offset.Length];
            Array.Copy(offset, A, offset.Length);
            while (true)
            {
                //if (z>= Indice(dimMinore)) return MIN;
                if (!FuoriIndice(A)) this[A] = T.GetArray()[z];
                
                int k = dimMinore.Length - 1;
                while (k >= 0 && A[k] == offset[k] + dimMinore[k] - 1) k--;
                if (k < 0) return;
                A[k]++;
                k++;
                while (k <= dimMinore.Length - 1)
                {
                    A[k] = offset[k];
                    k++;
                }
                z++;

            }
        }

        public double Norma()
        {
            double sum = 0;
            for (int i = 0;i<GetQuantitàElem(); i++)
            {
                sum += Math.Pow(array[i],2);
            }
            return Math.Sqrt(sum);
        }
        private static void DimNonCoincidenti(Tensore T1, Tensore T2)
        {
            int dim = Dimensione(T1);
            int[] dim1 = GetDimensioniContratte(T1);
            int[] dim2 = GetDimensioniContratte(T2);
            for (int i = 0; i < dim; i++)
            {
                if (dim1[i] != dim2[i]) throw new ArgumentException("dimensioni non coincidenti");
            }
        }
        private static Tensore Somma(Tensore T1, Tensore T2)
        {
            DimNonCoincidenti(T1, T2);
            Tensore RIS = new Tensore(T1.GetDimensioni());
            for (int i = 0;i < T1.GetQuantitàElem();i++)
            {
                RIS.GetArray()[i] = T1.GetArray()[i]+T2.GetArray()[i];
            }
            return RIS;

        }
        public static Tensore operator +(Tensore T1, Tensore T2)
        {
            return Somma(T1, T2);
        }
        public static Tensore operator +(Tensore T1, double d)
        {
            Tensore RIS = new Tensore(T1.GetDimensioni());
            for (int i = 0; i < T1.GetQuantitàElem(); i++)
            {
                RIS.GetArray()[i] = T1.GetArray()[i] + d;
            }
            return RIS;
        }
        public static Tensore operator +(double d, Tensore T2)
        {
            return T2 + d;
        }
        public static Tensore operator -(Tensore T1)
        {
            return T1 * (-1);
        }
        public static Tensore operator -(Tensore T1, Tensore T2)
        {
            return T1+(-T2);
        }
        
        private static Tensore ProdottoHadamard(Tensore T1, Tensore T2)
        {
            DimNonCoincidenti(T1, T2);
            
            Tensore RIS = new Tensore(T1.dimensioni);
            for (int i = 0; i < T1.GetQuantitàElem(); i++)
            {
                RIS.GetArray()[i] = T1.GetArray()[i] * T2.GetArray()[i];
            }
            if (T1.dimensioni.Length < T2.dimensioni.Length) RIS.Ristruttura(T2.dimensioni);
                return RIS;

        }
        public static Tensore operator ^(Tensore T1, Tensore T2)
        {
            return ProdottoHadamard(T1, T2);
        }
        public int GetDimensione(int i)
        {
            if (i < 0) throw new ArgumentException("la dimensione negativa non esiste");
            else if (i >= dimensioni.Length) return 1;
            else return dimensioni[i];
        }

        public static int[] GetDimensioniContratte(Tensore T)
        {
            int dimeff = Dimensione(T);
            int[] RIS = new int[dimeff];
            for (int j=0; j < dimeff;j++) RIS[j] = T.dimensioni[j];
            return RIS;
        }
        public static V[] Slice<V>(V[] v, int a=0, int b=0)
        {
            if (b <= 0) b = v.Length + b;
            V[] RIS = new V[b - a];
            for (int j=a; j < b; j++)
            {
                RIS[j-a] = v[j];
            }
            return RIS;
        }
        public static V[] vettore<V>(int dim, V k)
        {
            V[] z = new V[dim];
            for (int i = 0; i < dim; i++)
            {
                z[i] = k;
            }
            return z;
        }
        
        private static Tensore RighePerColonne(Tensore T1, Tensore T2)
        {

            if (T1.dimensioni.Length == 1) { T1 = Ristruttura(T1, new int[] { 1, T1.GetDimensione(0) }); }
            if (T2.dimensioni.Length == 1) { T2 = Ristruttura(T2, new int[] { T2.GetDimensione(0),1 }); }
            Tensore RIS = new Tensore(new int[] { T1.GetDimensione(0), T2.GetDimensione(1) });
            for (int i = 0; i < T1.GetDimensione(0); i++)
            {
                for (int j = 0; j< T2.GetDimensione(1); j++) {
                    for (int k = 0; k < T2.GetDimensione(0); k++)
                    {
                        RIS[new int[] { i, j }] += T1[new int[] { i, k }] * T2[new int[] { k, j }];
                    }

                }
            }
            
            return RIS;
        }
        private static Tensore ProdottoExcel(Tensore T1, Tensore T2)
        {
            if (T1.array.Length == 1) { return T2 * T1.array[0]; }
            if (T2.array.Length == 1) { return T1 * T2.array[0]; }
            if (T1 == null || T2 == null) throw new ArgumentNullException("T1 e T2 non possono essere null");
            if (T1.GetDimensione(T1.dimensioni.Length - 1) != T2.GetDimensione(0)) throw new ArgumentException("ultima e prima dimensione non coimbaciano");
            if (T1.dimensioni.Length <= T2.dimensioni.Length && T2.dimensioni.Length <= 2) { return RighePerColonne(T1, T2); }
            Tensore RIS = null;
            for (int i = 0; i< T2.dimensioni[0]; i++) {
                int[] dimensioniFetta1 = new int[T1.dimensioni.Length], offsetFetta1 = new int[T1.dimensioni.Length], dimensioniFetta2 = new int[T2.dimensioni.Length], offsetFetta2 = new int[T2.dimensioni.Length];
                Array.Copy(T1.dimensioni, dimensioniFetta1, T1.dimensioni.Length);
                dimensioniFetta1[dimensioniFetta1.Length - 1] = 1;
                Array.Copy(T2.dimensioni, dimensioniFetta2, T2.dimensioni.Length);
                dimensioniFetta2[0] = 1;
                Array.Fill(offsetFetta1, 0); offsetFetta1[offsetFetta1.Length-1] = i;
                Array.Fill(offsetFetta2, 0); offsetFetta2[0] = i;
                Tensore Min1 = T1.Minore(dimensioniFetta1, offsetFetta1);
                Min1.dimensioni = Slice<int>(Min1.dimensioni, 0,-1);
                Tensore Min2 = T2.Minore(dimensioniFetta2, offsetFetta2);
                Min2.dimensioni = Slice<int>(Min2.dimensioni,1);
                if (RIS == null) RIS = ProdottoGeneratore(Min1, Min2);
                else RIS += ProdottoGeneratore(Min1, Min2);
            }
            return RIS;
        }

        public static Tensore operator *(Tensore T1, Tensore T2)
        {
            return ProdottoExcel(T1, T2);
        }
        public static Tensore operator *(double d, Tensore T1)
        {
            Tensore RIS = Copia(T1);
            for (int i = 0; i < T1.GetArray().Length; i++)
            {
                RIS.GetArray()[i] *= d;
            }
            return RIS;
        }
        public static Tensore operator *(Tensore T1, double d)
        {
            return d * T1;
        }
        public static Tensore operator /(Tensore T1, double d)
        {
            return (1/d) * T1;
        }

        public static int Dimensione (Tensore T)
        {
            int RIS = T.GetDimensioni().Length;
            int conto = 0;
            for (int i = T.GetDimensioni().Length-1; i >=0; i--)
            {
                if (T.GetDimensione(i) == 1) conto++;
                else break;
            }
            RIS -= conto; 
            return RIS;
        }
        public static V [] Concatena<V>(V[] v1, V[] v2)
        {
            V[] RIS = new V[v1.Length+v2.Length];
            for (int i = 0;i < RIS.Length; i++)
            {
                if (i<v1.Length) RIS[i] = v1[i];
                else RIS[i] = v2[i-v1.Length];
            }
            return RIS;
        }
        public static bool VettoriUguali<V>(V[] v1, V[] v2)
        {
            if (v1 == null || v2 == null || v1.Length!=v2.Length) return false;
            for (int i = 0;i< v1.Length; i++)
            {
                if (!v1[i].Equals(v2[i])) return false;
            }
            return true;
        }
        public static Tensore ProdottoGeneratore(Tensore T1, Tensore T2)
        {
            int[] dimensioniRIS = new int[Dimensione(T1) + Dimensione(T2)];
            double[] arrayRIS = new double[T1.GetQuantitàElem() * T2.GetQuantitàElem()];
            dimensioniRIS = Concatena<int>(T1.dimensioni,T2.dimensioni);
            int j = 0;
            for (int z1 = 0; z1<T1.GetQuantitàElem(); z1++)
            {
                for (int z2 = 0; z2 < T2.GetQuantitàElem(); z2++)
                {
                    arrayRIS[j] = T1.GetArray()[z1] * T2.GetArray()[z2];
                    j++;
                }
            }
           
            return new Tensore(arrayRIS, dimensioniRIS);
        }

        private static int ProdottoComulativo(int[] A, int i)
        {
            int RIS = 1;
            for (int k=i; k<A.Length; k++) RIS *= A[k];
            return RIS;
        }
        public int[] Indici(int indice)
        {
            int[] RIS = new int[dimensioni.Length];
            for (int i = 0;i<dimensioni.Length;i++)
            {
                RIS[i] = indice/ProdottoComulativo(dimensioni, i+1);
                indice%=ProdottoComulativo(dimensioni, i+1);
            }
            return RIS;
        }
        public int[] IndiciEstesi(int i, Tensore T) // indice di matrice [2 3] diventa se ha in input un Tensore 3D [2 3 0]
        {
            if (T.dimensioni.Length < dimensioni.Length) throw new ArgumentException("T deve avere più dimensioni");
            int[] dim = Tensore.Concatena<int>(Indici(i), Tensore.vettore<int>(T.dimensioni.Length - dimensioni.Length, 0));
            return dim;
        }

        private static Tensore Convoluzione(Tensore T1, Tensore T2)
        {
            Tensore RIS = Copia(T1);
            for (int i = 0; i < T1.dimensioni.Length; i++)
            {
                RIS.GetDimensioni()[i] = RIS.GetDimensione(i) - T2.GetDimensione(i) + 1;
                if (RIS.GetDimensioni()[i] < 0) throw new Exception("Dimensione negativa");
            }
            RIS.dimensioni = GetDimensioniContratte(RIS);
            RIS.array = new double[RIS.GetQuantitàElem()];

            for (int i = 0; i<RIS.GetQuantitàElem(); i++)
            {

                RIS.array[i] = T1.Prodotto_Somma_Minore(T2.GetDimensioni(), RIS.IndiciEstesi(i,T1), T2);
                
            }
            return RIS;
        }

        public static Tensore operator &(Tensore T1, Tensore T2)
        {
            int i = 0;
            while (T1.GetDimensione(i) == T2.GetDimensione(i) && (T1.GetDimensione(i)!=1)) i++;
            if (T1.GetDimensione(i) > T2.GetDimensione(i)) return Convoluzione(T1, T2);
            else return Convoluzione(T2, T1);
        }

        private static Tensore ConvoluzioneTotale(Tensore T1, Tensore T2)
        {
            Tensore RIS = Copia(T1);
            for (int i = 0; i < RIS.GetQuantitàElem(); i++)
            {
                RIS.array[i] = T1.Prodotto_Somma_Minore(T2.GetDimensioni(), RIS.Indici(i),T2);
            }
            return RIS;
        }
        public static Tensore operator |(Tensore T1, Tensore T2)
        {
            int i = 0;
            while (T1.GetDimensione(i) == T2.GetDimensione(i) && (T1.GetDimensione(i) != 1)) i++;
            if (T1.GetDimensione(i) > T2.GetDimensione(i)) return ConvoluzioneTotale(T1, T2);
            else return ConvoluzioneTotale(T2, T1);
        }

        public void Ristruttura(int[] nuovadimensione) //numero di elementi deve rimanere invariato!
        {
            if (GetQuantitàElem(nuovadimensione) != GetQuantitàElem()) throw new ArgumentException("E' cambiato il numero di elementi infatti hai un nuovo numero di elementi pari a " + GetQuantitàElem(nuovadimensione).ToString() + " contro il numero di elementi attuali " + GetQuantitàElem().ToString());
            else dimensioni = nuovadimensione;
        }
        public static Tensore Ristruttura(Tensore T, int[] nuovadimensione) //numero di elementi deve rimanere invariato!
        {
            if (GetQuantitàElem(nuovadimensione) != T.GetQuantitàElem()) throw new ArgumentException("E' cambiato il numero di elementi infatti hai un nuovo numero di elementi pari a " + GetQuantitàElem(nuovadimensione).ToString() + " contro il numero di elementi attuali " + T.GetQuantitàElem().ToString());
            else
            {
                Tensore RIS = Copia(T);
                RIS.dimensioni=nuovadimensione;
                return RIS;
            }
        }
        public void Ristruttura(Tensore T) //numero di elementi deve rimanere invariato!
        {
            if (GetQuantitàElem(T.dimensioni) != GetQuantitàElem()) throw new ArgumentException("E' cambiato il numero di elementi infatti hai un nuovo numero di elementi pari a " + GetQuantitàElem(T.dimensioni).ToString() + " contro il numero di elementi attuali " + GetQuantitàElem().ToString());
            else dimensioni = T.dimensioni;
        }
        public static double SommaInterna(Tensore T1) {
            double somma = 0;
            for (int i=0;i<T1.GetArray().Length;i++)
            {
                somma += T1.GetArray()[i];
            }
            return somma;
        }
        public static Tensore Copia(Tensore T)
        {
            if (T == null) return null;
            int[] dimensioniCopia = new int[T.GetDimensioni().Length];
            Array.Copy(T.GetDimensioni(), dimensioniCopia, dimensioniCopia.Length);
            double[] arrayCopia = new double[T.GetArray().Length];
            Array.Copy(T.GetArray(), arrayCopia, arrayCopia.Length);
            return new Tensore(arrayCopia, dimensioniCopia);
        }

        public void Imposta(double d)
        {
            for (int i=0;i<GetQuantitàElem(); i++) { array[i]= d; }
        }

        public static string StampaVet<V>(V[] A, string s="")
        {
            
            for (int i=0; i<A.Length; i++)
            {
                s += A[i] + "       ";
            }
            return s;
        }

        override public string ToString()
        {
            string s = "";
            for (int i=0;i<GetQuantitàElem(); i++)
            {
                for (int j=dimensioni.Length-1; j >= 0; j--)
                {
                    if (Indici(i)[j] == 0) s += " [";
                    else break;
                }
                s += " " + array[i] + " ";
                for (int j= dimensioni.Length-1; j>=0; j--)
                {
                    if (Indici(i)[j] == dimensioni[j] - 1) s += " ]";
                    else break;
                }
            }
            return s;
        }

        public void ValoriACaso(double min = 0, double max = 1)
        {
            for (int i=0;i<GetQuantitàElem(); i++)
            {
                array[i] = Sorte.ACaso(min, max);
            }
        }
        public static Tensore Trasponi(Tensore T)
        {
            if (T.dimensioni.Length != 2) throw new ArgumentException("l'argomento non è una matrice");
            Tensore RIS = Copia(T);
            int temp = RIS.dimensioni[0];
            RIS.dimensioni[0] = RIS.dimensioni[1];
            RIS.dimensioni[1] = temp;
            return RIS;
        }
        public static double Max(Tensore T)
        {
            double max = -99999999;
            for (int i = 0; i < T.GetQuantitàElem(); i++) { 
                if (T.array[i] > max) { 
                    max = T.array[i]; 
                } 
            }
            return max;
        }
        public static double Max(Tensore T, out int[] posizioneMax)
        {
            double max = -99999999;
            posizioneMax = T.Indici(0);
            for (int i = 0; i < T.GetQuantitàElem(); i++)
            {
                if (T.array[i] > max)
                {
                    max = T.array[i]; posizioneMax = T.Indici(i);
                }
            }
            return max;
        }

        public override bool Equals(object? obj)
        {
            Tensore T = (Tensore)obj;
            return VettoriUguali<int>(GetDimensioniContratte(this), GetDimensioniContratte(T)) && VettoriUguali<double>(this.array, T.array);
        }
     
        public static void Attendi(int n)
        {
            int k = 0;
            for (int i=0;i<n*1000000000;i++)
            {
                k++;
            }
        }
    }
}
