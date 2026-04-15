BankKonto kunde1 = new BankKonto("kunde1", 123);
BankKonto kunde2 = new BankKonto("kunde2", 123);

kunde1.Name = "Kunde1";
kunde2.Name = "Kunde2";

Console.WriteLine(kunde1.Name);
Console.WriteLine(kunde2.Name);

Console.WriteLine("Hvor meget vil du indsætte til kunde1's konto?");
double deposit = Convert.ToDouble(Console.ReadLine());
kunde1.deposit(deposit);
Console.WriteLine(deposit+" er nu blevet indsat");

Console.WriteLine("Hvor meget vil du hæve fra kunde1's konto?");
double withdraw = Convert.ToDouble(Console.ReadLine());
kunde1.withdraw(withdraw);
Console.WriteLine("Du har nu hævet: "+withdraw);

Console.WriteLine("kunde1's saldo: "+kunde1.getSaldo());