namespace Assignment6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
    #region Q1
    //Class: is a reference Type, stored in heap, Assignment copies the reference,
    //can be null,
    //can inherit,
    //we use it in the complex data,
    //if there's no constructor it will add a default constructor
    //----------------------------------------------------
    //Struct: is a Value Type,
    //stored in stack,
    //Assignment copies the Value,
    //cannot be null, con't inherit,
    //we use it for small data,
    //always have a default parameterless Constructor
    //-----------------------------------------------------
    //Class are better because of inheritance, it's easier to inherit member or state rather than copy the same code over and over and if we wantt to edit property we can edit in one place and evey child will be edited  
    #endregion
    #region Q2
    //public class Shipment
    //{
    //    public string TrackingCode { get; set; }
    //}
    //public class ExpressShipment: Shipment
    //{
    //    public decimal ExtraFee { get; set; }
    //}
    //A- parent class: Shipment
    //B- Child class: ExpressShipment
    //C- members are inherited by ExpressShipment: string TrackingCode 
    //D- if we want to edit the code we can edit in one place rather than edit to everycode

    #endregion
}
