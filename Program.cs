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
        static double totalFinalMark;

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

                    //calculate the module mark contribution to final mark
                    totalFinalMark += ModuleContribution(markObtained, markAchievable, finalMarkWeight);
                }

                //display the predicted final semester mark
                DisplayPredictedSemesterMark(totalFinalMark, moduleName);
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
        static double ModuleContribution(int markObtained, int markAchievable, int moduleWeight)
        {
            //calculate the contribution of the mark obtained from a test
            double moduleContribution = ((markObtained / markAchievable) * (moduleWeight / 100));

            return moduleContribution;
        }

        //display the final semester mark
        static void DisplayPredictedSemesterMark(double predictedMark, string moduleCode)
        {
            //banner
            Console.WriteLine("".PadRight(100, '-'));
            Console.WriteLine($"The predicted mark for {moduleCode.ToUpper()} is {predictedMark}");
        }

    } //class
} //namespace
