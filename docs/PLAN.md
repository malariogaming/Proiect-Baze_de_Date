# Plan de lucru: frontend Muzeu

Codul se scrie cu ajutorul lui Claude, task cu task. Estimările reprezintă timpul tău: rulat, verificat, cerut corecturi și înțeles codul. Se lucrează pe branch-ul `frontend`.

## 1. Calendar

| Zi | Rezultat | Taskuri | Ore |
|---|---|---|---|
| 1 | Pornește, te poți loga cu orice rol, expozițiile merg | T01-T05 | 5 |
| 2 | Administrarea completă și ecranul ghidului | T06-T10 | 5 |
| 3 | Partea de vizitator, testare, prezentare | T11-T14 | 5 |
| Rezervă | corecturi, apoi opționale | - | 3 |

Total: 15 ore, plus 3 rezervă. Zilele nu trebuie să fie consecutive.

## 2. Taskuri

### T01 - Mediul de lucru
- Estimare: 1,5 ore | Depinde de: -
- Pași: README pașii 0-3, cu backend-ul modificat; creezi branch-ul `frontend`
- Gata când: testul din consolă afișează expozițiile și testele CV1-CV4, fără „PROBLEMĂ”
- De știut: ce face scriptul SQL și ce este un connection string

### T02 - Proiectul WPF și infrastructura
- Estimare: 0,5 ore | Depinde de: T01
- Fișiere: `Muzeu.WPF.csproj`, `App.xaml`, `App.config`, `Infrastructura/*`
- Gata când: soluția compilează și se deschide o fereastră
- De știut: `INotifyPropertyChanged`, `ICommand`

### T03 - Login, primul administrator, înregistrare vizitator
- Estimare: 1 oră | Depinde de: T02
- Fișiere: `LoginWindow.xaml`, `ViewModels/LoginViewModel.cs`
- Gata când: creezi administratorul, te loghezi, iar un vizitator nou își face cont
- De știut: hash-ul parolei și clasa `Sesiune`

### T04 - Meniu pe roluri și tablou de bord
- Estimare: 0,5 ore | Depinde de: T03
- Fișiere: `MainWindow.xaml`, `MainViewModel.cs`, `TablouDeBordView.xaml`
- Gata când: administratorul și vizitatorul văd meniuri diferite, iar delogarea merge
- De știut: `ContentControl` și `DataTemplate`

### T05 - Expoziții
- Estimare: 1,5 ore | Depinde de: T04
- Fișiere: `ExpozitiiView.xaml`, formularul și ViewModel-urile lor
- Gata când: adaugi, modifici, cauți și închei o expoziție, iar sala ocupată e refuzată
- De știut: diferența dintre DTO și entitate

### T06 - Artefacte: listă, filtre, formular
- Estimare: 1 oră | Depinde de: T05
- Gata când: filtrele se combină și un artefact nou primește automat cod de inventar

### T07 - Artefacte: mutări și restaurări
- Estimare: 1 oră | Depinde de: T06
- Gata când: o mutare apare în istoric, iar un artefact în restaurare nu poate fi expus
- De știut: trigger-ul din baza de date

### T08 - Angajați și conturi
- Estimare: 1 oră | Depinde de: T04
- Gata când: creezi cont de ghid pentru Dumitru Elena și te loghezi cu el

### T09 - Tururi și „Tururile mele”
- Estimare: 1 oră | Depinde de: T08
- Gata când: administratorul programează un tur, iar ghidul îl vede cu participanții lui

### T10 - Vizitatori și rezervări
- Estimare: 1 oră | Depinde de: T04
- Gata când: o rezervare se poate confirma, marca efectuată și anula

### T11 - Descoperă expozițiile și cumpără bilete
- Estimare: 1,5 ore | Depinde de: T03, T09
- Gata când: vizitatorul vede artefactele și părerile altora, vede prețul, rezervă și plătește simulat, iar locurile turului scad
- De știut: tranzacția din `VanzareService`

### T12 - Rezervările mele și feedback
- Estimare: 1 oră | Depinde de: T10, T11
- Gata când: vizitatorul își vede doar rezervările lui și dă o notă după vizită

### T13 - Testare pe roluri
- Estimare: 1 oră | Depinde de: T05-T12
- Gata când: scenariul de demonstrație merge cap-coadă, inclusiv cu date greșite

### T14 - Date de demonstrație și repetiție
- Estimare: 1,5 ore | Depinde de: T13
- Gata când: poți explica fiecare punct „De știut” fără notițe

## 3. Scenariu de demonstrație
1. **Vizitator:** își face cont, alege o expoziție, cumpără 2 bilete la un tur, plătește simulat.
2. **Ghid:** vede turul și noul participant.
3. **Administrator:** adaugă o expoziție temporară, încearcă o sală ocupată (refuz), mută un artefact și arată istoricul.
4. **Administrator, apoi Vizitator:** o vizită de azi e marcată efectuată, iar vizitatorul lasă feedback.

## 4. Date necesare pentru demonstrație
- Tururile din script sunt din noiembrie 2026, deci programezi altele noi.
- „Ceramica de Cucuteni” se încheie pe 31.01.2027. După această dată, adaugi altă expoziție temporară.
- Lunea muzeul e închis. Dacă prezentați într-o luni, faci rezervarea pentru altă zi și pregătești dinainte o vizită deja efectuată, pentru feedback.
- Scriptul SQL șterge și recreează baza. Nu îl mai rula după ce ai pregătit datele.

## 5. Opțional, în ordine
1. Rapoarte
2. Programul muzeului
3. Vânzare la casă

## 6. Stare
| Task | Stare |
|---|---|
| Rolul Vizitator în backend | gata |
| T01 | gata |
| T02-T10 | gata (confirmarea și anularea se testează la T11) |
| T11 | în lucru: cod scris, de testat |
| T12-T14 | de făcut |
