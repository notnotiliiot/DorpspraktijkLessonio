namespace Dorpspraktijk.Lessonio.WebUI.Components.ViewModels;

public record RegistrationVm(
    int Id,
    string Title,
    string Trainer,
    DateTime Date,
    string Time,
    int Credits,
    string Status,
    string CreditState
);
