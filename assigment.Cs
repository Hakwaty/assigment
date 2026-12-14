
using System.Runtime.InteropServices.Java;

static void printWelcomesMessage()
{
    Console.WriteLine("Welcome to the library!");
}

static void printBookTitle(string title)
{
    Console.WriteLine("BooK title :"+title);
}
static void AddBonusPages(int pages)
{
    pages+=50;
}
static void ApplyDiscount(double []prices)
{
  prices[0]-=5;
}
static void AddBonusPages( ref int pages)
{
    pages+=50;
}

static void ReplaceArray( ref double []prices)
{
    
prices=new double []{10.0,12.5,15.0};
}

static void printBookInfo(string title, int pages=300)
{
    Console.WriteLine("title"+title);
    Console.WriteLine("pages"+pages);
}





static void Main(string[] args)
{
    double []prices ={25.5,40.0,33.7};
    Console.WriteLine(prices[1]);
    int [,]shelfcopies=new int [2,2];
    shelfcopies[0,0]=3;
    shelfcopies[0,1]=5;
    shelfcopies[1,0]=1;
    shelfcopies[1,1]=4;
    Console.WriteLine(shelfcopies[1,0]);
printWelcomesMessage();

printBookTitle("Clean Code");
int pages=400;
AddBonusPages(pages);
// the output will be  400 because the value of pages is passed by value to the method AddBonusPages, so the original value of pages in Main remains unchanged.
Console.WriteLine(pages);
double []prices2={25.5,40.0};
ApplyDiscount(prices2);
//  the out put will be 20.5 because the array prices2 is passed by reference to the method ApplyDiscount
Console.WriteLine(prices2[0]);
int pages2=400;
AddBonusPages(ref pages2);
Console.WriteLine(pages2);
// the output will be 450 because the value of pages2 is passed by reference to the method AddBonusPages
ReplaceArray(ref prices2);
Console.WriteLine(prices2.Length);

printBookInfo("Java");
printBookInfo("C#", 500);


printBookInfo( pages: 600,title: "Python");
}




