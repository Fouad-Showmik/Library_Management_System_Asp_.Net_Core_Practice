namespace LibraryManagementSystem.Stratergies.LateFee
{
    public class StudentMemberFeeStratergy:ILateFeeStratergy
    {
        public decimal CalculateFee(int daysLate) => daysLate * 2;
    }
}
