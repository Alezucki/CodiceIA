using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reti_Neurali
{
    /*
    public class RetropropagazioneCNN
    {
        private ImpiantoCNN ICNN;
        FunzioneCosto F;
        public RetropropagazioneCNN(ImpiantoCNN I, FunzioneCosto F)
        {
            ICNN = I;
            this.F = F;
        }

        private static Matrice DER_C_BIAS(Tensore T1, Matrice Bias)
        {
            Matrice RIS = new Matrice(Bias, 0);
            for (int a = 0; a < Bias.c; a++)
            {
                RIS[0, a] = Matrice.SommaInterna(T1[0, a]);
            }
            return RIS;
        }
        private static Tensore DER_C_W(Tensore T1, Tensore Peso, Tensore Input)
        {
            Tensore RIS = new Tensore(Peso);
            for (int a = 0; a < Peso.r; a++)
            {
                for (int b = 0; b < Peso.c; b++)
                {
                    for (int c = 0; c < Peso.p; c++)
                    {
                        for (int d = 0; d < Peso.q; d++)
                        {
                            RIS[d, c][a, b] = 0;
                            for (int m = 0; m < T1.r; m++)
                            {
                                for (int e = 0; e < T1.c; e++)
                                {
                                    RIS[d, c][a, b] += T1[0, d][m, e] * Input[0, c][m + a, e + b];
                                }
                            }

                        }
                    }
                }
            }
            return RIS;
        }
        private static Tensore CONVSPEC(Tensore T1, Tensore Peso, Tensore Input)
        {
            Tensore RIS = new Tensore(Input);
            for (int k = 0; k < RIS.p; k++)
            {
                for (int i = 0; i < RIS.r; i++)
                {
                    for (int j = 0; j < RIS.c; j++)
                    {

                        RIS[0, k][i, j] = 0; //se varia o i o j o k inizializza a 0
                        for (int d = 0; d < T1.r; d++)
                        {
                            for (int e = 0; e < T1.c; e++)
                            {
                                for (int f = 0; f < T1.p; f++)
                                {
                                    if (!Peso.FuoriBordi(i - d, j - e, f, 0)) RIS[0, k][i, j] += T1[0, f][d, e] * Peso[k, f][i - d, j - e]; //altrimenti somma 0, cioè non fa nulla
                                }
                            }
                        }
                    }
                }
            }
            return RIS;
        }
        private void AllenaMediano(double Tasso_Apprendimento, Dictionary<Tensore, Matrice> D)
        {
            //Si inizia con l'impianto denso
            ImpiantoDenso ID = ICNN.getDenso();

            Matrice[,] vet = new Matrice[ID.GetProfondità() + 1, D.Count];


            for (int i = 1; i <= ID.GetProfondità(); i++)
            {
                Matrice SommaGrad = null;
                Matrice SommaVarBias = null;
                int k = 0;
                LivelloDenso LCorrente = ID.GetLivelli()[ID.GetProfondità() - i];
                foreach (Tensore Input in D.Keys)
                {
                    Matrice Output = ICNN.Elabora(Input);
                    Matrice OutputDesiderato = D[Input];
                    vet[0, k] = F.derMM(Output, OutputDesiderato);
                    Matrice DerFunzioneAttivazione = LCorrente.GetFunzione().derMM(LCorrente.bias + LCorrente.Input * LCorrente.Pesi);
                    if (SommaGrad == null) { SommaGrad = LCorrente.Input * (vet[i - 1, k] ^ DerFunzioneAttivazione); }
                    else { SommaGrad += LCorrente.Input * (vet[i - 1, k] ^ DerFunzioneAttivazione); }
                    if (SommaVarBias == null) { SommaVarBias = (vet[i - 1, k] ^ DerFunzioneAttivazione); }
                    else { SommaVarBias += (vet[i - 1, k] ^ DerFunzioneAttivazione); }
                    vet[i, k] = (vet[i - 1, k] ^ DerFunzioneAttivazione) * LCorrente.Pesi.Trasponi();
                    k++;
                }
                Matrice GradienteMedio = SommaGrad / D.Count;
                Matrice VarBiasMedia = SommaGrad / D.Count;
                LCorrente.Pesi -= GradienteMedio * Tasso_Apprendimento;
                LCorrente.bias -= GradienteMedio * Tasso_Apprendimento;
            }
            //ora l'immagine e si piagne

            ImpiantoImmagine IM = ICNN.getImm();
            Tensore[,] vet2 = new Tensore[IM.GetProfondità() + 1, D.Count];

            Tensore SommaVarFiltri = null;
            Matrice SommaVarBias2 = null;
            for (int i = 1; i < IM.GetProfondità(); i++)
            {
                LivelloImmagine LCorrente = IM[IM.GetProfondità() - i];
                int k = 0;
                Tensore GradienteFiltro = new Tensore(Tensore.Tensorizza(LCorrente.Pesi), 0);
                Matrice GradienteBias = new Matrice(LCorrente.bias, 0);
                foreach (Tensore Input in D.Keys)
                {

                    vet2[0, k] = Tensore.Tensorizza(vet[ID.GetProfondità(), k]);

                    Tensore[] DerivateFunzioneAttivazione = new Tensore[LCorrente.GetLarghezza()];
                    for (int l = 0; l < LCorrente.GetLarghezza(); l++)
                    {
                        DerivateFunzioneAttivazione[l] = LCorrente.GetFunzione().derTT(LCorrente.bias[0, l] + LCorrente.Input & LCorrente.Pesi[l]);
                    }
                    Tensore DerivataFAtt = Tensore.Tensorizza(DerivateFunzioneAttivazione);
                    vet2[i, k] = CONVSPEC(vet2[i - 1, k] ^ DerivataFAtt, Tensore.Tensorizza(LCorrente.Pesi), Input);
                    GradienteFiltro += DER_C_W(vet2[i - 1, k] ^ DerivataFAtt, Tensore.Tensorizza(LCorrente.Pesi), Input);
                    GradienteBias += DER_C_BIAS(vet2[i - 1, k] ^ DerivataFAtt, LCorrente.bias);

                    k++;

                }
                GradienteFiltro /= D.Count;
                GradienteBias /= D.Count;
                LCorrente.Pesi = Tensore.Vettorizza(Tensore.Tensorizza(LCorrente.Pesi) - GradienteFiltro * Tasso_Apprendimento, "q");
                LCorrente.bias -= GradienteBias * Tasso_Apprendimento;
            }

        }

    }
    public class ImpiantoCNN
    {
        ImpiantoImmagine IM;
        ImpiantoDenso ID;
        public ImpiantoCNN(ImpiantoImmagine iM, ImpiantoDenso iD)
        {
            IM = iM;
            ID = iD;
        }
        public ImpiantoDenso getDenso() { return ID; }
        public ImpiantoImmagine getImm() { return IM; }

        public Matrice Elabora(Tensore Input, double probabilità_Spegnimento = 0)
        {
            return ID.Elabora(Tensore.vettoreAppiattito(IM.Elabora(Input)), probabilità_Spegnimento);
        }
    }
    public class ImpiantoImmagine
    {
        LivelloImmagine[] Livelli;
        private int profondità;

        public LivelloImmagine[] getLivelli() { return Livelli; }
        public int GetProfondità() { return profondità; }
        public LivelloImmagine this[int i]
        {
            get { return Livelli[i]; }
            set { Livelli[i] = value; }
        }
        public ImpiantoImmagine(int larghezza, int profondità, FUNZIONI F, int lFiltro, int hFiltro)
        {
            Livelli = new LivelloImmagine[larghezza];
            this.profondità = profondità;
            for (int i = 0; i < profondità; i++)
            {

                Livelli[i] = new LivelloImmagine(larghezza, F, lFiltro, hFiltro);

            }

        }

        public void AggiungiLivello(LivelloImmagine L)
        {
            profondità++;
            LivelloImmagine[] temp = Livelli;
            Livelli = new LivelloImmagine[profondità];
            Array.Copy(temp, Livelli, profondità - 1);
            Livelli[profondità - 1] = L;
        }
        public Tensore Elabora(Tensore Input)
        {
            for (int i = 0; i < profondità; i++)
            {
                Input = Livelli[i].Elabora(Input);
            }
            return Input;
        }

    }


    public class LivelloImmagine
    {

        public Tensore[] Pesi;
        protected int lFiltro, hFiltro;
        private int larghezza;
        double max, min;
        public Matrice bias;
        FUNZIONI F;
        public Tensore Input, Output;

        public LivelloImmagine(int larghezza, FUNZIONI F, int lFiltro, int hFiltro)
        {
            this.F = F;
            this.larghezza = larghezza;
            Pesi = null;
            bias = null;
            min = -1; max = 1;
            this.lFiltro = lFiltro; this.hFiltro = hFiltro;

        }
        public LivelloImmagine(int larghezza, FUNZIONI F, double min, double max, int lFiltro, int hFiltro)
        {
            this.F = F;
            this.larghezza = larghezza;
            Pesi = null;
            bias = null;
            this.min = min; this.max = max;
            this.lFiltro = lFiltro; this.hFiltro = hFiltro;
        }

        public int GetLarghezza() { return larghezza; }
        private void ImpostaPesi(int l, int h, int c)
        {
            Pesi = new Tensore[larghezza];
            for (int i = 0; i < larghezza; i++)
            {
                Pesi[i] = new Tensore(l, h, c, 1);
            }
            for (int k = 0; k < larghezza; k++)
            {
                for (int i = 0; i < c; i++)
                {
                    Pesi[k][0, i].ValoriACaso(min, max);
                }
            }
            bias = new Matrice(1, larghezza);
            bias.ValoriACaso(min, max);
        }


        public LivelloImmagine Copia()
        {
            LivelloImmagine L;

            L = new LivelloImmagine(this.larghezza, this.F, min, max, lFiltro, hFiltro);
            for (int i = 0; i < larghezza; i++) L.Pesi[i] = Pesi[i].Copia();
            L.bias = bias.Copia();
            return L;
        }

        public FUNZIONI GetFunzione()
        {
            return F;
        }
        public Tensore Elabora(Tensore Input)
        {
            if (lFiltro > Input.r && hFiltro > Input.c) throw new Exception("Filtro troppo grosso rispetto all'immagine");
            if (Input == null) throw new ArgumentException("Input nullo in Elaborazione");
            if (Pesi == null || Pesi[0].p != Input.p)
            {
                ImpostaPesi(lFiltro, hFiltro, Input.p);
            }
            this.Input = Input;
            Tensore RIS = new Tensore(Input.r - Pesi[0].r + 1, Input.c - Pesi[0].c + 1, larghezza, 1);
            for (int i = 0; i < larghezza; i++)
            {
                RIS[0, i] = F.AzioneMM(bias[0, i] + (Input & Pesi[i]).RitornaMat());
            }

            Output = RIS;
            return RIS;


        }


    }*/
}
