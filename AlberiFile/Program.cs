using System;
using System.IO;
using Libreria;

string percorso = @"C:\Users\User\Desktop\ProvaFiles";

if (!Directory.Exists(percorso))
        {
            Console.WriteLine("Cartella non valida!");
            return;
        }

        Albero albero = new Albero();

        DirectoryInfo dir = new DirectoryInfo(percorso);
        FileInfo[] files = dir.GetFiles("*", SearchOption.AllDirectories);

        foreach (FileInfo file in files)
        {
            albero.Radice = albero.Inserisci(albero.Radice, file.Length);
        }

        long totale = albero.CalcolaPesoTotale(albero.Radice);
        Console.WriteLine("Peso totale dei file: " + totale + " byte");
    