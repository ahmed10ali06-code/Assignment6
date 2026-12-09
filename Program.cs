namespace Assignment6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryCenter center = new DeliveryCenter();
            Console.WriteLine("Enter the Center Name: ");
            center.CenterName = Console.ReadLine();

            #region StandardShipment

            Console.WriteLine("StandardShipment: ");
            Console.WriteLine("Tracking code: ");
            string trackingCode = Console.ReadLine();

            Console.WriteLine("Description: ");
            string description = Console.ReadLine();

            Console.WriteLine("Weight: ");
            decimal weight = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Delivery fee: ");
            decimal fee = decimal.Parse(Console.ReadLine());

            Console.WriteLine("City: ");
            string city = Console.ReadLine();

            Console.WriteLine("Street: ");
            string street = Console.ReadLine();

            Console.WriteLine("Building number: ");
            int building = int.Parse(Console.ReadLine());

            DeliveryAddress deliveryAddress = new DeliveryAddress(city, street, building);
            StandardShipment shipment = new StandardShipment(trackingCode, description, weight, fee, deliveryAddress);
            #endregion

            Console.WriteLine("-------------------");

            #region ExpressShipment

            Console.WriteLine("ExpressShipment");
            Console.WriteLine("Tracking code: ");
            string trackingCode2 = Console.ReadLine();

            Console.WriteLine("Description: ");
            string description2 = Console.ReadLine();

            Console.WriteLine("Weight: ");
            decimal weight2 = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Delivery fee: ");
            decimal fee2 = decimal.Parse(Console.ReadLine());

            Console.WriteLine("City: ");
            string city2 = Console.ReadLine();

            Console.WriteLine("Street: ");
            string street2 = Console.ReadLine();

            Console.WriteLine("Building number: ");
            int building2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Extra Fee: ");
            decimal ExFee = decimal.Parse(Console.ReadLine());


            DeliveryAddress deliveryAddress2 = new DeliveryAddress(city2, street2, building2);
            ExpressShipment expressShipment = new ExpressShipment(trackingCode2, description2, weight2, fee2, deliveryAddress2, ExFee);
            #endregion

            Console.WriteLine("-------------------");

            #region InternationalShipment

            Console.WriteLine("InternationalShipment");
            Console.WriteLine("Tracking code: ");
            string trackingCode3 = Console.ReadLine();

            Console.WriteLine("Description: ");
            string description3 = Console.ReadLine();

            Console.WriteLine("Weight: ");
            decimal weight3 = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Delivery fee: ");
            decimal fee3 = decimal.Parse(Console.ReadLine());

            Console.WriteLine("City: ");
            string city3 = Console.ReadLine();

            Console.WriteLine("Street: ");
            string street3 = Console.ReadLine();

            Console.WriteLine("Building number: ");
            int building3 = int.Parse(Console.ReadLine());
            Console.WriteLine("destinationCountry: ");
            string destinationCountry = Console.ReadLine();
            Console.WriteLine("customsFee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress deliveryAddress3 = new DeliveryAddress(city3, street3, building3);
            InternationalShipment international = new InternationalShipment(trackingCode3, description3, weight3, fee3, deliveryAddress3, destinationCountry, customsFee);
            #endregion
            #region add and print
            Console.WriteLine("-------------------");
            center.AddShipment(shipment);
            center.AddShipment(expressShipment);
            center.AddShipment(international);
            Console.WriteLine(center.CenterName);
            center.PrintAllShipments();

            #endregion

            #region search
            Console.WriteLine("-------------------");

            Console.WriteLine("Enter a trackingcode to search:");
            string itemSearch = Console.ReadLine();
            Shipment search = center[itemSearch];
            if (search != null)
            {
                search.PrintShipment();
            }
            else
                Console.WriteLine("Shipment not found.");
            #endregion

            #region remove
            Console.WriteLine("-----------------------");
            Console.WriteLine("Enter a trackingcode to remove:");
            string itemRemove = Console.ReadLine();
            Shipment remove = center[itemRemove];
            if (remove != null)
            {
                center.RemoveShipment(remove);
            }
            else Console.WriteLine("not found");
                center.PrintAllShipments();

            

            #endregion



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
