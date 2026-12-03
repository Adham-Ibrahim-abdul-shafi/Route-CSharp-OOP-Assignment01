namespace OOP___Smart_Delivery_Management_System
{
    internal class Program
    {

        static void Main(string[] args)
        {
            DeliveryCenter deliveryCenter = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i+1} Data");
                Console.WriteLine();
                string trackingCode;
                do
                {
                    Console.Write("Tracking Code: ");
                    trackingCode = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(trackingCode));

                string description; ;
                do
                {
                    Console.Write("Description: ");
                    description = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(description));

                decimal weight;
                do
                {
                    Console.Write("Weight: ");
                }while(!decimal.TryParse(Console.ReadLine(), out weight) || weight<=0);

                decimal deliveryFee;
                do
                {
                    Console.Write("Delivery Fee: ");
                } while (!decimal.TryParse(Console.ReadLine(), out deliveryFee) || deliveryFee <= 0);

                string city;
                do
                {
                    Console.Write("City: ");
                    city = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(city));

                string street;
                do
                {
                    Console.Write("street: ");
                    street = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(street));

                int buildingNumber;
                do
                {
                    Console.Write("Building Number: ");
                } while (!int.TryParse(Console.ReadLine(), out buildingNumber));

                DeliveryAddress deliveryAddress01 = new DeliveryAddress(city,street,buildingNumber);
                Shipment shipment01 = new Shipment(trackingCode , description,weight,deliveryFee,deliveryAddress01);

                Console.WriteLine();
                bool added = deliveryCenter.AddShipment(shipment01);
                if (added)
                {
                    Console.WriteLine($"Shipment {i+1} added successfully.");
                }else
                {
                    Console.WriteLine($"Shipment {i + 1} not added successfully.");
                }
                Console.WriteLine();
                Console.WriteLine();

            }

            Console.WriteLine("--- All Shipments ---");
            Console.WriteLine();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Shipment {1+i} Data: ");
                deliveryCenter[i].PrintShipment();
                Console.WriteLine();
            }
            Console.WriteLine();

            string searchTrackingCode;
            do
            {
                Console.Write("Enter a tracking Code to search: ");
                searchTrackingCode = Console.ReadLine();
            }while(string.IsNullOrWhiteSpace(searchTrackingCode));
            Console.WriteLine();

            Shipment searchShipment = deliveryCenter[searchTrackingCode];
            if(searchShipment.Equals(default))
            {
                Console.WriteLine("Shipment Not Found");
            }else
            {
                Console.WriteLine($"Shipment found: {searchShipment.TrackingCode} - {searchShipment.Description}");
            }
            Console.WriteLine();

            Console.WriteLine("--- Struct Copy Test ---");
            DeliveryAddress original = new DeliveryAddress("Cairo","Tahrir Street",15);
            DeliveryAddress copy = original;
            copy.BuildingNumber = 20;
            copy.Street = "Makram Ebeid Street";
            copy.City = "Cairo";

            Console.WriteLine($"Original Address:{original}");
            Console.WriteLine($"Copied Address  :{copy}");



        }
    }
}
