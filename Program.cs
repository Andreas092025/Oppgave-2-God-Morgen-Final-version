using System;
using System.Collections.Generic;

namespace Oppgave_2_God_morgen
{
    class Program

        // Pseudokode:
        // START program
        //    Hent brukernavn
        //    Hvis tomt → bruk "Bruker"
        //    Hent tid, dag og måned
        //    Gi passende hilsen basert på tid på døgnet
        //    Gi passende hilsen basert på ukedag
        //
        //    Spør: "Vil du se noe morsomt?"
        //       Hvis JA → vis ASCII-art med laster-effekt
        //       Hvis NEI → avslutt med hilsen
        // SLUTT program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.Unicode;
            Console.InputEncoding = System.Text.Encoding.Unicode;


            // Hilsen og innhenting av brukernavn, med mindre brukernavnet er tomt så kommer bare "bruker" opp
            Console.WriteLine("Hei på deg, jeg har en kjempe deal som jeg tror du vil like. Bare gi meg navnet ditt så skal jeg vise deg den!");
            Console.Write("Signer her -> ");

            // Hvis brukernavnet er tomt så får man "Bruker" som standard navn
            string? userName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(userName))
                userName = "Bruker";

            // Henter dagens dato og tid
            DateTime now = DateTime.Now;
            string[] months = { "Januar", "Februar", "Mars", "April", "Mai", "Juni", "Juli", "August", "September", "Oktober", "November", "Desember" };
            string[] days = { "Søndag", "Mandag", "Tirsdag", "Onsdag", "Torsdag", "Fredag", "Lørdag" };
            // Henter månedsnavn og ukedagsnavn
            string monthName = months[now.Month - 1];
            string dayName = days[(int)now.DayOfWeek];

            // Finn riktig hilsen basert på klokkeslett
            TimeSpan time = now.TimeOfDay;
            string greeting = time switch
            {
                var t when t >= TimeSpan.FromHours(6) && t < TimeSpan.FromHours(12) => "God morgen",
                var t when t >= TimeSpan.FromHours(12) && t < TimeSpan.FromHours(18) => "God ettermiddag",
                var t when t >= TimeSpan.FromHours(18) && t < TimeSpan.FromHours(22) => "God kveld",
                _ => "God natt"
            };

            // Dagshilsen basert på ukedag
            var dayGreetings = new Dictionary<string, string>
            {
                ["Monday"] = "Insert Garfield hates Monday meme here",
                ["Tuesday"] = "Bare fire dager igjen til helg, keep going, you're doing great!",
                ["Wednesday"] = "Halvveis til helg!",
                ["Thursday"] = "Nesten der! Bare en dag igjen så er det helg!",
                ["Friday"] = "Det er freda' så hva skjer'a?",
                ["Saturday"] = "La oss ta Lørdagen etter hornene!",
                ["Sunday"] = "Ta det med ro kompis — Mandagen nærmer seg...Faen"
            };
            // Skriver ut hilsen basert på alt over
            Console.WriteLine($"{greeting}, {userName}!");
            Console.WriteLine($"I dag er det {dayName}, {now.Day}. {monthName} {now.Year}.");
            Console.WriteLine(dayGreetings[now.DayOfWeek.ToString()]);
            Console.WriteLine($"Klokken er: {now:HH:mm}");

            Console.WriteLine("Vil du se noe morsomt? (Y/N)");
            Console.Write("> ");
            string svar = (Console.ReadLine() ?? "").Trim().ToLower();
            // Lister med litt forskjellige måter å si ja og nei på norsk og engelsk
            string[] jaSvar = { "ja", "j", "yes", "y", "klart", "ok", "jepp", "yup", "selvfølgelig", "klart det", "kjør på", "så klart", "absolutt", "definitivt", "ja takk", "ja, gjerne" };
            string[] neiSvar = { "nei", "n", "no", "nah", "neppe", "absolutt ikke", "aldri", "aldri i livet", "ikke en sjanse", "nææ", "næ", "nei takk", "nei takk" };
            if (Array.Exists(jaSvar, element => element == svar))
            {
                // Simulerer lasting/Loading
                Console.Write("Laster");
                for (int i = 0; i < 5; i++)
                {
                    Thread.Sleep(500); // vent et halvt sekund
                    Console.Write(".");
                }
                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Yellow;
                // Console.BackgroundColor = ConsoleColor.Red; Ville ikke funke som jeg ønsket siden forground fargen ble bare stuck med default fargen. 

                Console.WriteLine(@"
#####################################################################################################
##############################    |This code is not powered by|   ###################################                                              
#####################################################################################################
#####################################################################################################
################*+++**###########**++++++++++**########*+++++++**###########*+++++++*################
############+-::::::::::=#####=::::::::::::::::::-*+-:::::::::::::-=####+-:::::::::::::-+###########3
##########+:::-+#@@@%*-:::=*-:::-+%@@@@@@@@@@@*=:::::-=#@@@@@@@#+-:::--:::-=#@@@@@@@#=-:::=##########
#########=::-%@@@@@@@@@@+:::::*@@@@@@@@@@@@@@@@@@+-#@@@@@@@@@@@@@@@*:::-#@@@@@@@@@@@@@@@+:::+########
########+::=@@@@#:..+@@@@*:::%@@@@+..........-@@@@@@@@@#-.....:*@@@@@+%@@@@@#-.....:#@@@@@-::+#######
########-::%@@@-     .%@@@-:#@@@+.            .@@@@@*.           -@@@@@@@#:           =@@@%=::*######
#######*::=@@@#       %@@@--@@@%.             -@@@%:.            .=@@@@@:.            .=@@@#::=######
#######+::*@@@=      :@@@#:+@@@*      .....::#@@@#       ....     .@@@#      .....     .#@@@-::*#####
#######-::%@@@.      +@@@+:*@@@-      -@@@@@@@@@#.     .=@@#.     .@@#:     .+@@#.      +@@@=::+#####
#######::-@@@%       %@@@-:%@@@:      +@@@@@@@@@-.    .+@@@@.    .=@@=.    .-@@@@:      =@@@*::+#####
######*::+@@@*      .@@@%:-%@@#.     .#@@@@@@@@#.     :%@@@@%-::-*@@%.     .#@@@@:      =@@@*::+#####
######=::*@@@-      -@@@*:=@@@*.          .*@@@=      =@@@#####%@@@@=      :@@@@@:      +@@@+::+#####
######-:-#@@%:      +@@@=:*@@@=            -@@@.      #@=        =@@:      =@@@@%:      *@@@=::*#####
#####*::-%@@#.     .#@@@-:#@@%-          .:%@@@.      %%:        -@@.      *@@@@*.     .%@@@-:-*#####
#####+::=@@@*.     :%@@#--@@@%.     .+%%%@@@@@@.      %@-        =@%       #@@@@=.     -@@@#::=######
#####=::*@@@=     .=@@@@@@@@@*      :%@@@@@@@@@.      %@@@=      *@%.      *@@@#.     .*@@@+::+######
#####=::#@@@-     .+@@@@@@@@@=      -@@@@@@@@@@:      *@@%.     .@@@.      -@@%:      =@@@#::-#######
####*-::@@@%.     ......:+@@@:      .::::-#@@@@+.     ....     .@@@@=      ....      -@@@@-::*#######
####*::=@@@*             .*@%              +@@@%:.           .:%@@@@@:.           ..+@@@@-::+########
####+::+@@@+             .%@@.            .#@@@@%:          .+@@@@@@@#:          .-%@@@%-::+#########
####*::-@@@@+...........=@@@@%:..........-@@@@@@@@@=.. ...-%@@@@@=*@@@@%-.. ...-%@@@@@*:::+##########
#####=::=%@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@*-#@@@@@@@@@@@@@@%+:::-#@@@@@@@@@@@@@@%+:::=############
######+:::-*%@@@@@@@@@@@@*=-+%@@@@@@@@@@@@#=:::::=#@@@@@@@@*=-:::--::-=#@@@@@@@@#=-:::=*#############
########+::::::::::::::::::::::::::::::::::::=*=::::::::::::::-*###*-::::::::::::::-*################
###########*++=========++*##**++========++*#######*+======+*###########*+======+*####################
#####################################################################################################
#####################################################################################################");
                Console.ResetColor(); //resetter fargene tilbake til default etter å ha vist det morsomme.
                Console.WriteLine("\n");
                Console.WriteLine($"Haha, morsomt ikke sant? Ha en fin dag videre {userName}, stå på!");
                //programmet avsluttes her etter å ha vist det morsomme.
            }
            else if (Array.Exists(neiSvar, element => element == svar))
            {
                Console.WriteLine($"Greit, ha en fin dag videre {userName}!");
                //programmet avsluttes her hvis brukeren sier nei. 
            }
            else
            {
                Console.WriteLine($"Jeg tar det som et nei. Ha en fin dag videre {userName}!");
                //programmet avsluttes her hvis brukeren presser enter og ikke skriver noe.
            }
        }
    }
}
