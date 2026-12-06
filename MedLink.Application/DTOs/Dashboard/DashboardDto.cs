namespace MedLink.Application.DTOs.Dashboard;

public class StatDto
{
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public int Value { get; set; }
    public string Tone { get; set; } = "default";   // default | danger
}

public class ActivityDto
{
    public DateTime At { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public bool IsEmergency { get; set; }
}

public class DashboardDto
{
    public string Role { get; set; } = string.Empty;
    public List<StatDto> Stats { get; set; } = [];
    public string RecentTitle { get; set; } = string.Empty;
    public List<ActivityDto> Recent { get; set; } = [];
    public string? Alert { get; set; }
}