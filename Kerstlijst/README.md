# Kerstlijst

## Ontwerpkeuzes

### 1. Drie lagen (Domain, Persistence, MAUI)
- **Probleem:** als de applicatie schermen, regels & data door elkaar zitten, zal een wijzigign hoogstwaarschijnlijk iets breken.
- **Oplossing:** elk project één taak geven: Domain bevat regels, Persistence de opslag, en MAUI de applicatie schermen.
- **Gevolgen:** Domain heeft geen project references, dus de opslag kan gewijzigd worden zonder iets te wijzigen in Domain.
- **Alternatief:** waarschijnlijk is het mogelijk om alles in één MAUI-project te steken. Niet gedaan omdat de regels dan vastzitten aan de applicatie schermen (en omdat het niet moest volgens de opdracht).

### 2. Persoon heeft eigen regels
- **Probleem:** een persoon zonder voornaam en/of geboortejaar in de toekomst mag niet bestaan.
- **Oplossing:** controle zit in de 'set' van de properties Persoon.cs. Constructor gebruikt die properties ook.
- **Gevolgen:** elke service krijgt dezelfde controle.

### 3. Persoon berekent zelf leeftijd
- **Probleem:** de lijst op het scherm moet huidige leeftijd van de persoon tonen.
- **Oplossing:** Persoon kent geboortedatum, dus methode 'BerekenLeeftijd' hoort in deze klasse (information expert)
- **Gevolgen:** leeftijd wordt niet zomaar opgeslagen, is actueel.
- **Alternatief:** ik zou het kunnen bewaren als een veld, maar de leeftijd zou dan na een verjaardag fout zijn (leeftijd verandert, maar een bewaard getal niet).

### 4. Geschenk heeft eigen regels
- **Probleem:** een geschenk zonder titel en/of met een negatieve prijs mag niet bestaan.
- **Oplossing:** controles zit in de 'set' van de 'Titel' & 'Prijs'. Alleen titel zit in de constructor want alleen die is verplicht.
- **Gevolgen:** elk applicatie scherm krijgt dezelfde controles.
- **Alternatief:** alle velden in de constructor zetten. Niet gedaan want de meeste zijn optioneel.

### 5. Geschenk bewaart enkel ID van ontvanger
- **Probleem:** een geschenk moet gekoppeld zijn aan een persoon, en die persoon kan gewijzigd worden.
- **Oplossing:** Geschenk bewaart OntvangerId, niet hele persoon.
- **Gevolgen:** na een wijziging van de persoon (bv. naam), zal de koppeling nog steeds kloppen. 
- **Alternatief:** heel de persoon bewaren in Geschenk. Niet gedaan want je kan een kopie krijgen die verouderd zal zijn.<br>
 -> bv. bij Personen staat "Dennis" en in het geschenk zit een kopie "Dennis". Verander ik de naam bij Personen naar "Dennniz", dan staat er in het geschenk nog steeds "Dennis".

### 6. Interfaces voor opslag
- **Probleem:** Domain moet personen en geschenken kunnen opslaan, maar mag niet afhankelijk zijn van de database.
- **Oplossing:** interfaces aanmaken voor Persoon en Geschenk, ze staan in Domain en zeggen enkel wat de opslag moet doen.

### 7. Repository per soort
- **Probleem:** personen en geschenken moeten bewaard blijven na afsluiten applicatie.
- **Oplossing:** de repositories voeren de interfaces uit, en krijgen allebei LiteDatabase mee via hun constructor (dependency injection).
- **Alternatief:** 1 repository voor alles, niet gedaan want die repository heeft dan meerdere taken.

### 8. Services tussen schermen en repositories
- **Probleem:** andere schermen moeten ook veranderingen weten (persoon gewijzigd, ...).
- **Oplossing:** de 2 services laten eerst de repository de wijziging bewaren en daarna sturen ze een message.

### 9. Messaging om schermen te vernieuwen
- **Probleem:** na een wijziging moeten andere schermen de gewijzigde gegevens tonen
- **Oplossing:** services sturen een message via IMessenger (JokeService.cs oefening), schermen luisteren en laden opnieuw.
- **Alternatief:** de gegevens, lijsten, ... zou je kunnen refreshen, maar de opdracht vraagt messaging.

### 10. ViewModelBase
- **Probleem:** scherm toont niet zelf een aangepaste waarde
- **Oplossing:** ViewModelBase voert INotifyPropertyChanged uit, SetProperty gaat nieuwe/aangepaste waarde opslaan en gaat doorgeven met OnPropertChanged.
- **Gevolgen:** alle ViewModels erven deze klasse.
- **Alternatief:** elke ViewModels die we moeten maken, eigen code geven die nieuwe waardes bewaart en toont. Dit is extra veel code, makkelijker om een ViewModelBase aan te maken.

## Problemen

### 1. Eerste test bouwen van de app
- De app bouwde eerst niet omdat Rider op MacBook geen standaard Android SDK en JDK heeft, dit heb ik opgelost door het manueel te installeren.

## Bronnen
- Cursus: https://hogent-so2.github.io/so2/01-klassen-objecten.html
- Oefeningen: https://github.com/hogent-so2/software-ontwerp-2-source/tree/main/Maui
- JDK installeren: https://learn.microsoft.com/en-us/java/openjdk/download