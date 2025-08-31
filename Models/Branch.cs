namespace BranchesAPI.Models
{
    public class Branch
    {
        public int Id { get; set; }
        public string? BranchName { get; set; }
        public string? Address { get; set; }
        public string? BookingUnits { get; set; }
        public string? Status { get; set; }
    }
}
