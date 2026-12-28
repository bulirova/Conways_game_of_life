# Conwayova hra života

Konzolová simulace v C# pro předmět KIN/IS. Na mřížce 8 × 18 rozmístíte živé buňky a sledujete jejich vývoj po jednotlivých krocích nebo automaticky. Program počítá živé, nově vzniklé a zaniklé buňky. Při vymření populace nebo dosažení stabilního obrazce se pozastaví.

[Dokumentace na Wiki](https://github.com/bulirova/Conways_game_of_life/wiki/Home) obsahuje čtyři etapy vývoje, rozbor algoritmu, ukázky kódu a snímky z konzole.

## Spuštění

Potřebujete .NET SDK 10 a interaktivní terminál. Pro pohodlné zobrazení doporučuji alespoň 40 sloupců a 22 řádků. Ve složce se souborem [semestr_projekt.cs](semestr_projekt.cs) spusťte příkaz

```powershell
dotnet run --file semestr_projekt.cs
```

## První pokus

Na prázdném poli stiskněte **mezerník → šipku doprava → mezerník → šipku doprava → mezerník**. Vznikne řada tří buněk. Prvním stisknutím Enteru ji otočíte na výšku, druhým se vrátí do původní polohy. Tento obrazec se nazývá blikač. Stisknutím P jej rozpohybujete.

## Ovládání

| Klávesa | Funkce |
| --- | --- |
| Šipky | Posun kurzoru |
| Mezerník | Změna stavu vybrané buňky při pauze |
| Enter | Jedna generace při pauze nebo potvrzení rychlosti |
| P | Spuštění nebo pozastavení simulace |
| S | Pauza a zadání rychlosti od 1 do 10 generací za sekundu |
| R | Vymazání pole a statistik se zachováním rychlosti |
| Esc | Zrušení zadávání rychlosti, jinak ukončení hry |

## Pravidla a omezení

Živá buňka přežije se dvěma nebo třemi živými sousedy. Mrtvá ožije právě se třemi. Počítají se i sousedé na úhlopříčkách. Pozice mimo pole jsou mrtvé a protilehlé okraje se nepropojují.

Program rozpozná stabilitu porovnáním dvou po sobě jdoucích generací. Periodické obrazce jako blikač běží dál, i když se celkový počet živých buněk nemění.

![Stabilní čtverec se statistikami populace](https://github.com/bulirova/Conways_game_of_life/wiki/etapa-4.png)
