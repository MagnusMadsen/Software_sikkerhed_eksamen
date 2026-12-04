# risiko analyse

Risiko analysen bliver udarbejdet efter et skema'er sådan vi følger ISO 27005 hvor der står det skal være kvalitativt. det medføre vi ender med en skema der ser ud som nedenstående. 

|            |     |     | Sandsynlighed |     |     |     |
| :--------: | :-: | :-: | :-----------: | :-: | :-: | --- |
|            |     |  1  |       2       |  3  |  4  | 5   |
|            |  1  |     |               |     |     |     |
| Konsekvens |  2  |     |               |     |     |     |
|            |  3  |     |               |    |     |     |
|            |  4  |     |               |     |     |     |
|            |  5  |     |               |     |     |     |


| **Konsekvens** | **Beskrivelse** |
|---------------|-----------------|
| **1 - Meget lav** | Der er en meget lille konsekvens, hvis hændelsen opstår. Det samlede økonomiske tab er **under 20.500 kr.**, fx ved en mindre fejlrettelse. |
| **2 - Lav** | Der er en lille konsekvens, hvis hændelsen opstår. Det samlede økonomiske tab er **fra 20.500 kr. til under 100.000 kr.**, fx ved udgifter til fejlfinding og udbedring. |
| **3 - Mellem** | Der er en moderat konsekvens, hvis hændelsen opstår. Det samlede økonomiske tab er **fra 100.000 kr. til under 250.000 kr.**, fx ved tabt indtjening under et kort driftsstop. |
| **4 - Høj** | Der er en stor konsekvens, hvis hændelsen opstår. Det samlede økonomiske tab er **fra 250.000 kr. til under 750.000 kr.**, fx ved tabt indtjening under et længere driftsstop og udgifter til ekstern bistand. |
| **5 - Meget høj** | Der er en meget stor konsekvens, hvis hændelsen opstår. Det samlede økonomiske tab er **750.000 kr. eller mere**, fx ved omfattende genopretning og erstatningsudgifter. |


| **Sandsynlighed** | **Beskrivelse** |
|------------------|-----------------|
| **1 - Meget lav** | Sårbarheden kræver meget specifikke forhold, avanceret viden eller intern adgang for at kunne udnyttes. Der findes ingen kendte angreb eller aktive trusselsaktører, der målretter denne type sårbarhed. |
| **2 - Lav** | Sårbarheden kan udnyttes, men kræver betydelige ressourcer, specialiseret viden eller adgang til systemer, som normalt er utilgængelige for angribere. Der findes få kendte eksempler på misbrug. |
| **3 - Mellem** | Sårbarheden kan udnyttes af en erfaren angriber med almindeligt tilgængelige værktøjer og viden. Der findes kendte angrebsmetoder, men de kræver en vis indsats eller særlige betingelser. |
| **4 - Høj** | Sårbarheden kan relativt let udnyttes af eksterne angribere. Offentligt tilgængelige værktøjer eller exploits eksisterer, og lignende sårbarheder ses regelmæssigt udnyttet i praksis. |
| **5 - Meget høj** | Sårbarheden er let at udnytte over internettet uden særlige forudsætninger. Automatiserede angreb, bots eller kendte exploits gør det sandsynligt, at den vil blive forsøgt udnyttet løbende mod webshoppen. |



## misbrugstilfælde 1: Manipulering af vareantallet

**CIA**

Integriteten (I) brydes, når et ugyldigt vareantal giver en forkert ordresum. Webshoppen kan derfor ende med at opkræve for lidt eller udbetale penge uberettiget.

|            |     |     | **Sandsynlighed** |     |     |     |
| :--------: | :-: | :-: | :-----------: | :-: | :-: | --- |
|            |     |  1  |       2       |  3  |  4  | 5   |
|            |  1  |     |               |     |     |     |
| **Konsekvens** |  2  |     |               |     |     |     |
|            |  3  |     |               |    |     |     |
|            |  4  |     |               |     |     |     |
|            |  5  |     |               |     |    x |     |


Beregn en risikoscore: 20

`Risiko = Sandsynlighed × Konsekvens`

* **Manipulering af vareantallet**:  5x4 = **20**


kan risikoen overføres?

ja, dette kan overføres men er ikke hensigstmæssigt på baggrund af at webshoppen er firmaets primære indkomst, så at være afhængig af et andet firma er ikke optimalt. 


kan risikoen minimeres?


der er tekniske foranstaltninger der kan tages i brug som vil mindske risikoen ned til at være meget lav i sandsynlighed og konsekvens.

## Misbrugstilfælde 2: Tyveri af kundeoplysninger

**CIA**

Fortroligheden (C) brydes, når oplysninger om en ordre bliver vist til en uvedkommende. Det kan afsløre kundens navn og leveringsadresse.

|                |     |     | **Sandsynlighed** |     |     |     |
| :------------: | :-: | :-: | :---------------: | :-: | :-: | --- |
|                |     |  1  |         2         |  3  |  4  |  5  |
|                |  1  |     |                   |     |     |     |
| **Konsekvens** |  2  |     |                   |     |  x  |     |
|                |  3  |     |                   |     |     |     |
|                |  4  |     |                   |     |     |     |
|                |  5  |     |                   |     |     |     |

Beregn en risikoscore: 8

`Risiko = Sandsynlighed × Konsekvens`

* **Tyveri af kundeoplysninger**:  2x4 = **8**

Sandsynligheden afhænger af adgangskontrollen. Konsekvensen afhænger af typen og omfanget af de oplysninger, der kan blive vist.

kan risikoen overføres?

En eventuel risikooverførsel afhænger af, hvilke aftaler virksomheden har lavet med tredjeparter ved et databrud.

kan risikoen minimeres?

Kontrollér ordreejerskab på serveren, og begræns de oplysninger, der vises.

## Misbrugstilfælde 3: Manipulering af priser

**CIA**

Integriteten (I) brydes, hvis en vare afregnes til en anden stykpris end den, webshoppen har fastsat. En lavere stykpris giver et for lavt ordrebeløb.

|                |     |     | **Sandsynlighed** |     |     |     |
| :------------: | :-: | :-: | :---------------: | :-: | :-: | --- |
|                |     |  1  |         2         |  3  |  4  |  5  |
|                |  1  |     |                   |     |     |     |
| **Konsekvens** |  2  |     |                   |     |     |     |
|                |  3  |     |                   |     |     |     |
|                |  4  |     |                   |     |     |     |
|                |  5  |     |                   |  x  |     |     |

Beregn en risikoscore: 15

`Risiko = Sandsynlighed × Konsekvens`

* **Manipulering af priser**:  5x3 = **15**

Sandsynligheden afhænger af, hvordan priser valideres. Konsekvensen afhænger af prisforskellen og antallet af berørte ordrer.

kan risikoen overføres?

Nej

kan risikoen minimeres?

Nej 

## misbrugstilfælde 4: Misbrug af adgang til anden kundes konto

**CIA**

Fortroligheden (C) brydes, hvis en uvedkommende kan se personlige oplysninger på kundens konto. Integriteten (I) brydes også, hvis vedkommende ændrer kontooplysningerne.


|            |     |     | **Sandsynlighed** |     |     |     |
| :--------: | :-: | :-: | :-----------: | :-: | :-: | --- |
|            |     |  1  |       2       |  3  |  4  | 5   |
|            |  1  |     |               |     |     |     |
| **Konsekvens** |  2  |     |                 |     |     |     
|            |  3  |     |               |   x  |     |     |
|            |  4  |     |               |     |     |     |
|            |  5  |     |               |     |     |     |


Beregn en risikoscore: 9 

`Risiko = Sandsynlighed × Konsekvens`

* **Misbrug af adgang til anden kundes konto**:  3x3 = **9**


kan risikoen overføres?

ja, dette kan overføres men er ikke hensigstmæssigt på baggrund af at webshoppen er firmaets primære indkomst, så at være afhængig af et andet firma er ikke optimalt. 

kan risikoen minimeres?


der er tekniske foranstaltninger der kan tages i brug som vil mindske risikoen ned til at være meget lav i sandsynlighed og konsekvens.


## Misbrugstilfælde 5: Svar på blogindlæg med skadeligt indhold

**CIA**

Bloggens integritet (I) brydes, hvis en skadelig kommentar ændrer det indhold, andre besøgende får vist. Fortroligheden (C) brydes også, hvis beskyttede brugeroplysninger afsløres.


|                |     |     | **Sandsynlighed** |     |     |     |
| :------------: | :-: | :-: | :---------------: | :-: | :-: | --- |
|                |     |  1  |         2         |  3  |  4  | 5   |
|                |  1  |     |                   |     |     |     |
| **Konsekvens** |  2  |     |                   |     |  x  |     |
|                |  3  |     |                   |     |     |     |
|                |  4  |     |                   |     |     |     |
|                |  5  |     |                   |     |     |     |

Beregn en risikoscore: 8

`Risiko = Sandsynlighed × Konsekvens`

* **Svar på blogindlæg med skadeligt indhold**:  4x2 = **8**



kan risikoen overføres?

ja, dette kan overføres men er ikke hensigstmæssigt på baggrund af at webshoppen er firmaets primære indkomst, så at være afhængig af et andet firma er ikke optimalt. 


kan risikoen minimeres?

der er tekniske foranstaltninger der kan tages i brug som vil mindske risikoen ned til at være meget lav i sandsynlighed og konsekvens.


---

---

---

## argument for priotering 

**Manipulering af vareantallet** har den højeste risikoscore i vores analyse med 20 (4 i sandsynlighed × 5 i konsekvens). Et manipuleret vareantal i indkøbskurven kan føre til, at en ordre afregnes til et for lavt beløb, så webshoppen mister indtjening. Det kan også føre til at webshoppen skal betale penge retur for noget de ikke har sendt. Misbruget kræver heller ikke avancerede tekniske kompetencer, derfor vælger vi at arbejde videre med dette misbrugstilfælde først. 

Prioriteringen er dog ikke udelukkende baseret på risikoscoren, men også på en række forretningsmæssige oversager. 

Indkøbskurven understøtter webshoppens primære forretningsmål, og manipulation af vareantallet har altså derfor stor betydning, ikke kun i økonomisk tab men også for virksomhedens omdømme og brandværdi hvis kunderne er usikre på brug af hjemmesiden. 

Vi vurderer samtidig, at sårbarheden kan håndteres inden for projektets tidsmæssige rammer.
