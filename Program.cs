using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academic_Performance_Tracker_Console
{
    class Program
    {
        static List<double> markContribution = new List<double>();
        static double contributionMark;
        static List<string> modules = new List<string>();
        static List<double> semesterMarks = new List<double>();
        

        static void Main(string[] args)
        {
            //prompt user to enter their information
            Console.Write("Enter your name: ");
            string userName = Console.ReadLine();

            Console.Write("Enter your surname: ");
            string userSurname = Console.ReadLine();

            int moduleCount = InputValidation("\nEnter number of modules to enter: ");

            //prompt user to enter the details for each of the modules
            string moduleName;
            double moduleCredits;
            double tasksNumber;
            double markObtained;
            double markAchievable;
            double finalMarkWeight;
            double finalmark = 0;

            Console.Clear();
            Console.WriteLine("Enter the module information:");

            for (int i = 0; i < moduleCount; i++)
            {
                //module details
                Console.Write($"Module {i + 1} Code: ");
                moduleName = Console.ReadLine();
                moduleCredits = InputValidation($"{moduleName.ToUpper()} Credits: ");
                tasksNumber = InputValidation($"How many graded assessments are in {moduleName}: ");

                //add the modules to the global list
                modules.Add(moduleName);

                //loop through the number of tasks
                for (int j = 0; j < tasksNumber; j++)
                {
                    //banner
                    Console.WriteLine($"\nTask {j + 1}");
                    Console.WriteLine("".PadRight(50, '-'));
                    Console.WriteLine("If the task has not been written or mark is not available, enter zero (0) \n");

                    //enter details per task
                    markObtained = (double)InputValidation("Enter the mark obtained: ");

                    //ensure there's no divison by zero
                    do
                    {
                        markAchievable = (double)InputValidation("Enter the marks achievable: ");

                        if (markAchievable == 0)
                        {
                            //display error message
                            Console.WriteLine("Cannot divide by zero. (Check syllabus/module guide for mark)");
                        }

                    } while (markAchievable == 0);

                    finalMarkWeight = (double)InputValidation("Enter the weight of the task to the final semester mark in percentage (%): ");

                    //calculate the task's contribution mark
                    contributionMark = (markObtained / markAchievable) * (finalMarkWeight);

                    //add contribution mark to the list
                    AddToList(contributionMark);
                }

                //calculate the final mark
                finalmark = FinalMark(RetriveList());

                //add the semester mark to the global list
                semesterMarks.Add(finalmark);

                //clear the list
                ClearList();
                Console.WriteLine("\n");
            }

            //display all the listed modules and their predicted marks
            Console.Clear();
            Console.WriteLine($"Hi, {userName} {userSurname}!");
            Console.WriteLine("".PadRight(50, '_'));

            for(int i = 0; i < modules.Count; i++)
            {
                Console.WriteLine($"Predicted mark for {modules[i].ToUpper()} is {semesterMarks[i]:F2}");
            }


            //wait and close
            Console.Write("\n\nPress any key to exit...");
            Console.ReadKey();
        }

        //valid user input
        static int InputValidation(string message)
        {
            //variables
            bool isValid;
            int input;

            do
            {
                Console.Write(message);
                isValid = int.TryParse(Console.ReadLine(), out input);

                //display an error message
                if (!isValid)
                {
                    Console.WriteLine("\n\tInvalid input! Please try again...\n");

                }

            } while (!isValid);

            return input;
        }

        //add the contribution marks to the contributionMark list
        static void AddToList(double mark)
        {
            markContribution.Add(mark);
        }

        //return the global list
        static List<double> RetriveList()
        {
            return markContribution;
        }

        //add the list contents together
        static double FinalMark(List<double> list)
        {
            //variables
            double finalPredictedMark = 0;

            //iterate through the loop
            foreach (double mark in list)
            {
                finalPredictedMark += mark;
            }

            return finalPredictedMark;
        }

        //clear the list
        static void ClearList()
        {
            markContribution.Clear();
        }

    } //class
} //namespace
