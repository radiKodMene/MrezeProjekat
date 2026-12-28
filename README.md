# MrezeProjekat — Upotreba algoritama kriptografije u komunikaciji (C#)

Projekat iz predmeta **Primena računarskih mreža u infrastrukturnim sistemima.**  
Implementacija klijent-server aplikacije u **C# (.NET 10)** za bezbednu, neblokirajuću razmenu šifrovanih poruka preko **TCP** i **UDP** protokola.

## Projektni tim (Grupa 2)
- **Nemanja Cvejić** — PR 26/2024
- **Matija Puzić** — PR 29/2024

## Funkcionalnosti
- Izbor transportnog protokola pri pokretanju (**TCP** ili **UDP**)
- Podrška za kriptografske algoritme iz `System.Security.Cryptography`: **DES**, **RSA**, **AES** i **TripleDES (3DES)**
- Prepoznavanje izabranog algoritma na serveru pomoću **SHA-256** heširanja i čuvanje konteksta po klijentu (`NacinKomunikacije`)
- Dvosmerna šifrovana razmena poruka (klijent → server → klijent)
- Istovremeni, neblokirajući rad servera sa više klijenata pomoću `Socket.Select`
- Merenje i prikaz srednjeg vremena dekripcije po algoritmu i dužini poruke na kraju rada servera

## Struktura rešenja
- `Common/` — deljeni modeli (`NacinKomunikacije`, `MreznaPoruka`), kriptografski algoritmi, SHA heširanje i JSON/TCP serijalizacija
- `Server/` — serverska konzolna aplikacija (TCP/UDP `Socket.Select` + merenje performansi)
- `Client/` — klijentska konzolna aplikacija (izbor protokola i algoritma, handshake, razmena poruka)

## Preduslovi
- [.NET 10 SDK](https://dotnet.microsoft.com/)

## Pokretanje

1. Build celog rešenja:
   ```bash
   dotnet build MrezeProjekat.sln
   ```

2. Pokretanje servera (u prvom terminalu):
   ```bash
   dotnet run --project Server
   ```

3. Pokretanje jednog ili više klijenata (u odvojenim terminalima):
   ```bash
   dotnet run --project Client
   ```
