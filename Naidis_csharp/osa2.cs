using System;
using System.Text;
using System.Text.RegularExpressions;

namespace cssharp
{
    internal class osa2
    {
        private static string SisestaNimi(string prompt)
        {
            string nimi;
            while (true)
            {
                Console.Write(prompt);
                nimi = Console.ReadLine();
                if (Regex.IsMatch(nimi, @"^[A-Za-z]+$"))
                    break;
                else
                    Console.WriteLine("Palun sisesta oma nimi ainult inglise keeles, ilma numbrite ja erimärkideta!");
            }
            return nimi;
        }

        private static int SisestaInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            int number;
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out number) && number >= min && number <= max)
                    break;
                else
                    Console.WriteLine($"Palun sisesta korrektne arv vahemikus {min} kuni {max}!");
            }
            return number;
        }

        private static float SisestaFloat(string prompt)
        {
            float number;
            while (true)
            {
                Console.Write(prompt);
                if (float.TryParse(Console.ReadLine(), out number))
                    break;
                else
                    Console.WriteLine("Palun sisesta korrektne number!");
            }
            return number;
        }

        private static string SisestaValik(string prompt, string[] valikud)
        {
            string sisend;
            while (true)
            {
                Console.Write(prompt);
                sisend = Console.ReadLine().Trim().ToLower();
                foreach (var valik in valikud)
                {
                    if (sisend == valik.ToLower())
                        return sisend;
                }
                Console.WriteLine("Palun vali lubatud valik.");
            }
        }

        public static string Juku(string nimi = "Juku")
        {
            int vanus = 0;
            string vastus = "";
            string pilet = "";

            nimi = SisestaNimi("Sisesta oma nimi: ");

            if (nimi.ToLower() == "juku")
            {
                Console.WriteLine("Lähme kinno!");
                vanus = SisestaInt("Sisesta oma vanus: ", 1, 99);

                if (vanus < 6)
                    pilet = "Sulle on kinopilet tasuta!";
                else if (vanus <= 14)
                    pilet = "Sulle on kinopilet lastepilet!";
                else if (vanus <= 65)
                    pilet = "Sulle on kinopilet täispilet!";
                else
                    pilet = "Sulle on kinopilet sooduspilet!";
            }
            else
            {
                Console.WriteLine("Ma olen hõivatud");
            }

            Console.WriteLine(pilet);
            return vastus;
        }

        public static void pinginabrid()
        {
            string nimi1 = SisestaNimi("1. Sisesta oma nimi: ");
            string nimi2 = SisestaNimi("2. Sisesta oma nimi: ");

            Console.WriteLine($"{nimi1} ja {nimi2} te olete pinginabrid");
        }

        public static void pindala()
        {
            float a = SisestaFloat("Sisesta ristküliku esimene külg: ");
            float b = SisestaFloat("Sisesta ristküliku teine külg: ");
            float pindala = a * b;
            Console.WriteLine($"Ristküliku pindala on {pindala}");
        }

        public static void soodus()
        {
            float hind = SisestaFloat("Sisesta hind: ");
            hind = hind * 1.3f;
            Console.WriteLine($"Hind on {hind}");
        }

        public static void tem()
        {
            float tem = SisestaFloat("Sisesta temperatuur: ");
            if (tem < 18)
                Console.WriteLine("Temperatuur on alla 18");
            else
                Console.WriteLine("Temperatuur on üle nulli");
        }

        public static void pikk()
        {
            float pikk = SisestaFloat("Sisesta sinu pikkus: ");
            if (pikk < 150)
                Console.WriteLine("Sa oled lühike");
            else if (pikk <= 180)
                Console.WriteLine("Sa oled keskmise pikkusega");
            else
                Console.WriteLine("Sa oled pikk");
        }

        public static void pood()
        {
            string[] products = { "piim", "sai", "leib" };
            float[] prices = { 1.2f, 0.8f, 1.5f };
            float tulemus = 0;

            for (int i = 0; i < products.Length; i++)
            {
                Console.WriteLine($"Vali, mida sa tahad ostida ({i + 1}. {products[i]}): ");
                string ost = SisestaValik("Vali (1/2/3): ", new string[] { "1", "2", "3" });
                int mitu = SisestaInt("Kui palju tahad osta?: ", 1, 1000);

                int index = int.Parse(ost) - 1;
                tulemus += prices[index] * mitu;
                Console.WriteLine($"Sa ostsid {products[index]} hinnaga {prices[index] * mitu}€");
            }

            Console.WriteLine($"Sa ostsid kokku {tulemus}");
        }
    }
}