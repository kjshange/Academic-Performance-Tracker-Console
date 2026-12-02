using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academic_Performance_Tracker_Console
{
    class Program
    {
        /* TODO: 
         * create a genric list to store the values of the each task mark
         * iterate through the list to add the values of each task mark
         * display the value using a method
         */
        static List<double> markContribution = new List<double>();
        static double contributionMark;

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
            int moduleCredits;
            int tasksNumber;
            int markObtained;
            int markAchievable;
            int finalMarkWeight;
            double finalmark = 0;
            

            Console.Clear();
            Console.WriteLine("Enter the module information:");

            for(int i = 0; i < moduleCount; i++)
            {
                //module details
                Console.Write($"Module {i + 1} Code: ");
                moduleName = Console.ReadLine();
                moduleCredits = InputValidation($"{moduleName.ToUpper()} Credits: ");
                tasksNumber = InputValidation($"How many graded assessments are in {moduleName}: ");

                //loop through the number of tasks
                for (int j = 0; j < tasksNumber; j++)
                {
                    //banner
                    Console.WriteLine($"\nTask {j + 1}");
                    Console.WriteLine("".PadRight(50, '-'));
                    Console.WriteLine("If the task has not been written or mark is not available, enter zero (0) \n");

                    //enter details per task
                    markObtained = InputValidation("Enter the mark obtained: ");
                    markAchievable = InputValidation("Enter the marks achievable: ");
                    finalMarkWeight = InputValidation("Enter the weight of the task to the final semester mark in percentage (%): ");

                    //calculate the task's contribution mark
                    contributionMark = (markObtained / markAchievable) * (finalMarkWeight / 100);

                    //add contribution mark to the list
                    AddToList(contributionMark);
                }

                //calculate the final mark
                finalmark = FinalMark(RetriveList());

                //display the predicted final semester mark
                DisplayPredictedSemesterMark(finalmark, moduleName);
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
                if(!isValid)
                {
                    Console.WriteLine("\n\n\tInvalid input! Please try again...");

                }

            } while(!isValid);

            return input;
        }

        //calculate the current standing of the modules mark
        //static double ModuleContribution(int markObtained, int markAchievable, int moduleWeight)
        //{
        //    //calculate the contribution of the mark obtained from a test
            
        //    return ((markObtained / markAchievable) * (moduleWeight / 100));
        //}

        //display the final semester mark
        static void DisplayPredictedSemesterMark(double predictedMark, string moduleCode)
        {
            //banner
            Console.WriteLine("".PadRight(100, '-'));
            Console.WriteLine($"The predicted mark for {moduleCode.ToUpper()} is {predictedMark}");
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
            foreach(double mark in list)
            {
                finalPredictedMark += mark;
            }

            return finalPredictedMark;
        }

    } //class
} //namespace
