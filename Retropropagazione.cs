using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reti_Neurali
{
    class Retropropagazione_Mediana_Densa
    {

        public Impianto I;
        Tensore[] RisultatoElaborazione;
        public Retropropagazione_Mediana_Densa(Impianto I)
        {
            this.I = I;


        }

        public double FunzioneCosto(Tensore Out, Tensore OutAtt)
        {
            //Console.WriteLine("Retropropagazione - FunzioneCosto - (Out - OutAtt).Norma() " + (Out - OutAtt).Norma());
            return Math.Pow((Out - OutAtt).Norma(),2);
        }
        public Tensore DerivataFunzioneCosto(Tensore Out, Tensore OutAtt)
        {
            return 2*(Out - OutAtt);
        }

        public void AggiornaMediano(double TassoDiApprendimento, Dictionary<Tensore, Tensore> D, double probabilità_spegnimento = 0)
        {
            int DimensioneBatch = D.Count;

            Tensore[,] Vet = new Tensore[I.GetProfondità() + 1, DimensioneBatch];
            Tensore OutputCorretto;

            int numero_campione = 0;
            int k = 0;
            RisultatoElaborazione = new Tensore[D.Count];
            foreach (Tensore Input in D.Keys)
            {
                
                D.TryGetValue(Input, out OutputCorretto);
                RisultatoElaborazione[k] = I.Elabora(Input);
                Vet[0, numero_campione] = DerivataFunzioneCosto(RisultatoElaborazione[k], OutputCorretto);
                numero_campione++;
                //Console.WriteLine("progresso iniziale: "+numero_campione+"/"+D.Count);
                k++;
            }
            
            for (int i = 1; i < I.GetProfondità() + 1; i++)
            {
                //preparazione variabili di accumulo per il livello
                Livello LCorrente = I[I.GetProfondità() - i];
                Tensore Gradiente = null;
                Tensore VarBias = null;

                numero_campione = 0;
                //aggiornamento variabili di accumulo per il livrllo
                
                foreach (Tensore Input in D.Keys)
                {
                    Tensore G, VB;
                    LCorrente.Retropropagazione(Vet[i - 1, numero_campione], out G, out VB, out Vet[i, numero_campione]);
                    
                    
                    if (VarBias == null) VarBias = VB;
                    else VarBias += VB;
                    
                    if (Gradiente == null) Gradiente = G;
                    else Gradiente += G;
                    numero_campione++;
                    //Console.WriteLine("progresso profonda: " + numero_campione + "/" + D.Count);
                }
                //aggiornamento dei valori medi per il livello
                if (Gradiente==null || VarBias == null) { continue; }
                Gradiente /= DimensioneBatch; VarBias /= DimensioneBatch; //con normalizza è come se scalassi il learning rate. Quando c'è scomparsa del gradiente 1/norma è grande ed è come learning rate alto che può portare l'errore a divergere (si è vero nella direzione del gradiente decresci ma se ti sposti di una certa quantità ottimale bassa (infinitesimale in effetti) non di 1000 unità)
                if (Gradiente.Norma() < 0.00001) continue;
                
                //Console.WriteLine("Norma gradiente livello" + (I.GetProfondità()-i+1).ToString()+": " + Gradiente.Norma());
                
                LCorrente.Pesi -= TassoDiApprendimento * Gradiente; //- perchè il gradiente dice dove cresce io voglio che il costo decresca
                LCorrente.bias -= TassoDiApprendimento * VarBias; 
                //Console.WriteLine(Tensore.StampaVet<Tensore>(Vet, "vettore Vet "));
                //Console.WriteLine("\n\ngradiente "+ Gradiente);


            }

        }

        public void Allena(double TassoDiApprendimento, Dictionary<Tensore, Tensore> D, double erroreMax = 1, int MaxMinimi = 5, double probabilità_spegnimento = 0, double STAGNAMENTO = 0.0001, double dimensioneMinbatch = 50)
        {
            Dictionary<Tensore, Tensore> DRidotto = new Dictionary<Tensore, Tensore>();
            if (dimensioneMinbatch > D.Count) dimensioneMinbatch = D.Count;
            double p = dimensioneMinbatch / D.Count;
            foreach (Tensore Input in D.Keys)
            {
                if (Sorte.probabilità(p)) DRidotto.Add(Input, D[Input]);
            }

            Impianto Imigliore = I;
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

                AggiornaMediano(TassoDiApprendimento, DRidotto, probabilità_spegnimento);
                errore = 0;
                Tensore FORMAinput = null;
                
                int k = 0;
                foreach (Tensore Input in DRidotto.Keys)
                {
                    FORMAinput = Input;
                    Tensore OutputCorretto;
                    DRidotto.TryGetValue(Input, out OutputCorretto);
                    
                    errore += FunzioneCosto(RisultatoElaborazione[k], OutputCorretto);
                    k++;
                }
                errore /= DRidotto.Count;
                
                if (minErrore > errore)
                {
                    minErrore = errore;

                    Imigliore = I.Copia();
                }
                Console.WriteLine("l'errore è pari a: "+errore+" minimo n° "+MinimiTrovati); 
                //I.Stampa();
                
                


                VARIAZIONE_ERRORE = errore - errorePrec;


                if (Math.Abs(VARIAZIONE_ERRORE) < Math.Abs(STAGNAMENTO) && streak == 0)
                {
                    I.Reimposta(FORMAinput);
                    TassoDiApprendimento = TASSOINIZIALE;
                    MinimiTrovati++;
                    //Console.WriteLine("tasso aumentato a: " + TassoDiApprendimento);

                }

                if (VARIAZIONE_ERRORE > 0) streak++;
                if (streak >= 3) { streak = 0; TassoDiApprendimento *= 0.5; }




                errorePrec = errore;

            }


            Console.WriteLine("MEGLIO : " + minErrore);
            I.CopiaProfonda(Imigliore);
        }
    }
}
