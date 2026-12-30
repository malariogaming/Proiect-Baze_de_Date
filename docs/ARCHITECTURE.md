# Arhitectura aplicației Muzeu

## 1. Rezumat
Aplicație desktop WPF pentru administrarea unui muzeu: colecția de artefacte, expozițiile, tururile ghidate, vizitatorii și biletele cumpărate online. Folosește o bază de date SQL Server.

Backend-ul (bază de date și servicii) a fost făcut înaintea acestui document. Documentul îl descrie, adaugă rolul Vizitator și proiectează interfața.

```mermaid
flowchart LR
    V["View (XAML)"] <-->|binding| VM[ViewModel]
    VM -->|apel de metodă| S["Servicii (Muzeu.Backend)"]
    S -->|LINQ to SQL| DB[(SQL Server: MuzeuDB)]
```

## 2. Backend
**Existent:** 7 servicii: `AngajatService`, `ExpozitieService`, `ArtefactService`, `ProgramService`, `TurService`, `VanzareService`, `RaportService`. Erorile de validare vin ca `MuzeuException`, cu mesaj pentru utilizator.

**Adăugat pentru rolul Vizitator:**

| Unde | Ce |
|---|---|
| Tabelul `Utilizatori` | coloana `IdVizitator` (FK), rolul `Vizitator`, cel mult un cont per vizitator |
| `AngajatService.InregistreazaVizitator` | creează vizitatorul și contul lui într-o singură tranzacție |
| `AngajatService.Login` | completează `IdVizitator` și `NumeVizitator` în `Sesiune.UtilizatorCurent` |
| `AngajatService.ExistaUtilizatori` | numără doar conturile de personal |
| `AngajatService.SchimbaRol` | refuză conturile de vizitator |
| `VanzareService.StergeVizitator` | refuză vizitatorii care au cont |

```mermaid
erDiagram
    Angajati |o--o{ Utilizatori : "cont personal"
    Vizitatori |o--o| Utilizatori : "cont vizitator"
    Sali ||--o{ Expozitii : gazduieste
    Angajati |o--o{ Expozitii : curator
    Expozitii |o--o{ Artefacte : "contine (fara = depozit)"
    Categorii ||--o{ Artefacte : clasifica
    Artefacte ||--o{ Restaurari : are
    Artefacte ||--o{ IstoricLocatii : "mutari (trigger)"
    Expozitii ||--o{ TururiGhidate : prezinta
    Angajati ||--o{ TururiGhidate : ghid
    Vizitatori |o--o{ Vizite : face
    TururiGhidate |o--o{ Vizite : "rezervari"
    Vizite ||--o{ Bilete : contine
    TipuriBilet ||--o{ Bilete : tip
    Vizite ||--o{ Feedback : primeste
```

`ProgramSaptamanal` și `ExceptiiProgram` nu au legături cu alte tabele.

## 3. Acoperirea cerinței

| Cerință | Ecran | Metode principale |
|---|---|---|
| Colecții de artefacte | Artefacte | `ArtefactService.Cauta`, `Adauga`, `Modifica`, `MutaInExpozitie`, `MutaInDepozit`, `IncepeRestaurare`, `FinalizeazaRestaurare` |
| Expoziții temporare | Expoziții | `ExpozitieService.GetAll`, `Cauta`, `Adauga`, `Modifica`, `Incheie` |
| Bilete online | Cumpără bilete | `VanzareService.CalculeazaPret`, `Rezerva`, `Confirma` |
| Gestionarea vizitatorilor | Vizitatori, Rezervări | `VanzareService.CautaVizitatori`, `ModificaVizitator`, `GetVizite` |
| Membrii muzeului (personal și vizitatori) | Angajați și conturi, Vizitatori | `AngajatService.GetAngajati`, `CreeazaCont`, `GetUtilizatori` |
| Rol Vizitator | Înregistrare, ecranele vizitatorului | `AngajatService.InregistreazaVizitator`, `Login` |
| Rol Ghid | Tururile mele | `TurService.GetTururi`, `GetParticipanti` |
| Rol Administrator | toate ecranele de administrare | toate serviciile |

## 4. Roluri

| Ecran | Admin | Curator | Casier | Ghid | Vizitator |
|---|:-:|:-:|:-:|:-:|:-:|
| Tablou de bord | da | da | da | da | |
| Expoziții | da | da | | | |
| Artefacte | da | da | | | |
| Tururi (programare) | da | | | | |
| Tururile mele | | | | da | |
| Rezervări | da | | da | | |
| Vizitatori | da | | da | | |
| Angajați și conturi | da | | | | |
| Descoperă expozițiile | | | | | da |
| Cumpără bilete | | | | | da |
| Rezervările mele (+ feedback) | | | | | da |
| *Opțional:* Vânzare la casă | da | | da | | |
| *Opțional:* Program, Rapoarte | da | | | | |

Interfața ascunde ecranele nepermise. Backend-ul nu verifică rolurile.

## 5. Structura proiectului `Muzeu.WPF`
WPF App (.NET Framework 4.8), fără biblioteci externe.

```
Muzeu.WPF/
  App.xaml              stiluri comune, legătura ViewModel -> View (DataTemplate)
  App.config            connection string "MuzeuDB"
  Infrastructura/       ViewModelBase, FormularViewModel, RelayCommand, Ui, Numere
  ViewModels/           câte unul pentru fiecare ecran
  Views/                UserControl pentru pagini și formulare
  LoginWindow.xaml      login, înregistrare vizitator, creare prim administrator
  MainWindow.xaml       meniu lateral + pagina curentă
  FormularWindow.xaml   fereastra comună pentru toate formularele
```

- **Navigare:** `MainViewModel` are proprietatea `PaginaCurenta`, afișată într-un `ContentControl`. Meniul se construiește din `Sesiune.UtilizatorCurent.Rol`.
- **Erori:** toate apelurile către servicii trec prin `Ui.Incearca`, care afișează mesajul din `MuzeuException`.
- **Liste:** se leagă la DTO-uri și se reîncarcă după fiecare modificare. Când sunt goale, arată un text explicativ.
- **Parola:** `PasswordBox` nu permite binding, deci fereastra copiază parola în ViewModel la evenimentul `PasswordChanged`.

## 6. Ecrane

| View | ViewModel | Metode apelate |
|---|---|---|
| `LoginWindow` | `LoginViewModel` | `ExistaUtilizatori`, `CreeazaPrimulAdmin`, `Login`, `InregistreazaVizitator` |
| `MainWindow` | `MainViewModel` | `Delogare` |
| `TablouDeBordView` | `TablouDeBordViewModel` | `GetTablouDeBord` |
| `ExpozitiiView` + formular | `ExpozitiiViewModel`, `ExpozitieEditViewModel`, `ExpozitieIncheieViewModel` | `GetAll`, `Cauta`, `GetById`, `GetSali`, `GetCuratori`, `Adauga`, `Modifica`, `Incheie`, `Sterge` |
| `ArtefacteView` + formulare | `ArtefacteViewModel`, `ArtefactEditViewModel`, `ArtefactMutaViewModel`, `RestaurareIncepeViewModel`, `RestaurareFinalizeazaViewModel` | `Cauta`, `GetById`, `GenereazaCodInventar`, `GetCategorii`, `Adauga`, `Modifica`, `MutaInExpozitie`, `MutaInDepozit`, `GetIstoricLocatii`, `GetRestaurari`, `GetRestauratori`, `IncepeRestaurare`, `FinalizeazaRestaurare` |
| `TururiView` + formulare | `TururiViewModel`, `TurEditViewModel`, `TurAnuleazaViewModel` | `GetTururi`, `GetParticipanti`, `GetExpozitiiDeschise`, `GetGhiziDisponibili`, `Adauga`, `Modifica`, `AnuleazaTur` |
| `TururileMeleView` | `TururileMeleViewModel` | `GetTururi` cu `idGhid` din sesiune, `GetParticipanti` |
| `RezervariView` + formular | `RezervariViewModel`, `VizitaAnuleazaViewModel` | `GetVizite`, `GetDetalii`, `Confirma`, `MarcheazaEfectuata`, `Anuleaza` |
| `VizitatoriView` + formular | `VizitatoriViewModel`, `VizitatorEditViewModel` | `CautaVizitatori`, `GetVizitatorById`, `GetVizite`, `AdaugaVizitator`, `ModificaVizitator`, `StergeVizitator` |
| `PersonalView`, cu filele de mai jos | `PersonalViewModel` | - |
| `AngajatiView` + formular | `AngajatiViewModel`, `AngajatEditViewModel` | `GetAngajati`, `GetAngajatById`, `AdaugaAngajat`, `ModificaAngajat`, `DezactiveazaAngajat`, `ReactiveazaAngajat`, `StergeAngajat` |
| `ConturiView` + formulare | `ConturiViewModel`, `ContNouViewModel`, `ContRolViewModel`, `ContParolaViewModel` | `GetUtilizatori`, `GetAngajatiFaraCont`, `CreeazaCont`, `SchimbaRol`, `ReseteazaParola`, `DezactiveazaCont`, `ReactiveazaCont` |
| `DescoperaView` | `DescoperaViewModel` | `GetActive`, `GetById`, `GetByExpozitie` (fără valoarea estimată), `GetFeedback` (părerile vizitatorilor) |
| `CumparaBileteView` + plata simulată | `CumparaBileteViewModel`, `PlataViewModel` | `GetTipuriBilet`, `GetExpozitiiDeschise`, `GetTururiViitoare`, `GetProgramPentruData`, `CalculeazaPret`, `Rezerva`, `Confirma` |
| `RezervarileMeleView` | `RezervarileMeleViewModel` | `GetVizite` cu `idVizitator` din sesiune, `GetDetalii`, `Confirma`, `Anuleaza`, `AdaugaFeedback` |

## 7. Fluxuri importante

**Prima pornire:** dacă `ExistaUtilizatori()` e `false`, fereastra cere crearea administratorului. Contul de ghid îl creează apoi administratorul și îl leagă de un angajat cu funcția Ghid.

**Bilet online:**
```mermaid
sequenceDiagram
    actor V as Vizitator
    participant UI as CumparaBilete
    participant S as VanzareService
    V->>UI: alege ziua, turul (opțional), biletele
    UI->>S: CalculeazaPret(cerere)
    S-->>UI: linii și total
    V->>UI: Rezervă
    UI->>S: Rezerva(cerere)
    Note over S: tranzacție Serializable:<br/>verifică locurile, salvează vizita și biletele
    S-->>UI: Id rezervare (Rezervata)
    V->>UI: Plătește (simulat)
    UI->>S: Confirma(id)
    S-->>UI: Confirmata
```
Dacă vizitatorul renunță la plată, rezervarea rămâne „Rezervata” și o poate plăti din „Rezervările mele”. Plata e simulată: nu se cer și nu se salvează date de card.

**Doi cumpărători, ultimul loc la tur:** tranzacția Serializable din `VanzareService` împiedică vânzarea aceluiași loc de două ori. Unul dintre ei primește o eroare.

## 8. Legătura cu cursurile

| Subiect | Unde |
|---|---|
| WPF, XAML, data binding | toate ecranele |
| MVVM, `INotifyPropertyChanged`, comenzi | `Muzeu.WPF` |
| LINQ to SQL | serviciile din backend, `MuzeuDB.dbml` |
| Tranzacții | `Rezerva`, `AnuleazaTur`, `InregistreazaVizitator` |
| Trigger | istoricul mutărilor |
| Procedură stocată, funcție, view | `sp_VenituriPerioada`, `fn_EsteDeschis`, `vw_StatisticiExpozitii` |
| Constrângeri și chei externe | scriptul SQL |

## 9. Limitări
- Aplicația e desktop, deci „online” înseamnă că vizitatorul își cumpără singur biletul din contul lui, nu dintr-un site.
- Un vizitator deja înregistrat de personal nu își poate face cont cu același email.
- Parolele sunt salvate ca SHA-256 simplu. Într-o aplicație reală s-ar folosi un hash cu salt.
