internal class Program
{
    private static void Main(string[] args)
    {
        List<int> grades = new List<int> { 90, 85, 72, 65, 55, 92, 88, 77, 60, 100 };
        Dictionary<string, int> gradeCounts = new Dictionary<string, int> {
    { "A", 0 }, { "B", 0 }, { "C", 0 }, { "D", 0 }, { "F", 0 }
};

        foreach (var grade in grades)
        {
            string letterGrade = grade switch
            {
                >= 90 => "A",
                >= 80 => "B",
                >= 70 => "C",
                >= 60 => "D",
                _ => "F"
            };
            gradeCounts[letterGrade]++;
        }

        foreach (var grade in gradeCounts)
        {
            Console.WriteLine($"{grade.Key}: {grade.Value} students");
        }  
    }
}