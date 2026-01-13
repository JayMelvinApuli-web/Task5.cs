using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Press any following key");
        Console.Write("Enter Total Students : ");
        int totalStudents = int.Parse(Console.ReadLine());

        string[] names = new string[totalStudents];
        int[,] marks = new int[totalStudents, 3]; // English, Math, Computer
        int[] total = new int[totalStudents];

        for (int i = 0; i < totalStudents; i++)
        {
            Console.WriteLine("*********************************************");
            Console.Write("Enter Student Name : ");
            names[i] = Console.ReadLine();

            marks[i, 0] = GetValidMarks("English");
            marks[i, 1] = GetValidMarks("Math");
            marks[i, 2] = GetValidMarks("Computer");

            total[i] = marks[i, 0] + marks[i, 1] + marks[i, 2];
        }

        // Sort students by total marks (Descending Order)
        for (int i = 0; i < totalStudents - 1; i++)
        {
            for (int j = i + 1; j < totalStudents; j++)
            {
                if (total[j] > total[i])
                {
                    // Swap total
                    int tempTotal = total[i];
                    total[i] = total[j];
                    total[j] = tempTotal;

                    // Swap names
                    string tempName = names[i];
                    names[i] = names[j];
                    names[j] = tempName;

                    // Swap marks
                    for (int k = 0; k < 3; k++)
                    {
                        int tempMark = marks[i, k];
                        marks[i, k] = marks[j, k];
                        marks[j, k] = tempMark;
                    }
                }
            }
        }

        // Display Report Card
        Console.WriteLine("****************Report Card*******************");

        for (int i = 0; i < totalStudents; i++)
        {
            Console.WriteLine("****************************************");
            Console.WriteLine($"Student Name: {names[i]}, Position: {i + 1}, Total: {total[i]}/300");
        }

        Console.WriteLine("****************************************");
    }

    static int GetValidMarks(string subject)
    {
        int marks;
        while (true)
        {
            Console.Write($"Enter {subject} Marks (Out Of 100) : ");
            bool isValid = int.TryParse(Console.ReadLine(), out marks);

            if (isValid && marks >= 0 && marks <= 100)
                return marks;

            Console.WriteLine("Invalid input! Marks must be between 0 and 100.");
        }
    }
}
