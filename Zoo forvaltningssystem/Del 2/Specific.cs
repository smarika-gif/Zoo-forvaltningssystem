using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo_forvaltningssystem.Del_2
{
   
      public  class Animal
        {
            public string Navn;
            public int Alder;
            public double Weight;
            public string Species;


            public Animal(string name, int age, double weight, string species)
            {
                Navn = name;
                Alder = age;
                Weight = weight;
                Species = species;

            }


        }
       public class Hunde : Animal
        {
            public Hunde() : base("", 0, 0.0, "Hunde") { }


            public string MakeSound()
            {
                return " WOOF WOOF ";

            }



        }
        class Katte : Animal
        {
            public Katte() : base("", 0, 0, "Katte") { }

            public string CatSound()
            {
                return "Meow";
            }


        }

        class Fugle : Animal
        {
            public Fugle() : base("", 0, 0, "Fugle") { }

            public string FugleSound()

            {
                 return "Chirp Chrip";
             }


        }
    }


