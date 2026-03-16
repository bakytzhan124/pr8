namespace pr8.Reports
{
    public class UserReport : IReport
    {
        public string Generate()
        {
            return "User Report\nUser1\nUser2\nUser3\n";
        }
    }
}