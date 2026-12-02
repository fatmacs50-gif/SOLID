// See https://aka.ms/new-console-template for more information
using EncapsulateWhatVaries;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;


Pizza pizza = Pizza.order(PizzaConstant.VeggetarianPizza);
    Console.WriteLine(pizza);
 




public class Pizza
{
    public virtual string Title => $"{nameof(Pizza)}";

    public virtual decimal Price => 10m;


    public static Pizza Create(string type) //Encapsulate What Varies
    {
        Pizza pizza;
        if (type.Equals(PizzaConstant.ChessesPizza))
            pizza = new Cheese();

        else if ( type.Equals(PizzaConstant.VeggetarianPizza))
            pizza = new Veggetarian();

        else
            pizza = new Chicken();

        return pizza;


    }
    

    public static Pizza order(string type)
    {
        Pizza pizza = Create(type);

        Prepare();
        cook();
        cut();
        return pizza;


    }

    private static void Prepare()
    {
        Console.Write("Preparing ...");
        Thread.Sleep(500);
        Console.WriteLine(" Done");

    }

    private static void cook()
    {
        Console.Write("Cooking ...");
        Thread.Sleep(500);
        Console.WriteLine(" Done");
    }

    private static void cut()
    {
        Console.Write("Cutting & Boxing ...");
        Thread.Sleep(500);
        Console.WriteLine(" Done");
    }

    public override string ToString()
    {
        return $"\n{Title}"+
               $"\n\tPrice: {Price.ToString("C")}";
    }


}

public class Cheese : Pizza
{
    public override string Title => $"{base.Title} {nameof(Cheese)}"; //
    public override decimal Price => base.Price + 3m;
}


class Chicken : Pizza
{
    public override string Title => $"{base.Title} {nameof(Chicken)}"; //
    public override decimal Price => base.Price + 5m;
}


 public  class Veggetarian : Pizza
{
    public override string Title => $"{base.Title} {nameof(Veggetarian)}"; //
    public override decimal Price => base.Price + 4m;

}