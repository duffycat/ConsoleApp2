// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

Console.WriteLine("input first number");
double in1 = double.Parse(Console.ReadLine());
Console.WriteLine("input second number");
double in2 = double.Parse(Console.ReadLine());
double out1 = in1 * in2;
Console.WriteLine("the two numbers multiplied together is " + out1);





//string filePath = @"C:\Users\p460200\Downloads\calc.txt";
string docpath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
string filePath = Path.Combine(docpath, "calc.txt");
string content = "the two input numbers are" + Environment.NewLine + in1 + (" : ") + in2 + Environment.NewLine + "and the results are" + Environment.NewLine + out1;

try
{
    // Write the content to the file
    File.WriteAllText(filePath, content);
    Console.WriteLine("Text successfully written to the file.");
}
catch (IOException ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}
