Console.WriteLine("Shopping Cart Calculator");
 
Console.Write("How many items are you purchasing? ");
int itemCount = Convert.ToInt32(Console.ReadLine());
 
double subtotal = 0;
 
for (int i = 1; i <= itemCount; i++)
{
    Console.Write("Enter the price of item " + i + ": ");
    double price = Convert.ToDouble(Console.ReadLine());
 
    subtotal += price;
}
 
double discount = 0;
 
if (subtotal >= 100)
{
    discount = subtotal * 0.10;
}
 
double total = subtotal - discount;
 
Console.WriteLine("\nShopping Cart Summary");
Console.WriteLine($"Subtotal: {subtotal:C}");
Console.WriteLine($"Discount: {discount:C}");
Console.WriteLine($"Total: {total:C}");