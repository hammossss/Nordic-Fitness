
# Nordic Fitness – Mini projekt (Skapa medlemskap)

## Problem statement
Nordic Fitness vill göra det enklare för nya kunder att bli medlemmar. Idag kan registrering ta tid eller kännas otydlig. 
Den här mini-lösningen visar ett enkelt flöde där en besökare väljer en plan, fyller i sina uppgifter och får en bekräftelse.

## Stakeholders
- **Guest (Besökare):** vill snabbt bli medlem.
- **Member (Medlem):** vill veta vilken plan den har och att medlemskapet är aktivt.
- **Admin/Staff (Personal):** vill kunna se att nya medlemskap skapas (ej byggt i prototypen).

## Krav (MoSCoW)

### Funktionella krav (minst 5)
1. **[Must]** Systemet ska visa medlemskapsplaner (namn + pris).
2. **[Must]** Guest ska kunna klicka “Bli medlem” på en plan.
3. **[Must]** Systemet ska visa ett formulär för att skapa medlemskap.
4. **[Must]** Formuläret ska ha fält för namn, e-post, plan och villkor.
5. **[Must]** Systemet ska visa en bekräftelse när medlemskap är skapat (status + medlems-id).
6. **[Should]** Systemet ska stoppa skapande om obligatoriska fält inte är ifyllda.
7. **[Could]** Systemet kan spara vald plan lokalt (för att visa att val hänger med).
8. **[Won’t]** Betalning och inloggning ingår inte i denna mini-leverans.

### Icke-funktionella krav (minst 3)
9. **[Must]** Semantisk HTML (header, nav, main, section, footer).
10. **[Must]** Tillgänglighet: labels kopplade till inputs och tydliga knappar.
11. **[Should]** Minimal JavaScript: endast 1 micro-interaction.

## Use Case (UC-01): Skapa medlemskap

- **Actor:** Guest
- **Goal:** Skapa ett medlemskap hos Nordic Fitness
- **Preconditions:**
  - Guest är på webbplatsen.
  - Det finns minst en plan att välja.
- **Trigger:** Guest klickar “Bli medlem”.
- **Main flow:**
  1. Guest ser planerna på startsidan.
  2. Guest väljer en plan och går till registreringssidan.
  3. Guest fyller i namn och e-post, väljer plan och accepterar villkor.
  4. Guest klickar “Skapa medlemskap”.
  5. Systemet visar bekräftelse (status: Aktivt + medlems-id).
- **Alternate flow (A1): Saknade uppgifter**
  1. Guest försöker skapa medlemskap utan att fylla i allt eller utan att acceptera villkor.
  2. Systemet visar ett meddelande och medlemskap skapas inte.
- **Postconditions:**
  - Medlemskap är skapat (i prototypen: visas som bekräftelse i UI).

## Change notes (2 ändringar)
1. Jag förenklade lösningen till endast “Skapa medlemskap” (ingen bokning av pass) för att hinna klart.
2. Jag valde en enkel JS-feature (theme toggle) för att uppfylla kravet “minimal JS” utan att göra det för avancerat.
