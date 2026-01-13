using System.Diagnostics.CodeAnalysis;

//Console.WriteLine("enter the number1");
//int num1 = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine("enter the number2");
//int num2 = Convert.ToInt32(Console.ReadLine());
//int sum = num1 + num2;
//int product = num2 * num1;
//int diff = num2 - num1;
//num2 = num1;
//Console.WriteLine(num2);
//Console.WriteLine("the sum is " + " " + sum);
//Console.WriteLine("the sum is " + " " + product);
//Console.WriteLine("the sum is " + " " + diff);
int[,] arr = new int[3,3]
{
    { 1,2,8},
    { 5,6,7},
    { 11,12,43}
};
for (int i=0; i < 3; i++)
{
    for(int j = 0; j < 3; j++)
    {
        Console.WriteLine(arr[i,j]+" ");
    }
    Console.WriteLine();
}
