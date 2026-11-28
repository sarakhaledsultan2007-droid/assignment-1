using System.Runtime.InteropServices;
using System.Text;

int pages = 464;
if (pages > 300)
{
    Console.WriteLine("long book");
}
else
{
    Console.WriteLine("short book");
}

bool isAvailable = true;
if(pages>300 && isAvailable==true)
{
    Console.WriteLine("you can borrow this book"); ;
}
string title = "Refactoring";
string[] books =
{
    "Clern code","The pragmatic programmer","Refactoring"
};
for(int i=0; i<books.Length;i++)
{
    Console.WriteLine((i +1) +"." + books[i]);
}
switch(title)
{
    case "clean code":
        Console.WriteLine("great choice!");
        break;
    case "Refactoring":
        Console.WriteLine("Nice pick!");
        break;
    default:
        Console.WriteLine("Never heard of it");
        break;
}
string sizelable = pages > 300 ? "long Book" : "short Book";
Console.WriteLine(sizelable);

int j = 0;
while(j< books.Length)
{
    Console.WriteLine(books [j]);
    j++;
}
int k = 1;
do
{
    Console.WriteLine("Checking book...");
    k++;
}
while (k <= 3);
foreach (string book in books)
{
    Console.WriteLine(book);
}
foreach (string book in books)
{
    Console.WriteLine(book);
    if(book =="Refactoring")
    {
        break;
    }
}
foreach (string book in books)
{
    if(book=="The pragmatic programmer")
    {
        continue;
    }
    Console.WriteLine(book);
}
 static void PrintFirstbook(string[] books)
{
    if (books.Length == 0)
    {
        return;
    }
    Console.WriteLine(books[0]);
}

