# Stappenplan: Perfecte Web UI voor Dorpspraktijk Lessonio

Dit stappenplan helpt je om een Blazor WebUI te bouwen die volledig samenwerkt met de andere lagen (Domain, Application, Infrastructure) en voldoet aan moderne UI-eisen.

---

## 1. Services injecteren
- Gebruik dependency injection om services (bijv. LessonService, CreditService) beschikbaar te maken in je pagina’s/components.
- Voorbeeld:
  ```razor
  @inject ILessonService LessonService
  @inject ICreditService CreditService
  ```

## 2. Data ophalen en tonen
- Haal data op in `OnInitializedAsync` of via events.
- Toon data met Flowbite/Tailwind UI-componenten (cards, tables, badges).
- Voorbeeld:
  ```razor
  @code {
      private List<LessonDto> Lessons;
      protected override async Task OnInitializedAsync()
      {
          Lessons = await LessonService.GetAvailableLessonsAsync();
      }
  }
  ```

## 3. Acties uitvoeren
- Gebruik service-methodes om acties uit te voeren (inschrijven, credits kopen, aanwezigheid bevestigen).
- Verwerk het resultaat (success/fout) en update de UI.
- Voorbeeld:
  ```razor
  private async Task RegisterForLesson(Guid lessonId)
  {
      var result = await LessonService.RegisterAsync(lessonId);
      if (result.Success)
          Navigation.NavigateTo("/client/inschrijvingen");
      else
          ErrorMessage = result.ErrorMessage;
  }
  ```

## 4. Navigatie en status tonen
- Gebruik Blazor’s NavigationManager voor navigatie.
- Toon status/success/foutmeldingen met Flowbite/Tailwind alerts.
- Voorbeeld:
  ```razor
  @if (!string.IsNullOrEmpty(ErrorMessage))
  {
      <div class="bg-red-100 text-red-700 p-3 rounded mb-4">@ErrorMessage</div>
  }
  ```

## 5. Gebruik Flowbite/Tailwind voor UI
- Gebruik Flowbite/Tailwind classes voor alle UI-elementen.
- Zorg voor een moderne, responsieve, toegankelijke interface.
- Voorbeeld:
  ```razor
  <button class="bg-green-600 text-white px-4 py-2 rounded shadow hover:bg-green-700 transition">Inschrijven</button>
  ```

---

## Aanpak per pagina/component

1. **Dashboard**: Toon overzicht, acties, status.
2. **Lessen**: Haal lessen op, toon als kaarten/tabel, inschrijven mogelijk.
3. **Credits**: Toon saldo, transacties, credits kopen.
4. **Inschrijvingen**: Toon ingeschreven lessen, status.
5. **Aanwezigheid (trainer)**: Toon deelnemers, bevestig aanwezigheid.
6. **Profiel**: Toon en bewerk profielgegevens.
7. **Les aanmaken/bewerken (trainer)**: Formulier voor lesdetails.

---

## Extra tips
- Gebruik loading indicators bij async data.
- Structureer code met partial classes voor grotere pagina’s.
- Gebruik shared components voor herbruikbare UI (bijv. alerts, cards).
- Test UI op verschillende devices/schermgroottes.

---

## Voorbeeld structuur

```
WebUI/
??? Pages/
?   ??? ClientDashboard.razor
?   ??? ClientLessons.razor
?   ??? ClientCredits.razor
?   ??? ClientLessonRegistration.razor
?   ??? ClientProfile.razor
?   ??? ClientTransactions.razor
?   ??? TrainerDashboard.razor
?   ??? TrainerLessonAttendance.razor
?   ??? TrainerLessonEdit.razor
??? Components/
?   ??? Shared/
?   ??? Layout/
?   ??? Pages/
```

---

**Volg dit stappenplan voor een perfecte, moderne, goed werkende web UI!**
