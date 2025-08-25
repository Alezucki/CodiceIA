using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reti_Neurali
{
    //aggiungere anche una funzione Allena_e_Verifica()
    static class TestSottrazione
    {
        static Dictionary<Tensore, Tensore> D;
        public static Dictionary<Tensore, Tensore> Genera(int dim, int maxintervallo = 10)
        {
            D = new Dictionary<Tensore, Tensore>();
            for (int i = 0; i < dim; i++)
            {
                double v1 = Sorte.ACaso(0, maxintervallo);
                double v2 = Sorte.ACaso(0, maxintervallo);
                double ris = v1 - v2;
                D.Add(new Tensore(new double[] { v1,v2 }, new int[] {1,2}), new Tensore(new double[] { ris }, new int[] {1}));
            }
            return D;
        }

    }
    static class TestMoltiplicazione
    {
        static Dictionary<Tensore, Tensore> D;
        public static Dictionary<Tensore, Tensore> Genera(int dim, int maxintervallo = 10)
        {
            D = new Dictionary<Tensore, Tensore>();
            for (int i = 0; i < dim; i++)
            {
                double v1 = Sorte.ACaso(0, maxintervallo);
                double v2 = Sorte.ACaso(0, maxintervallo);
                double ris = v1 * v2;
                D.Add(new Tensore(new double[] { v1, v2 }, new int[] { 1, 2 }), new Tensore(new double[] { ris }, new int[] { 1,1 }));
            }
            return D;
        }

    }
    static class TestImmagini3C
    {
        static Dictionary<Tensore, Tensore> D;
        public static Dictionary<Tensore, Tensore> Genera(string str)
        {
            Dictionary<string, Tensore> Cartelle_Risultato = new Dictionary<string, Tensore>();
            string[] cartelle = Dir.UltimeDir(str);
            foreach(string cartella in cartelle)
            {
                Cartelle_Risultato.Add(cartella, Convertitore.ConvertiInInt(cartella));
            }
            D = new Dictionary<Tensore, Tensore>();
            foreach (string s in Cartelle_Risultato.Keys)
            {
                    string[] files = Directory.GetFiles(str+"\\"+s);
                
                for (int i = 0;i < files.Length; i++)
                {
                    D.Add(new Immagine(files[i]).GetTensore()/255, Cartelle_Risultato[s]); //Tensore risultato e i vari input
                }

            }
            return D;
        }

    }
    static class TestImmagini1C
    {
        static Dictionary<Tensore, Tensore> D;
        public static Dictionary<Tensore, Tensore> Genera(string str)
        {
            Dictionary<string, Tensore> Cartelle_Risultato = new Dictionary<string, Tensore>();
            string[] cartelle = Dir.UltimeDir(str);
            foreach (string cartella in cartelle)
            {
                Cartelle_Risultato.Add(cartella, Convertitore.ConvertiInInt(cartella));
            }
            D = new Dictionary<Tensore, Tensore>();
            foreach (string s in Cartelle_Risultato.Keys)
            {
                string[] files = Directory.GetFiles(str + "\\" + s);

                for (int i = 0; i < files.Length; i++)
                {
                    D.Add(new Immagine1C(files[i]).GetTensore() / 255, Cartelle_Risultato[s]); //Tensore risultato e i vari input
                }

            }
            return D;
        }

    }

    static class DizionarioImmagini
    {
        static Dictionary<NeoTensore, NeoTensore> D;
        public static Dictionary<NeoTensore, NeoTensore> Genera(string str)
        {
            Dictionary<string, NeoTensore> Cartelle_Risultato = new Dictionary<string, NeoTensore>();
            string[] cartelle = Dir.UltimeDir(str);
            foreach (string cartella in cartelle)
            {
                Cartelle_Risultato.Add(cartella, Convertitore.ConvertiInIntNeo(cartella));
            }
            D = new Dictionary<NeoTensore, NeoTensore>();
            foreach (string s in Cartelle_Risultato.Keys)
            {
                string[] files = Directory.GetFiles(str + "\\" + s);

                for (int i = 0; i < files.Length; i++)
                {
                    D.Add(new Immagine(files[i]).GetNeoTensore(), Cartelle_Risultato[s]); //Tensore risultato e i vari input
                }

            }
            return D;
        }

    }

    static class Convertitore
    {
        public static Tensore ConvertiInInt(string str)
        {
            return new Tensore(new double[] { int.Parse(str) }, new int[] { 1, 1 });
        }
        public static NeoTensore ConvertiInIntNeo(string str)
        {
            return new NeoTensore(new double[] { int.Parse(str) }, new int[] { 1, 1 });
        }
    }
    static class Dir
    {
        public static string[] UltimeDir(string str) {
            string[] s = Directory.GetDirectories(str);
            for (int j=0;j<s.Length;j++)
            {
                str = "";
                for (int i = s[j].Length - 1; i >= 0; i--)
                {
                    if (s[j][i] == '\\') break;
                    str = s[j][i] + str;
                    
                }
                s[j] = str;
            }
            return s;
        }

    }

}

