int pages = 464;
bool isAvailable = true;
string title = "Refactoring";
string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
//q1
if (pages > 300)
{
    Console.WriteLine("Long Book");
}
else
{
    Console.WriteLine("Short Book");
}
//q2
if (pages > 300 && isAvailable)
{
    Console.WriteLine("You can borrow this book");
}
// q3
switch (title)
{
    case "Clean Code":
        Console.WriteLine("Great choice!");
        break;
    case "Refactoring":
        Console.WriteLine("Nice pick!");
        break;
    default:
        Console.WriteLine("Never heard of it");
        break;
}
//q4
string sizeLabel=pages>300?"Long Book":"Short Book";
Console.WriteLine(sizeLabel);
//q5
for (int i = 0; i < books.Length; i++)
{
    Console.WriteLine($"{i + 1}. {books[i]}");
}
//q6
int j = 0;
while (j < books.Length)
{
    Console.WriteLine(books[j]);
    j++;
}
//q7
int count = 0;
do
{
    Console.WriteLine("Checking book...");
    count++;
} while (count < 3);
//q8
foreach (string book in books)
{
    Console.WriteLine(book);
}
//q9
foreach (string book in books)
{
    if (book == "Refactoring")
    {
        break;
    }
    Console.WriteLine(book);
}
//q10
foreach (string book in books)
{
    if (book == "The Pragmatic Programmer")
    {
        continue;
    }
    Console.WriteLine(book);
}
//q11
PrintFirstBook(books);

static void PrintFirstBook(string[] books)
{
    if (books.Length == 0)
    {
        return;
    }
    Console.WriteLine(books[0]);
}