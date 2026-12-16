namespace PanzioProject.Models;

public static class BookingStatuses
{
    public const string Pending = "Függő";
    public const string Confirmed = "Megerősített";
    public const string CheckedIn = "Bejelentkezett";
    public const string CheckedOut = "Kijelentkezett";
    public const string Cancelled = "Lemondott";

    public static bool IsAllowedTransition(string current, string next) =>
        (current, next) switch
        {
            (Pending, Confirmed or Cancelled) => true,
            (Confirmed, CheckedIn or Cancelled) => true,
            (CheckedIn, CheckedOut) => true,
            _ => false
        };
}
