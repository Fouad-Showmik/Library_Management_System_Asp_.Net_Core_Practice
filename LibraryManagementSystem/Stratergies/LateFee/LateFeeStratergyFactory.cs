namespace LibraryManagementSystem.Stratergies.LateFee
{
    public class LateFeeStratergyFactory
    {
        public ILateFeeStratergy GetStratergy(string memberType)
        {
            return memberType switch
            {
                "Regular" => new RegularMemberFeeStratergy(),
                "Student" => new StudentMemberFeeStratergy(),
                "VIP" => new VipMemberFeeStratergy(),
                _ => new RegularMemberFeeStratergy()
            };
        }
    }
}
