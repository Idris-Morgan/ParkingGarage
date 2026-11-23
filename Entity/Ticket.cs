namespace ParkingGarage.Entity
{
    public sealed record Ticket(
        int Id,
        string CustomerName,
        string Entry,
        string Exit,
        decimal Amount,
        string Status);
}
