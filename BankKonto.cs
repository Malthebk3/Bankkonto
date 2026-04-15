class BankKonto
{
    private int id;
    private double saldo;
    private string name;
 
    public BankKonto(string name, int id)
    {
        this.name = name;
        this.id = id;
        this.saldo = 0;
    }
    public string Name
    {
        get
        {
            return this.name;
        }
        set
        {
            this.name = value;
        }
    }
    public void withdraw(double withdrawAmount)
    {
        if (withdrawAmount > this.saldo)
        {
            throw new ArgumentException("Du kan ikke hæve et større beløb end den saldoen på kontoen.");
        }
        else
        {
            this.saldo -= withdrawAmount;
            Console.WriteLine("Du har nu hævet: "+withdrawAmount+", Din saldo er nu: "+this.saldo);
        }
    }
    public void deposit(double depositAmount)
    {
        if (depositAmount < 0)
        {
            throw new ArgumentException("Du kan ikke indsætte et negativt beløb");
        }
        else
        {
            this.saldo += depositAmount;
            Console.WriteLine("Du har nu indsat: "+depositAmount+", Din saldo er nu: "+this.saldo);
        }
    }
    public double getSaldo()
    {
        return this.saldo;
    }
}