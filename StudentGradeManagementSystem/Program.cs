using System;


namespace StudentGradeManagement
{
    class Program
    {
        /// <summary>
        ///This is a main method.
        ///All the fields,arrays are declared and initialized.
        ///It invoke all the required methods for input and display
        /// </summary>
        static void Main()
        {
            WelcomeMessage();
            try
            {
                // Subjects array
                string[] subjects = { "Maths", "Science", "Computer", "Social" };

                //Column Width is initialized for proper alignment and UI.
                const int nameWidth = 15;
                const int subjectWidth = 12;
                const int averageWidth = 8;

                // get number of students
                GetStudentCount(out int studentCount);

                // 2D array to store StudentName , Subjects , Average
                string[,] studentData = new string[studentCount, subjects.Length + 2];

                // Input student data
                InputStudentData(studentData, studentCount, subjects);

                // Display report
                DisplayReport(studentData, studentCount, subjects, nameWidth, subjectWidth, averageWidth);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error is  {ex.Message}");
            }
        }

        /// <summary>
        /// This method asks the total no of students with properly validated studentCount input 
        /// </summary>
        /// <param name="studentCount"></param>
        /// 
        static void GetStudentCount(out int studentCount)
        {

            Console.Write("Enter total number of students: ");

            while (!int.TryParse(Console.ReadLine(), out studentCount) || studentCount <= 0)
            {
                Console.WriteLine("Invalid input! Please enter a positive number:");

            }

        }
        
        /// <summary>
        /// This method asks for the student name and marks.
        /// then it fills those data into a studentData 2D array along with converted grade
        /// </summary>
        /// <param name="studentData"></param>
        /// <param name="studentCount"></param>
        /// <param name="subjectsList"></param>
        static void InputStudentData(string[,] studentData, int studentCount, string[] subjectsList)
        {
            for (int i = 0; i < studentCount; i++)
            {
                Console.Write($"\nEnter name for Student {i + 1}: ");

                //Here the name of the student is filled in the first column of studentData array and iterated over the studentCount.

                studentData[i, 0] = Console.ReadLine() ?? string.Empty;

                int totalMarks = TotalMarks(subjectsList, out string[] marksWithGrades);

                // Here marks and grade is filled in studentData array after j+1 since at j=0 i.e first column,student name is filled. 
                for (int j = 0; j < subjectsList.Length; j++)
                    studentData[i, j + 1] = marksWithGrades[j];

                // Store rounded average float value at the last column which is subjectList length+1.
                string grade;
                studentData[i, subjectsList.Length + 1] = $"{CalculateAverage(totalMarks, subjectsList.Length,out grade).ToString("F3")} ({grade})";
            }
        }

        /// <summary>
        /// returns marks with converted grade and calculate total
        /// </summary>
        /// <param name="subjectsList"></param>
        /// <param name="marksWithGrades"></param>
        /// <returns></returns>
        static int TotalMarks(string[] subjectsList, out string[] marksWithGrades)
        {
            //marks with grade array initialization 
            //the size of this array is same as the size of subjectList
            marksWithGrades = new string[subjectsList.Length];
            int total = 0;

            //marks is iterated over the subject length and filled inside marksWithGrade array along with converted grade.
            for (int j = 0; j < subjectsList.Length; j++)
            {
                int marks = GetValidMarks(subjectsList[j]);
                
                //here it calculates the sum of marks to further to get average grade
                total += marks;

                string grade = ConvertGrade(marks);
                marksWithGrades[j] = $"{marks} ({grade})";
            }

            return total;
        }

        /// <summary>
        /// Calculate average marks rounded to 3 decimal places
        /// </summary>
        /// <param name="total"></param>
        /// <param name="subjectCount"></param>
        /// <returns></returns>
        static float CalculateAverage(int total, int subjectCount,out string grade)
        {
            float avg = (float)Math.Round((float)total / subjectCount,3);

             grade = ConvertGrade(avg);
            return avg; //as math.round takes (double,rounding point) so convert to float.
        }

        /// <summary>
        /// Get valid marks for a subject
        /// </summary>
        /// <param name="subject"></param>
        /// <returns></returns>
        static int GetValidMarks(string subject)
        {
           int marks;

            do
            {
                Console.Write($"Enter marks in {subject} in range(0-100): ");
            }
            while (!int.TryParse(Console.ReadLine(), out marks) || marks < 0 || marks > 100);
            return marks;
            
        }

        /// <summary>
        /// Convert marks into grade accordingly.
        /// </summary>
        /// <param name="marks"></param>
        /// <returns></returns>
        static string ConvertGrade(float marks)
        {
            if (marks >= 90) return "A+";
            else if (marks >= 80) return "A";
            else if (marks >= 70) return "B";
            else if (marks >= 60) return "C";
            else if (marks >= 50) return "D";
            else return "F";
        }

     /// <summary>
     /// This method display student records horizontally in proper format.
     /// </summary>
     /// <param name="studentData"></param>
     /// <param name="studentCount"></param>
     /// <param name="subjectsList"></param>
     /// <param name="nameW"></param>
     /// <param name="subjectW"></param>
     /// <param name="avgW"></param>
     /// 

        // Display report
        static void DisplayReport(string[,] studentData, int studentCount, string[] subjectsList, int nameW, int subjectW, int avgW)
        {
            float totalAverage = 0;

            Console.WriteLine("\n\t\t\t===== STUDENT REPORT =====");

            // Here the header is displayed in the format Name|Subject|Average with left alignment
            Console.Write("{0,-" + nameW + "}", "Name");
            foreach (var subject in subjectsList)
                Console.Write("{0,-" + subjectW + "}", subject);
            Console.WriteLine("{0,-" + avgW + "}", "Average"); //it becomes{0,-8} which means Average is printed left-aligned in 8-character space.

            // Student rows
            for (int i = 0; i < studentCount; i++)
            {
                //studentName is displayed over the rows
                Console.Write("{0,-" + nameW + "}", studentData[i, 0]);

                //individual subject grade and average marks is displayed over the corresponding rows and columns
                for (int j = 0; j < subjectsList.Length; j++)
                {


                    Console.Write("{0,-" + subjectW + "}", studentData[i, j + 1]);
                }
                Console.WriteLine("{0,-" + avgW + "}", studentData[i, subjectsList.Length + 1]);

               

                //This gives average grade with marks eg: 80.45 (A)
                string averageGrade = studentData[i, subjectsList.Length + 1];
                //We should split it
                string averageOnly = averageGrade.Split(' ')[0];
                totalAverage = totalAverage + float.Parse(averageOnly);

               
            }

            OverallAverage(studentCount,totalAverage);

        }
        /// <summary>
        /// This method gives the overall average scored by the students
        /// </summary>
        /// <param name="studentCount"></param>
        /// <param name="totalAverage"></param>
        static void OverallAverage(int studentCount,float totalAverage)
        {

            // Calculate overall average
            float overallAverage = (float)Math.Round(totalAverage / studentCount, 3);
            string overallGrade = ConvertGrade(overallAverage);

            Console.WriteLine("\n\t\t\t=====AVERAGE SCORE =====");
            Console.WriteLine($"\t\t Average Marks of all students = {overallAverage} ({overallGrade})");

        }

        static void WelcomeMessage()
        {
            Console.WriteLine("\n\t\t\t*********************************************");
            Console.WriteLine("\t\t\t Welcome to the Student Management Software");
            Console.WriteLine("\t\t\t*********************************************\n");
        }  
    
    }
}
