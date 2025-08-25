using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Reti_Neurali
{
    public class NeoRetropropagazione
    {

        private List<NeoTensore> LGradienti;
        private List<NeoTensore> LVarBias;
        private List<NeoTensore> LValTrascinato;
        public NeoImpianto I;
            public NeoRetropropagazione(NeoImpianto I)
            {
                this.I = I;
                LGradienti = new List<NeoTensore>();
                LVarBias = new List<NeoTensore>();
                LValTrascinato = new List<NeoTensore>();

        }

            
            public double FunzioneCosto(NeoTensore Out, NeoTensore OutAtt)
            {
                //Console.WriteLine("Retropropagazione - FunzioneCosto - (Out - OutAtt).Norma() " + (Out - OutAtt).Norma());
                return Math.Pow((Out - OutAtt).Norma(), 2);
            }
            public NeoTensore DerivataFunzioneCosto(NeoTensore Out, NeoTensore OutAtt)
            {
                return 2 * (Out - OutAtt);
            }

            public void AggiornaMediano(double TassoDiApprendimento, Dictionary<NeoTensore, NeoTensore> D, double probabilità_spegnimento = 0)
            {
                int DimensioneBatch = D.Count;

                NeoTensore[,] Vet = new NeoTensore[I.GetProfondità() + 1, DimensioneBatch];
                NeoTensore OutputCorretto;

                int numero_campione = 0;
            
                foreach (NeoTensore Input in D.Keys)
                {
                    D.TryGetValue(Input, out OutputCorretto);
                
                    Vet[0, numero_campione] = DerivataFunzioneCosto(I.Elabora(Input, probabilità_spegnimento), OutputCorretto);
  
                numero_campione++;
                    
                }
            
            
                for (int i = 1; i < I.GetProfondità() + 1; i++)
                {
                    //preparazione variabili di accumulo per il NeoLivello
                    NeoLivello LCorrente = I[I.GetProfondità() - i];
                    NeoTensore Gradiente = null;
                    NeoTensore VarBias = null;

                    numero_campione = 0;
                    //aggiornamento variabili di accumulo per il livrllo
                    foreach (NeoTensore Input in D.Keys)
                    {
                        NeoTensore G, VB;
                        LCorrente.Retropropagazione(Vet[i - 1, numero_campione], out G, out VB, out Vet[i, numero_campione]);


                        if (VarBias == null) VarBias = VB;
                        else VarBias += VB;

                        if (Gradiente == null) Gradiente = G;
                        else Gradiente += G;
                        numero_campione++;
                    }
                    //aggiornamento dei valori medi per il NeoLivello
                    if (Gradiente == null || VarBias == null) { continue; }
                    Gradiente /= DimensioneBatch; VarBias /= DimensioneBatch; //con normalizza è come se scalassi il learning rate. Quando c'è scomparsa del gradiente 1/norma è grande ed è come learning rate alto che può portare l'errore a divergere (si è vero nella direzione del gradiente decresci ma se ti sposti di una certa quantità ottimale bassa (infinitesimale in effetti) non di 1000 unità)
                    if (Gradiente.Norma() < 0.00001) continue;

                    //Console.WriteLine("Norma gradiente NeoLivello" + (I.GetProfondità()-i+1).ToString()+": " + Gradiente.Norma());

                    LCorrente.Pesi -= TassoDiApprendimento * Gradiente; //- perchè il gradiente dice dove cresce io voglio che il costo decresca
                    LCorrente.bias -= TassoDiApprendimento * VarBias;
                    //Console.WriteLine(NeoTensore.StampaVet<NeoTensore>(Vet, "vettore Vet "));
                    //Console.WriteLine("\n\ngradiente "+ Gradiente);


                }

            }

            public void Allena(double TassoDiApprendimento, Dictionary<NeoTensore, NeoTensore> D, double erroreMax = 1, int MaxMinimi = 5, double probabilità_spegnimento = 0)
            {
                NeoImpianto Imigliore = I;
                double minErrore = 10000000;
                double errore = erroreMax + 1;
                int epoca = 0;
                double TASSOINIZIALE = TassoDiApprendimento;
                double VARIAZIONE_ERRORE = 1;
                int streak = 0;
                double errorePrec = errore + 1;
                int MinimiTrovati = 0;

                while (errore > erroreMax && MinimiTrovati < MaxMinimi)
                {
                    epoca++;

                    AggiornaMediano(TassoDiApprendimento, D, probabilità_spegnimento);
                    errore = 0;

                    NeoTensore FORMAinput = null;
                    foreach (NeoTensore Input in D.Keys)
                    {
                        FORMAinput = Input;
                        NeoTensore OutputCorretto;
                        D.TryGetValue(Input, out OutputCorretto);
                        //Console.WriteLine("output reale "+I.Elabora(Input)+ " output corretto "+ OutputCorretto);
                        errore += FunzioneCosto(I.Elabora(Input), OutputCorretto);
                    }
                    errore /= D.Count;
                    if (minErrore > errore)
                    {
                        minErrore = errore;

                        Imigliore = I.Copia();
                    }
                    Console.WriteLine("l'errore è pari a: " + errore + " minimo n° " + MinimiTrovati);
                    //I.Stampa();
                    double STAGNAMENTO = 0.00001;
                    double CRESCITA_STAGNAMENTO = TASSOINIZIALE / 20;


                    VARIAZIONE_ERRORE = errore - errorePrec;


                    if (Math.Abs(VARIAZIONE_ERRORE) < Math.Abs(STAGNAMENTO) && streak == 0)
                    {
                        I.Reimposta(FORMAinput);
                        TassoDiApprendimento = TASSOINIZIALE;
                        MinimiTrovati++;
                        //Console.WriteLine("tasso aumentato a: " + TassoDiApprendimento);

                    }

                    if (VARIAZIONE_ERRORE > 0) TassoDiApprendimento *= 0.2;




                    errorePrec = errore;

                }


                Console.WriteLine("MEGLIO : " + minErrore);
                I.CopiaProfonda(Imigliore);
            }
    }
}
