namespace DalTest;
using DalApi;
using DO;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Xml.Linq;

/// <summary>
/// initialization class to initialize the DAL with test data.
/// </summary>
public static class Initialization
{
    /// <summary>
    /// generic DAL interface variable with access to Icourier, IOrder, IDelivery and IConfig interfaces.
    /// </summary>
    private static IDal? s_dal;


    /// <summary>
    /// variable to hold the random generator.
    /// </summary>
    private static readonly Random s_rand = new();

    /// <summary>
    /// address and coordinates internal class.
    /// </summary>
    internal class AddressAndCoordinates
    {
        public string? Address { get; set; } /// address string
        public double Latitude { get; set; } /// latitude coordinate
        public double Longitude { get; set; } /// longitude coordinate
        public double AirDistance { get; set; } /// air distance from company location
        public double WalkOrBikeDistance { get; set; } = 0; /// estimated walk or bike distance
        public double DriveDistance { get; set; } = 0; /// estimated drive distance
    }

    /// <summary>
    /// static list of addresses with their coordinates.
    /// </summary>
    internal static AddressAndCoordinates[] addresses =
    {

            new AddressAndCoordinates { Address = "1 David Remez St, Jerusalem", Latitude = 31.768319, Longitude = 35.213710},
            new AddressAndCoordinates { Address = "10 HaPalmach St, Jerusalem", Latitude = 31.765432, Longitude = 35.204567 },
            new AddressAndCoordinates { Address = "5 Herzl Blvd, Beit Shemesh", Latitude = 31.748056, Longitude = 34.988611 },
            new AddressAndCoordinates { Address = "12 HaRav Kook St, Modiin-Maccabim-Reut", Latitude = 31.900278, Longitude = 35.010833 },
            new AddressAndCoordinates { Address = "20 HaAtzmaut Blvd, Lod", Latitude = 31.951944, Longitude = 34.888611 },
            new AddressAndCoordinates { Address = "15 Rothschild St, Rishon LeZion", Latitude = 31.963056, Longitude = 34.804167 },
            new AddressAndCoordinates { Address = "8 Weizmann St, Tel Aviv", Latitude = 32.080556, Longitude = 34.780278 },
            new AddressAndCoordinates { Address = "3 HaGalil St, Petah Tikva", Latitude = 32.087778, Longitude = 34.887222 },
            new AddressAndCoordinates { Address = "7 HaHistadrut St, Netanya", Latitude = 32.332778, Longitude = 34.855278 },
            new AddressAndCoordinates { Address = "4 HaNassi St, Rehovot", Latitude = 31.894722, Longitude = 34.811389 },
            new AddressAndCoordinates { Address = "6 Jabotinsky St, Bnei Brak", Latitude = 32.088611, Longitude = 34.839167 },
            new AddressAndCoordinates { Address = "9 Ben Gurion Blvd, Holon", Latitude = 32.015278, Longitude = 34.772222 },
            new AddressAndCoordinates { Address = "11 HaTamar St, Mevaseret Zion", Latitude = 31.805000, Longitude = 35.145000 },
            new AddressAndCoordinates { Address = "13 HaGefen St, Maale Adumim", Latitude = 31.778611, Longitude = 35.299167 },
            new AddressAndCoordinates { Address = "14 HaZayit St, Givat Ze'ev", Latitude = 31.845833, Longitude = 35.170833 },
            new AddressAndCoordinates { Address = "16 HaDekel St, Har Adar", Latitude = 31.838611, Longitude = 35.123611 },
            new AddressAndCoordinates { Address = "17 HaShikma St, Shoham", Latitude = 31.998611, Longitude = 34.935000 },
            new AddressAndCoordinates { Address = "18 HaRimon St, Kiryat Ono", Latitude = 32.052222, Longitude = 34.859167 },
            new AddressAndCoordinates { Address = "19 HaAlon St, Yehud", Latitude = 32.030000, Longitude = 34.888611 },
            new AddressAndCoordinates { Address = "21 HaTe'ena St, Ramla", Latitude = 31.929167, Longitude = 34.873611 },
            new AddressAndCoordinates { Address = "22 HaSharon St, Kfar Saba", Latitude = 32.180000, Longitude = 34.910000 },
            new AddressAndCoordinates { Address = "23 HaYasmin St, Ra'anana", Latitude = 32.184167, Longitude = 34.873611 },
            new AddressAndCoordinates { Address = "24 HaNarkis St, Herzliya", Latitude = 32.165000, Longitude = 34.849167 },
            new AddressAndCoordinates { Address = "25 HaRakevet St, Bat Yam", Latitude = 32.023611, Longitude = 34.751944 },
            new AddressAndCoordinates { Address = "26 HaTzabar St, Or Yehuda", Latitude = 32.029167, Longitude = 34.857222 },
            new AddressAndCoordinates { Address = "27 HaShoshan St, Ramat Gan", Latitude = 32.080000, Longitude = 34.814167 },
            new AddressAndCoordinates { Address = "28 HaTzafon St, Givatayim", Latitude = 32.069167, Longitude = 34.812222 },
            new AddressAndCoordinates { Address = "29 HaNegev St, Ashdod", Latitude = 31.801944, Longitude = 34.643611 },
            new AddressAndCoordinates { Address = "30 HaGalil St, Ashkelon", Latitude = 31.669167, Longitude = 34.571944 },
            new AddressAndCoordinates { Address = "31 HaYarkon St, Tel Aviv", Latitude = 32.085000, Longitude = 34.768611 },
            new AddressAndCoordinates { Address = "32 HaRav Uziel St, Ramat Hasharon", Latitude = 32.146944, Longitude = 34.843611 },
            new AddressAndCoordinates { Address = "33 HaRav Herzog St, Kiryat Gat", Latitude = 31.610000, Longitude = 34.765000 },
            new AddressAndCoordinates { Address = "34 HaRav Maimon St, Be'er Yaakov", Latitude = 31.935000, Longitude = 34.845000 },
            new AddressAndCoordinates { Address = "35 HaRav Shach St, Elad", Latitude = 32.052222, Longitude = 34.944167 },
            new AddressAndCoordinates { Address = "36 HaRav Elyashiv St, Beitar Illit", Latitude = 31.705000, Longitude = 35.115000 },
            new AddressAndCoordinates { Address = "37 HaRav Kanievsky St, Modi'in Illit", Latitude = 31.933611, Longitude = 35.043611 },
            new AddressAndCoordinates { Address = "38 HaRav Ovadia St, Tzur Hadassah", Latitude = 31.735000, Longitude = 35.095000 },
            new AddressAndCoordinates { Address = "39 HaRav Goren St, Nes Tziona", Latitude = 31.933611, Longitude = 34.800000 },
            new AddressAndCoordinates { Address = "40 HaRav Amital St, Yavne", Latitude = 31.878611, Longitude = 34.738611 },
            new AddressAndCoordinates { Address = "41 HaRav Lau St, Shoham", Latitude = 31.998611, Longitude = 34.935000 },
            new AddressAndCoordinates { Address = "42 HaRav Druckman St, Ganei Tikva", Latitude = 32.060000, Longitude = 34.880000 },
            new AddressAndCoordinates { Address = "43 HaRav Ariel St, Rosh HaAyin", Latitude = 32.083611, Longitude = 34.970000 },
            new AddressAndCoordinates { Address = "44 HaRav Levanon St, Pardes Hanna", Latitude = 32.470000, Longitude = 34.990000 },
            new AddressAndCoordinates { Address = "45 HaRav Yisraeli St, Hadera", Latitude = 32.435000, Longitude = 34.920000 },
            new AddressAndCoordinates { Address = "46 HaRav Tzvi Yehuda St, Zichron Yaakov", Latitude = 32.566944, Longitude = 34.951944 },
            new AddressAndCoordinates { Address = "47 HaRav Aviner St, Caesarea", Latitude = 32.500000, Longitude = 34.900000 },
            new AddressAndCoordinates { Address = "48 HaRav Lichtenstein St, Binyamina", Latitude = 32.520000, Longitude = 34.950000 },
            new AddressAndCoordinates { Address = "49 HaRav Melamed St, Kfar Yona", Latitude = 32.316944, Longitude = 34.933611 },
            new AddressAndCoordinates { Address = "50 HaRav Eliezer St, Kadima", Latitude = 32.250000, Longitude = 34.933611 }
    };

    /// <summary>
    /// function to calculate the distance between two coordinates using the Haversine formula.
    /// </summary>
    /// <param name="lat1">latitude of the first address</param>
    /// <param name="lon1">longitude of the first address</param>
    /// <param name="lat2">latitude of the second address</param>
    /// <param name="lon2">longitude</param>
    /// <returns>distance in km</returns>
    public static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371; /// Radius of the Earth in kilometers

        double dLat = DegreesToRadians(lat2 - lat1); /// difference in latitude
        double dLon = DegreesToRadians(lon2 - lon1); /// difference in longitude

        /// Haversine formula
        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        /// c is the angular distance in radians
        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return R * c;
    }

    /// <summary>
    /// degree to radians conversion function.
    /// </summary>
    /// <param name="degrees">degrees to conver</param>
    /// <returns>covered degrees</returns>
    private static double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180;
    }

    /// <summary>
    /// / function to create random couriers and add them to the DAL.
    /// </summary>
    private static void CreateCourier()
    {
        /// list of Israeli full names
        string[] israeliFullNames = {"Avraham Cohen", "Daniel Levi", "Yossi Mizrahi", "Moshe Peretz", "Yitzhak Katz",
                                    "Ariel Shapiro", "Tamar Goldberg", "Noa Ben-David", "Miriam Barak", "Rachel Avraham",
                                    "Sarah Halevi", "Yonatan Ashkenazi", "Leah Eliyahu", "Yael Navon", "Michael Gross",
                                    "Ori Shalev", "Noah Regev", "Elad Dayan", "Chaim Friedman", "Roni Kaplan" };
        /// <summary>
        /// Creates a new random courier. by using random values for the properties.
        /// <summary>
        for (int i = 0; i < 20; i++)
        {
            int id;
            /// ensure unique ID
            do
                id = s_rand.Next(200000000, 400000000); /// random Israeli ID number
            while (s_dal!.Courier.Read(id) != null); /// check if ID already exists
            // generate random start date within the last 5 years

            DateTime start = new DateTime(s_dal.Config.Clock.Year - (s_rand.Next(1, 6)), s_rand.Next(1, 13), s_rand.Next(1, 29));// day 1-28 to avoid invalid dates
            string name = israeliFullNames[s_rand.Next(israeliFullNames.Length)];// random name from the list
            string phone = $"0{s_rand.Next(50, 60)}-{s_rand.Next(1000000, 9999999)}";// random Israeli phone number
            string email = name.Replace(" ", ".").ToLower() + "@example.com";// simple email generation

            // generate a random password with pattern: CVCVCV!NNN (C=consonant, V=vowel, N=number)
            string consonants = "bcdfghjklmnpqrstvwxyz";
            string vowels = "aeiou";
            string symbols = "!@#$%^&*?";

            char c1 = char.ToUpper(consonants[s_rand.Next(consonants.Length)]);
            char v1 = vowels[s_rand.Next(vowels.Length)];
            char c2 = consonants[s_rand.Next(consonants.Length)];
            char v2 = vowels[s_rand.Next(vowels.Length)];
            char c3 = consonants[s_rand.Next(consonants.Length)];
            char v3 = vowels[s_rand.Next(vowels.Length)];
            char special = symbols[s_rand.Next(symbols.Length)];
            int number = s_rand.Next(100, 1000);

            string password = $"{c1}{v1}{c2}{v2}{c3}{v3}{special}{number}";

            bool isActive = s_rand.NextDouble() < 0.9;// 90% chance to be active
            Shipping shippingType = (Shipping)s_rand.Next(0, 4);// random shipping type
            double? maxDistance = null;// by default no max distance
            if (s_rand.Next(0, 2) == 1)//50% chance to have a max distance
            {
                double companyMax = s_dal.Config.MaximumAirDistance ?? 100;//if company max distance is not set, assume 100 km

                maxDistance = shippingType switch//switch to determine reasonable max distance based on shipping type
                {
                    Shipping.Leg => s_rand.Next(1, 4), /// walking max distance between 1 to 3 km
                    Shipping.Bike => s_rand.Next(2, 11), /// biking max distance between 2 to 10 km
                    Shipping.Motorcycle => s_rand.Next(5, 31), /// motorcycle max distance between 5 to 30 km
                    Shipping.Car => s_rand.Next(5, 51), /// car max distance between 5 to 50 km
                    _ => s_rand.Next(1, 20) /// default max distance between 1 to 20 km
                };
                maxDistance = Math.Min(maxDistance.Value, companyMax);// ensure it does not exceed company max distance
            }
            /// create new courier object
            Courier newCourier = new(id, start, name, phone, email, password, isActive, maxDistance, shippingType);
            s_dal!.Courier.Create(newCourier);//create courier in DAL
        }
    }

    /// <summary>
    /// creates a new random order by using random values for the properties.
    /// </summary>
    private static void CreateOrder()
    {
        // list of possible order descriptions
        string[] orderDescriptions = {"Acetone Bottle","Ethanol Solution","Isopropyl Alcohol","Hydrogen Peroxide","Sodium Bicarbonate",
                                        "Citric Acid","Glycerin","Calcium Carbonate","Magnesium Sulfate","Copper Sulfate","Iron Filings",
                                        "Zinc Powder","Alum","Phenolphthalein Indicator","Litmus Paper","Distilled Water","Petroleum Ether",
                                        "Sodium Chloride","Potassium Nitrate","Baking Soda","Silica Gel","Activated Charcoal","Soap Base",
                                        "Beeswax", "Paraffin Wax","Candle Dye","Sodium Hydroxide","Potassium Hydroxide","Acetic Acid",
                                        "Citric Acid Crystals","Lemon Extract","Vanillin Powder","Alum Powder","Borax","Hydrochloric Acid",
                                        "Sodium Carbonate","Calcium Hydroxide","Magnesium Carbonate","Copper Wire","Glass Beakers","Plastic Funnels",
                                        "Measuring Cylinders","pH Paper Strips","Dropper Bottles","Test Tubes","Plastic Stirring Rods","Safety Gloves",
                                        "Protective Goggles","Lab Apron","Mortar & Pestle"};
        // list of Israeli full names

        string[] israeliFullNames = {"Itay Cohen","Gal Levi","Nadav Mizrahi","Shai Peretz","Eliav Katz","Lior Shapiro","Yaara Goldberg",
                                        "Eden Ben-David","Hadar Barak","Avital Avraham","Michal Halevi","Yonatan Ashkenazi","Levana Eliyahu","Noga Navon",
                                        "Ori Gross","Tamar Shalev","Alon Regev","Erez Dayan","Chana Friedman","Rafael Kaplan","Dani Cohen","Shira Levi",
                                        "Boaz Mizrahi","Yair Peretz","Eliana Katz","Tal Shapiro","Maayan Goldberg","Noam Ben-David","Yael Barak",
                                        "Shani Avraham","Hila Halevi","Yonah Eliyahu","Roni Navon","Matan Gross","Liat Shalev","Eitan Regev","Hanan Dayan",
                                        "Omer Friedman","Talia Kaplan","Itamar Cohen","Nitzan Levi","Asaf Mizrahi","Noa Peretz","Yaakov Katz","Or Shapiro",
                                        "Michal Goldberg","Daniel Ben-David","Ruth Barak","Leah Avraham","Amit Halevi"};



        for (int i = 0; i < addresses.Length; i++)// calculate air distance from company location to each address
        {
            /// calculate air distance from company location (default to Jerusalem coordinates if not set)
            addresses[i].AirDistance = CalculateDistance(addresses[i].Latitude, addresses[i].Longitude, s_dal!.Config.Latitude ?? 31.752141066579878, s_dal!.Config.Longitude ?? 35.216817360036586);
            /// estimate walk/bike and drive distances based on air distance with some random factor
            addresses[i].WalkOrBikeDistance = addresses[i].AirDistance + s_rand.NextDouble() * 5;
            /// estimate drive distance
            addresses[i].DriveDistance = addresses[i].AirDistance + s_rand.NextDouble() * 5;
        }
        // For each address, estimate walk/bike and drive distances based on air distance
        for (int i = 0; i < 50; i++)
        {
            int id = 0;

            int maxDaysBack = 11;// maximum days back from current date to open the order
            int randomDays = s_rand.Next(0, maxDaysBack + 1);// random days back
            int randomHours = s_rand.Next(0, 24);// random hours back
            int randomMinutes = s_rand.Next(0, 60);// random minutes back
            DateTime timeOpenOrder = s_dal!.Config.Clock.AddDays(-randomDays).AddHours(-randomHours).AddMinutes(-randomMinutes);// calculate random open time
            // generate random order properties

            OrderType typeOfTheOrder = (OrderType)s_rand.Next(0, 3);// random order type
            string? description = orderDescriptions[s_rand.Next(orderDescriptions.Length)];// random description from the list
            string customerName = israeliFullNames[s_rand.Next(israeliFullNames.Length)];// random customer name from the list
            string customerPhone = $"0{s_rand.Next(50, 60)}-{s_rand.Next(1000000, 9999999)}";// random Israeli phone number
            double? volume = s_rand.Next(0, 15);//volume between 0 to 15 cubic meters
            double? weightKg = s_rand.Next(0, 60);//weight between 0 to 60 kg
            bool fragile = s_rand.Next(0, 2) == 1;// random fragile
            bool requiresCooling = s_rand.Next(0, 2) == 1;// random requires cooling
            bool hazardousMaterials = s_rand.Next(0, 2) == 1;// random hazardous materials

            int randomAddressIndex = s_rand.Next(addresses.Length);// random address index
            string address = addresses[randomAddressIndex].Address ?? "";// get address
            double latitude = addresses[randomAddressIndex].Latitude;// get latitude
            double longitude = addresses[randomAddressIndex].Longitude;// get longitude

            Order newOrder = new(id, timeOpenOrder, typeOfTheOrder, description, address, longitude,
                latitude, customerName, customerPhone, volume, weightKg, fragile, requiresCooling, hazardousMaterials);// create new order object
            s_dal.Order!.Create(newOrder);/// create order in DAL

        }
    }

    /// <summary>
    /// createsa a new random delivery by using random values for the properties.
    /// </summary>
    private static void CreateDelivery()//create random deliveries
    {
        /// creates a new random delivery by using random values for the properties.

        for (int i = 0; i < 30; i++)
        {
            /// Load fresh data each iteration to get updated deliveries list
            List<DO.Order> allOrders = s_dal!.Order.ReadAll().ToList();
            List<DO.Courier> allCourier = s_dal!.Courier.ReadAll().ToList();
            List<DO.Delivery> allDeliveries = s_dal!.Delivery.ReadAll().ToList();

            /// check if there are available orders and couriers
            if (allOrders.Count == 0 || allCourier.Count == 0)
            {
                Console.WriteLine("Cannot create deliveries: missing orders or couriers.");
                break;
            }

            int id = 0;// delivery id
            int randomNumOrder = s_rand.Next(allOrders.Count);// get random order index
            int orderId = allOrders[randomNumOrder].Id;// get order id

            // Calculate the distance for this order once
            double orderDistance = CalculateDistance(
            allOrders[randomNumOrder].Latitude,
            allOrders[randomNumOrder].Longitude,
            s_dal!.Config.Latitude ?? 31.752141066579878,
            s_dal!.Config.Longitude ?? 35.216817360036586);

            int courierId;
            int randomNumCourier;
            int attempts = 0;
            const int MAX_ATTEMPTS = 100;
            bool isValidCourier;

            do
            {
                randomNumCourier = s_rand.Next(allCourier.Count);
                courierId = allCourier[randomNumCourier].Id;
                attempts++;

                bool distanceOk = !allCourier[randomNumCourier].MaxDistance.HasValue ||
                         allCourier[randomNumCourier].MaxDistance.Value >= orderDistance;
                bool isActive = allCourier[randomNumCourier].IsActive;
                bool hasNoActiveDelivery = !allDeliveries.Any(d => d.CourierId == courierId && d.DeliveryEndTime == null);

                isValidCourier = distanceOk && isActive && hasNoActiveDelivery;
            }
            while (!isValidCourier && attempts < MAX_ATTEMPTS);

            if (!isValidCourier)
            {

                continue;
            }

            Shipping shippingType = allCourier[randomNumCourier].ShippingType;

            /// generate random delivery start time after order open time
            int daysRange = Math.Max(1, (s_dal.Config.Clock - allOrders[randomNumOrder].TimeOpenOrder).Days);
            DateTime deliveryStartTime = allOrders[randomNumOrder].TimeOpenOrder
             .AddDays(s_rand.Next(0, daysRange))
             .AddHours(s_rand.Next(24))
             .AddMinutes(s_rand.Next(60));

            DeliveryCompletion? completionStatus;
            DateTime? deliveryEndTime;

            if (s_rand.Next(0, 10) < 7)
            {
                completionStatus = (DeliveryCompletion)(s_rand.Next(0, 5));
                int endDaysRange = Math.Max(1, (s_dal.Config.Clock - deliveryStartTime).Days);
                deliveryEndTime = deliveryStartTime
               .AddDays(s_rand.Next(0, endDaysRange))
               .AddHours(s_rand.Next(0, 5))
               .AddMinutes(s_rand.Next(0, 60));
            }
            else
            {
                completionStatus = null;
                deliveryEndTime = null;
            }

            double? actualDistance = null;
            var addr = addresses.FirstOrDefault(a => a.Address == allOrders[randomNumOrder].Address);
            if (addr != null)
            {
                actualDistance = (shippingType == Shipping.Leg || shippingType == Shipping.Bike)
                 ? addr.WalkOrBikeDistance
            : addr.DriveDistance;
            }

            Delivery newDelivery = new(id, orderId, courierId, shippingType, deliveryStartTime, actualDistance, completionStatus, deliveryEndTime);
            s_dal.Delivery!.Create(newDelivery);
        }
    }

    /// <summary>
    /// method to initialize the DAL.
    /// </summary>
    /// <param name="dalCourier">variable of courier</param>
    /// <param name="dalOrder">variable of order</param>
    /// <param name="dalDelivery">variable of delivery</param>
    /// <param name="dalConfig">variable of config</param>
    /// <exception cref="NullReferenceException"></exception>
    public static void Do()// main function to initialize the DAL with test data
    {
        ///dal interface with access to Icourier, IOrder, IDelivery and IConfig interfaces.
        //s_dal = dal ?? throw new NullReferenceException("DAL object can not be null!");
        s_dal = DalApi.Factory.Get;

        /// reset configuration and delete all existing data
        Console.WriteLine("Reset Configuration values and List values...");
        s_dal.ResetDB(); /// reset the database, reset courier, order, delivery and config data                       
        Console.WriteLine("Initializing all the lists ...");
        CreateCourier(); /// create random couriers
        CreateOrder(); /// create random orders
        CreateDelivery(); /// create random deliveries
    }
}