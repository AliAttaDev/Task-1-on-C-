using System;

class Program
{
    static void Main()
    {
        // 1️⃣ إدخال عدد الطلاب
        Console.Write("Enter number of students: ");
        int numStudents = int.Parse(Console.ReadLine());

        string[] studentNames = new string[numStudents]; 
        int[] studentGrades = new int[numStudents];     

        
        for (int i = 0; i < numStudents; i++)
        {
            Console.Write($"Enter name of student {i + 1}: ");
            studentNames[i] = Console.ReadLine();

            Console.Write($"Enter grade for {studentNames[i]}: ");
            studentGrades[i] = int.Parse(Console.ReadLine());
        }

        int choice; 

        do
        {
            
            Console.WriteLine("\n--- Menu ---");
            Console.WriteLine("1. Show all students");
            Console.WriteLine("2. Show average grade");
            Console.WriteLine("3. Show highest grade");
            Console.WriteLine("4. Show failed students");
            Console.WriteLine("5. Exit");
            Console.Write("Enter your choice: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    // 4️⃣ عرض جميع الطلاب وتصنيف درجاتهم
                    Console.WriteLine("\n--- All Students ---");
                    for (int i = 0; i < numStudents; i++)
                    {
                        string gradeClass;

                        if (studentGrades[i] >= 90)
                            gradeClass = "Excellent";
                        else if (studentGrades[i] >= 75)
                            gradeClass = "Very Good";
                        else if (studentGrades[i] >= 60)
                            gradeClass = "Good";
                        else if (studentGrades[i] >= 50)
                            gradeClass = "Pass";
                        else
                            gradeClass = "Fail";

                        Console.WriteLine($"{studentNames[i]} - Grade: {studentGrades[i]} - {gradeClass}");
                    }
                    break;

                case 2:
                    
                    int sum = 0;
                    int iSum = 0;
                    while (iSum < numStudents)
                    {
                        sum += studentGrades[iSum];
                        iSum++;
                    }
                    double average = (double)sum / numStudents;
                    Console.WriteLine($"\nAverage Grade: {average:F2}");
                    break;

                case 3:
                    
                    int maxGrade = studentGrades[0];
                    int iMax = 1;
                    while (iMax < numStudents)
                    {
                        if (studentGrades[iMax] > maxGrade)
                            maxGrade = studentGrades[iMax];
                        iMax++;
                    }
                    Console.WriteLine($"\nHighest Grade: {maxGrade}");
                    break;

                case 4:
                    
                    Console.WriteLine("\n--- Failed Students ---");
                    bool hasFail = false;
                    for (int i = 0; i < numStudents; i++)
                    {
                        if (studentGrades[i] < 50)
                        {
                            Console.WriteLine($"{studentNames[i]} - Grade: {studentGrades[i]}");
                            hasFail = true;
                        }
                    }
                    if (!hasFail)
                        Console.WriteLine("No failed students.");
                    break;

                case 5:
                    Console.WriteLine("Exiting program...");
                    break;

                default:
                    Console.WriteLine("Invalid choice, try again!");
                    break;
            }

        } while (choice != 5);
    }
}
