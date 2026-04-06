using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cssharp
{
    internal class start_page_Osa4cs

    {
        public static void Main(string[] args)
        {

            while (true)
            {
                Console.WriteLine("4. Osa Funktsioonid");
                string valik = Console.ReadLine();
                string fail = "";
                List<string> list= new List<string>();
                switch (valik)
                {
                    case "1": osa4.Faili_kirjutamine(); break;
                    case "2": osa4.Faili_lugemine(); break;
                       
                    case "3":
                        Console.Write("failinimi: ");
                        fail = Console.ReadLine();
                        osa4.Ridade_lugemine(fail);
                  

                        break;
                    case "4":
                        Console.Write("failinimi: ");
                        fail = Console.ReadLine();
                        list =  osa4.Ridade_lugemine_listiks(fail);
                        break;

                    case "5": osa4.Listi_muutmine_kuvamine(); break;
                    case "6": osa4.Otsing_nimekirjast(); break;
                    case "7":osa4.Listi_salvestamine(); break;
                        



                        break;
                    default: Console.Write("sisesta kehtiv number: "); break;
                }
            }
        }
    }
}
