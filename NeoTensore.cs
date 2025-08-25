using RaffinazioneDati;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reti_Neurali
{
    public class NeoTensore //Console.WriteLine
    {
        public Vettore array;
        public int[] dimensioni;
        

        public NeoTensore(Vettore array, int[] dimensioni)
        {
            
            this.array = array;
            this.dimensioni = dimensioni;
        }
        public NeoTensore(NeoTensore T)
        {
            
            this.array = new Vettore(T.GetQuantitàElem(),T.array.precisione);
            this.dimensioni = new int[T.dimensioni.Length];
            Array.Copy(T.dimensioni, dimensioni, dimensioni.Length);
        }
        public NeoTensore(Tensore T, int precisione=1)
        {

            this.array = new Vettore(T.array, precisione);
            this.dimensioni = new int[T.dimensioni.Length];
            Array.Copy(T.dimensioni, dimensioni, dimensioni.Length);
        }
        public NeoTensore(double[] a, int[] dimensioni, int precisione = 1)
        {

            this.array = new Vettore(a, precisione);
            this.dimensioni = dimensioni;
            
        }
        public NeoTensore(int[] dimensioni, int precisione=1)
        {
            
            this.dimensioni = dimensioni;
            this.array = new Vettore(GetQuantitàElem(), 0,precisione);
        }
        public int GetQuantitàElem()
        {
            int elementi_totali = 1;
            for (int i = 0; i < dimensioni.Length; i++) { elementi_totali *= dimensioni[i]; }
            return elementi_totali;
        }
        public int GetPrecisione()
        {
            return array.precisione;
        }
        public static int GetQuantitàElem(params int[] dimensioni)
        {
            int elementi_totali = 1;
            for (int i = 0; i < dimensioni.Length; i++) { elementi_totali *= dimensioni[i]; }
            return elementi_totali;
        }
        public Vettore GetArray() { return array; }

        public int[] GetDimensioni() { return dimensioni; }
        public int[] GetDimensioniEstese(int n)
        {
            if (n < GetDimensioni().Length) throw new ArgumentException("n deve essere maggiore");
            return Tensore.Concatena<int>(dimensioni, Tensore.vettore<int>(n - GetDimensioni().Length, 1));
        }


        public int Indice(params int[] indici)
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
        private double GetElem(params int[] indici)
        {

            return array[Indice(indici)];
        }
        public double this[params int[] indici]
        {
            get => GetElem(indici);
            set => array[Indice(indici)] = value;
        }
        public NeoTensore this[int[] offset, int[] dim]
        {
            get => Minore(dim, offset);
            set => ModificaMinore(dim, offset, value);
        }
        public NeoTensore this[int dimensione, int numeroFetta]
        {
            get => Fetta(dimensione, numeroFetta);
            set => ModificaFetta(dimensione, numeroFetta, value);
        }
        public bool FuoriIndice(params int[] indici)
        {
            bool fuori = false;
            for (int i = 0; i < dimensioni.Length; i++)
            {
                fuori = fuori || indici[i] >= dimensioni[i] || indici[i] < 0;
            }
            return fuori;
        }
        public NeoTensore Minore(int[] dimMinore, int[] offset)
        {

            NeoTensore MIN = new NeoTensore(dimMinore, GetPrecisione());
            
            int[] A = new int[offset.Length];
            Array.Copy(offset, A, offset.Length);
            int p = 0;
            while (true)
            {
                //if (z>= Indice(dimMinore)) return MIN;

                Vettore V;
                int inizio = Indice(A);
                int fine = inizio + dimMinore[^1];
                if ( FuoriIndice(Tensore.Concatena(Tensore.Slice<int>(A,0,-1) , new int[] {0})) )
                {
                    V = new Vettore(dimMinore[^1], 0,1);
                    //Console.WriteLine("A "+V);
                }
                else if (offset[^1] < 0)
                {
                    int sforamento = -offset[^1];
                    int z = Indice(Tensore.Concatena(Tensore.Slice<int>(A, 0, -1), new int[] { 0 }));
                    if (offset[^1] + dimMinore[^1]<0) fine = z;
                    else fine = z + offset[^1] + dimMinore[^1];
                    V = Vettore.Concatena(new Vettore(sforamento,0,1),this.array[z, fine]);
                    //Console.WriteLine("B "+V);
                }
                else if (offset[offset.Length - 1] + dimMinore[dimMinore.Length - 1] > GetDimensione(dimensioni.Length - 1))
                {
                    int sforamento = fine - GetDimensione(dimensioni.Length - 1);
                    fine = GetDimensione(dimensioni.Length - 1);
                    V = Vettore.Concatena(this.array[inizio, fine], new Vettore(sforamento,0,1));
                    //Console.WriteLine("C "+V);
                }
                else
                {
                    V = this.array[inizio, fine];
                    //Console.WriteLine("D " + V);
                }
                
                    
                MIN.GetArray()[p,p+V.GetDimensione()] = V; p += V.GetDimensione();

                if (dimMinore.Length - 2 < 0 || offset.Length - 2 < 0) { MIN.array.Comprimi(); return MIN; }
                int k = Math.Min(dimMinore.Length - 2, offset.Length - 2);
                while (k >= 0 && A[k] == offset[k] + dimMinore[k] - 1) k--;
                if (k < 0) { MIN.array.Comprimi(); return MIN; }
                A[k]++;
                k++;
                while (k <= Math.Min(dimMinore.Length - 2, offset.Length - 2))
                {
                    A[k] = offset[k];
                    k++;
                }
                

            }
        }
        private void ModificaMinore(int[] dimMinore, int[] offset, NeoTensore T)
        {

            if (dimensioni.Length>T.dimensioni.Length) T.Ristruttura(T.GetDimensioniEstese(dimensioni.Length));
            else if (dimensioni.Length < T.dimensioni.Length) Ristruttura(T.GetDimensioniEstese(T.dimensioni.Length));
            int[] A = new int[offset.Length];
            Array.Copy(offset, A, offset.Length);
            int p = 0;
            while (true)
            {
                //if (z>= Indice(dimMinore)) return MIN;

                Vettore V;
                int inizio = Indice(A);
                int fine = inizio + dimMinore[^1];
                if (FuoriIndice(Tensore.Concatena(Tensore.Slice<int>(A, 0, -1), new int[] { 0 })))
                {
                    continue;
                }
                else if (offset[^1] < 0)
                {
                    int sforamento = -offset[^1];
                    int z = Indice(Tensore.Concatena(Tensore.Slice<int>(A, 0, -1), new int[] { 0 }));
                    if (offset[^1] + dimMinore[^1] < 0) continue; //niente viene modificato
                    else fine = z + offset[^1] + dimMinore[^1];
                    this.array[z, fine] = T.array[sforamento + p, p + dimMinore[^1]];
                    //Console.WriteLine("B "+V);
                }
                else if (offset[offset.Length - 1] + dimMinore[dimMinore.Length - 1] > GetDimensione(dimensioni.Length - 1))
                {
                    int sforamento = fine - GetDimensione(dimensioni.Length - 1);
                    fine = GetDimensione(dimensioni.Length - 1);
                    this.array[inizio, fine] = T.array[0, fine - inizio];
                    //Console.WriteLine("C "+V);
                }
                else
                {
                    this.array[inizio, fine] = T.array[p, p + dimMinore[^1]]; ;
                    //Console.WriteLine("D " + V);
                }

                p += dimMinore[^1];



                if (dimMinore.Length - 2 < 0 || offset.Length - 2 < 0) { T.Ristruttura(GetDimensioniContratte(T)); return; }
                int k = Math.Min(dimMinore.Length - 2, offset.Length - 2);
                while (k >= 0 && A[k] == offset[k] + dimMinore[k] - 1) k--;
                if (k < 0) { T.Ristruttura(GetDimensioniContratte(T)); return; }
                A[k]++;
                k++;
                while (k <= Math.Min(dimMinore.Length - 2, offset.Length - 2))
                {
                    A[k] = offset[k];
                    k++;
                }


            }
        }
        public NeoTensore Fetta(int dimensione, int numeroFetta)
        {
            int[] offset = Tensore.vettore<int>(dimensioni.Length, 0); offset[dimensione] = numeroFetta;
            int[] dim = Tensore.Slice<int>(dimensioni); dim[dimensione] = 1;
            return Minore(dim, offset);
        }
        public void ModificaFetta(int dimensione, int numeroFetta, NeoTensore T)
        {
            int[] offset = Tensore.vettore<int>(dimensioni.Length, 0); offset[dimensione] = numeroFetta;
            int[] dim = Tensore.Slice<int>(dimensioni); dim[dimensione] = 1;
            ModificaMinore(dim, offset, T);
        }
        public NeoTensore Estrudi(int n)
        {
            NeoTensore RIS = Copia(this);
            RIS.dimensioni = Tensore.Concatena<int>(RIS.dimensioni, new int[] {n});
            for (int i = 0; i < RIS.array.GetL().Count; i++)
            {
                RIS.array.GetL()[i].indicefinale *= n;
            }
            return RIS;
        }

        public NeoTensore Estendi(int n, int dim_da_estendere, double d)
        {
            if (n == 0) return Copia(this);
            int[] dimT = Tensore.Slice<int>(dimensioni);
            if (dim_da_estendere >= dimensioni.Length) dimT = GetDimensioniEstese(dim_da_estendere + 1);
            dimT[dim_da_estendere] = n;
            NeoTensore T = new NeoTensore(dimT, GetPrecisione());
            T.Imposta(d);
            return Estendi(T);
        }

        public NeoTensore Estendi(int n, NeoTensore T, int dim_preferenziale = 0)
        {
            NeoTensore RIS = Copia(this);
            for (int i = 0; i < n; i++)
            {
                RIS = RIS.Estendi(T, dim_preferenziale);
            }
            return RIS;
        }
        public NeoTensore Estendi(NeoTensore T, int dim_preferenziale = 0)
        {
            int dimensione_discordante = -1;
            int[] nuove_dim = new int[Math.Max(dimensioni.Length, T.dimensioni.Length)];
            for (int i = 0; i < nuove_dim.Length; i++)
            {
                if (GetDimensione(i) != T.GetDimensione(i))
                {
                    if (dimensione_discordante != -1) throw new ArgumentException("più di una dimensione discordante");
                    dimensione_discordante = i;
                }
            }
            if (dimensione_discordante == -1) dimensione_discordante = dim_preferenziale;

            for (int i = 0; i < nuove_dim.Length; i++)
            {
                if (i != dimensione_discordante) nuove_dim[i] = GetDimensione(i);
                else nuove_dim[i] = GetDimensione(i) + T.GetDimensione(i);
            }
            NeoTensore RIS = new NeoTensore(nuove_dim, GetPrecisione());
            RIS[Tensore.vettore<int>(nuove_dim.Length, 0), GetDimensioniEstese(nuove_dim.Length)] = Copia(this);
            int[] offset = Tensore.vettore<int>(nuove_dim.Length, 0);
            offset[dimensione_discordante] = GetDimensione(dimensione_discordante);
            RIS[offset, T.GetDimensioniEstese(nuove_dim.Length)] = Copia(T);
            return RIS;
        }



        public double Norma()
        {
            double sum = 0;
            double somma = (array ^ 2).SommaInterna();
            return Math.Sqrt(sum);
        }
        private static void DimNonCoincidenti(NeoTensore T1, NeoTensore T2)
        {
            int dim = Dimensione(T1);
            int[] dim1 = GetDimensioniContratte(T1);
            int[] dim2 = GetDimensioniContratte(T2);
            for (int i = 0; i < dim; i++)
            {
                if (dim1[i] != dim2[i]) throw new ArgumentException("dimensioni non coincidenti");
            }
        }
        private static NeoTensore Somma(NeoTensore T1, NeoTensore T2)
        {
            DimNonCoincidenti(T1, T2);
            NeoTensore RIS = new NeoTensore(T1.GetDimensioni(), Math.Max(T1.GetPrecisione(), T2.GetPrecisione()));
            RIS.array = T1.GetArray() + T2.GetArray();
            return RIS;

        }
        public static NeoTensore operator +(NeoTensore T1, NeoTensore T2)
        {
            return Somma(T1, T2);
        }
        public static NeoTensore operator +(NeoTensore T1, double d)
        {
            NeoTensore RIS = new NeoTensore(T1.GetDimensioni(), T1.GetPrecisione());
            RIS.array = T1.GetArray()+d;
            return RIS;
        }
        public static NeoTensore operator +(double d, NeoTensore T2)
        {
            return T2 + d;
        }
        public static NeoTensore operator -(NeoTensore T1)
        {
            return T1 * (-1);
        }
        public static NeoTensore operator -(NeoTensore T1, NeoTensore T2)
        {
            return T1 + (-T2);
        }

        private static NeoTensore ProdottoHadamard(NeoTensore T1, NeoTensore T2)
        {
            DimNonCoincidenti(T1, T2);

            NeoTensore RIS = new NeoTensore(T1.dimensioni, T1.GetPrecisione());

            RIS.array = T1.array * T2.array;
            
            if (T1.dimensioni.Length < T2.dimensioni.Length) RIS.Ristruttura(T2.dimensioni);
            return RIS;

        }
        public static NeoTensore operator ^(NeoTensore T1, NeoTensore T2)
        {
            return ProdottoHadamard(T1, T2);
        }
        public int GetDimensione(int i)
        {
            if (i < 0) throw new ArgumentException("la dimensione negativa non esiste");
            else if (i >= dimensioni.Length) return 1;
            else return dimensioni[i];
        }

        public static int[] GetDimensioniContratte(NeoTensore T)
        {
            int dimeff = Dimensione(T);
            int[] RIS = new int[dimeff];
            for (int j = 0; j < dimeff; j++) RIS[j] = T.dimensioni[j];
            if (RIS.Length == 0) return new int[] { 1 };
            return RIS;
        }


        private static NeoTensore ProdottoExcel(NeoTensore T1, NeoTensore T2)
        {
            if (T1 == null || T2 == null) throw new ArgumentNullException("T1 e T2 non possono essere null");
            if (T1.GetDimensione(T1.dimensioni.Length - 1) != T2.GetDimensione(0)) throw new ArgumentException("ultima e prima dimensione non coimbaciano");
            NeoTensore RIS = null;
            for (int i = 0; i < T2.dimensioni[0]; i++)
            {
                int[] dimensioniFetta1 = new int[T1.dimensioni.Length], offsetFetta1 = new int[T1.dimensioni.Length], dimensioniFetta2 = new int[T2.dimensioni.Length], offsetFetta2 = new int[T2.dimensioni.Length];
                Array.Copy(T1.dimensioni, dimensioniFetta1, T1.dimensioni.Length);
                dimensioniFetta1[dimensioniFetta1.Length - 1] = 1;
                Array.Copy(T2.dimensioni, dimensioniFetta2, T2.dimensioni.Length);
                dimensioniFetta2[0] = 1;
                Array.Fill(offsetFetta1, 0); offsetFetta1[offsetFetta1.Length - 1] = i;
                Array.Fill(offsetFetta2, 0); offsetFetta2[0] = i;
                NeoTensore Min1 = T1.Minore(dimensioniFetta1, offsetFetta1);
                Min1.dimensioni = Tensore.Slice<int>(Min1.dimensioni, 0, -1);
                NeoTensore Min2 = T2.Minore(dimensioniFetta2, offsetFetta2);
                Min2.dimensioni = Tensore.Slice<int>(Min2.dimensioni, 1);
                if (RIS == null) RIS = ProdottoGeneratore(Min1, Min2);
                else RIS += ProdottoGeneratore(Min1, Min2);
            }
            return RIS;
        }

        public static NeoTensore operator *(NeoTensore T1, NeoTensore T2)
        {
            return ProdottoExcel(T1, T2);
        }
        public static NeoTensore operator *(double d, NeoTensore T1)
        {
            NeoTensore RIS = Copia(T1);
            for (int i = 0; i < T1.GetArray().GetDimensione(); i++)
            {
                RIS.GetArray()[i] *= d;
            }
            return RIS;
        }
        public static NeoTensore operator *(NeoTensore T1, double d)
        {
            return d * T1;
        }
        public static NeoTensore operator /(NeoTensore T1, double d)
        {
            return (1 / d) * T1;
        }

        public static int Dimensione(NeoTensore T)
        {
            int RIS = T.GetDimensioni().Length;
            int conto = 0;
            for (int i = T.GetDimensioni().Length - 1; i >= 0; i--)
            {
                if (T.GetDimensione(i) == 1) conto++;
                else break;
            }
            RIS -= conto;
            return RIS;
        }
        
        public static NeoTensore ProdottoGeneratore(NeoTensore T1, NeoTensore T2)
        {
            int[] dimensioniRIS = new int[Dimensione(T1) + Dimensione(T2)];
            
            Vettore arrayRIS = new Vettore(T1.GetQuantitàElem() * T2.GetQuantitàElem(), T1.GetPrecisione());
            
            dimensioniRIS = Tensore.Concatena<int>(T1.dimensioni, T2.dimensioni);
            
            if (T1.GetPrecisione() < T2.GetPrecisione())
            {
                int j = T2.GetQuantitàElem();
                for (int z1 = 0; z1 < T1.GetQuantitàElem(); z1++)
                {
                    arrayRIS[j - T2.GetQuantitàElem(), j] = T1.GetArray()[z1] * T2.GetArray();
                    j += T2.GetQuantitàElem();

                }
            }
            else
            {
                int j = T1.GetQuantitàElem();
                for (int z2 = 0; z2 < T2.GetQuantitàElem(); z2++)
                {
                    arrayRIS[j - T1.GetQuantitàElem(), j] = T1.GetArray() * T2.GetArray()[z2];
                    j += T1.GetQuantitàElem();

                }
            }

            return new NeoTensore(arrayRIS, dimensioniRIS);
        }

        private static int ProdottoComulativo(int[] A, int i)
        {
            int RIS = 1;
            for (int k = i; k < A.Length; k++) RIS *= A[k];
            return RIS;
        }
        public int[] Indici(int indice)
        {
            int[] RIS = new int[dimensioni.Length];
            for (int i = 0; i < dimensioni.Length; i++)
            {
                RIS[i] = indice / ProdottoComulativo(dimensioni, i + 1);
                indice %= ProdottoComulativo(dimensioni, i + 1);
            }
            return RIS;
        }
        public int[] IndiciEstesi(int i, NeoTensore T) // indice di matrice [2 3] diventa se ha in input un NeoTensore 3D [2 3 0]
        {
            if (T.dimensioni.Length < dimensioni.Length) throw new ArgumentException("T deve avere più dimensioni");
            int[] dim = Tensore.Concatena<int>(Indici(i), Tensore.vettore<int>(T.dimensioni.Length - dimensioni.Length, 0));
            return dim;
        }

        private static NeoTensore Convoluzione(NeoTensore T1, NeoTensore T2)
        {
            NeoTensore RIS = Copia(T1);
            for (int i = 0; i < T1.dimensioni.Length; i++)
            {
                RIS.GetDimensioni()[i] = RIS.GetDimensione(i) - T2.GetDimensione(i) + 1;
                if (RIS.GetDimensioni()[i] < 0) throw new Exception("Dimensione negativa");
            }
            RIS.dimensioni = GetDimensioniContratte(RIS);
            RIS.array = new Vettore(RIS.GetQuantitàElem(), T1.GetPrecisione());

            for (int i = 0; i < RIS.GetQuantitàElem(); i++)
            {
                RIS.array[i] = SommaInterna(T1.Minore(T2.GetDimensioni(), RIS.IndiciEstesi(i, T1)) ^ T2);
                Console.WriteLine("progresso: " + i + "/" + RIS.GetQuantitàElem());
                
            }
            RIS.array.Comprimi();
            return RIS;
        }

        public static NeoTensore operator &(NeoTensore T1, NeoTensore T2)
        {
            int i = 0;
            while (T1.GetDimensione(i) == T2.GetDimensione(i) && (T1.GetDimensione(i) != 1)) i++;
            if (T1.GetDimensione(i) > T2.GetDimensione(i)) return Convoluzione(T1, T2);
            else return Convoluzione(T2, T1);
        }

        private static NeoTensore ConvoluzioneTotale(NeoTensore T1, NeoTensore T2)
        {
            NeoTensore RIS = Copia(T1);
            for (int i = 0; i < RIS.GetQuantitàElem(); i++)
            {
                RIS.array[i] = SommaInterna(T1.Minore(T2.GetDimensioni(), RIS.Indici(i)) ^ T2);
                
            }
            RIS.array.Comprimi();
            return RIS;
        }
        public static NeoTensore operator |(NeoTensore T1, NeoTensore T2)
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
        public void Ristruttura(NeoTensore T) //numero di elementi deve rimanere invariato!
        {
            if (GetQuantitàElem(T.dimensioni) != GetQuantitàElem()) throw new ArgumentException("E' cambiato il numero di elementi infatti hai un nuovo numero di elementi pari a " + GetQuantitàElem(T.dimensioni).ToString() + " contro il numero di elementi attuali " + GetQuantitàElem().ToString());
            else dimensioni = T.dimensioni;
        }
        public static double SommaInterna(NeoTensore T1)
        {
            return T1.array.SommaInterna();
        }
        public static NeoTensore Copia(NeoTensore T)
        {
            if (T == null) return null;
            int[] dimensioniCopia = new int[T.GetDimensioni().Length];
            Array.Copy(T.GetDimensioni(), dimensioniCopia, dimensioniCopia.Length);
            
            Vettore arrayCopia = new Vettore(T.array);
            return new NeoTensore(arrayCopia, dimensioniCopia);
        }

        public void Imposta(double d)
        {
             array = new Vettore(GetQuantitàElem(),d);
        }

        public static string StampaVet<V>(V[] A, string s = "")
        {

            for (int i = 0; i < A.Length; i++)
            {
                s += A[i] + "       ";
            }
            return s;
        }

        override public string ToString()
        {
            string s = "";
            int ultimaDim = GetDimensione(dimensioni.Length - 1);
            for (int i = 0; i < GetQuantitàElem(); i+=ultimaDim)
            {
                for (int j = dimensioni.Length - 2; j >= 0; j--)
                {
                    if (Indici(i)[j] == 0) s += " [";
                    else break;
                }
                s += array[i, i+ultimaDim].ToString(); //ha le parentesi quadre incluse
                for (int j = dimensioni.Length - 2; j >= 0; j--)
                {
                    if (Indici(i)[j] == dimensioni[j] - 1) s += "] ";
                    else break;
                }
            }
            return s;
        }
        public void Stampa(string s="\n")
        {
            Console.WriteLine(s);
            int ultimaDim = GetDimensione(dimensioni.Length - 1);
            for (int i = 0; i < GetQuantitàElem(); i += ultimaDim)
            {
                for (int j = dimensioni.Length - 2; j >= 0; j--)
                {
                    if (Indici(i)[j] == 0) Console.Write(" [");
                    else break;
                }
                Console.Write(array[i, i + ultimaDim].ToString()); //ha le parentesi quadre incluse
                for (int j = dimensioni.Length - 2; j >= 0; j--)
                {
                    if (Indici(i)[j] == dimensioni[j] - 1) Console.Write(" ]");
                    else break;
                }
            }
            
        }


        public void ValoriACaso(double min = 0, double max = 1)
        {
            for (int i = dimensioni[^1]; i <= GetQuantitàElem(); i += dimensioni[^1])
            {
                
                array[i- dimensioni[^1],i] = new Vettore(dimensioni[^1],Sorte.ACaso(min, max), GetPrecisione());
            }
        }
        public static NeoTensore Trasponi(NeoTensore T)
        {
            if (T.dimensioni.Length != 2) throw new ArgumentException("l'argomento non è una matrice");
            NeoTensore RIS = Copia(T);
            int temp = RIS.dimensioni[0];
            RIS.dimensioni[0] = RIS.dimensioni[1];
            RIS.dimensioni[1] = temp;
            return RIS;
        }
        public static double Max(NeoTensore T)
        {
            double max = -99999999;
            for (int i = 0; i < T.GetQuantitàElem(); i++)
            {
                if (T.array[i] > max)
                {
                    max = T.array[i];
                }
            }
            return max;
        }
        public static double Max(NeoTensore T, out int[] posizioneMax)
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
            NeoTensore T = (NeoTensore)obj;
            return Tensore.VettoriUguali<int>(GetDimensioniContratte(this), GetDimensioniContratte(T)) && array.Equals(T.array);
        }

        public static void Attendi(int n)
        {
            int k = 0;
            for (int i = 0; i < n * 1000000000; i++)
            {
                k++;
            }
        }
        public int ElementiRisparmiati() { return array.ElementiRisparmiati(); }
        public void SuperComprimi(double errore) { array.SuperComprimi(errore); }
    }

}
