// A simple Calculator
Console.WriteLine("What operation would you like to carry out? \n Multiplication(*) \n Addition(+) \n Subtraction(-) \n Division(/) \n pow(^) \n exit");

Console.WriteLine("Input the value(s) you would like to calculate");
Console.WriteLine("Input first value below");
int firstValue = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Input second value below");
int secondValue = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Input operation");
string selectoperation = Console.ReadLine();


    switch (selectoperation)
    {//addition
        case "+":
            Console.WriteLine(firstValue + secondValue);
            break;
        //substraction
        case "-":
            Console.WriteLine(firstValue - secondValue);
        break;
        //division
    case "/":
            Console.WriteLine(firstValue % secondValue);
        break;
        //multiplication
    case "*":
            Console.WriteLine(firstValue * secondValue);
        break;
        //pow
    case "^":
            Console.WriteLine(Math.Pow(firstValue, secondValue));
        break;
        //unknow operation
    default: Console.WriteLine("Такого нету");
            break;

    }

