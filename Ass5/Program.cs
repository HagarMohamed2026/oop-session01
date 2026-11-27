#region
//Q1:
/*public struct DeliveryAddress
{
    public string City;
    public string Street;
}
//a) Modifying the copy doesn`t change the original, because it is a struct(value type),so copying it creats a new copy.

public class Customer
{
    public string Name;
}
//b) The Change appears in both variables, because it is a class(reference type), so both refer to the same object.


//Q2:
public struct Shipment
{
    public string Description;
    public double Weight;
    public decimal DeliveryFee;
}
//a)problems:
//All fields are public, so anyone can change them.
//there is no validation, so they can be negative.
//External code depends directly on the fields, so any change to them may affect it.

//b) they will protect the data,because the setter can reject invalid values.*/
#endregion

public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
   {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;

    }
    public string GetFullAddress()
    {
        return City + "," + Street + "," + BuildingNumber;
    }
}

public struct Shipment
{
    private string trackingCode;
    private string description;
    private double weight;
    private decimal deliveryFee;

    public DeliveryAddress Destination { get; set; }

    public string TrackingCode
    {
        get
        {
            return trackingCode;
        }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
                trackingCode = value;
        }
    }
    public string Description
    {
        get
        {
            return description;
        }
         set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }
    public double Weight
    {
        get
        {
            return weight;
        }
        set
        {
            if (value > 0)
                weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get
        {
            return deliveryFee;
        }
        private set
        {
            if (value > 0)
                deliveryFee = value;
        }
    }

    public decimal EstimatedCost 
    {
        get
        {
            return DeliveryFee + (decimal)Weight * 5;
        }
    }

    public Shipment(string trackingCode)
    {
        TrackingCode = trackingCode;
        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50;
        Destination = default;
    }
    public Shipment(string trackingCode,string description,double weight,decimal deliveryFee, DeliveryAddress destination) :this(trackingCode)
    {
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;

    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if(newFee > 0)
            DeliveryFee = newFee;
    }

    public void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight}Kg ");
        Console.WriteLine($"Delivery Fee: {DeliveryFee}EGP ");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost}EGP ");
    }

}


public struct DeliveryCenter
{
    private Shipment[] shipments; 
    public DeliveryCenter()
    {
        shipments = new Shipment[10];
    }

    public Shipment this[int index]
    {
        get
        {
            if(index >= 0 && index < 10 )
                return shipments[index];
           else return default;
        }
        set
        {
            if (index >= 0 && index < 10)
                shipments[index] = value;
        } 
        
    }
    public Shipment this[string code]
    {
        get
        {
            for(int i = 0; i<10; i++)
            {
                if (shipments[i].TrackingCode == code)
                    return shipments[i];
            }
            return default;

        }
    }

    public bool AddShipment(Shipment shipment)
    {
        for(int i = 0; i <= 10; i++)
        {
            if (shipments[i].TrackingCode == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }
         return false;
    }
}

class Program
{

    static void Main()
    {
        DeliveryCenter center = new DeliveryCenter();
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"Enter Shipment{i}Data:");
            Console.Write("Tracking Code:");
            string code = Console.ReadLine();
            Console.Write("Description:");
            string description = Console.ReadLine();
            Console.Write("Weight:");
            double.TryParse(Console.ReadLine(), out double weight);
            Console.Write("Delivery Fee:");
            decimal.TryParse(Console.ReadLine(), out decimal fee);
            Console.Write("City:");
            string city = Console.ReadLine();
            Console.Write("Street:");
            string street = Console.ReadLine();
            Console.Write("Building Number:");
            int.TryParse(Console.ReadLine(), out int num);


            DeliveryAddress deliveryAddress = new DeliveryAddress(city, street, num);
            Shipment shipment = new Shipment(code, description, weight, fee, deliveryAddress);

            if (center.AddShipment(shipment))
                Console.WriteLine("Shipment added successfully.\n");
            else
                Console.WriteLine("Delivery center is full.\n");
        }

            Console.WriteLine("--- All Shipments ---");
            for (int j = 0; j < 3; j++)
            {
                center[j].PrintShipment();
                Console.WriteLine();
            }


            Console.Write("Enter a tracking code to search: ");
            string search = Console.ReadLine();
            Shipment found = center[search];

            if (found.TrackingCode != null)
                found.PrintShipment();
            else
                Console.WriteLine("Shipment not found");


            Console.WriteLine("--- Struct Copy Test ---");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = original;
            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;
            Console.WriteLine($"Original: {original.GetFullAddress()}");
            Console.WriteLine($"Copy: {copy.GetFullAddress()}");
        }
    }
