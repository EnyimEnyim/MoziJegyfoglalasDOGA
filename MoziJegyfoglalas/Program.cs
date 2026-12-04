using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoziJegyfoglalas
{
    internal class Program
    {
        private static bool[] Foglalt = new bool[20];
        static void Main(string[] args)
        {

            Console.OutputEncoding = Encoding.UTF8;


            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("========== MOZI – HELYFOGLALÁS ==========");
                Console.WriteLine("1. Helyek megjelenítése");
                Console.WriteLine("2. Helyfoglalás");
                Console.WriteLine("3. Foglalás lemondása");
                Console.WriteLine("4. Statisztika");
                Console.WriteLine("5. Első szabad hely");
                Console.WriteLine("0. Kilépés");

                int valasztas = SzamBekeres("Választás: ");
                Console.WriteLine();

                switch (valasztas)
                {
                    case 1: HelyekKiirasa(); break;
                    case 2: Foglalas(); break;
                    case 3: Lemondas(); break;
                    case 4: Statisztika(); break;
                    case 5: ElsoSzabadHely(); break;
                    case 0: return;
                    default: Console.WriteLine("Nincs ilyen menüpont."); break;
                }
            }
        }

        // KÉSZ: biztonságos egészszám-beolvasás.
        private static int SzamBekeres(string kerdes)
        {
            int szam;
            while (true)
            {
                Console.Write(kerdes);
                if (int.TryParse(Console.ReadLine(), out szam))
                {
                    return szam;
                }
                Console.WriteLine("Egész számot adj meg!");
            }
        }

        // KÉSZ: a helyszám alapján meghatározza a jegy árát.
        // Csak az 1–20 közötti helyszámokra használjuk.
        private static int HelyAra(int helyszam)
        {
            if (helyszam <= 5) return 3000;
            if (helyszam <= 15) return 2500;
            return 2000;
        }

        // 1. FELADAT – 15 pont
        private static void HelyekKiirasa()
        {
            //Console.WriteLine("TODO: mind a 20 hely száma, O/X állapota és jegyára.");
            for(int i = 0; i < Foglalt.Length; i++)
            {
                if (Foglalt[i] == false)
                {
                    Console.WriteLine($"{i+1}. hely O - ára {HelyAra(i)} Ft");
                }
                else
                {
                    Console.WriteLine($"{i+1}. hely X - ára {HelyAra(i)} Ft");
                }
            }


            Console.ReadLine();
            Console.Clear();
        }

        // 2. FELADAT – 25 pont
        private static void Foglalas()
        {
            //Console.WriteLine("TODO: helyszám bekérése, ellenőrzése, foglalás.");
            Console.WriteLine("Adjon meg egy számot 1 és 20 között: ");
            int bekert = Convert.ToInt32(Console.ReadLine());
            if (bekert > 0 && bekert <= 20)
            {
                if (Foglalt[bekert-1] == false)
                {
                    Console.WriteLine($"Sikeres foglalás! A jegyár: {HelyAra(bekert)} Ft");
                    Foglalt[bekert-1] = true;
                }
                else
                {
                    Console.WriteLine("A választott hely már foglalt!");
                }
                Console.ReadLine();
                Console.Clear();
                return;
            }
            else
            {
                Console.WriteLine("Hibás érték!");
                Console.ReadLine();
                Console.Clear();
                return;
            }
        }

        // 3. FELADAT – 20 pont
        private static void Lemondas()
        {
            //Console.WriteLine("TODO: egy meglévő foglalás lemondása.");
            Console.WriteLine("Adja meg a lemondani kívánt hely számát: ");
            int bekert = Convert.ToInt32(Console.ReadLine());
            if (bekert > 0 && bekert <= 20)
            {
                if (Foglalt[bekert - 1] == true)
                {
                    Console.WriteLine($"Sikeres helylemondás!");
                    Foglalt[bekert - 1] = false;
                }
                else
                {
                    Console.WriteLine("A választott hely szabad ezálatl nem lehet lemondani");
                }
                Console.ReadLine();
                Console.Clear();
                return;              
            }
            else
            {
                Console.WriteLine("Hibás érték!");
                Console.ReadLine();
                Console.Clear();
                return;
            }
        }

        // 4. FELADAT – 25 pont
        private static void Statisztika()
        {
            //Console.WriteLine("TODO: foglalt/szabad helyek, bevétel és kihasználtság.");
            int szabad = 0;
            double foglalt = 0;
            int bevetel = 0;
            for(int i = 0; i < Foglalt.Length; i++)
            {
                if(Foglalt[i] == true)
                {
                    foglalt++;
                    bevetel += HelyAra(i);
                }
                else
                {
                    szabad++;
                }
            }
            Console.WriteLine($"A szabad helyek száma: {szabad} db");
            Console.WriteLine($"A foglalt helyek száma: {foglalt} db");
            Console.WriteLine($"A bevétel: {bevetel} Ft");
            double szazalek = (foglalt / 20) * 100;
            Console.WriteLine($"A kihasználtság {szazalek}%");
            Console.ReadLine();
            Console.Clear();
            return;

        }

        // 5. FELADAT – 15 pont
        private static void ElsoSzabadHely()
        {
            //Console.WriteLine("TODO: a legkisebb számú szabad hely megkeresése.");
            bool talalat = false;  
            for (int i = 0; i < Foglalt.Length; i++)
            {
                if(Foglalt[i] == false)
                {
                    Console.WriteLine($"Az első szabad hely a {i + 1}. hely");
                    talalat = true;
                    Console.ReadLine();
                    Console.Clear();
                    break;
                }
                    
            }
            if(talalat == false)
            {
                Console.WriteLine("Nincs szabad hely");
                Console.ReadLine();
                Console.Clear();
            }
                
            
        }
    
    }
}
