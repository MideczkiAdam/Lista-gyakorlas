using System.Runtime.ExceptionServices;

namespace Lista_gyakorlas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // FELADATOK 1

            int szam = 2000;
            List<int> szamok = new List<int>();

            while (szam >= 1000)
            {
                if (szam % 3 == 0 && szam % 10 == 7)
                {
                    szamok.Add(szam);
                }
                szam--;
            }

            //a)
            int count = 0;
            foreach (int i in szamok)
            {
                int szazas = (i / 100) % 10;
                int tizes = (i / 10) % 10;

                if (tizes + szazas == 10)
                {
                    count++;
                }
            }

            //b)
            for (int i = szamok.Count -1; i >= 0; i--) // Hátulról kell kezdeni a törlést, mert előrébb kerülnek a számok
            {
                if ((szamok[i] / 100) % 10 == 5)
                {
                    szamok.RemoveAt(i);
                }
            }

            //c)
            Random rnd = new Random();
            for (int i = 0; i < 5; i++)
            {
                int random = rnd.Next(3000,4001);
                szamok.Insert(0, random);
            }

            //d)
            for (int idx = 0; idx < szamok.Count; idx++)
            {
                if (szamok[idx].ToString().Contains("0"))
                {
                    szamok[idx] *= 3;
                }
            }

            // FELADATOK 2

            List<String> gyumolcsok = new List<string>() { "alma", "körte", "szilva", "barack", "füge" };

            // 1.
            Console.WriteLine("hozzáadás \n");
            while (gyumolcsok.Count < 8)
            {
                string uj = Console.ReadLine();
                if (!gyumolcsok.Contains(uj))
                {
                    gyumolcsok.Add(uj);
                }
                else
                {
                    Console.WriteLine("kutya");
                }
            }

            // 2.
            Console.WriteLine("törlés \n");
            string torol = Console.ReadLine();
            while (torol != "")
            {
                if (gyumolcsok.Contains(torol))
                {
                    gyumolcsok.Remove(torol);
                }
                else
                {
                    torol = Console.ReadLine();
                }
            }

            // 3.
            Console.WriteLine("Lista végére \n");
            int index;
            while (true)
            {
                index = Convert.ToInt32(Console.ReadLine());

                if (index >= 0 && index < gyumolcsok.Count)
                {
                    string gyumolcs = gyumolcsok[index];

                    gyumolcsok.RemoveAt(index);
                    gyumolcsok.Add(gyumolcs);
                    break;
                }
                else
                {
                    Console.WriteLine("hibas idx");
                }
            }
        }
    }
}
