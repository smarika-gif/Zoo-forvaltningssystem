using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;


namespace Zoo_forvaltningssystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool programkører = true;
            while (programkører)
            {
                Console.Clear();
                Console.WriteLine("\t\t╔═══════════════════════ Animal ═══════════════════╗");
                Console.WriteLine("\t\t║                                                  ║ ");
                Console.WriteLine("\t\t║         1. Oprette nye dyr.                      ║ ");
                Console.WriteLine("\t\t║         2. Se liste af dyr.                      ║ ");
                Console.WriteLine("\t\t║         3. Se specifik information om et dyr .   ║ ");
                Console.WriteLine("\t\t║         4. Slette dyr.                           ║ ");
                Console.WriteLine("\t\t║                                                  ║ ");
                Console.WriteLine("\t\t║                   9. EXIT.                       ║ ");
                Console.WriteLine("\t\t╚══════════════════════════════════════════════════╝");
                Console.WriteLine();

                Console.Write("Indtaste dit vælg: ");
                int vælg = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                switch (vælg)
                {
                    case 1:
                        OptionOprette();
                        break;

                    case 2:
                        OptionListe();
                        break;

                    case 3:
                        OptionInformation();
                        break;

                    case 4:
                        OptionSlette();
                        break;

                    case 9:
                        programkører = false;
                        break;

                    default:
                        Console.WriteLine("\t Ugyldigt valg. Prøv igen! Tyk ENTER");
                        Console.WriteLine();
                        Console.ReadKey();
                        break;
                }


            }
        }

            static List<Animal> list = new List<Animal>();
        
        public static void OptionOprette() 
        {
           
            Console.WriteLine("\t\tDu har vælgt at oprette nye dyr!");
            Console.WriteLine();

            Console.Write("\t\t\tHvilken species dyr vil du gerne oprette?: ");            
            string Dyr = Console.ReadLine();
            Console.WriteLine();


            Console.Write("Navn: ");
            string navn = Console.ReadLine();
            Console.WriteLine();

            Console.Write("Alder: ");
            int alder = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();

            Console.Write("Weight: ");
            double weight = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine();

            Console.WriteLine("Din dyr er belv oprettet!");
            Console.WriteLine();

            Console.WriteLine("\t Tyk ENTER for at forsætte.");


            Animal newDyr = new Animal(navn, alder, weight,Dyr);
           list.Add(newDyr);

            Console.ReadKey();
        }

        public static void OptionListe()
        {
            Console.WriteLine("\tDu har vælgt at se liste af dyr!");
            Console.WriteLine();
            if (list.Count == 0)
            {
                Console.WriteLine("Ingen dyr fundet!");
                Console.WriteLine();
                Console.WriteLine("\t Tyk ENTER for at forsætte.");
                Console.ReadKey();
            }
            else
            {
                foreach (Animal dyr in list)
                {
                    Console.WriteLine("\t {0}", dyr.Species);
                    Console.WriteLine();
                    Console.ReadKey();
                    Console.WriteLine("\t Tyk ENTER for at forsætte.");
                }


                Console.ReadKey();
            }
            
        }

        public static void OptionInformation()
        {
            Console.WriteLine("\tDu har vælgt at se specifik information om et dyr!");
            Console.WriteLine();
            if (list.Count == 0)
            {
                Console.WriteLine("Ingen dyr fundet! Du skal oprette dyr for at se specifik information om dyr.");
                Console.WriteLine();
                Console.WriteLine("\t Tyk ENTER for at forsætte.");
                Console.ReadKey();
            }
            else
            {
                foreach (Animal animal in list)
                {
                    Console.WriteLine("\t Species: {0}.", animal.Species);
                    Console.WriteLine("\t Navn: {0}.", animal.Navn);
                    Console.WriteLine("\t Alder: {0} år.", animal.Alder);
                    Console.WriteLine("\t Weight: {0}.", animal.Weight);
                    Console.WriteLine();
                    Console.WriteLine("\t Tyk ENTER for at forsætte.");
                    Console.ReadKey();
                   
                }
            }
                Console.ReadKey();
        }

        public static void OptionSlette()
        {
            Console.WriteLine("\tDu har vælgt at slette dyr!");

            Console.WriteLine();
            Console.ReadKey();
        }
    }
}
