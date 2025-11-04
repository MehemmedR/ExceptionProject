class Program
{
    static void Main()
    {
        MeetingSchedule schedule = new MeetingSchedule();

        try
        {
            schedule.SetMeeting("Aysel", new DateTime(2025, 11, 4, 10, 0, 0), new DateTime(2025, 11, 4, 11, 0, 0));
            schedule.SetMeeting("Zarina", new DateTime(2025, 11, 4, 11, 0, 0), new DateTime(2025, 11, 4, 12, 0, 0));

            schedule.SetMeeting("Elvin", new DateTime(2025, 11, 4, 10, 30, 0), new DateTime(2025, 11, 4, 11, 30, 0));
        }
        catch (WrongDateIntervalException ex)
        {
            Console.WriteLine($" Xəta: {ex.Message}");
        }
        catch (ReservedDateIntervalException ex)
        {
            Console.WriteLine($" Xəta: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Naməlum xəta: {ex.Message}");
        }

        schedule.ShowAllMeetings();
    }
}
