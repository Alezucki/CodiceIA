using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reti_Neurali
{
    //this[int i, int j]
        public class Matrice
        {
            public int r;
            public int c;
            public double[,] matrice; // Corrected: Rectangular array


            public Matrice(int r, int c)
            {
                this.r = r;
                this.c = c;
                this.matrice = new double[r, c]; // Corrected: Rectangular array instantiation

            }
            public Matrice(Matrice M, double d)
            {
                this.r = M.r;
                this.c = M.c;
                this.matrice = new double[M.r, M.c]; // Corrected: Rectangular array instantiation
                this.Inizializza(d);
            }
            public Matrice(int r, int c, double valore)
            {
                this.r = r;
                this.c = c;
                this.matrice = new double[r, c]; // Corrected: Rectangular array instantiation
                this.Inizializza(valore);

            }
            public Matrice(double[,] matrice)
            {
                this.r = matrice.GetLength(0);
                this.c = matrice.GetLength(1);
                this.matrice = matrice;
            }

            public static double SommaInterna(Matrice M)
            {
                double somma = 0;
                for (int i = 0; i < M.r; i++)
                {
                    for (int j = 0; j < M.c; j++)
                    {
                        somma += M[i, j];
                    }
                }
                return somma;
            }

            public Matrice Minore(int i, int j, int dimr, int dimc)
            {
                Matrice RIS = new Matrice(dimr, dimc);

                for (int k = 0; k < Math.Abs(dimr); k++)
                {
                    for (int l = 0; l < Math.Abs(dimc); l++)
                    {
                        int k1 = k * (dimr / Math.Abs(dimr));
                        int l1 = k * (dimc / Math.Abs(dimc));
                        if (i + k1 < r && j + l1 < c && i + k1 >= 0 && j + l1 >= 0) RIS[k, l] = this[i + k1, j + l1];
                        else RIS[k, l] = 0;
                    }
                }
                return RIS;
            }
            public Matrice Convoluzione(Matrice Filtro)
            {
                Matrice RIS = new Matrice(this.r - Filtro.r + 1, this.c - Filtro.c + 1);
                for (int i = 0; i < RIS.r; i++)
                {
                    for (int j = 0; j < RIS.c; j++)
                    {
                        RIS[i, j] = SommaInterna(Minore(i, j, Filtro.r, Filtro.c) ^ Filtro);
                    }
                }
                return RIS;
            }
            public static Matrice operator &(Matrice M1, Matrice M2)
            {
                if (M1.r <= M2.r && M1.c <= M2.c) return M2.Convoluzione(M1);
                else if (M1.r >= M2.r && M1.c >= M2.c) return M1.Convoluzione(M2);
                else throw new ArgumentException("Filtro troppo grosso");
            }
            public double Media()
            {
                return SommaInterna(this) / (r * c);
            }
            public void Inizializza(double v = 0)
            {
                for (int i = 0; i < r; i++)
                {
                    for (int j = 0; j < c; j++)
                    {
                        this[i, j] = v;
                    }
                }
            }

            public Matrice Trasponi()
            {
                Matrice Trasposta = new Matrice(c, r);


                for (int i = 0; i < r; i++)
                {
                    for (int j = 0; j < c; j++)
                    {
                        Trasposta[j, i] = this[i, j];
                    }
                }

                return Trasposta;
            }
            public void ImpostaElem(int i, int j, double val)
            {
                if (i < r && j < c) matrice[i, j] = val;
                else throw new ArgumentException("i e j fuori limite");
            }
            override public string ToString()
            {
                string s = "";
                if (matrice == null) return "NON IMPOSTATA";
                for (int i = 0; i < r; i++)
                {
                    for (int j = 0; j < c; j++)
                    {
                        s += this[i, j].ToString() + " ";
                    }
                    s += "\n";
                }
                return s;
            }
            public double Elemento(int i, int j)
            {
                return this.matrice[i, j];
            }
            public static Matrice operator *(double d, Matrice M)
            {
                Matrice Ris = new Matrice(M.r, M.c);
                for (int i = 0; i < M.r; i++)
                {
                    for (int j = 0; j < M.c; j++)
                    {
                        Ris[i, j] = d * M[i, j];
                    }
                }
                return Ris;
            }
            public static Matrice operator *(Matrice M, double d)
            {
                Matrice Ris = new Matrice(M.r, M.c);
                for (int i = 0; i < M.r; i++)
                {
                    for (int j = 0; j < M.c; j++)
                    {
                        Ris[i, j] = d * M[i, j];
                    }
                }
                return Ris;
            }
            public static Matrice operator *(Matrice M1, Matrice M2)
            {

                return M1.Moltiplica(M2);
            }
            public static Matrice operator +(Matrice M1, Matrice M2)
            {

                return M1.Somma(M2);
            }
            public static Matrice operator +(double d, Matrice M)
            {
                Matrice M1 = new Matrice(M.r, M.c);
                M1.Inizializza(d);
                return M1.Somma(M);
            }
            public static Matrice operator +(Matrice M, double d)
            {
                return d + M;
            }
            public static Matrice operator -(Matrice M)
            {

                Matrice Ris = new Matrice(M.r, M.c);
                for (int i = 0; i < M.r; i++)
                {
                    for (int j = 0; j < M.c; j++)
                    {
                        Ris.matrice[i, j] = -1 * M.matrice[i, j];
                    }
                }
                return Ris;
            }
            public static Matrice operator -(Matrice M1, Matrice M2)
            {

                return M1.Somma(-M2);
            }
            public double this[int i, int j]
            {

                get => Elemento(i, j);
                set => ImpostaElem(i, j, value);
            }

            public static Matrice operator /(Matrice M1, double d)
            {
                return M1 * (1 / d);
            }
            public static Matrice operator ^(Matrice M1, Matrice M2)
            {//Console

                return M1.ProdottoElemento(M2);
            }

            public double Max()
            {
                double max = -100000;
                for (int i = 0; i < r; i++)
                {
                    for (int j = 0; j < c; j++)
                    {
                        if (max < this[i, j]) max = this[i, j];
                    }
                }
                return max;
            }

            public Matrice Taglia(int max)
            {
                Matrice RIS = Copia();
                while (RIS.Max() > max)
                {
                    RIS /= 10;
                }
                return RIS;
            }
            public void Imposta(double[,] matrice) // Corrected: Parameter type
            {
                // Check for dimensions mismatch, though not strictly required by the prompt, it's good practice
                if (matrice.GetLength(0) != r || matrice.GetLength(1) != c)
                {
                    // Optionally, throw an exception or log an error
                    Console.WriteLine("Error: Input matrix dimensions do not match current matrix dimensions.");
                    return;
                }

                for (int i = 0; i < r; i++)
                {
                    for (int j = 0; j < c; j++)
                    {
                        this.matrice[i, j] = matrice[i, j]; // Corrected: Accessing rectangular array elements
                    }
                }
            }
            public void ValoriACaso(double min = 0, double max = 10)
            {

                for (int i = 0; i < this.r; i++)
                {
                    for (int j = 0; j < this.c; j++)
                    {


                        this.matrice[i, j] = Sorte.ACaso(min, max);
                    }
                }
            }

            public Matrice ConNeg(Matrice MConv)
            {
                Matrice RIS = new Matrice(this.r + MConv.r - 1, this.c + MConv.c - 1);
                for (int i = 0; i < RIS.r; i++)
                {
                    for (int j = 0; j < RIS.c; j++)
                    {
                        RIS[i, j] = SommaInterna(this.Minore(i, j, -MConv.r, -MConv.c) ^ MConv); //i e j sformano dalla matrice "this" ed è giusto.
                    }
                }
                return RIS;
            }
            public static Matrice operator |(Matrice M1, Matrice M2)
            {
                if (M1.r > M2.r && M1.c > M2.c) return M1.ConNeg(M2);
                if (M2.r <= M1.r && M2.c <= M1.c) return M2.ConNeg(M1);
                else throw new ArgumentException("la convoluzione negativa non accetta dimensioni di questo tipo");

            }
            public Matrice Somma(Matrice M)
            {
                if (M == null)
                {
                    return null;
                }
                if (this.c != M.c || this.r != M.r)
                {
                    throw new Exception("Dimensioni diverse delle due matrici");
                    // Return null or throw an exception if multiplication is not possible
                }

                Matrice RIS = new Matrice(this.r, this.c);

                for (int i = 0; i < this.r; i++)
                {
                    for (int j = 0; j < M.c; j++)
                    {
                        RIS.matrice[i, j] = this.matrice[i, j] + M.matrice[i, j]; // Initialize sum for each element

                        // Corrected: Accessing rectangular array elements
                    }
                }

                return RIS;
            }

            public Matrice ProdottoElemento(Matrice M)
            {
                if (M == null)
                {
                    return null;
                }
                if (this.c != M.c && this.r != M.r)
                {
                    return null; // Return null or throw an exception if multiplication is not possible
                }

                Matrice RIS = new Matrice(this.r, this.c);

                for (int i = 0; i < this.r; i++)
                {
                    for (int j = 0; j < M.c; j++)
                    {
                        RIS.matrice[i, j] = this.matrice[i, j] * M.matrice[i, j]; // Initialize sum for each element

                        // Corrected: Accessing rectangular array elements
                    }
                }

                return RIS;

            }
            public Matrice Moltiplica(Matrice M)
            {
                if (M == null)
                {
                    return null;
                }
                if (this.c != M.r)
                {
                    return null; // Return null or throw an exception if multiplication is not possible
                }

                Matrice RIS = new Matrice(this.r, M.c);

                for (int i = 0; i < this.r; i++)
                {
                    for (int j = 0; j < M.c; j++)
                    {
                        RIS.matrice[i, j] = 0; // Initialize sum for each element

                        for (int k = 0; k < this.c; k++)
                        {
                            RIS.matrice[i, j] += this.Elemento(i, k) * M.Elemento(k, j); // Corrected: Accessing rectangular array elements
                        }
                    }
                }
                return RIS;
            }

            public Matrice Copia()
            {
                Matrice RIS = new Matrice(r, c);
                RIS.Imposta(matrice);
                return RIS;
            }

            public double Norma()
            {
                double somma = 0;
                for (int i = 0; i < this.r; i++)
                {
                    for (int j = 0; j < this.c; j++)
                    {
                        somma += Math.Pow(this[i, j], 2);
                    }
                }
                double radice = Math.Sqrt(somma);
                return radice;

            }
            public Matrice Normalizza(double soglia = 1)
            {
                double norma = this.Norma(); // calcola sqrt(sum(x_i^2))
                                             //Console.Write("norma: ");Console.WriteLine(norma);
                return this * (soglia / (norma + 0.01));

            }
            public void stampa(string s)
            {
                Console.WriteLine(s);

                for (int i = 0; i < r; i++)
                {
                    for (int j = 0; j < c; j++)
                    {
                        // Corrected: Format the output for Log.Information

                        Console.Write(this.Elemento(i, j));
                        Console.Write(" ");
                    }
                    Console.WriteLine();
                }
            }
            public bool Equals(Matrice M)
            {
                if (this == M) return true;
                if (this.r != M.r || this.c != M.c) return false;

                for (int i = 0; i < r; i++)
                {
                    for (int j = 0; j < c; j++)
                    {
                        if (this[i, j] != M[i, j]) return false;
                    }
                }
                return true;
            }
        }
    }


