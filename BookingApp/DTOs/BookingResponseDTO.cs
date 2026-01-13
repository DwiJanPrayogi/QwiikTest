namespace BookingApp.DTOs
{
    public record BookingResponse(
        Guid AppointmentId, 
        string CustomerName, 
        DateTime AllocatedDate, 
        int TokenNumber, 
        string Note
    );
}