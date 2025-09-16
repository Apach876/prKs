Calc calculus = new Calc();

class Calc
{
    public int M;
    public int num1;
    public int num2;
    private String operand;
    bool ur = true;
    void Calculating()
    {
        switch (operand)
        {
            case "+":
                twoOp();
                Console.WriteLine(num1 + num2);
                break;
            case "-":
                twoOp();
                Console.WriteLine(num1 - num2);
                break;
            case "*":
                twoOp();
                Console.WriteLine(num1 * num2);
                break;
            case "/":
                twoOp();
                Console.WriteLine(num1 / num2);
                break;
            case "%":
                twoOp();
                Console.WriteLine(num1 % num2);
                break;
            case "1/":
                oneOp();
                Console.WriteLine(1.0/num1);
                break;
            case "^2":
                oneOp();
                Console.WriteLine(num1*num1); ;
                break;
            case "sqrt":
                oneOp();
                Console.WriteLine((int)Math.Sqrt(num1));
                break;
            case "M+":
                oneOp();
                M += num1;
                break;
            case "M-":
                oneOp();
                M -= num1;
                break;
            case "MR":
                Console.WriteLine(M);
                break;
            case "exit":
                ur = false;
                break;

        }
    }

    void oneOp()
    {
        Console.WriteLine("Введите число");
        String wnum1 = Console.ReadLine();
        num1 = int.Parse(wnum1);
    }

    void twoOp()
    {
        Console.WriteLine("Введите первое число");
        String wnum1 = Console.ReadLine();
        num1 = int.Parse(wnum1);
        Console.WriteLine("Введите второе число");
        String wnum2 = Console.ReadLine();
        num2 = int.Parse(wnum2);
    }
    
    public Calc()
    {
        M = 0;
        while (ur)
        {
            Console.WriteLine("Введите опперанд");
            operand = Console.ReadLine();
            Calculating();
        }
    }

}

