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
    }
}