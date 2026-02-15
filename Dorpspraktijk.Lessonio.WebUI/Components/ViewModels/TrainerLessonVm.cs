namespace Dorpspraktijk.Lessonio.WebUI.Components.ViewModels;

public record TrainerLessonVm(
    int Id,
    string Title,
    string Description,
    DateTime Date,
    string Time,
    int Duration,
    int MaxParticipants,
    int RegistrationCount,
    string Status,
    List<TrainerParticipantVm> Participants
)
{
    public int SpotsLeft => MaxParticipants - RegistrationCount;
}

public record TrainerParticipantVm(
    int Id,
    string Name,
    string Email,
    string Status // "Registered", "Attended", "No-show"
);
