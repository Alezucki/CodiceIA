using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reti_Neurali
{
    public class Impianto
    {
        Livello[] Livelli;
        private int profondità;


        
        public Impianto()
        {
            Livelli = null;
            profondità = 0;

        }
        public Impianto Copia()
        {
            Impianto I = new Impianto();
            foreach (Livello L in GetLivelli())
            {
                I.AggiungiLivello(L.Copia());
            }
            return I;
        }
        public Livello this[int i]
        {
            get { return Livelli[i]; }
            set { Livelli[i] = value; }
        }
        public void DropOut(double probabilità_spegnimento, Tensore Output)
        {
            for (int i = 0; i < Output.GetDimensione(1); i++) //tutti gli hidden layer
            {
                double Acceso_o_Spento = Sorte.ACaso(0, 1);
                if (Acceso_o_Spento < probabilità_spegnimento) Output[[1, i]] = 0;//se 0.7 è la probabilità che sarà spento allora il numero causale probabilmente entrerà nell'if 
            }
            Output *= (1 / (1 - probabilità_spegnimento));

        }
        public void AggiungiLivelli(Livello L, int n)
        {
            for (int i = 0; i < n; i++)
            {
                AggiungiLivello(L);
            }
        }
        public void CopiaProfonda(Impianto I)
        {
            this.profondità = I.GetProfondità();
            this.Livelli = new Livello[profondità];
            int i = 0;
            foreach (Livello L in I.GetLivelli())
            {
                Livelli[i] = L;
                i++;
            }
        }

        public void AggiungiLivello(Livello L)
        {
            Livello[] temp = Livelli;
            profondità++;
            Livelli = new Livello[profondità];
            if (temp != null) temp.CopyTo(Livelli, 0);
            Livelli[profondità - 1] = L;

        }
        public Livello[] GetLivelli()
        {
            return Livelli;
        }
        public Impianto(Livello[] Livelli)
        {
            profondità = Livelli.Length;
            this.Livelli = Livelli;
        }

        public void Reimposta(Tensore Input)
        {
            Livello LivelloPrec = null;
            foreach (Livello L in Livelli)
            {
                if (LivelloPrec != null)
                    L.ImpostaPesi(LivelloPrec.GetLarghezza());
                else L.ImpostaPesi(Input.GetDimensione(1));
                LivelloPrec = L;
            }
        }

        public Tensore Elabora(Tensore Input, double probabilità_spegnimento = 0)
        {

            for (int i = 0; i < profondità; i++)
            {
                Input = this.Livelli[i].Elabora(Input); //input si modifica fino all'ultimo lvl 
                if (i < profondità - 1) DropOut(probabilità_spegnimento, Input); //il controllo sul primo livello non serve.
            }
            return Input;
        }


        public int GetProfondità()
        {
            return profondità;
        }
        public int GetLarghezza(int lvl = 0)
        {
            return Livelli[lvl].GetLarghezza();
        }
        public void Stampa(string s = "")
        {
            Console.Write(s); Console.WriteLine(ToString());
        }
        public override string ToString()
        {
            string s = "";
            for (int i = 0; i < GetProfondità(); i++)
            {
                s += "---------------- LIVELLO " + i.ToString() + " ----------------\n" + Livelli[i].ToString() + "\n";
            }
            return s;
        }
    }

    public class Livello
    {
        public Tensore Pesi, bias;
        virtual public Livello Copia() => throw new NotImplementedException();
        virtual public void ImpostaPesi(int dimInput) => throw new NotImplementedException();
        virtual public int GetLarghezza() => throw new NotImplementedException();
        virtual public Tensore Elabora(Tensore T) => throw new NotImplementedException();
        virtual public void Retropropagazione(Tensore ValoreTrascinato, out Tensore Gradiente, out Tensore VarBias, out Tensore ValoreTrascinatoOut) => throw new NotImplementedException();
    }
    public class LivelloDenso: Livello
    {

        public int larghezza;
        public Tensore Input;
        public Tensore Output;
        public Tensore Z;
        protected Funzioni F;
        int dimInput;
        protected double min, max;

        public void ImpostaPesiXavier(int dimInput)
        {
            int dimOut = larghezza;
            min = -Math.Sqrt(6 / (dimInput + dimOut)); max = Math.Sqrt(6 / (dimInput + dimOut));
            ImpostaPesi(dimInput);

        }
        override public void ImpostaPesi(int dimInput)
        {
            int dimOut = larghezza;
            Pesi = new Tensore(new int[] { dimInput, dimOut });
            bias = new Tensore(new int[] { 1, dimOut });

            Pesi.ValoriACaso(min, max);
            bias.Imposta(0);
        }
        public LivelloDenso(int larghezza, Funzioni F)
        {
            this.F = F;
            this.larghezza = larghezza;
            Pesi = null;
            bias = null;
            min = -1; max = 1;

        }
        public LivelloDenso(int larghezza, Funzioni F, double min, double max)
        {
            this.F = F;
            this.larghezza = larghezza;
            Pesi = null;
            bias = null;
            this.min = min; this.max = max;
        }
        override public Livello Copia()
        {
            LivelloDenso L;

            L = new LivelloDenso(this.larghezza, this.F, min, max);
            L.Pesi = Tensore.Copia(Pesi);
            L.bias = Tensore.Copia(bias);
            return L;
        }

        public Funzioni GetFunzione()
        {
            return F;
        }
        override public Tensore Elabora(Tensore Input)
        {
            if (Input == null) throw new ArgumentException("Input nullo in Elaborazione");
            Input.Ristruttura(new int[] { 1, Input.GetQuantitàElem() });
            if (Pesi == null || Pesi.GetDimensione(0) != Input.GetDimensione(1))
            {

                if (F.GetType() == new TANH().GetType()) ImpostaPesiXavier(Input.GetDimensione(1));

                else ImpostaPesi(Input.GetDimensione(1));
            }
            Z = (Input*Pesi) + bias; //array 1 D che non ci deve stare
            this.Input = Input;
            this.Output = F.azione(Z);
            //this.Output.Ristruttura(new int[] { 1, Output.GetDimensione(0) });
            return this.Output;
        }
        public void Stampa()
        {
            Console.Write(ToString());
        }
        override public string ToString()
        {
            string s = "----------------------------------\n";
            if (Input != null) s += "input: " + Input.ToString();
            else s += "\ninput: NULLO";
            if (Pesi != null) s += "\n\nPesi: " + Pesi.ToString();
            else s += "\n\nPesi: NULLI";
            if (bias != null) s += "\n\nbias: " + bias.ToString();
            else s += "\n\nbias: NULLO";
            if (Input != null) s += "\n\nOutput: " + Output.ToString();
            else s += "\n\nOutput: NULLO";
            s += "\n----------------------------------\n";
            return s;

        }
        override public void Retropropagazione(Tensore ValoreTrascinato, out Tensore Gradiente, out Tensore VarBias, out Tensore ValoreTrascinatoOut)
        {
            Tensore DerAttivazione = GetFunzione().der(Z);
            Tensore delta = (ValoreTrascinato ^ (DerAttivazione));
            VarBias = delta;
            Gradiente = Tensore.Trasponi(Input) * delta;
            ValoreTrascinatoOut = delta * Tensore.Trasponi(Pesi);
            Gradiente /= Gradiente.Norma(); VarBias /= VarBias.Norma();
        }
        override public int GetLarghezza() { return larghezza; }
    }

    public class LivelloImmagine : Livello
    {

        public int larghezza;
        public Tensore Input;
        public Tensore Output;
        public Tensore Z;
        public int righeFiltro, colonneFiltro;
        protected Funzioni F;
        int dimInput;
        protected double min, max;

        public void ImpostaPesiXavier(int dimInput)
        {
            int dimOut = larghezza;
            min = -Math.Sqrt(6 / (dimInput + dimOut)); max = Math.Sqrt(6 / (dimInput + dimOut));
            ImpostaPesi(dimInput);

        }
        override public void ImpostaPesi(int dimInput)
        {
            int dimOut = larghezza;
            Pesi = new Tensore(new int[] { righeFiltro, colonneFiltro, dimInput, dimOut });
            bias = new Tensore(new int[] { 1, dimOut });

            Pesi.ValoriACaso(min, max);
            bias.Imposta(0);
        }
        public LivelloImmagine(int larghezza, Funzioni F, int righeFiltro, int colonneFiltro)
        {
            this.F = F;
            this.larghezza = larghezza;
            Pesi = null;
            bias = null;
            min = -1; max = 1;
            this.righeFiltro = righeFiltro;this.colonneFiltro=colonneFiltro;
        }
        public LivelloImmagine(int larghezza, Funzioni F, double min, double max, int righeFiltro, int colonneFiltro)
        {
            this.F = F;
            this.larghezza = larghezza;
            Pesi = null;
            bias = null;
            this.min = min; this.max = max;
            this.righeFiltro = righeFiltro; this.colonneFiltro = colonneFiltro;
        }
        override public Livello Copia()
        {
            LivelloImmagine L;

            L = new LivelloImmagine(this.larghezza, this.F, min, max, righeFiltro, colonneFiltro);
            L.Pesi = Tensore.Copia(Pesi);
            L.bias = Tensore.Copia(bias);
            return L;
        }

        public Funzioni GetFunzione()
        {
            return F;
        }
        override public Tensore Elabora(Tensore Input)
        {
            if (Input == null) throw new ArgumentException("Input nullo in Elaborazione");
            if (Pesi == null || Pesi.GetDimensione(0) != Input.GetDimensione(1))
            {

                if (F.GetType() == new TANH().GetType()) ImpostaPesiXavier(Input.GetDimensione(1));

                else ImpostaPesi(Input.GetDimensione(2));
            }
            Z = new Tensore(new int[] { Input.GetDimensione(0) - Pesi.GetDimensione(0) + 1, Input.GetDimensione(1) - Pesi.GetDimensione(1) + 1, larghezza });
            //Output = new Tensore(Z);
            for (int k = 0; k < larghezza; k++)
            {
                Tensore Ris = Input & Pesi[new int[] { 0, 0, 0,k }, new int [] { Pesi.GetDimensione(0), Pesi.GetDimensione(1),Pesi.GetDimensione(2),1}];
                Z[new int[] { 0, 0, k }, new int[] { Ris.GetDimensione(0), Ris.GetDimensione(1), 1 }] = Ris + bias[new int[] { 0, k }];
            }
            Output = F.azione(Z);
            this.Input = Input;
            return this.Output;
        }
        public void Stampa()
        {
            Console.Write(ToString());
        }
        override public string ToString()
        {
            string s = "----------------------------------\n";
            if (Input != null) s += "input: " + Input.ToString();
            else s += "\ninput: NULLO";
            if (Pesi != null) s += "\n\nPesi: " + Pesi.ToString();
            else s += "\n\nPesi: NULLI";
            if (bias != null) s += "\n\nbias: " + bias.ToString();
            else s += "\n\nbias: NULLO";
            if (Input != null) s += "\n\nOutput: " + Output.ToString();
            else s += "\n\nOutput: NULLO";
            s += "\n----------------------------------\n";
            return s;

        }
        override public void Retropropagazione(Tensore ValoreTrascinato, out Tensore Gradiente, out Tensore VarBias, out Tensore ValoreTrascinatoOut)
        {
            Tensore DerAttivazione = new Tensore(Z);
            DerAttivazione = F.der(Z);
            ValoreTrascinato.Ristruttura(DerAttivazione); //reverse dell'azione di appiattimento nella retropropagazione che si fa la rete neurale al contrario
            Tensore delta = (ValoreTrascinato ^ (DerAttivazione));
            VarBias = new Tensore(bias); 
            ValoreTrascinatoOut = new Tensore(Input);
            Tensore FettaGradiente = new Tensore(Tensore.Slice<int>(Pesi.GetDimensioni(), 0,-1));

            ValoreTrascinatoOut.Imposta(0);
            Tensore FettaValoreTrascinatoOut = ValoreTrascinatoOut[2,0];
            
            for (int a = 0; a < delta.GetDimensione(0); a++)
            {
                for (int b = 0; b < delta.GetDimensione(1); b++)
                {
                        int righeAccettabili = Math.Min(delta.GetDimensione(0), a + Pesi.GetDimensione(0));
                        int colonneAccettabili = Math.Min(delta.GetDimensione(1), b + Pesi.GetDimensione(1));
                        for (int d = a; d < righeAccettabili; d++)
                        {
                            for (int e = b; e < colonneAccettabili; e++)
                            {
                                for (int f = 0; f < ValoreTrascinato.GetDimensione(2); f++)
                                {
                                    FettaValoreTrascinatoOut[new int[] { a, b, 0 }] += delta[new int[] { d, e, f }] * Pesi[new int[] { d - a, e - b, 0, f }]; //!!!questo forse può essere fatto a blocchi con delta*... implementa "shift" ottimizzato per NeoTensore
                                }
                            }
                        }

                }
            }
            ValoreTrascinatoOut = FettaValoreTrascinatoOut.Estendi(Input.GetDimensione(2) - 1, FettaValoreTrascinatoOut, 2);
            

            VarBias.Imposta(0);
            for (int a = 0; a < VarBias.GetDimensione(1); a++)
            {
                for (int b = 0; b < delta.GetDimensione(0); b++) {
                    for (int c = 0; c < delta.GetDimensione(1); c++) {
                        VarBias[new int[] {0, a }] += delta[new int[] { b, c, a }];
                    }
                }
            }


            for (int c = 0; c < FettaGradiente.GetDimensione(2); c++)
            {
                Tensore FettaInput = Input[new int[] { 0, 0, c }, new int[] { Input.GetDimensione(0), Input.GetDimensione(1), 1 }];
                Tensore FettaInputEstesa = FettaInput.Estendi(delta.GetDimensione(2) - 1, FettaInput, 2);
                FettaGradiente[new int[] { 0, 0, c }, new int[] { FettaGradiente.GetDimensione(0), FettaGradiente.GetDimensione(1), 1 }] = delta & FettaInputEstesa;
            }
                Gradiente = FettaGradiente.Estrudi(Pesi.GetDimensione(3));
            Gradiente /= Gradiente.Norma(); VarBias /= VarBias.Norma();
            
            
            //Console.WriteLine("Calcolo gradiente " + Gradiente + "\n\nvarbias " + VarBias+"\n\nDerIn"+ValoreTrascinatoOut+"\n______________________________________________________________\n");
        }
        override public int GetLarghezza() { return larghezza; }
    }

    
    public class LivelloPooling : Livello //solo la cella vincitrice (col massimo) si becca il gradiente in crescita
    {
        private int passo, righe, colonne;
        int [][] posizioniRelativeMassimi; Tensore Input, Output;
        public LivelloPooling(int passo, int righe, int colonne)
        {
            this.passo = passo;
            this.righe = righe;
            this.colonne = colonne;
            
        }
        override public Livello Copia()
        {
            LivelloPooling LP = new LivelloPooling(passo,righe, colonne);
            return LP;
        }
        public override void ImpostaPesi(int dimInput)
        {
            
        }

        override public int GetLarghezza() { return 1; }
        override public Tensore Elabora(Tensore T) { //per ogni fetta il pooling si applica in maniera indiepndnete

            while (passo>0 && (T.GetDimensione(0) - righe) % passo != 0 || (T.GetDimensione(1) - colonne) % passo != 0) passo--;
            if (passo <= 0) throw new Exception("nel pooling qualcosa col passo è andato storto");
            this.Input = T;
            Output = new Tensore(new int[] { (T.GetDimensione(0)-righe)/passo+1, (T.GetDimensione(1) - colonne) / passo + 1, T.GetDimensione(2) });
            
            posizioniRelativeMassimi = new int[Output.GetDimensione(0)* Output.GetDimensione(1) * Output.GetDimensione(2)+1][];
            
            for (int p = 0; p < Output.GetDimensione(2);p++)
            {
                for (int i=0; i<Output.GetDimensione(0); i++)
                {
                    for (int j = 0; j<Output.GetDimensione(1); j++)
                    {
                        int indice = p * Output.GetDimensione(1) * Output.GetDimensione(0) + i * Output.GetDimensione(1) + j;
                        Output[new int[] { i, j, p }] = Tensore.Max(T[new int[] { i * righe, j * colonne, p }, new int[] { righe, colonne, 1 }], out posizioniRelativeMassimi[indice]);
                    }
                }
                
            }
            
            return Output;
        }
        override public void Retropropagazione(Tensore ValoreTrascinato, out Tensore Gradiente, out Tensore VarBias, out Tensore ValoreTrascinatoOut) 
        {
            Gradiente = null;
            VarBias = null;
            ValoreTrascinatoOut = new Tensore(Input);


            for (int p = 0; p < ValoreTrascinato.GetDimensione(2); p++) //la èrofondità di input e di output sono uguali
            {

                for (int i = 0; i < ValoreTrascinato.GetDimensione(0); i++)
                {
                    for (int j = 0; j < ValoreTrascinato.GetDimensione(1); j++)
                    {
                        Tensore Minore = new Tensore(new int[] { righe, colonne, 1 });
                        Minore.Imposta(0);
                        int indice = p * ValoreTrascinato.GetDimensione(1) * ValoreTrascinato.GetDimensione(0) + i * ValoreTrascinato.GetDimensione(1) + j;
                        Minore[posizioniRelativeMassimi[indice]] = ValoreTrascinato[2, p][new int[] {i,j,0}];
                        
                        ValoreTrascinatoOut[new int[] {i*righe,j*colonne,p}, new int[] { righe, colonne, 1 }] = Minore;

                    }
                }
            
            }
            

        }
        public override string ToString()
        {
            return "livello pooling con righe: "+ righe.ToString() +"colonne: " + colonne.ToString() + " passo: " + passo.ToString();
        }

    }
}
