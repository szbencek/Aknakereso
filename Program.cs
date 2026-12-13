using System;

class Aknakereső
{
    static void Main(string[] args)
    {
        int sorokSzama;
        do
        {
            Console.Write("Add meg a sorok számát (5-20): ");
            sorokSzama = Convert.ToInt32(Console.ReadLine());

            if (sorokSzama < 5 || sorokSzama > 20) Console.WriteLine("Helytelen tartomány! A sorok számának 5 és 20 között kell lennie!");
        } while (sorokSzama < 5 || sorokSzama > 20);

        int oszlopokSzama;
        do
        {
            Console.Write("Add meg az oszlopok számát (5-70): ");
            oszlopokSzama = Convert.ToInt32(Console.ReadLine());

            if (oszlopokSzama < 5 || oszlopokSzama > 70) Console.WriteLine("Helytelen tartomány! Az oszlopok számának 5 és 70 között kell lennie!");
        } while (oszlopokSzama < 5 || oszlopokSzama > 70);

        int maxAknak = (sorokSzama * oszlopokSzama) / 10;
        int aknakSzama;
        do
        {
            Console.Write($"Add meg az aknák számát (1-{maxAknak}): ");
            aknakSzama = Convert.ToInt32(Console.ReadLine());

            if (aknakSzama < 1) Console.WriteLine("Legalább 1 aknának lennie kell!");
            else if (aknakSzama > maxAknak) Console.WriteLine($"Maximum {maxAknak} akna helyezhető el!");
        } while (aknakSzama < 1 || aknakSzama > maxAknak);


        int[,] terkep = new int[sorokSzama, oszlopokSzama];
        Random veletlen = new Random();

        int lerakott = 0;
        while (lerakott < aknakSzama)
        {
            int randomSor = veletlen.Next(sorokSzama);
            int randomOszlop = veletlen.Next(oszlopokSzama);

            if (terkep[randomSor, randomOszlop] == 0)
            {
                terkep[randomSor, randomOszlop] = 1;
                lerakott++;
            }
        }

        int lovesek = 0;
        int semlegesitett = 0;
        int megmaradt = aknakSzama;
        string uzenet = "";
        string muszer = "";
        bool vege = false;

        while (!vege)
        {
            Console.Clear();

            double hatekonysag = 0;
            if (lovesek > 0)
            {
                hatekonysag = 100.0 * semlegesitett / lovesek;
            }

            Console.WriteLine("AKNA SEMLEGESÍTÉS");
            Console.WriteLine("Lövések: " + lovesek + " | Megmaradt aknák: " + megmaradt + " | Hatékonyság: " + hatekonysag.ToString("0.##") + "%");

            if (uzenet != "") Console.WriteLine(uzenet);
            if (muszer != "") Console.Write(muszer);

            int lovesOszlop = KoordinataBekeres("Lövés oszlopa: ", oszlopokSzama, terkep, sorokSzama, oszlopokSzama);
            if (lovesOszlop == -1)
            {
                Console.WriteLine("Kilépett a játékból.");
                return;
            }

            int lovesSor = KoordinataBekeres("Lövés sora: ", sorokSzama, terkep, sorokSzama, oszlopokSzama);
            if (lovesSor == -1)
            {
                Console.WriteLine("Kilépett a játékból.");
                return;
            }

            lovesek++;
            muszer = "";

            int x = lovesOszlop - 1;
            int y = lovesSor - 1;

            if (terkep[y, x] == 1)
            {
                terkep[y, x] = 2;
                semlegesitett++;
                megmaradt--;
                uzenet = "Találat! Az akna semlegesítve.";

                if (megmaradt == 0)
                {
                    vege = true;
                    uzenet = "Találat! Az akna semlegesítve. Gratulálok, nyertél!";
                }
            }
            else if (terkep[y, x] == 2) uzenet = "Ezt az aknát már eltaláltad!";
            else
            {
                if (terkep[y, x] == 0) terkep[y, x] = 3;
                uzenet = "Üres mező.";

                // 8 irány vizsgálata legfeljebb 3 lépésre
                int[] dx = { 0, 1, 1, 1, 0, -1, -1, -1 };
                int[] dy = { -1, -1, 0, 1, 1, 1, 0, -1 };
                string[] iranynevek = { "Északra", "Északkeletre", "Keletre", "Délkeletre", "Délre", "Délnyugatra", "Nyugatra", "Északnyugatra" };

                bool talaltValamit = false;

                for (int i = 0; i < 8; i++)
                {
                    string talaltTavolsagok = "";
                    for (int tav = 1; tav <= 3; tav++)
                    {
                        int celX = x + dx[i] * tav;
                        int celY = y + dy[i] * tav;

                        if (celX >= 0 && celX < oszlopokSzama && celY >= 0 && celY < sorokSzama)
                        {
                            if (terkep[celY, celX] == 1)
                            {
                                talaltValamit = true;
                                if (talaltTavolsagok == "") talaltTavolsagok = tav.ToString();
                                else talaltTavolsagok = talaltTavolsagok + " és " + tav;
                            }
                        }
                    }

                    if (talaltTavolsagok != "") muszer = muszer + iranynevek[i] + ": " + talaltTavolsagok + " mezőre.\n";
                }

                if (!talaltValamit) muszer = "A vizsgált mezőkön nincs akna.\n";
            }
        }

        Console.Clear();
        double vegsoHatekonysag = 100.0 * semlegesitett / lovesek;
        Console.WriteLine("Akna Semlegesítés");
        Console.WriteLine("Lövések: " + lovesek + " | Megmaradt aknák: " + megmaradt + " | Hatékonyság: " + vegsoHatekonysag.ToString("0.##") + "%");
        Console.WriteLine(uzenet);
    }

    static int KoordinataBekeres(string szoveg, int maxErtek, int[,] terkep, int sorok, int oszlopok)
    {
        while (true)
        {
            Console.Write(szoveg);
            string valasz = Console.ReadLine().ToLower();

            if (valasz == "exit")
            {
                return -1; // Kilépést jelenti
            }
            else if (valasz == "map")
            {
                Console.Write("  ");
                for (int o = 1; o <= oszlopok; o++)
                {
                    Console.Write(o + " ");
                }
                Console.WriteLine();

                for (int s = 0; s < sorok; s++)
                {
                    Console.Write((s + 1) + " ");
                    for (int o = 0; o < oszlopok; o++)
                    {
                        if (terkep[s, o] == 2)
                            Console.Write("X ");
                        else if (terkep[s, o] == 3)
                            Console.Write("o ");
                        else
                            Console.Write(". ");
                    }
                    Console.WriteLine();
                }
                Console.WriteLine(". érintetlen   o mellélövés   X találat");
            }
            else
            {
                int szam = int.Parse(valasz);
                if (szam >= 1 && szam <= maxErtek)
                {
                    return szam;
                }
            }
        }
    }
}