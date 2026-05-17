namespace DecisionSupportSystem.Models
{
    public class Alternative
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class Criterion
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class LPR
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Range { get; set; }
    }
}