namespace TASK_2;

public class Calculator(double A, double B, string sign)
{
    private readonly double A = A;
    private readonly double B = B;
    private readonly string sign = sign;

    public double Calculate()
    {
        if (sign == "-")
        {
            return A - B;
        }
        else if (sign == "+")
        {
            return A + B;
        }
        else if (sign == "*")
        {
            return A * B;
        } 
        else if (sign == "/")
        {
            if (B == 0)
            {
                throw new DivideByZeroException("cannot divide by zero");
            }
            else
            {
                return A / B;
            }
        }
        else
        {
            throw new InvalidOperationException("invalid arithmetic operator");
        }
    }

}
