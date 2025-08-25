using RaffinazioneDati;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RaffinazioneDati
{
    using Reti_Neurali;
#pragma once
    using System;
    using System.CodeDom;
    using System.Globalization;
    using System.Security.Cryptography;

    
    class Programma
    {
        public static void Clear() {
            Console.SetCursorPosition(0, Console.CursorTop);
            Console.Write("");
        }
        public static double[] v(params double[] doubles)
        {
            return doubles;
        }
        public static int[] v(params int[] ints)
        {
            return ints;
        }
        static void Main(string[] args)
        {


            
            Immagine Imm = new Immagine(@"C:\Users\AleZu\Downloads\MNIST Dataset JPG format\MNIST Dataset JPG format\MNIST - JPG - training\1\99.jpg");
            Impianto ID = new Impianto();
            ID.AggiungiLivello(new LivelloImmagine(32, new RELU(),-0.2,0.2,3,3));
            ID.AggiungiLivello(new LivelloPooling(2,2,2));
            ID.AggiungiLivello(new LivelloImmagine(64, new RELU(), -0.2, 0.2, 3, 3));
            ID.AggiungiLivello(new LivelloPooling(2, 2, 2));
            ID.AggiungiLivello(new LivelloDenso(64, new RELU(), -0.1, 0.1));
            ID.AggiungiLivello(new LivelloDenso(1, new NULLA()));
            

            Dictionary<Tensore,Tensore> Allenamento = TestImmagini1C.Genera(@"C:\Users\AleZu\Downloads\MNIST Dataset JPG format\MNIST Dataset JPG format\MNIST - JPG - training - Copia");
            
            
            
            

            //RETROPROPAGAZIONE
            Retropropagazione_Mediana_Densa R = new Retropropagazione_Mediana_Densa(ID);
            R.Allena(0.00001, Allenamento, 0.5, 5, 0, 0.001);
            Console.WriteLine(ID.Elabora(new Immagine(@"C:\Users\AleZu\Downloads\MNIST Dataset JPG format\MNIST Dataset JPG format\MNIST - JPG - testing\4\9412.jpg").GetTensore())); //è il 4
            




            /*
            Vettore V1 = new Vettore(10,3,0);
            Vettore V2 = Vettore.Concatena(new Vettore(3, 3, 0), new Vettore(4, 5, 0), new Vettore(3,1,0));
            Console.WriteLine("1 - " + V1.Nodi());
            Console.WriteLine(V2.Nodi());
            V1[2, 5] = V2[5, 8];
            Console.WriteLine("2 - "+V1.Nodi());
            V1 *= V2;
            Console.WriteLine("3 - " + V1.Nodi());
            Console.WriteLine(V1[9]);
            */



            /*
            Immagine Imm = new Immagine(@"C:\Users\AleZu\Downloads\MNIST Dataset JPG format\MNIST Dataset JPG format\MNIST - JPG - training\1\99.jpg");
            NeoImpianto ID = new NeoImpianto();
            ID.AggiungiLivello(new NeoLivelloImmagine(32, new RELU(), -0.7, 0.7, 3, 3));
            ID.AggiungiLivello(new NeoLivelloPooling(2, 2, 2));
            ID.AggiungiLivello(new NeoLivelloImmagine(64, new RELU(), -0.7, 0.7, 3, 3));
            ID.AggiungiLivello(new NeoLivelloDenso(128, new RELU()));
            ID.AggiungiLivello(new NeoLivelloDenso(1, new NULLA()));


            Dictionary<NeoTensore, NeoTensore> Allenamento = DizionarioImmagini.Genera(@"C:\Users\AleZu\Downloads\MNIST Dataset JPG format\MNIST Dataset JPG format\MNIST - JPG - training - Copia");





            //RETROPROPAGAZIONE
            NeoRetropropagazione R = new NeoRetropropagazione(ID);
            R.Allena(0.05, Allenamento, 0.5, 1, 0);
            ID.Elabora(new Immagine(@"C:\Users\AleZu\Downloads\MNIST Dataset JPG format\MNIST Dataset JPG format\MNIST - JPG - testing\4\9412.jpg").GetNeoTensore()); //è il 4
            */

            /*
            Tensore T1 = new Tensore(new double[] { 6}, new int[] { 1,1 });
            Tensore T2 = new Tensore(new double[] { 2, 4, 6, 8}, new int[] { 2, 2});
            
            Console.WriteLine(T1*T2);*/
            

            /*
            NeoTensore T1 = new NeoTensore(new int[] { 3,3 },1);
            NeoTensore T3 = new NeoTensore(new int[] { 3,3,100 }, 1);
            
            
            
            T1.ValoriACaso(-0.7,0.7);


            Console.WriteLine(T1);
            Console.WriteLine(T1.Estrudi(5));
            
            Console.WriteLine("Cifra decimale "+T1.GetPrecisione() + "Compressione " + T1.ElementiRisparmiati());
            */

            
            /*
            Tensore T1 = new Tensore(new int[] { 3,2});
            Tensore T2 = new Tensore(new int[] { 2 });


            T1.ValoriACaso(-1,1);
            T2.Imposta(10);

            Console.WriteLine(T1);
            Console.WriteLine(T2);
            Console.WriteLine(T1*T2);
            */
            

        }
    }
}
