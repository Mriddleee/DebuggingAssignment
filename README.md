C# Shopping Cart Calculator

Program Description

The Shopping Cart Calculator is a C# console application that calculates the total cost of items purchased. The program asks the user how many items they are purchasing, collects the price of each item, calculates the subtotal, and applies a 10% discount when the subtotal is $100 or more.

The program then displays the subtotal, discount, and final total in currency format.

How to Run the Program:

Open the project folder in Visual Studio Code.
Open the terminal.

Run the following command to start the program:

dotnet run
Enter the number of items you are purchasing.
Enter the price of each item when prompted.
View the subtotal, discount, and final total.

Bugs Found and Fixed

The item count was not converted from a string into an integer.
The item price was not converted from a string into a double.
The subtotal was being replaced instead of adding each item's price.
The discount was being added instead of subtracted from the subtotal.
The output was not formatted as currency.

Testing

The program was tested using four different test cases:
Test 1: Two items costing $10 and $20. Expected total: $30.
Test 2: Three items costing $25, $25, and $50. Expected total: $90 after the discount.
Test 3: Two items costing $40 and $30. Expected total: $70.
Test 4: Three items costing $50 each. Expected total: $135 after the discount.