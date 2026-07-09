namespace LibraryManagementSystem.Stratergies.LateFee
{
    public class RegularMemberFeeStratergy:ILateFeeStratergy
    {
        public decimal CalculateFee(int daysLate) => daysLate * 5;
    }
}
