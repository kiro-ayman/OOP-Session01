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
            DeliveryAddress address = new DeliveryAddress("cairo", "nozha", 123);
            DeliveryAddress address2 = new DeliveryAddress();
            address2 = address;
            address2.City = "alex";
            address2.Street = "stanli";
            address2.BuildingNumber = 456;

            Console.WriteLine(address.GetFullAddress());
            Console.WriteLine(address2.GetFullAddress()); 
            #endregion


            #endregion
        }
    }
}
