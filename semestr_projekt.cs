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

int generace = 0;
bool bezi = false;
int zivych = 0;
int narozeno = 0;
int zemrelo = 0;
string zprava = "";

void VynulujStatistikyKroku()
{
    narozeno = 0;
    zemrelo = 0;
    zprava = "";
}

void DalsiGenerace()
{
    VynulujStatistikyKroku();
    zivych = 0;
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

            if (novePole[radek, sloupec])
                zivych++;
            if (!herniPole[radek, sloupec] && novePole[radek, sloupec])
                narozeno++;
            if (herniPole[radek, sloupec] && !novePole[radek, sloupec])
                zemrelo++;
        }
    }
    herniPole = novePole;
    generace++;

    // Stejný počet živých buněk nestačí. Nesmí se změnit ani jedna pozice.
    if (zivych == 0)
        zprava = zemrelo > 0 ? "Populace vymřela." : "Pole je prázdné.";
    else if (narozeno == 0 && zemrelo == 0)
        zprava = "Stabilní obrazec.";

    if (zprava != "")
        bezi = false;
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


int rychlost = 2; // Počet generací za sekundu.

long dalsiKrok = 0;
int stavRadek = pocetRadku + 6; // Dva okraje a čtyři řádky nápovědy.

void VykresliStav()
{
    Console.ResetColor();
    Console.SetCursorPosition(2, stavRadek);
    Console.Write($"Živí sousedé: {SpocitejSousedy(kurzorRadek, kurzorSloupec)}   Generace: {generace}".PadRight(36));
    Console.SetCursorPosition(2, stavRadek + 1);
    Console.Write($"{(bezi ? "Běží" : "Pauza")}   Rychlost: {rychlost} gen/s".PadRight(36));
    Console.SetCursorPosition(2, stavRadek + 2);
    Console.Write($"Živé: {zivych}  Vznik: {narozeno}  Zánik: {zemrelo}".PadRight(36));
    Console.SetCursorPosition(2, stavRadek + 3);
    Console.Write(zprava.PadRight(36));
}

void NastavRychlost()
{
    string vstup = "";
    string chyba = "Esc zruší zadání.";
    while (true)
    {
        Console.SetCursorPosition(2, stavRadek + 4);
        Console.Write($"Generací/s (1–10): {vstup}_".PadRight(36));
        Console.SetCursorPosition(2, stavRadek + 5);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write(chyba.PadRight(36));
        Console.ResetColor();

        ConsoleKeyInfo znak = Console.ReadKey(true);
        if (znak.Key == ConsoleKey.Escape)
            break;
        if (znak.Key == ConsoleKey.Enter)
        {
            if (int.TryParse(vstup, out int cislo) && cislo >= 1 && cislo <= 10)
            {
                rychlost = cislo;
                break;
            }
            chyba = "Zadej celé číslo od 1 do 10.";
            vstup = "";
        }
        else if (znak.Key == ConsoleKey.Backspace && vstup.Length > 0)
            vstup = vstup[..^1];
        else if (!char.IsControl(znak.KeyChar) && vstup.Length < 12)
            vstup += znak.KeyChar;
    }

    for (int i = 4; i <= 5; i++)
    {
        Console.SetCursorPosition(2, stavRadek + i);
        Console.Write(new string(' ', 36));
    }
}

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
    Console.WriteLine("  [Enter] Další krok  [S] Rychlost");
    Console.WriteLine("  [P] Start / pauza   [R] Restart");


    VykresliPole();
    VykresliStav();

    while (true)
    {
        // Při automatickém běhu nečekáme na stisk klávesy.
        if (bezi && Environment.TickCount64 >= dalsiKrok)
        {
            dalsiKrok = Environment.TickCount64 + 1000 / rychlost;
            DalsiGenerace();
            VykresliPole();
            VykresliStav();
        }
        if (bezi && !Console.KeyAvailable)
        {
            Thread.Sleep(10);
            continue;
        }

        ConsoleKey klavesa = Console.ReadKey(true).Key;
        if (klavesa == ConsoleKey.Escape)
            break;

        if (klavesa == ConsoleKey.P)
        {
            bezi = !bezi;
            zprava = "";
            dalsiKrok = Environment.TickCount64 + 1000 / rychlost;
        }
        else if (klavesa == ConsoleKey.R)
        {
            bezi = false;
            Array.Clear(herniPole);
            generace = 0;
            zivych = 0;
            VynulujStatistikyKroku();
            kurzorRadek = pocetRadku / 2;
            kurzorSloupec = pocetSloupcu / 2;
            VykresliPole();
        }
        else if (klavesa == ConsoleKey.S)
        {
            bezi = false;
            VykresliStav();
            NastavRychlost();
        }
        else if (!bezi && klavesa == ConsoleKey.Enter)
        {
            DalsiGenerace();
            VykresliPole();
        }

        int predchoziRadek = kurzorRadek;
        int predchoziSloupec = kurzorSloupec;


        if (!bezi && klavesa == ConsoleKey.Spacebar)
        {
            // Operátor ! obrátí stav vybrané buňky.
            herniPole[kurzorRadek, kurzorSloupec] = !herniPole[kurzorRadek, kurzorSloupec];
            zivych += herniPole[kurzorRadek, kurzorSloupec] ? 1 : -1;
            VynulujStatistikyKroku();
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
        VykresliStav();
    }
}
finally
{
    Console.ResetColor();
    Console.CursorVisible = true;
    Console.SetCursorPosition(0, stavRadek + 6);
    Console.WriteLine();
}
