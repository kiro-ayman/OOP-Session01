namespace OOP_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part 1

            #region Q1
            // a)  the copy will change but the original will not change becaise struct is value type
            // b)  the copy will change and the original will change because class is reference type
            #endregion

            #region Q2
            //a) any one can change the value of the variable because it is public 
            //   no validation on the value of the variable so can put value that is not valid
            //   no connection between fields so if you change the value of one field it will not affect the other fields

            //b) private fields hide the internal data of the class while public properties provide controlled access to that data so you can make validation and constrol who can access    



            #endregion

            #endregion

            #region part 2

            #region Q1
            //DeliveryAddress address = new DeliveryAddress("cairo", "nozha", 123);
            //DeliveryAddress address2 = new DeliveryAddress();
            //address2 = address;
            //address2.City = "alex";
            //address2.Street = "stanli";
            //address2.BuildingNumber = 456;

            //Console.WriteLine(address.GetFullAddress());
            //Console.WriteLine(address2.GetFullAddress()); 
            #endregion

            #region Q2 => Q6
            DeliveryCenter deliveryCenter = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i + 1}");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();

                while (string.IsNullOrWhiteSpace(code))
                {
                    Console.Write("Invalid code. Enter again: ");
                    code = Console.ReadLine();
                }

                Console.Write("Description: ");
                string description = Console.ReadLine();

                while (string.IsNullOrWhiteSpace(description))
                {
                    Console.Write("Invalid description. Enter again: ");
                    description = Console.ReadLine();
                }

                double weight;
                Console.Write("Weight: ");

                while (!double.TryParse(Console.ReadLine(), out weight)
                       || weight <= 0)
                {
                    Console.Write("Enter a positive weight: ");
                }

                decimal fee;
                Console.Write("Delivery Fee: ");

                while (!decimal.TryParse(Console.ReadLine(), out fee)
                       || fee <= 0)
                {
                    Console.Write("Enter a positive fee: ");
                }

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                
                Console.Write("Building Number: ");

                int parsedBuildingNumber;
                bool isbarsed= int.TryParse(Console.ReadLine(), out  parsedBuildingNumber);
                while (!isbarsed)
                {
                    Console.Write("Enter a positive building number: ");
                     isbarsed = int.TryParse(Console.ReadLine(), out  parsedBuildingNumber);

                }



                DeliveryAddress address = new DeliveryAddress();
                address.City = city;
                address.Street = street;
                address.BuildingNumber = parsedBuildingNumber;

                Shipment shipment = new Shipment(
                    code,
                    description,
                    weight,
                    fee,
                    address
                );

                bool added = deliveryCenter.AddShipment(shipment);

                if (added)
                { Console.WriteLine("Shipment added successfully!"); }
                else
                {
                    Console.WriteLine("Delivery Center is full.");
                }
            }

            // d) Print three shipments 
            Console.WriteLine("\n========== ALL SHIPMENTS ==========");

            for (int i = 0; i < 3; i++)
            {
                Shipment shipment = deliveryCenter[i];

                if (shipment != null)
                    shipment.PrintShipment();
            }

            // e) Ask for tracking code
            Console.Write("\nEnter tracking code to search: ");
            string searchCode = Console.ReadLine();

            // f) Search using string indexer
            Shipment foundShipment = deliveryCenter[searchCode];

            // g) Print result
            if (foundShipment != null)
            {
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // h)  struct copy behavior
            Console.WriteLine("\n========== STRUCT COPY ==========");

            DeliveryAddress address1 = new DeliveryAddress();

            address1.City = "Cairo";
            address1.Street = "Nasr City";

            DeliveryAddress address2 = address1;

            address2.City = "Alexandria";

            Console.WriteLine("Original City: " + address1.City);
            Console.WriteLine("Copied City: " + address2.City);
        }
        
    

            #endregion


            #endregion


}
 

    }


