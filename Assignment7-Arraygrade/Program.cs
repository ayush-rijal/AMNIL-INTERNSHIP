using System;

class Program
{
    static void Main()
    {
        string[] studentName = new string[5];
        string[] studentGrade = new string[5];
        string[,] displayDetail = new string[5, 2];
        float averageGrade = 0;
        int total = 0;

        Console.WriteLine("Please  enter 5 student name:");

        for (int i = 0; i < 5; i++)
        {
            studentName[i] = Console.ReadLine()?? string.Empty;
            displayDetail[i, 0] = studentName[i];


        }

        Console.WriteLine("\nPlease  enter their grade:");

        for (int i = 0; i < 5; i++)
        {

            //validating grade as integer
            int grade;
            while (!int.TryParse(Console.ReadLine(),out grade))
            {
                Console.WriteLine("Enter valid positive grade number");
            }
            studentGrade[i] =grade.ToString();

            displayDetail[i, 1] = studentGrade[i];
            total += int.Parse(studentGrade[i]);

        }
        averageGrade = (float)total / 5;

        //Before Sorting
        Console.WriteLine("\n Grades before sorting");
        for (int i = 0; i < 5; i++)
        {

            Console.WriteLine($"Name:{displayDetail[i, 0]}\t Grade: {displayDetail[i, 1]}");


        }

        //Sorting the grade
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                int  firstGrade = int.Parse(displayDetail[j, 1]);
                int secondGrade = int.Parse(displayDetail[j + 1, 1]);

                if (firstGrade > secondGrade)
                {
                    string tempName = displayDetail[j, 0];
                    string tempGrade = displayDetail[j, 1];

                    displayDetail[j, 0] = displayDetail[j + 1, 0];
                    displayDetail[j + 1, 0] = tempName;


                    displayDetail[j, 1] = displayDetail[j + 1, 1];
                    displayDetail[j + 1, 1] = tempGrade;
                }
                

            }
        }
        Console.WriteLine();


        //After Sorting
        Console.WriteLine("List of grades after Sorting");
        for (int i = 0; i < 5; i++)
        {

            Console.WriteLine($"Name:{displayDetail[i, 0]}\t Grade: {displayDetail[i, 1]}");

            
        }

        Console.WriteLine($"\nAverage grade is : {averageGrade}");
        Console.WriteLine($"Highest grade is : {displayDetail[studentGrade.Length-1,1]}");
        Console.WriteLine($"Lowest grade is : {displayDetail[0,1]}");

    }
}
               


















//if (int.Parse(studentGrade[j + 1]) > int.Parse(studentGrade[j]))
                //{
                //    string temp = studentGrade[j];
                //    studentGrade[j] = studentGrade[j + 1];
                //    studentGrade[j + 1] = temp;
                // }