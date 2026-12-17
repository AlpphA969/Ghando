namespace Ghando.Entity;

public class RequestForm : Abstract.Entity
{
    public string Name { set; get; } = default!;
    public string PhoneNumber { set; get; } = default!;
    public RequestStatus Status { set; get; }
    public string Text { set; get; } = default!;
    public string Subject { set; get; } = default!;
}
public enum RequestStatus : Byte
{
    Reviewed = 1 , 
    NotReviewed = 2 ,
}