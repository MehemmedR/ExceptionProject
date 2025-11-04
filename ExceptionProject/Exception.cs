public class ReservedDateIntervalException : Exception
{
    public ReservedDateIntervalException()
        : base("Bu tarix intervalında artıq görüş mövcuddur.") { }
}

public class WrongDateIntervalException : Exception
{
    public WrongDateIntervalException()
        : base("Başlanğıc tarixi bitiş tarixindən kiçik olmalıdır.") { }
}
