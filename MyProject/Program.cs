namespace MyProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("Yossi", 15, 10);
            s1.Name = "Talsi";
			//s1.SetName("Talsi");
			s1.Age=16; // שינוי הגיל ל-16
            s1.Age=-400; // ניסיון לשנות לגיל לא תקין, לא ישפיע 
			Console.WriteLine($"Age of s1:{s1.Age}"   );

		}
    }
}
