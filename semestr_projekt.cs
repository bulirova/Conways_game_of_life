const int pocetRadku = 8;
const int pocetSloupcu = 18;

// false = mrtvá buňka, true = živá buňka. Na začátku jsou všechny mrtvé.
bool[,] herniPole = new bool[pocetRadku, pocetSloupcu];

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Kurzor začíná uprostřed pole.
int kurzorRadek = pocetRadku / 2;
int kurzorSloupec = pocetSloupcu / 2;
string okraj = new string('─', pocetSloupcu * 2 + 1);

int SpocitejSousedy(int radek, int sloupec)
{
    int pocet = 0;
    for (int r = radek - 1; r <= radek + 1; r++)
    {
        for (int s = sloupec - 1; s <= sloupec + 1; s++)
        {
            // Samotná buňka není svým sousedem.
            if (r == radek && s == sloupec)
                continue;

            // Mimo pole jsou buňky mrtvé. Protilehlé okraje se nepropojují.
            if (r < 0 || r >= pocetRadku || s < 0 || s >= pocetSloupcu)
                continue;

            if (herniPole[r, s])
                pocet++;
        }
    }
    return pocet;
}

void DalsiGenerace()
{
    // Všechny buňky musí vycházet ze stejného původního pole.
    bool[,] novePole = new bool[pocetRadku, pocetSloupcu];
    for (int radek = 0; radek < pocetRadku; radek++)
    {
        for (int sloupec = 0; sloupec < pocetSloupcu; sloupec++)
        {
            int sousede = SpocitejSousedy(radek, sloupec);
            if (herniPole[radek, sloupec])
                novePole[radek, sloupec] = sousede == 2 || sousede == 3;
            else
                novePole[radek, sloupec] = sousede == 3;
        }
    }
    herniPole = novePole;
}

void VykresliBunku(int radek, int sloupec)
{
    // První buňka začíná za rámečkem a mezerou.
    Console.SetCursorPosition(2 + sloupec * 2, radek + 1);
    bool ziva = herniPole[radek, sloupec];
    bool vybrana = radek == kurzorRadek && sloupec == kurzorSloupec;

    Console.BackgroundColor = vybrana ? ConsoleColor.White : ConsoleColor.Black;
    Console.ForegroundColor = ziva ? ConsoleColor.Cyan : ConsoleColor.DarkGray;
    if (vybrana)
        Console.ForegroundColor = ConsoleColor.Black;

    Console.Write(ziva ? "■" : "·");
}

void VykresliPole()
{
    for (int radek = 0; radek < pocetRadku; radek++)
    {
        for (int sloupec = 0; sloupec < pocetSloupcu; sloupec++)
            VykresliBunku(radek, sloupec);
    }
}

int generace = 0;
Console.Clear();
Console.CursorVisible = false;

try
{
    // Rámeček a nápovědu stačí vypsat jednou.
    Console.BackgroundColor = ConsoleColor.Black;
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("┌" + okraj + "┐");
    for (int radek = 0; radek < pocetRadku; radek++)
        Console.WriteLine("│" + new string(' ', okraj.Length) + "│");
    Console.WriteLine("└" + okraj + "┘");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("  [↑↓←→] Pohyb       [Esc] Konec");
    Console.WriteLine("  [Mezerník] Změnit buňku");
    Console.Write("  [Enter] Další generace");

    VykresliPole();

    while (true)
    {
        Console.SetCursorPosition(2, pocetRadku + 4);
        Console.ResetColor();
        Console.Write($"Živí sousedé: {SpocitejSousedy(kurzorRadek, kurzorSloupec)}   Generace: {generace}");

        ConsoleKey klavesa = Console.ReadKey(true).Key;
        if (klavesa == ConsoleKey.Escape)
            break;

        if (klavesa == ConsoleKey.Enter)
        {
            DalsiGenerace();
            generace++;
            VykresliPole();
            continue;
        }

        int predchoziRadek = kurzorRadek;
        int predchoziSloupec = kurzorSloupec;


        if (klavesa == ConsoleKey.Spacebar)
        {
            // Operátor ! obrátí stav vybrané buňky.
            herniPole[kurzorRadek, kurzorSloupec] = !herniPole[kurzorRadek, kurzorSloupec];
        }

        // Před každým pohybem zkontrolujeme hranici pole.
        if (klavesa == ConsoleKey.UpArrow && kurzorRadek > 0)
            kurzorRadek--;
        else if (klavesa == ConsoleKey.DownArrow && kurzorRadek < pocetRadku - 1)
            kurzorRadek++;
        else if (klavesa == ConsoleKey.LeftArrow && kurzorSloupec > 0)
            kurzorSloupec--;
        else if (klavesa == ConsoleKey.RightArrow && kurzorSloupec < pocetSloupcu - 1)
            kurzorSloupec++;
        // Po přesunu odstraníme zvýraznění z předchozí buňky.
        if (predchoziRadek != kurzorRadek || predchoziSloupec != kurzorSloupec)
            VykresliBunku(predchoziRadek, predchoziSloupec);

        VykresliBunku(kurzorRadek, kurzorSloupec);
    }
}
finally
{
    Console.ResetColor();
    Console.CursorVisible = true;
    Console.SetCursorPosition(0, pocetRadku + 5);
    Console.WriteLine();
}
