# Sajam knjiga – informacioni sistem uprave sajma

Projektni zadatak iz predmeta **Osnovi informacionih sistema i softverskog inženjerstva**, 2026/2027.

Desktop aplikacija sajma knjiga, pisana u C# (.NET 10).
U ovoj fazi (prva kontrolna tacka) aplikacija radi kroz konzolu.

## Tim

| Uloga | Ime i prezime | Broj indeksa |
|---|---|---|
| Student 1 | David Pantelić | RA179-2024 |
| Student 2 | Milovan Velemir | RA118-2024 |

## Podela posla

### Student 1 – David Pantelić
- Arhitektura rešenja (projekti `Core` i `ConsoleClient`) i modeli podataka
- Serijalizacija (`Serializer`, `Storage`, `ISerializable`) i putanje do fajlova (`DataPaths`)
- `#posetilac`: `VisitorDAO`, `VisitorConsoleView`
- `#kupovina`: `PurchaseDAO`, `PurchaseConsoleView`
- `#izdavac`: `PublisherDAO`, `PublisherService` (provera šefa izdavača), `PublisherConsoleView`
- Veze knjiga – autor i lista želja: `BookAuthorDAO`, `WishlistItemDAO`
- Glavni meni konzole (`MainConsoleView`)

### Student 2 – Milovan Velemir
- Arhitektura rešenja (projekti `Core` i `ConsoleClient`) i modeli podataka
- Serijalizacija (`Serializer`, `Storage`, `ISerializable`) i putanje do fajlova (`DataPaths`)
- `#autor`: `AuthorDAO`, `AuthorConsoleView`
- `#knjiga`: `BookDAO`, `BookConsoleView`
- `#adresa`: `AddressDAO`, `AddressConsoleView`
- Veze knjiga – autor i lista želja: `BookAuthorDAO`, `WishlistItemDAO`
- Glavni meni konzole (`MainConsoleView`)

## Podela posla – druga kontrolna tačka (8.5–8.12)

### Student 1 – David Pantelić
- Observer šablon (`IObserver`, `Subject`), `Subject` u svim DAO klasama i zajednički `BookFairContext`
- `VisitorController` (dodavanje, izmena i brisanje posetioca zajedno sa adresom) i `PublisherController`
- `#menu_bar`: meni File / Edit / Help sa ikonicama i akceleratorima
- `#status_bar`: datum, vreme, naziv aplikacije i naziv otvorenog taba
- `#prikaz_posetilaca`: tabela posetilaca
- `#dodavanje_posetioca`, `#izmena_posetioca`: dijalozi `AddVisitor` i `EditVisitor` sa validacijom (`VisitorDTO`)
- `#brisanje_posetioca`: brisanje uz potvrdu (posetilac sa kupovinama ili listom želja se ne briše)
- `#dodavanje_knjige`, `#izmena_knjige`: dijalozi `AddBook` i `EditBook`, validacija u `BookDTO`
- Prečice na tastaturi (`Window_KeyDown`) i čuvanje podataka (`Save`)

### Student 2 – Milovan Velemir
- `#glavni_prozor`: WPF projekat i glavni prozor sa tabovima Posetioci, Autori i Knjige
- `AddressController`, `AuthorController` i `BookController`
- `#toolbar`: dugmad za dodavanje, izmenu i brisanje i polje za pretragu (Ctrl+F)
- `#prikaz_autora`, `#dodavanje_autora`, `#izmena_autora`, `#brisanje_autora`: tabela i dijalozi za autore sa validacijom (`AuthorDTO`)
- `#prikaz_knjiga`, `#brisanje_knjige`: tabela knjiga i brisanje uz potvrdu

## Prečice

| Prečica | Akcija |
|---|---|
| Ctrl+N | Dodavanje entiteta u otvorenom tabu |
| Ctrl+E | Izmena označenog entiteta |
| Ctrl+D | Brisanje označenog entiteta |
| Ctrl+S | Čuvanje podataka |
| Ctrl+1 / Ctrl+2 / Ctrl+3 | Tab Posetioci / Autori / Knjige |
| Ctrl+4 | Izdavači |
| Ctrl+F | Polje za pretragu |
| F1 | O aplikaciji |
| Alt+F4 | Zatvaranje aplikacije |

## Podaci

Podaci se čuvaju u folderu `Data/` pored `BookFair.slnx`, svaki entitet u svom `.txt` fajlu.
Polja su razdvojena znakom `|`, pa taj znak nije dozvoljen u unosu kao i novi red.



