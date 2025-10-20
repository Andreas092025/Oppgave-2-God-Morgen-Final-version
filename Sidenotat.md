# TO DO:

- Planlegge hvordan "God morgen" progammet skal være 
    - Lage via Excalidraw. ✔️
- lese meg opp/Gjøre litt research til hvordan jeg skal kode den. ✔️

- Oppgaven:
    - Skriv pseudokode som beskriver hvordan programmet skal gå fra input fra bruker til ferdig hilsen
    basert på dag og tiden av dagen.
    - Implementer deretter programmet i C#.

## Steps:

- Lage et program om viser klokkeslettet, dato og dagen lokalt på enheten's systemklokke (PC/Laptop) ✔️
- Impentere en Input ✔️
    - f.eks: Brukers navn eller får "bruker" som default
- Korte ned på koden. ✔️
- Oppdatere koden sånn at den ser litt mindre ut men forsatt fungerer. ✔️
- Mulig legge til ekstra ting hvis jeg føler eller har tid for det.
    - Implentere en To-do liste ❌
    - implentere en "Countdown til helgen" ❌
    - Vise klokkeslette i andre land/Tidsoner ❌
    - Noe morsomt som en Meme/copypasta (eksempel under). ✔️
        - > Kommer et spørsmål om man vil se noe "kult".
        - > Lagt til en "Laster/Loading" effekt.
        - > En ACII bilde 

- Evt Debugging og feilsøking
- Laste opp på Github (uten problemer håper jeg)

## Hva kan og skal koden gjøre:
- Koden skal vise klokkeslettet.
- Koden skal gi en form for hilsen som "God morgen", "God ettermiddag", "God kveld" osv. t.o.m "God helg" og "Godt nyttår".
- Få en form for input og gi noe på lik linje som "Hei {userName}, (give time of day greeetings) klokken er xx:xx" som output.
    - Kom fram til dette:
```C#
Console.WriteLine($"{greeting}, {userName}!");
Console.WriteLine($"I dag er det {dayName}, {now.Day}. {monthName} {now.Year}.");
Console.WriteLine(dayGreetings[now.DayOfWeek.ToString()]);
Console.WriteLine($"Klokken er: {now:HH:mm}");
```
Dette vil skrive ut med input fra bruker:
```
God morgen, Ola Nordman!
I dag er det Fredag, 17. Oktober 2025.
Det er freda' så hva skjer'a?
Klokken er: 09:47
```

Dette vil skrive ut med default input (Trykke enter/Hoppe over):
```
God morgen, Bruker!
I dag er det Fredag, 17. Oktober 2025.
Det er freda' så hva skjer'a?
Klokken er: 09:47
```