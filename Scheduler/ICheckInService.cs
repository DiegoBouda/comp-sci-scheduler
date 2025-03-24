
public interface ICheckInService
{
    void MarkCheckIn(int userId, DateTime checkInTime);
    int GetTotalCheckInDays(int userId, DateTime month);
    List<CheckIn> GetCheckInsForUser(int userId);
}