// See https://aka.ms/new-console-template for more information
#nullable disable

Alarmtype alarmtype = new Alarmtype(dummy);

Timer timer = new Timer(LooptAf);
int seconden = 10;
int sluimertijd = 5;

char keuze = ' ';

Console.WriteLine("Welkom bij de wekker");

do
{
    Console.WriteLine("Je hebt volgende mogeljkheden");
    Console.WriteLine(" A Stel de manier in waarop je geallermeerd wil worden");
    Console.WriteLine(" S Stel de sluimertijd in ");
    Console.WriteLine(" T Stel de tijd in waarop het alarm moet afgaan");
    Console.WriteLine(" X Stop de wekker");
    Console.WriteLine("Maak een keuze: ");
    keuze = (char)Console.Read();
    Console.ReadLine(); // om de enter te verwerken
    switch (keuze)
    {
        case 'a':
        case 'A':
            Console.WriteLine("Je hebt volgende mogelijkheden");
            Console.WriteLine("           A Zend de tekst (Het is tijd!)");
            Console.WriteLine("           B Laat een geluid afspelen");
            Console.WriteLine("           C Laat de lichten aan en uitgaan");
            Console.WriteLine("           D Kieper een emmer water door de kamer");
            Console.WriteLine("Maak een keuze: (hoofdletter om te starten, kleine letter om te stoppen)");
            char alarm = (char)Console.Read();
            Console.ReadLine(); // om de enter te verwerken
            Console.WriteLine();
            switch (alarm)
            {
                case 'a':
                    alarmtype -= new Alarmtype(ZendTekst);
                    break;
                case 'A':
                    alarmtype += new Alarmtype(ZendTekst);
                    break;
                case 'b':
                    alarmtype -= new Alarmtype(MaakLawaai);
                    break;
                case 'B':
                    alarmtype += new Alarmtype(MaakLawaai);
                    break;
                case 'c':
                    alarmtype -= new Alarmtype(KnipperLichten);
                    break;
                case 'C':
                    alarmtype += new Alarmtype(KnipperLichten);
                    break;
                case 'd':
                    alarmtype -= new Alarmtype(KiepDeEmmer);
                    break;
                case 'D':
                    alarmtype += new Alarmtype(KiepDeEmmer);
                    break;
            }
            break;

        case 's':
        case 'S':
            Console.WriteLine("Om de hoeveel seconden moet de wekker opnieuw aflopen?");
            sluimertijd = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();
            Console.WriteLine();
            timer.Change(seconden * 1000, sluimertijd * 1000);

            break;
        case 't':
        case 'T':
            Console.WriteLine("Binnen hoeveel seconden moet de wekker aflopen?");
            seconden = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();
            Console.WriteLine();
            timer.Change(seconden * 1000, sluimertijd * 1000);
            break;
        case 'x':
        case 'X':
            break;
    }
} while (keuze != 'x' && keuze != 'X');

void LooptAf(object state)
{
     alarmtype();
}

void ZendTekst()
{
    Console.WriteLine();
    Console.WriteLine("**************************");
    Console.WriteLine("*      Het is tijd!      *");
    Console.WriteLine("**************************");
        Console.WriteLine();


}

void MaakLawaai()
{
    Console.Beep();
}

void KnipperLichten()
{
    Console.WriteLine();
    Console.WriteLine("*******************************************");
    Console.WriteLine("*       De lichten gaa, aa, en uit!       *");
    Console.WriteLine("*******************************************");
        Console.WriteLine();
}

void KiepDeEmmer()
{
    Console.WriteLine();
    Console.WriteLine("<B>Dat is allicht heel nat!<b>");
    Console.WriteLine();

}

void dummy()
{

}

delegate void Alarmtype();