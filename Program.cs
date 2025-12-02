namespace ConsoleApp3
{
    internal class Program
    {
       
        
            

class GrossPayCalculator
        {
            static void Main()
            {
                while (true) // Loop to allow multiple employees
                {
                    Console.WriteLine("=== Gross Pay Calculator ===");

                    // Input hours worked with validation
                    double hoursWorked;
                    while (true)
                    {
                        Console.Write("Enter hours worked: ");
                        if (double.TryParse(Console.ReadLine(), out hoursWorked))

                        {
                            if (hoursWorked < 0)
                            {
                                Console.WriteLine("Error: Hours worked cannot be negative. Please enter again.");
                                continue;
                            }
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid input. Please enter a numeric value.");
                        }
                    }

                    // Input hourly rate with validation
                    double hourlyRate;
                    while (true)
                    {

                        Console.Write("Enter hourly rate: ");
                        if (double.TryParse(Console.ReadLine(), out hourlyRate))
                        {
                            if (hourlyRate < 0)
                            {
                                Console.WriteLine("Error: Hourly rate cannot be negative. Please enter again.");
                                continue;
                            }
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid input. Please enter a numeric value.");
                        }
                    }


                    double grossPay;

                    if (hoursWorked <= 40)
                    {
                        // Straight time pay
                        grossPay = hoursWorked * hourlyRate;
                    }
                    else
                    {
                        double overtimeHours = hoursWorked - 40;

                        if (overtimeHours > 12)
                        {
                            Console.WriteLine("Overtime hours exceed 12. Please see the manager.");
                            grossPay = (40 * hourlyRate) + (overtimeHours * hourlyRate * 1.5);

                        }
                        else
                        {
                            grossPay = (40 * hourlyRate) + (overtimeHours * hourlyRate * 1.5);
                        }
                    }

                    Console.WriteLine($"Gross pay: ${grossPay:F2}");

                    // Ask if the user wants to calculate another employee
                    Console.Write("Do you want to enter another employee? (Y/N): ");
                    string response  = Console.ReadLine().ToUpper()??"";
                    if (response != "Y")
                    {
                        break;
                    }


                    Console.WriteLine(); // Blank line for readability
                }

                Console.WriteLine("Thank you for using the Gross Pay Calculator!");
            }
        }

    }
}

