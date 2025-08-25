using Reti_Neurali;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reti_Neurali
{
    public class NeoImpianto { 
    NeoLivello[] Livelli;
    private int profondità;



    public NeoImpianto()
    {
        Livelli = null;
        profondità = 0;

    }
    public NeoImpianto Copia()
    {
        NeoImpianto I = new NeoImpianto();
        foreach (NeoLivello L in GetLivelli())
        {
            I.AggiungiLivello(L.Copia());
        }
        return I;
    }
    public NeoLivello this[int i]
    {
        get { return Livelli[i]; }
        set { Livelli[i] = value; }
    }
    public void DropOut(double probabilità_spegnimento, NeoTensore Output)
    {
        for (int i = 0; i < Output.GetDimensione(1); i++) //tutti gli hidden layer
        {
            double Acceso_o_Spento = Sorte.ACaso(0, 1);
            if (Acceso_o_Spento < probabilità_spegnimento) Output[[1, i]] = 0;//se 0.7 è la probabilità che sarà spento allora il numero causale probabilmente entrerà nell'if 
        }
        Output *= (1 / (1 - probabilità_spegnimento));

    }
    public void AggiungiLivelli(NeoLivello L, int n)
    {
        for (int i = 0; i < n; i++)
        {
            AggiungiLivello(L);
        }
    }
    public void CopiaProfonda(NeoImpianto I)
    {
        this.profondità = I.GetProfondità();
        this.Livelli = new NeoLivello[profondità];
        int i = 0;
        foreach (NeoLivello L in I.GetLivelli())
        {
            Livelli[i] = L;
            i++;
        }
    }

    public void AggiungiLivello(NeoLivello L)
    {
        NeoLivello[] temp = Livelli;
        profondità++;
        Livelli = new NeoLivello[profondità];
        if (temp != null) temp.CopyTo(Livelli, 0);
        Livelli[profondità - 1] = L;

    }
    public NeoLivello[] GetLivelli()
    {
        return Livelli;
    }
    public NeoImpianto(NeoLivello[] Livelli)
    {
        profondità = Livelli.Length;
        this.Livelli = Livelli;
    }

    public void Reimposta(NeoTensore Input)
    {
        NeoLivello NeoLivelloPrec = null;
        foreach (NeoLivello L in Livelli)
        {
            if (NeoLivelloPrec != null)
                L.ImpostaPesi(NeoLivelloPrec.GetLarghezza());
            else L.ImpostaPesi(Input.GetDimensione(1));
            NeoLivelloPrec = L;
        }
    }
    public NeoTensore Elabora(NeoTensore Input, double probabilità_spegnimento = 0)
    {

        for (int i = 0; i < profondità; i++)
        {
            Input = this.Livelli[i].Elabora(Input); //input si modifica fino all'ultimo lvl 
            if (i < profondità - 1) DropOut(probabilità_spegnimento, Input); //il controllo sul primo NeoLivello non serve.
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
            s += "---------------- NeoLivello " + i.ToString() + " ----------------\n" + Livelli[i].ToString() + "\n";
        }
        return s;
    }
}

public class NeoLivello
{
    public NeoTensore Pesi, bias;
    virtual public NeoLivello Copia() => throw new NotImplementedException();
    virtual public void ImpostaPesi(int dimInput) => throw new NotImplementedException();
    virtual public int GetLarghezza() => throw new NotImplementedException();
    virtual public NeoTensore Elabora(NeoTensore T) => throw new NotImplementedException();
    virtual public void Retropropagazione(NeoTensore ValoreTrascinato, out NeoTensore Gradiente, out NeoTensore VarBias, out NeoTensore ValoreTrascinatoOut) => throw new NotImplementedException();
}
public class NeoLivelloDenso : NeoLivello
{

    public int larghezza;
    public NeoTensore Input;
    public NeoTensore Output;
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
        Pesi = new NeoTensore(new int[] { dimInput, dimOut });
        bias = new NeoTensore(new int[] { 1, dimOut });

        Pesi.ValoriACaso(min, max);
        bias.Imposta(0);
    }
    public NeoLivelloDenso(int larghezza, Funzioni F)
    {
        this.F = F;
        this.larghezza = larghezza;
        Pesi = null;
        bias = null;
        min = -1; max = 1;

    }
    public NeoLivelloDenso(int larghezza, Funzioni F, double min, double max)
    {
        this.F = F;
        this.larghezza = larghezza;
        Pesi = null;
        bias = null;
        this.min = min; this.max = max;
    }
    override public NeoLivello Copia()
    {
        NeoLivelloDenso L;

        L = new NeoLivelloDenso(this.larghezza, this.F, min, max);
        L.Pesi = NeoTensore.Copia(Pesi);
        L.bias = NeoTensore.Copia(bias);
        return L;
    }

    public Funzioni GetFunzione()
    {
        return F;
    }
    override public NeoTensore Elabora(NeoTensore Input)
    {
        if (Input == null) throw new ArgumentException("Input nullo in Elaborazione");
        Input.Ristruttura(new int[] { 1, Input.GetQuantitàElem() });
        if (Pesi == null || Pesi.GetDimensione(0) != Input.GetDimensione(1))
        {

            if (F.GetType() == new TANH().GetType()) ImpostaPesiXavier(Input.GetDimensione(1));

            else ImpostaPesi(Input.GetDimensione(1));
        }
        NeoTensore M = Input * Pesi; //array 1 D che non ci deve stare

        this.Input = Input;
        this.Output = F.azione(M + bias);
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
    override public void Retropropagazione(NeoTensore ValoreTrascinato, out NeoTensore Gradiente, out NeoTensore VarBias, out NeoTensore ValoreTrascinatoOut)
    {
        NeoTensore DerAttivazione = GetFunzione().der(bias + (Input * Pesi));
        NeoTensore delta = (ValoreTrascinato ^ (DerAttivazione));
        VarBias = delta;
        Gradiente = NeoTensore.Trasponi(Input) * delta;
        ValoreTrascinatoOut = delta * NeoTensore.Trasponi(Pesi);
        Gradiente /= Gradiente.Norma(); VarBias /= VarBias.Norma();
    }
    override public int GetLarghezza() { return larghezza; }
}

public class NeoLivelloImmagine : NeoLivello
{

    public int larghezza;
    public NeoTensore Input;
    public NeoTensore Output;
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
        Pesi = new NeoTensore(new int[] { righeFiltro, colonneFiltro, dimInput, dimOut });
        bias = new NeoTensore(new int[] { 1, dimOut });

        Pesi.ValoriACaso(min, max);
        bias.Imposta(0);
    }
    public NeoLivelloImmagine(int larghezza, Funzioni F, int righeFiltro, int colonneFiltro)
    {
        this.F = F;
        this.larghezza = larghezza;
        Pesi = null;
        bias = null;
        min = -1; max = 1;
        this.righeFiltro = righeFiltro; this.colonneFiltro = colonneFiltro;
    }
    public NeoLivelloImmagine(int larghezza, Funzioni F, double min, double max, int righeFiltro, int colonneFiltro)
    {
        this.F = F;
        this.larghezza = larghezza;
        Pesi = null;
        bias = null;
        this.min = min; this.max = max;
        this.righeFiltro = righeFiltro; this.colonneFiltro = colonneFiltro;
    }
    override public NeoLivello Copia()
    {
        NeoLivelloImmagine L;

        L = new NeoLivelloImmagine(this.larghezza, this.F, min, max, righeFiltro, colonneFiltro);

        L.Pesi = NeoTensore.Copia(Pesi);
        L.bias = NeoTensore.Copia(bias);
        return L;
    }

    public Funzioni GetFunzione()
    {
        return F;
    }
    override public NeoTensore Elabora(NeoTensore Input)
    {
        if (Input == null) throw new ArgumentException("Input nullo in Elaborazione");
        if (Pesi == null || Pesi.GetDimensione(0) != Input.GetDimensione(1))
        {

            if (F.GetType() == new TANH().GetType()) ImpostaPesiXavier(Input.GetDimensione(1));

            else ImpostaPesi(Input.GetDimensione(2));
        }
        Output = new NeoTensore(new int[] { Input.GetDimensione(0) - Pesi.GetDimensione(0) + 1, Input.GetDimensione(1) - Pesi.GetDimensione(1) + 1, larghezza });
        
        
        for (int k = 0; k < larghezza; k++)
        {
            NeoTensore Ris = Input & Pesi[new int[] { 0, 0, 0, k }, new int[] { Pesi.GetDimensione(0), Pesi.GetDimensione(1), Pesi.GetDimensione(2), 1 }];
            Output[new int[] { 0, 0, k }, new int[] { Ris.GetDimensione(0), Ris.GetDimensione(1), 1 }] = F.azione(Ris + bias[new int[] { 0, k }]);
        }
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
    override public void Retropropagazione(NeoTensore ValoreTrascinato, out NeoTensore Gradiente, out NeoTensore VarBias, out NeoTensore ValoreTrascinatoOut)
    {
        NeoTensore DerAttivazione = new NeoTensore(new int[] { Input.GetDimensione(0) - Pesi.GetDimensione(0) + 1, Input.GetDimensione(1) - Pesi.GetDimensione(1) + 1, larghezza });
        for (int k = 0; k < larghezza; k++)
        {
            NeoTensore Ris = Input & Pesi[new int[] { 0, 0, 0, k }, new int[] { Pesi.GetDimensione(0), Pesi.GetDimensione(1), Pesi.GetDimensione(2), 1 }];
            DerAttivazione[new int[] { 0, 0, k }, new int[] { Ris.GetDimensione(0), Ris.GetDimensione(1), 1 }] = F.der(Ris + bias[new int[] { 0, k }]);
        }

        ValoreTrascinato.Ristruttura(DerAttivazione); //reverse dell'azione di appiattimento nella retropropagazione che si fa la rete neurale al contrario
        NeoTensore delta = (ValoreTrascinato ^ (DerAttivazione));
        VarBias = new NeoTensore(bias);
        ValoreTrascinatoOut = new NeoTensore(Input);
        NeoTensore FettaGradiente = new NeoTensore(Tensore.Slice<int>(Pesi.GetDimensioni(), 0, -1));

        ValoreTrascinatoOut.Imposta(0);
        NeoTensore FettaValoreTrascinatoOut = ValoreTrascinatoOut[2, 0];

        for (int a = 0; a < delta.GetDimensione(0); a++)
        {
            for (int b = 0; b < delta.GetDimensione(1); b++)
            {
                int righeAccettabili = Math.Min(delta.GetDimensione(0), a + Pesi.GetDimensione(0));
                int colonneAccettabili = Math.Min(delta.GetDimensione(1), b + Pesi.GetDimensione(1));

                FettaValoreTrascinatoOut[new int[] { a, b, 0 }] = NeoTensore.SommaInterna(delta[new int[] {a,b,0}, new int[] {righeAccettabili, colonneAccettabili, delta.GetDimensione(2)}] ^ Pesi[new int[] { 0, 0, 0,0 }, new int[] { righeAccettabili, colonneAccettabili, 1, delta.GetDimensione(2) }]); //!!!questo forse può essere fatto a blocchi con delta*... implementa "shift" ottimizzato per NeoNeoTensore

                }
        }
        ValoreTrascinatoOut = FettaValoreTrascinatoOut.Estendi(Input.GetDimensione(2) - 1, FettaValoreTrascinatoOut, 2);


        VarBias.Imposta(0);
        for (int a = 0; a < VarBias.GetDimensione(1); a++)
        {
            VarBias[new int[] { 0, a }] = NeoTensore.SommaInterna(delta[new int[] { 0, 0, a }, new int[] {delta.GetDimensione(0), delta.GetDimensione(1),1}]);
        }


        for (int c = 0; c < FettaGradiente.GetDimensione(2); c++)
        {
            NeoTensore FettaInput = Input[new int[] { 0, 0, c }, new int[] { Input.GetDimensione(0), Input.GetDimensione(1), 1 }];
            NeoTensore FettaInputEstesa = FettaInput.Estendi(delta.GetDimensione(2) - 1, FettaInput, 2);
            FettaGradiente[new int[] { 0, 0, c }, new int[] { FettaGradiente.GetDimensione(0), FettaGradiente.GetDimensione(1), 1 }] = delta & FettaInputEstesa;
        }
        Gradiente = FettaGradiente.Estrudi(Pesi.GetDimensione(3));
        Gradiente /= Gradiente.Norma(); VarBias /= VarBias.Norma();


        Console.WriteLine("Calcolo gradiente " + Gradiente + "\n\nvarbias " + VarBias + "\n\nDerIn" + ValoreTrascinatoOut + "\n______________________________________________________________\n");
    }
    override public int GetLarghezza() { return larghezza; }
}


public class NeoLivelloPooling : NeoLivello //solo la cella vincitrice (col massimo) si becca il gradiente in crescita
{
    private int passo, righe, colonne;
    int[][] posizioniRelativeMassimi; NeoTensore Input, Output;
    public NeoLivelloPooling(int passo, int righe, int colonne)
    {
        this.passo = passo;
        this.righe = righe;
        this.colonne = colonne;

    }
    override public NeoLivello Copia()
    {
        NeoLivelloPooling LP = new NeoLivelloPooling(passo, righe, colonne);
        return LP;
    }

    override public int GetLarghezza() { return 1; }
    override public NeoTensore Elabora(NeoTensore T)
    { //per ogni fetta il pooling si applica in maniera indiepndnete

        if ((T.GetDimensione(0) - righe) % passo != 0 || (T.GetDimensione(1) - colonne) % passo != 0) throw new ArgumentException("T non ha dimensioni multiple del pooling");
        this.Input = T;
        Output = new NeoTensore(new int[] { (T.GetDimensione(0) - righe) / passo + 1, (T.GetDimensione(1) - colonne) / passo + 1, T.GetDimensione(2) });

        posizioniRelativeMassimi = new int[Output.GetDimensione(0) * Output.GetDimensione(1) * Output.GetDimensione(2) + 1][];

        for (int p = 0; p < Output.GetDimensione(2); p++)
        {
            for (int i = 0; i < Output.GetDimensione(0); i++)
            {
                for (int j = 0; j < Output.GetDimensione(1); j++)
                {
                    int indice = p * Output.GetDimensione(1) * Output.GetDimensione(0) + i * Output.GetDimensione(1) + j;
                    Output[new int[] { i, j, p }] = NeoTensore.Max(T[new int[] { i * righe, j * colonne, p }, new int[] { righe, colonne, 1 }], out posizioniRelativeMassimi[indice]);
                }
            }

        }

        return Output;
    }
    override public void Retropropagazione(NeoTensore ValoreTrascinato, out NeoTensore Gradiente, out NeoTensore VarBias, out NeoTensore ValoreTrascinatoOut)
    {
        Gradiente = null;
        VarBias = null;
        ValoreTrascinatoOut = new NeoTensore(Input);


        for (int p = 0; p < ValoreTrascinato.GetDimensione(2); p++) //la èrofondità di input e di output sono uguali
        {

            for (int i = 0; i < ValoreTrascinato.GetDimensione(0); i++)
            {
                for (int j = 0; j < ValoreTrascinato.GetDimensione(1); j++)
                {
                    NeoTensore Minore = new NeoTensore(new int[] { righe, colonne, 1 });
                    Minore.Imposta(0);
                    int indice = p * ValoreTrascinato.GetDimensione(1) * ValoreTrascinato.GetDimensione(0) + i * ValoreTrascinato.GetDimensione(1) + j;
                    Minore[posizioniRelativeMassimi[indice]] = ValoreTrascinato[2, p][new int[] { i, j, 0 }];

                    ValoreTrascinatoOut[new int[] { i * righe, j * colonne, p }, new int[] { righe, colonne, 1 }] = Minore;

                }
            }

        }


    }
    public override string ToString()
    {
        return "NeoLivello pooling con righe: " + righe.ToString() + "colonne: " + colonne.ToString() + " passo: " + passo.ToString();
    }

}
}
