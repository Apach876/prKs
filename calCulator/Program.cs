Calc calculus = new Calc();

class Calc
{
    public int M;
    public int num1
    {
        get { return num1; }
        set
        { num1 = value; }
    }
    public int num2
    {
        get { return num2; }
        set
        { num2 = value; }
    }
    private String operand
    {
        get { return operand; }
        set {
            if (value is String)
            {
                operand = value;
            }
            else {
                Console.WriteLine("ОШИБКА! Отсутсвует операнд"); 
            }
        }
    }

    void Calculating()
    {
        switch (operand)
        {
            case "+":
                Console.WriteLine(num1 + num2);
                break;
            case "-":
                Console.WriteLine(num1 - num2);
                break;
            case "*":
                Console.WriteLine(num1 * num2);
                break;
            case "/":
                Console.WriteLine(num1 / num2);
                break;
            case "%":
                Console.WriteLine(num1 % num2);
                break;
            case "1/":
                Console.WriteLine(1/num1);
                break;
            case "^2":
                Console.WriteLine(num1^2); ;
                break;
            case "sqrt":
                Console.WriteLine((int)Math.Sqrt(num1));
                break;
            case "M+":
                M += num1;
                break;
            case "M-":
                M -= num1;
                break;
            case "MR":
                Console.WriteLine(M);
                break;
        }
    }




    public Calc()
    {
        M = 0;
        Console.WriteLine("Введите второе число");
        String wnum2 = Console.ReadLine();
        num2 = int.Parse(wnum2);
        Console.WriteLine("Введите опперанд");
        operand = Console.ReadLine();

    
    }

}

