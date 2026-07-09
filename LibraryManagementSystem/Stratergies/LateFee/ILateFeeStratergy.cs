namespace LibraryManagementSystem.Stratergies.LateFee
{
    public interface ILateFeeStratergy
    {
        decimal CalculateFee(int daysLate);
    }
}
