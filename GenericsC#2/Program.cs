using GenericsC_2;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
//Hash table is a non generic collection store data as key value pairs its key is unique and can not be null and its value is can be null its time complexity is O(1).
//Hashtable PhoneBook = new Hashtable(new StringEqualityComparer());
//PhoneBook.Add("Mona", 111);
//PhoneBook.Add("Ali", 222);
//PhoneBook.Add("Eslam", 333);
//PhoneBook.Add("Tamer", 444);
//PhoneBook.Add("Emad", 555);
//foreach(DictionaryEntry item in PhoneBook)
//{
//    Console.WriteLine(item);
//}
//Console.WriteLine("-------------");
//foreach(var item in PhoneBook.Keys)
//{
//    Console.WriteLine(item);
//}
//Console.WriteLine("-------------");
//foreach(var item in PhoneBook.Values)
//{
//    Console.WriteLine(item);
//}
//Console.WriteLine("------------");
//for(int i = 0; i < PhoneBook.Count; i++)
//{
//    Console.WriteLine(PhoneBook[i]);
//}
//PhoneBook["tamer"] = 2000;
//foreach(DictionaryEntry item in PhoneBook)
//{
//    Console.WriteLine(item);
//}
//Console.WriteLine(PhoneBook["Emad"]); // case sensitive even if it is capital or small emad Emad
//Console.WriteLine("----------------------");
////PhoneBook.Add("Ali", 3000); //can not duplicate because it is unique and we can not duplicate it in times. //unsafe
//if (!PhoneBook.ContainsKey("Ali")) //safw code
//{
//    PhoneBook.Add("Ali", 3000);

//}
//else
//{
//    Console.WriteLine("Key is already found");
//}
// Dictionary is a generic collection it store data as key value pairs its key is unique and can not be duplicated.
Dictionary<string, int> PhoneBook1 = new Dictionary<string, int>(new IEquality());
PhoneBook1.Add("Ahmed", 111);
PhoneBook1.Add("Omar", 222);
PhoneBook1.Add("Othman", 333);
PhoneBook1.Add("Bakr", 444);
foreach(KeyValuePair<string,int> item in PhoneBook1)
{
    Console.WriteLine(item);
}
Console.WriteLine("-----------------------------");
foreach(var item in PhoneBook1.Keys)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------------");
foreach (var item in PhoneBook1.Values)
{
    Console.WriteLine(item);
}
Console.WriteLine("-------------------------------");
PhoneBook1.Add("Mona", 999);
foreach(var item in PhoneBook1)
{
    Console.WriteLine(item);
}
//PhoneBook1.Add("Bakr", 000000); // can not duplicate because it is repeated
bool Result = PhoneBook1.TryGetValue("Bakr", out int Number);
Console.WriteLine(Result);
Console.WriteLine(Number);
//Console.WriteLine(PhoneBook1["bakr"]);
//PhoneBook1.Add("Bakr", 7777);
if (!PhoneBook1.ContainsKey("Bakr"))
{
    PhoneBook1.Add("Bakr", 8888);

}
else
{
    Console.WriteLine("Key is already found");
}
//
Employee employee01 = new Employee(10, "Ali", 20000);
Employee employee02 = new Employee(20, "Asmaa", 300000);
Console.WriteLine(employee01.Equals(employee02));
Dictionary<string, int> employees = new Dictionary<string, int>();
employees.Add("employee01", 1);
employees.Add("employee02", 2);
foreach(var item in employees)
{
    Console.WriteLine(item);
}
Console.WriteLine("------------------------");
// Sorted Dictionary is same as Dictionary but it is sorted.
SortedDictionary<string, int> PhoneBook2 = new SortedDictionary<string, int>();
PhoneBook2.Add("Sama", 111);
PhoneBook2.Add("Ayman", 222);
PhoneBook2.Add("Rawan", 333);
PhoneBook2.Add("Yassin", 444);
foreach(var item in PhoneBook2)
{
    Console.WriteLine(item);
}
//Console.WriteLine(PhoneBook2["rawan"]);
Employee employee3 = new Employee(10, "Othman", 40000);
Employee employee5 = new Employee(20, "Eslam", 50000);
foreach(var item in employees)
{
    Console.WriteLine(item);
}
// Sorted List
SortedList<string, int> PhoneBook4 = new SortedList<string, int>();
PhoneBook4.Add("Sara", 111);
PhoneBook4.Add("Omar", 333);
PhoneBook4.Add("Rawan", 222);
PhoneBook4.Add("Yassen", 555);
foreach(var item in PhoneBook4)
{
    Console.WriteLine(item);
}
int Number1 = PhoneBook4.GetValueAtIndex(0);
Console.WriteLine(Number1);
//for(int i = 0; i < PhoneBook4.Count; i++)
//{
//    Console.WriteLine(PhoneBook4[i]);
//}
string Name = PhoneBook4.GetKeyAtIndex(1);
Console.WriteLine(Name);
// Hash Set is a generic collection which is unordered no duplicate memory efficient fast lookup
HashSet<string> Names = new HashSet<string>();
Names.Add("Ahmed");
Names.Add("Omar");
Names.Add("Yassen");
Names.Add("Khaled");
foreach(var item in Names)
{
    Console.WriteLine(item);
}
Console.WriteLine("--------------------");
HashSet<Employee> employees1 = new HashSet<Employee>();
{
    new Employee(10, "Omar", 5_000);
    new Employee(20, "Mona", 1_000);
    new Employee(10, "Omar", 5_000);
    new Employee(30, "Amr", 9_000);
    new Employee(10, "Omar", 5_000);
    new Employee(20, "Mona", 5_000);
}
foreach(Employee employee in employees1)
{
    Console.WriteLine(employees);
}
Console.WriteLine("----------------------");
Car car = new Car(10, "BMW", 200);
Car car1 = new Car(20, "Nissan", 300);
//
SortedSet<int> Numbers = new SortedSet<int>(new IntComparer()) {
    4,5,6,4,2,1,3
};
//Console.WriteLine(Numbers.Max());
//Console.WriteLine(Numbers.Min());
//Console.WriteLine("---------------------");
//foreach(int i in Numbers)
//{
//    Console.WriteLine(i);
//}
SortedSet<int> Range = Numbers.GetViewBetween(2, 6);
foreach(var item in Range)
{
    Console.WriteLine(item);
}

