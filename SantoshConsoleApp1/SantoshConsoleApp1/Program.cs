using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Timers;
using System.Web;
using System.CodeDom;

namespace SantoshConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Santosh");
            //int a = 30;
            //int b = 45;
            //int c = 90;
            //long d = 58745896L;
            //decimal e1 = 456231578M;

            ////int(Default) < long (L) < decimal(M)

            //float e = 56746.10F;
            //double f = 584695.190;

            ////float(F) < double (Default)


            //string g = "";
            //string h = "Santosh";
            //Char i = 'a';
            ////Char in singleqoute, string in doublequote (othervise it will give error)
            ////string can be null but char can't
            ////stting + can concat but char works diffrently +(it works on unicode)

            //bool j = true;

            ////for all to check its Limit
            //Console.WriteLine(int.MaxValue);
            //Console.WriteLine(int.MinValue);

            //Console.WriteLine(float.MaxValue);
            //Console.WriteLine(float.MinValue);

            //Console.WriteLine(double.MaxValue);
            //Console.WriteLine(double.MinValue);

            ////type conversion  Convert.anyMethod(Element)
            //int k = 0;
            //string l = "5869852";
            //int m = Convert.ToInt32(l);
            //Console.WriteLine(m);
            //float n = Convert.ToSingle(l);
            //Console.WriteLine(n);
            //string o = Convert.ToString(k);
            //Console.WriteLine(o + "SAM");

            ////var keyword (it helps compiler to automatically assign required datatype without use telling it)

            //var p = 789456123;
            //var q = 789562L;
            //var r = true;
            //var s = 458625.55;
            //var t = 7895.2568F;
            //Console.WriteLine(p + q);



            ////Operators +,-,*,/,%
            //var u = 10;
            //var v = 2;
            //Console.WriteLine(u + v);
            //Console.WriteLine(u - v);
            //Console.WriteLine(u * v);
            //Console.WriteLine(u / v);
            //Console.WriteLine(u % v);
            //Console.WriteLine();

            ////Auto inrement, Auto decrement
            //Console.WriteLine(u++);
            //Console.WriteLine(++u);

            //Console.WriteLine(u += 10);

            //Console.WriteLine(u--);
            //Console.WriteLine(--u);

            //Console.WriteLine(u -= 5);



            ////Const keyword
            //var ab = 456;
            //ab = 895; //Possible
            //Console.WriteLine(ab);
            //Console.WriteLine();

            //const int ac = 568;
            ////ac = 562; Gives Error (Not possible)




            ////Activity
            //Console.WriteLine("Activity 1(Find Remainder)");
            //var bc = 15;
            //var cd = 5;
            //var remainder = bc % cd;
            //Console.WriteLine(remainder);
            //bc = 11;
            //remainder = bc % cd;
            //Console.WriteLine(remainder);


            ////Console Input output     (  .ReadLine() by default takes "string" type so if u are read int/float/boolean typecast it  )
            //Console.WriteLine("Console input output");
            //Console.WriteLine();
            //Console.Write("Enter your name: ");
            //string name = Console.ReadLine();
            //Console.Write("Enter your age: ");
            //int age = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter your address: ");
            //string address = Console.ReadLine();
            //Console.Write("Enter your phone number: ");
            //decimal phno = Convert.ToDecimal(Console.ReadLine());
            //Console.WriteLine();

            //Console.WriteLine("Your name is " + name + "Your age is " + age + "Your address is " + address + "Your Phonenumber is " + phno);
            //Console.WriteLine();



            ////if statements
            //Console.WriteLine("Enter your name: ");
            //string name1 = Console.ReadLine();
            //Console.WriteLine("Enter your age: ");
            //int age1 = Convert.ToInt32((Console.ReadLine()));
            //if (age1 <= 0 || age1 >= 120)
            //{
            //    Console.WriteLine("Age is not Valid");
            //}
            //else
            //{
            //    Console.WriteLine("Valid age");
            //    if (age1 <= 18)
            //    {
            //        Console.WriteLine("You are not allowed in party");
            //        Console.WriteLine("You'r teenager!...");
            //    }
            //    else if(age1>18 && age1 <= 50)
            //    {
            //        Console.WriteLine("You'r most welocome to party as ur age is betwwen 18 and 50 \n Section3 ");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Elders have section 4");
            //    }

            //}




            ////Switch Statements
            //Console.WriteLine("Enter the day of a week: ");
            //int day = Convert.ToInt32(Console.ReadLine());

            //switch (day)
            //{
            //    case 1: Console.WriteLine("monday");
            //        break;
            //    case 2: Console.WriteLine("Tuesday");
            //        break;
            //    case 3: Console.WriteLine("Wednesday");
            //        break;
            //    case 4: Console.WriteLine("Thrusday");
            //        break;
            //    case 5: Console.WriteLine("Friday");
            //        break;
            //    case 6: Console.WriteLine("Saturday");
            //        break;
            //    case 7: Console.WriteLine("Sunday");
            //        break;
            //    default : Console.WriteLine("Enter valid number between 1 to 7");
            //        break;
            //}


            ////For looping
            //Console.WriteLine("Enter msg to print: ");
            //string msg = Console.ReadLine();
            //Console.WriteLine("Enter number of times u want to print: ");
            //int times = Convert.ToInt32(Console.ReadLine());

            //if (times <= 0)
            //{
            //    Console.WriteLine("Enter valid value ");
            //}
            //else
            //{
            //    for(int i=0; i<times; i++)
            //    {
            //        Console.WriteLine(msg);
            //    }
            //    Console.WriteLine();
            //    Console.WriteLine("Multiples of 12");
            //    for (int i = 0; i<= 120; i += 12)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}






            ////while looping
            //Console.WriteLine("Ennter the message: ");
            //string msg2 = Console.ReadLine();
            //Console.WriteLine("Enter how many times: ");
            //var times2 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine();
            //var i = times2;

            //if (times2 < 0)
            //{
            //    Console.WriteLine("Enter valid Times");
            //}

            //while (i > 0)
            //    {
            //       Console.WriteLine(msg2);
            //       i--;
            //    }


            ////Gussing a number (activity)
            //var number = 58;
            //var gnum = 0;

            //Console.WriteLine("Guess the number: ");
            //while (gnum != number)
            //{
            //    gnum = Convert.ToInt32(Console.ReadLine());

            //    if (gnum < number)
            //    {
            //        Console.WriteLine("num is Greater.");
            //        Console.WriteLine("Guess once more............");
            //    }
            //    else if (gnum > number)
            //    {
            //        Console.WriteLine("num is Smaller.");
            //        Console.WriteLine("Guess once more............");
            //    }
            //}
            //Console.WriteLine("You guessed it correct. hurray!......");




            ////For above condition do while is correct or make more sense
            ////do while loop (it run once and then check for condition )
            ////do
            ////{

            ////} while (condion);




            ////Conditional Operator (?)
            //var age3 = 30;
            //var result = age3 > 50 ? "Elder" : "Not Elder";
            //Console.WriteLine(result);



            ////Numeric Formatting
            ////When we divide any numbers we might get more digits after decimal (wwe should handle that)
            //var abc = 347D;
            //var bcd = 458D;
            //var result = bcd / abc;
            //Console.WriteLine(result);
            //// To make it look good (Show upto certain decimal digits)
            //Console.WriteLine(string.Format( "{0}  {1}  {2}" , result, bcd, abc)); //Zero tells Value , 1 to bcd , 2 to abc , it will go on as u add variables...
            ////For formatting wirte after the 0th value in flower braces (it gives roundoff values)
            //Console.WriteLine(string.Format("{0: 0}", result)); //only before decimal(no decimal)
            //Console.WriteLine(string.Format("{0: 0.0}", result)); //after decimal one degit
            //Console.WriteLine(string.Format("{0: 0.00}", result)); //after decimal two digits
            //Console.WriteLine(string.Format("{0: 0.#}", result)); //insted of 0.0 for any digit youcan give 0.#, 0.## (This basically trims off 0's, Not print if vlue is Zero)




            ////Use of model globalization imported above .  Culture info is class in globalization
            //var cur = 3.333333333;
            //Console.WriteLine(cur.ToString("C", CultureInfo.CurrentCulture));
            //Console.WriteLine(cur.ToString("C", CultureInfo.CreateSpecificCulture("en-GB")));
            //Console.WriteLine(cur.ToString("C", CultureInfo.CreateSpecificCulture("en-US")));




            ////tryParse  ----> problem is when we ask for integer value if user enters 10h it will take (because input is always taken in strings). But while typecasting /converting to int it will give error to handle it we use tryparse. instead of converting we will give to inbuilt function in int, which takes 2 parameters input and output if only number is taken as input it will provide number otherwise it will not give error it will return 0.

            ////int num = 0;
            //bool success= true;
            //////it will return boolean so u assign to num directly such as --->   num =int.TryParse(inputnum, out num);
            ////int.TryParse(inputnum, out num);
            ////Console.WriteLine(num);
            //while (success)
            //{
            //    Console.WriteLine("Provide the integer nummber");
            //    var inputnum = Console.ReadLine();
            //    if (int.TryParse(inputnum,out int num))
            //    {
            //        Console.WriteLine("Parsing is successfully completed.. your value: {0}", num);
            //        success = false;
            //    }
            //    else
            //    {
            //        Console.WriteLine("Invalid parsing.....");
            //    }

            //}


            ////ACTIVITY --> Printing tables
            //bool success = true;
            //do
            //{
            //    Console.WriteLine("Enter the tables u want to print: ");
            //    var input = Console.ReadLine();
            //    if (int.TryParse(input, out int num))
            //    {
            //        Console.WriteLine("You have entered the value {0}", num);
            //        for (int i = 1; i <= 10; i++)
            //            Console.WriteLine("{0} * {1} = {2}", input, i, i*num);    
            //         success = false;
            //    }
            //    else
            //    {
            //        Console.WriteLine("Enter Valid Input.....");
            //    }
            //} while (success);





            ////ACTIVITY ---->  FizzBuzz Game
            //Console.WriteLine("Enter the last number to play game: ");
            //var inputnum = Console.ReadLine();
            //Console.WriteLine();
            //Console.WriteLine("Checck the number from 0: ");
            //if (int.TryParse(inputnum,out int num ))
            //{
            //    for (int i = 0; i <= num; i++) {
            //        if (i % 3 == 0 && i % 5 == 0)
            //            Console.WriteLine("Fizz Buzz");
            //        else if (i % 5 == 0)
            //            Console.WriteLine("Buzz");
            //        else if (i % 3 == 0)
            //            Console.WriteLine("Fizz");
            //        else
            //            Console.WriteLine(i);
            //    }
            //}







            ////Verbatium string literal (@)
            //var path = "C:\\Users\\Admin\\Downloads\\TelegramDesktop";
            //Console.WriteLine(path);
            ////no need to use backslash for every thing it will work as it is but 1 exception with double quote(if u write twice it will consider once). But we also cat use \n,\t with @
            //var path2 = @"C:\Users\Admin\Downloads\Telegram Desktop";
            //Console.WriteLine(path2);
            //var path3 = @"HI HE SAID TO U THAT ""You are beautiful"" ";
            //Console.WriteLine(path3);







            ////String Formating using {0} and String interpolation wsing $ starting with {variable name}
            //var name = "Santosh";
            //var phno = 4567892154;
            //var proff = "Student";
            //var location = "Near acharya institute of technology";
            ////This take more time and hard to read
            //Console.WriteLine("name is: "+ name + " phno is "+ phno + " proff " + proff);

            ////better use string formating
            //Console.WriteLine("Name is {0}, phno is {1}, proffesion is {2}, location is {3}", name, phno, proff, location);

            ////best use string interpolation . Colors of variable will change once u insert $ infront of string
            //Console.WriteLine($"Name is {name}, phno is {phno}, proffesion is {proff}, location is {location}");








            ////String Concatination
            //var n1 = "Santosh";
            //var p1 = 4561237895;
            //var pr1 = "Student";
            //Console.WriteLine("name is: " + n1 + " phno is " + p1 + " proff " + pr1);

            //var res = string.Concat("My name is ", n1, " and my phno is ", p1, " and my profession is ", pr1);
            //Console.WriteLine(res);
            ////or print directly
            //Console.WriteLine(string.Concat("My name is ", n1, " and my phno is ", p1, " and my profession is ", pr1));






            ////String Empty
            //Console.WriteLine("Enter your name: ");
            //var name = Console.ReadLine();
            //if (name == string.Empty) //Similar to ""
            //{
            //    Console.WriteLine("Enter valid name");
            //}
            //else
            //    Console.WriteLine($"Your name is {name}");

            //    Console.ReadKey();






            ////String equality checking 2 types  1. ==   2. string1.equals(string2)   ---> returns boolean function
            //var name1 = string.Empty;
            //var name2 = "Santosh";
            //if (name1.Equals(name2))
            //{
            //    Console.WriteLine("You name is same!....");
            //}
            //else
            //{
            //    Console.WriteLine("Not same");
            //}

            //Console.WriteLine(name1.Equals("") ? "Name is not valid" : "Name is a Valid");










            ////String iteration(Looping)
            //string name = "Santosh Meti";
            //Console.WriteLine(name);
            //for (int i = 0; i < name.Length; i++)
            //{
            //    Console.WriteLine(name[i]);
            //}
            //Console.WriteLine();
            //Console.Write(name[0]);
            //Console.Write(name[1]);
            //Console.Write(name[2]);
            //Console.WriteLine(name[3]);
            //Console.Write(name.Contains("Santosh"));









            //String is null or empty function
            //string.IsNullOrEmpty(STINGVARIABLE)


            //ACTIVITY  PASSWORD GENERATE

            //Console.WriteLine("Enter Password: ");
            //var pass1 = Console.ReadLine();
            //Console.WriteLine("Enter Password Again: ");
            //var pass2 = Console.ReadLine();

            //if (!string.IsNullOrEmpty(pass1) && !string.IsNullOrEmpty(pass2))
            //{
            //    if (pass1.Equals(pass2))
            //    {
            //        Console.WriteLine("Password is created sucessfully!.....");

            //    }
            //    else
            //    {
            //        Console.WriteLine("Password Missmatch...");
            //    }

            //}
            //else
            //{
            //    Console.WriteLine("Password can't be null or \"\" ");
            //}




            ////Arrays
            //int[] numbers = new int[]
            //{
            //    12,24,3,4,5,67,5
            //};

            //foreach (var num in numbers)
            //{

            //    Console.WriteLine($"Numbers are: {num}");
            //}

            //int numcount = 0;
            //Console.WriteLine("Enter the nor of elements you want to operate on: ");
            //numcount = Convert.ToInt32(Console.ReadLine());

            //int[] numbers = new int[numcount];

            //for (int i = 0; i < numcount; i++)
            //{
            //    Console.WriteLine($"Enter the Elements {i+1}: ");
            //    numbers[i] = Convert.ToInt32(Console.ReadLine());

            //}

            //foreach(int i in numbers)
            //{
            //    Console.Write($"{i},");
            //}

            //Console.WriteLine();
            //Array.Reverse(numbers);
            //foreach(int i in numbers)
            //{
            //    Console.Write($"{i},");
            //}

            //Console.WriteLine();
            //Array.Sort(numbers);
            //foreach (int i in numbers)
            //{
            //    Console.Write($"{i},");
            //}












            ////Lists ---> Dynamic (Add and delete the elements),no fixed size
            //List<int> numbers2 = new List<int>()
            //{
            //    1,2,3,4,5,6,7,8
            //};

            //numbers2.Add(1);
            //foreach (var num in numbers2)
            //{
            //    Console.Write(num);
            //}
            //Console.WriteLine();
            //numbers2.Remove(1);
            //foreach (var num in numbers2)
            //{
            //    Console.Write(num); 
            //}
            //Console.WriteLine();
            //Console.WriteLine(numbers2[0]);


            //Console.WriteLine(numbers2.Count());
            //Console.WriteLine();

            //Console.WriteLine();
            //numbers2.ForEach(x => Console.WriteLine(x));
            //Console.WriteLine();

            //var average = numbers2.Average();
            //var max = numbers2.Max();
            //var min = numbers2.Min();
            //Console.WriteLine($"Average is: {average}");
            //Console.WriteLine($"max is: {max}");
            //Console.WriteLine($"min is: {min}");



            //List<int> numbers3 = new List<int>()
            //{
            //    84,56,75,95,32,65,78
            //};


            ////numbers2.Concat(numbers3);               
            //Console.WriteLine();
            //foreach (var num in numbers3)
            //{
            //    Console.Write($"{num},");
            //}
            //Console.WriteLine();
            //foreach (var num in numbers2)
            //{
            //    Console.Write($"{num},");
            //}






            ////Dictonaries
            //Dictionary<int, string> students = new Dictionary<int, string>()
            //{
            //    {1,"Santosh" },
            //    {2,"Sampath" },
            //    {3,"Sanket" },
            //    {4,"Ritesh" },
            //    {5,"Praveen" },
            //    {6,"Chandru" },
            //};


            //students.Add(7, "Chinya");

            //foreach (KeyValuePair<int, string> student in students)
            //{
            //    Console.WriteLine($"{student.Key} - {student.Value}");
            //}


            //Console.WriteLine(students.ContainsKey(100));

            //students.Remove(1);
            //foreach(KeyValuePair<int, string> st in students)
            //{
            //    Console.WriteLine($"{st.Key} - {st.Value}");
            //}
            //students.Add(1, "Santosh");

            //foreach (KeyValuePair<int, string> st in students)
            //{
            //    Console.WriteLine($"{st.Key} - {st.Value}");
            //}

            //Console.WriteLine(students.TryGetValue(100, out string present));   









            ////Activity 1 - Seperation of odd and even numbers 
            //List<int> even = new List<int>();
            //List<int> odd = new List<int>();

            //for (int i = 0; i<100; i++)
            //{
            //    if (i% 2 == 0)
            //    {
            //        even.Add(i);
            //    }
            //    else
            //    {
            //        odd.Add(i);
            //    }
            //}
            //Console.WriteLine("Even numbers are: ");
            //foreach(var e in even)
            //{
            //    Console.Write($"{e} ");
            //}
            //Console.WriteLine();
            //Console.WriteLine("Odd numbers are: ");
            //foreach(var o in odd)
            //{
            //    Console.Write($"{o} ");
            //}




            ////Activity 2 - Array and multiples
            //int number = 7;
            //int multi = 10;
            //int count = 0;
            //List<int> result = new List<int>();
            //for (int i = 1; i <= multi; i++)
            //{
            //    //result[count] = number * i;  Gives error because u try to access the index which was not yet present so in list it won't work to assign. it works only for acesing or viewing or if index already present
            //    result.Add(number * i);
            //}

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item} ");
            //}



            ////Exception handling using try catch block 
            ////Their are many type of exceptions like Exception---> which will handle all type of exceptions, FormatException ----> it ensure thier is correct format input is provided, overflowException----> Ensure the range of datatype and many more
            //int num = default;
            //try
            //{
            //    Console.WriteLine("Entere the number: ");
            //    //int num = Convert.ToInt32(Console.ReadLine());  // if u assign num here it canoot be accessed outside the try block so assign it outside the block only
            //    num = Convert.ToInt32(Console.ReadLine());  //if here exception occurs then down line is not executed it is directly sent to catch block

            //    Console.WriteLine(num);
            //}
            //catch (FormatException)
            //{
            //    Console.WriteLine("Enter int format only");
            //}

            //catch (OverflowException)
            //{
            //    Console.WriteLine("Enter number less than 2 bn..");
            //}

            //catch (Exception)
            //{
            //    Console.WriteLine("Something went wrong!....");
            //}
            //finally
            //{
            //    Console.WriteLine("End of program");
            //}
            //Console.WriteLine($"I am Santosh (:");




            ////Printing Error messages
            //try
            //{
            //    Console.WriteLine("Entere the number: ");
            //    int num = Convert.ToInt32(Console.ReadLine());  
            //    Console.WriteLine(num);
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine($"{e.Message}"); //Gives n=best described message from excepttion type with its object
            //}



            //OOPs
            //Structures  ---> Diffrenet datatypes in one datatype
            //Person p = new Person();
            //p.Name = "Santosh";
            //p.Address = "Near Acharya Institute of technology";
            //p.City = "Banglore";
            //p.phno = 1234567894;

            //Console.WriteLine($"Name is: {p.Name}, Address is: {p.Address}, City is: {p.City}, phno is: {p.phno}");
            


            //Console.ReadLine();
        }
    //    static AddPerson(string name, string address, string city, int phno,string )
    //    {
    //        Person p = new Person();
    //        p.Name = name;
    //        p.Address = address;
    //        p.City = city;
    //        p.phno= phno;
    //        Console.WriteLine("Your Details are saved");
    //    }
    //    struct Person
    //    {
    //        public string Name;
    //        public string Address;
    //        public string City;
    //        public int phno;
    //    }
    //}
}
