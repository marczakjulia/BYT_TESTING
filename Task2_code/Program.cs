using TASK_2;


Calculator calculator1 = new Calculator(6,2,"/");
Console.WriteLine(calculator1.Calculate());

try
{
    Calculator calculator2 = new Calculator(12,0,"/");
    Console.WriteLine(calculator2.Calculate());
} catch (DivideByZeroException e)
{
    Console.WriteLine($"{e.Message}");
}

Calculator calculator3 = new Calculator(5,3,"*");
Console.WriteLine(calculator3.Calculate());

Calculator calculator4 = new Calculator(8,2,"*");
Console.WriteLine(calculator4.Calculate());

Calculator calculator5 = new Calculator(4,12,"+");
Console.WriteLine(calculator5.Calculate());

Calculator calculator6 = new Calculator(77,11,"+");
Console.WriteLine(calculator6.Calculate());

Calculator calculator7 = new Calculator(22,8,"-");
Console.WriteLine(calculator7.Calculate());

Calculator calculator8 = new Calculator(11,1,"-");
Console.WriteLine(calculator8.Calculate());

try
{
    Calculator calculator9 = new Calculator(7,1,"f");
    Console.WriteLine(calculator9.Calculate());
}  catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.Message}");
}

