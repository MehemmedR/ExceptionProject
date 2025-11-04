public class MeetingSchedule
{
    private List<Meeting> Meetings = new List<Meeting>();

    public void SetMeeting(string fullName, DateTime from, DateTime to)
    {
        if (from >= to)
            throw new WrongDateIntervalException();

        foreach (var meeting in Meetings)
        {
            if ((from < meeting.ToDate) && (to > meeting.FromDate))
                throw new ReservedDateIntervalException();
        }

        Meetings.Add(new Meeting(fullName, from, to));
        Console.WriteLine($" Görüş uğurla əlavə olundu: {fullName}");
    }

    public void ShowAllMeetings()
    {
        if (Meetings.Count == 0)
        {
            Console.WriteLine("Heç bir görüş tapılmadı.");
            return;
        }

        Console.WriteLine("\n Mövcud görüşlər:");
        foreach (var m in Meetings)
            Console.WriteLine(m);
    }
}
