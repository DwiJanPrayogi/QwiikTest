namespace BookingApp.DTOs
{
    public record BookingRequest(
        string CustomerName, 
        string Phone, 
        DateTime PreferredDate);
}