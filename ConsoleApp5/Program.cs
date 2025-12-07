Console.Write("Please enter first number: ");
int a = int.Parse(Console.ReadLine());

Console.Write("Please enter second number: ");
int b = int.Parse(Console.ReadLine());

Console.Write("please enter operation (+, -, *, /): ");
string operation = Console.ReadLine();

string result = operation switch
{
    "+" => $"Result: {a + b}",
    "-" => $"Result: {a - b}",
    "*" => $"Result: {a * b}",
    "/" => b != 0 ? $"Result: {a / b}" : "Sorry, but you cant divide by zero!",
    _ => "Just one question: What are you doing?!"
};

Console.WriteLine(result);
