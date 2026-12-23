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

## Problemen

### 1. Eerste test bouwen van de app
- De app bouwde eerst niet omdat Rider op MacBook geen standaard Android SDK en JDK heeft, dit heb ik opgelost door het manueel te installeren.

## Bronnen
- Cursus: https://hogent-so2.github.io/so2/01-klassen-objecten.html
- Oefeningen: https://github.com/hogent-so2/software-ontwerp-2-source/tree/main/Maui
- JDK installeren: https://learn.microsoft.com/en-us/java/openjdk/download