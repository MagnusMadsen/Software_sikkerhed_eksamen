## Brugstilfælde 1: Bestilling af varer

| Felt              | Beskrivelse                                                                                                                                                                                                                                                                                                                                                                |
| ----------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Brugstilfælde** | Bestilling af varer                                                                                                                                                                                                                                                                                                                                                        |
| **Forudsætning**  | Kunden har en kunde konto.                                                                                                                                                                                                                                                                                                                                                 |
| **Eksempel**      | Kunden kan vælge varer fra produktsiden og lægge dem i en indkøbskurv. Under bestillingen skal kunden indtaste de nødvendige oplysninger: navn på modtager, adresse, by, region, postnummer og land. Kunden skal desuden vælge leveringsmetode og kreditkort informationer herunder registeringsnummer, konto nummer, sikkerhedskode, som betalingen skal gennemføres med. |

### Misbrugstilfælde 1: Manipulér vareantallet – forkert ordrebeløb 

| Felt                 | Beskrivelse                                                                                                                   |
| -------------------- | ----------------------------------------------------------------------------------------------------------------------------- |
| **Misbrugstilfælde** | Manipulér vareantallet – forkert ordrebeløb                                                                                         |
| **Forudsætning**     | trusselsaktør har adgang til siden med produkter samt indkøbskurv                                                             |
| **Eksempel**         | ændring af antal af varer til at være negativt som medføre at trusselsaktøren modtager penge istedet for at betale for varen. |

CIA: I indkøbskurven brydes integriteten (I), når et negativt vareantal giver en forkert ordresum og kan føre til en uberettiget udbetaling.

### Misbrugstilfælde 4: Tyveri af kundeoplysninger

| Felt | Beskrivelse |
| --- | --- |
| **Misbrugstilfælde** | Tyveri af kundeoplysninger |
| **Forudsætning** | Webshoppen behandler kundeoplysninger i forbindelse med bestilling. |
| **Eksempel** | En uvedkommende får vist en anden kundes navn og leveringsadresse i forbindelse med en ordre. |

CIA: Fortroligheden (C) brydes, når en uvedkommende får adgang til oplysninger om en anden kunde.

### Misbrugstilfælde 5: Manipulering af priser

| Felt | Beskrivelse |
| --- | --- |
| **Misbrugstilfælde** | Manipulering af priser |
| **Forudsætning** | Webshoppen beregner et ordrebeløb ud fra varernes priser. |
| **Eksempel** | En vare bliver afregnet til en lavere stykpris end den pris, webshoppen har fastsat. |

CIA: Integriteten (I) brydes, når en ændret stykpris giver et forkert ordrebeløb.

---

---

## Brugstilfælde 2: Oprettelse af kundekonto

| Felt              | Beskrivelse                                                                                                                                                                                                                                                                                                                                                  |
| ----------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| **Brugstilfælde** | Oprettelse af kundekonto                                                                                                                                                                                                                                                                                                                                     |
| **Forudsætning**  | Kunden har en aktiv e-mail.                                                                                                                                                                                                                                                                                                                                  |
| **Eksempel**      | Kunden indtaster kontooplysninger: brugernavn, e-mail, firmanavn, adgangskode og bekræftelse af adgangskode. Kunden indtaster desuden adresse oplysninger, adresse, by, region, postnummer og land. Når kunden har indtastet alle oplysninger og godkendt oprettelsen, skal kunden sendes videre til forsiden og samtidig logges ind på sin kundekonto. |

### Misbrugstilfælde 2:  Misbrug af adgang til anden kundes konto

| Felt                 | Beskrivelse                                                                                                                      |
| -------------------- | -------------------------------------------------------------------------------------------------------------------------------- |
| **Misbrugstilfælde** | Misbrug af adgang til anden kundes konto                                                                        |
| **Forudsætning**     | Trusselsaktør har adgang til login siden                                                                                         |
| **Eksempel**         | Trusselsaktøren har adgang til login og kan misbruge password og brugernavn, trusselsaktør har mulighed for indsættelse af kode. |

CIA: Ved kontoovertagelse brydes fortroligheden (C), når en uvedkommende får adgang til kundedata. Uautoriserede ændringer af data bryder også integriteten (I).

---

---
## Brugstilfælde 3: Svar på blogindlæg

| Felt              | Beskrivelse                                                                                                                                                                                                                                       |
| ----------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| **Brugstilfælde** | Svar på blogindlæg                                                                                                                                                                                                                         |
| **Forudsætning**  | Har adgang til blog siden                                                                                                                                                                                                                           |
| **Eksempel**  |  Skal have mulighed for at skrive og indsende kommentarer til virksomhedens blogindlæg. Dette skal kunne foregå enten ved, at kunden er logget ind med sin egen konto, eller ved at brugeren kan indsende et svar uden at skulle være logget ind. ind. |

## Misbrugstilfælde 3: Svar på blogindlæg med skadeligt indhold                                                       
| Felt                 | Beskrivelse                                                                          |
| -------------------- | ------------------------------------------------------------------------------------ |
| **Misbrugstilfælde** | Svar på blogindlæg med skadeligt indhold                                            |
| **Forudsætning**     | Trusselsaktør har adgang til blog siden.                                             |
| **Eksempel**         | Trusselsaktøren har adgang til blog siden og kan oprette svar med skadeligt indhold. |

CIA: På bloggen brydes integriteten (I), hvis en kommentar manipulerer sidens visning for andre. Fortroligheden (C) brydes, hvis beskyttede oplysninger afsløres.


---

---

