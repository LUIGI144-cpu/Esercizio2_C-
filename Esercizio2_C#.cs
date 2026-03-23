using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace esercizio2
{
    class Anagrafica 
    {
        public string codice { get; set; }
        public string nome { get; set; }
        public string cognome { get; set; }
        public bool registrato { get; set; }

        public void Registra()
        {
            Console.WriteLine("Inserisci il tuo nome:");
            nome = Console.ReadLine();
            Console.WriteLine("Inserisci il tuo cognome:");
            cognome = Console.ReadLine();
            Console.WriteLine("Inserisci il tuo codice fiscale:");
            codice = Console.ReadLine();
        }

        public void Mostra()
        {
            Console.WriteLine($"Nome: {nome}, cognome: {cognome}, codice fiscale: {codice}"); 
        }

        public char controllo { get; set; }
        public void sicurezza(char controllo)
        {
            while (controllo != 's')
            {
                Console.WriteLine("Sei sicuro di aver inserito i dati corretti? (s/n)");
            controllo = char.Parse(Console.ReadLine());

            
                if (controllo == 's')
                {
                    Console.WriteLine("ok, perfetto");
                }
                else if (controllo == 'n')
                {
                    Console.WriteLine("Tranquillo rinseriscili:");
                    Registra();
                }
            }

            registrato = true;
            Console.WriteLine("Registrazione avvenuta con successo!");
        }
    }


    class Studente : Anagrafica
    {
        public double voto { get; set; }

        public void Voti()
        {
            while (voto < 1 || voto > 10)
            {
                Console.WriteLine("Inserisci il tuo voto: ");
                voto = double.Parse(Console.ReadLine());

                if (voto < 1 || voto > 10)
                {
                    Console.WriteLine("VOTO NON VALIDO!");
                }
            }
        }


        public bool promosso { get; set; }

        public void Promuovi()
        {
            if (voto >= 6)
            {
                Console.WriteLine("Sei stato promosso complimenti!");
                promosso = true;
            }
            else
            {
                Console.WriteLine("Non sei stato promosso, mi dispiace, ricorda non esiste sconfitta nel cuore di chi combatte");
            }


        }

        public bool Controlla ()
        {
            return promosso; 
        }
    }


    class program 
    {
        static void Main()
        {
            Studente alunno = new Studente();
            alunno.Registra();
            alunno.sicurezza(alunno.controllo);
            alunno.Mostra();
            alunno.Voti();
            alunno.Promuovi();
        }
    }
}