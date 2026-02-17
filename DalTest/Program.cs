using Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace DalTest
{
    internal class Program
    {
        /// <summary>
        /// variable to access the Data Access Layer (DAL) implementation with access to Courier, Order, Delivery, and Config operations.
        /// </summary>
        ///static readonly IDal s_dal = new DalList();//stage 2 using Lists

        /// <summary>
        /// variable to access the Data Access Layer (DAL) implementation with access to Courier, Order, Delivery, and Config operations.with XML files.
        /// </summary>
        /// static readonly IDal s_dal = new DalXml(); //stage 3 using XML files

        /// <summary>
        /// variable to access the Data Access Layer with factory method
        /// </summary>
        static readonly IDal s_dal = Factory.Get; //stage 4

        /// <summary>
        /// enumeration for the main menu options.
        /// </summary>
        public enum MainMenu
        {
            Exit = 0,
            ShowCourierMenu = 1,
            ShowOrderMenu = 2,
            ShowDeliveryMenu = 3,
            InitializationAllData = 4,
            ShowALLData = 5,
            ShowConfigMenu = 6,
            ResetConfigAndData = 7
        }

        /// <summary>
        /// enumeration for the entity menu options (Courier, Order, Delivery).
        /// </summary>
        public enum EntityMenu
        {
            Exit = 0,
            Add = 1,
            Read = 2,
            ReadAll = 3,
            Update = 4,
            Delete = 5,
            DeleteAll = 6
        }

        /// <summary>
        /// enumeration for the configuration menu options.
        /// </summary>
        public enum ConfigMenu
        {
            Exit = 0,
            AddMinute = 1,
            AddHour = 2,
            AddDay = 3,
            AddWeek = 4,
            AddMonth = 5,
            AddYear = 6,
            ShowCurrentClock = 7,
            UpdateVariable = 8,
            ShowVariable = 9,
            ResetAllConfig = 10
        }

        /// <summary>
        /// main entry point of the program. Handles user interaction and menu navigation.
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            /// try-catch block to handle exceptions during program execution.

            Console.WriteLine("Welcome to the Delivery Management System!\n");
            showMainMenu(); /// display the main menu
            Enum.TryParse(Console.ReadLine() ?? "0", out MainMenu choice); /// get user choice for main menu

            while (choice != MainMenu.Exit) /// loop until user chooses to exit
            {
                try
                {
                    /// handle user choice for main menu
                    /// handle user choice for main menu
                    switch (choice)
                    {
                        /// display and handle Courier menu
                        case MainMenu.ShowCourierMenu:
                            HandleCourierMenu();
                            break;

                        /// display and handle Order menu
                        case MainMenu.ShowOrderMenu:
                            HandleOrderMenu();
                            break;

                        /// display and handle Delivery menu
                        case MainMenu.ShowDeliveryMenu:
                            HandleDeliveryMenu();
                            break;

                        /// initialize all data
                        case MainMenu.InitializationAllData:
                            initializationAllData();
                            break;

                        /// show all data
                        case MainMenu.ShowALLData:
                            showAllData();
                            break;

                        /// display and handle Config menu
                        case MainMenu.ShowConfigMenu:
                            HandleConfigMenu();
                            break;

                        /// reset configuration and data
                        case MainMenu.ResetConfigAndData:
                            resetConfigAndData();
                            break;

                        /// exit the program
                        case MainMenu.Exit:
                            Console.WriteLine("Exiting...");
                            return;

                        /// handle invalid choice
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }

                }
                catch (Exception ex) /// catch any exceptions and display the error message
                {
                    Console.WriteLine(ex.Message);
                }
                showMainMenu(); /// display main menu again
                Enum.TryParse(Console.ReadLine() ?? "0", out choice); /// get user choice for main menu again
            }
        }

        /// <summary>
        /// display and handle Courier menu
        /// </summary>
        private static void HandleCourierMenu()
        {
            showEntityMenu("Courier"); /// display Courier menu
            Enum.TryParse(Console.ReadLine() ?? "0", out EntityMenu courierChoice); /// get user choice for Courier menu

            /// loop until user chooses to exit Courier menu
            while (courierChoice != EntityMenu.Exit)
            {
                /// handle user choice for Courier menu
                switch (courierChoice)
                {
                    case EntityMenu.Add: /// add a new Courier
                        createCourier();
                        break;

                    case EntityMenu.Read: /// read a Courier by ID
                        printCourier();
                        break;

                    case EntityMenu.ReadAll: /// read all Couriers
                        printAllCouriers();
                        break;

                    case EntityMenu.Update: /// update a Courier
                        updateCourier();
                        break;

                    case EntityMenu.Delete: /// delete a Courier by ID
                        deleteCourier();
                        break;

                    case EntityMenu.DeleteAll: /// delete all Couriers
                        deleteAllCouriers();
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                showEntityMenu("Courier"); /// display Courier menu again
                Enum.TryParse(Console.ReadLine() ?? "0", out courierChoice); /// get user choice for Courier menu again
            }
        }

        /// <summary>
        /// display and handle Order menu
        /// </summary>
        private static void HandleOrderMenu()
        {
            showEntityMenu("Order"); /// display Order menu
            Enum.TryParse(Console.ReadLine() ?? "0", out EntityMenu orderChoice); /// get user choice for Order menu

            /// loop until user chooses to exit Order menu
            while (orderChoice != EntityMenu.Exit)
            {
                /// handle user choice for Order menu
                switch (orderChoice)
                {
                    case EntityMenu.Add: /// add a new Order
                        createOrder();
                        break;

                    case EntityMenu.Read: /// read an Order by ID
                        printOrder();
                        break;

                    case EntityMenu.ReadAll: /// read all Orders
                        printAllOrders();
                        break;

                    case EntityMenu.Update: /// update an Order
                        updateOrder();
                        break;

                    case EntityMenu.Delete: /// delete an Order by ID
                        deleteOrder();
                        break;

                    case EntityMenu.DeleteAll: /// delete all Orders
                        deleteAllOrders();
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                showEntityMenu("Order"); /// display Order menu again
                Enum.TryParse(Console.ReadLine() ?? "0", out orderChoice); /// get user choice for Order menu again
            }
        }

        /// <summary>
        /// display and handle Delivery menu
        /// </summary>
        private static void HandleDeliveryMenu()
        {
            showEntityMenu("Delivery"); /// display Delivery menu
            Enum.TryParse(Console.ReadLine() ?? "0", out EntityMenu deliveryChoice); /// get user choice for Delivery menu

            /// loop until user chooses to exit Delivery menu
            while (deliveryChoice != EntityMenu.Exit)
            {
                /// handle user choice for Delivery menu
                switch (deliveryChoice)
                {
                    case EntityMenu.Add: /// add a new Delivery
                        createDelivery();
                        break;

                    case EntityMenu.Read: /// read a Delivery by ID
                        printDelivery();
                        break;

                    case EntityMenu.ReadAll: /// read all Deliveries
                        printAllDeliveries();
                        break;

                    case EntityMenu.Update: /// update a Delivery
                        updateDelivery();
                        break;

                    case EntityMenu.Delete: /// delete a Delivery by ID
                        deleteDelivery();
                        break;

                    case EntityMenu.DeleteAll: /// delete all Deliveries
                        deleteAllDeliveries();
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                showEntityMenu("Delivery"); /// display Delivery menu again
                Enum.TryParse(Console.ReadLine() ?? "0", out deliveryChoice); /// get user choice for Delivery menu again
            }
        }

        /// <summary>
        /// display and handle Config menu
        /// </summary>
        private static void HandleConfigMenu()
        {
            showConfigMenu(); /// display Config menu
            Enum.TryParse(Console.ReadLine() ?? "0", out ConfigMenu configChoice); /// get user choice for Config menu

            /// loop until user chooses to exit Config menu
            while (configChoice != ConfigMenu.Exit)
            {
                /// handle user choice for Config menu
                switch (configChoice)
                {
                    case ConfigMenu.AddMinute: /// add one minute to the system clock
                        s_dal.Config.Clock = s_dal.Config.Clock.AddMinutes(1);
                        Console.WriteLine($"Clock updated to: {s_dal.Config.Clock}");
                        break;

                    case ConfigMenu.AddHour: /// add one hour to the system clock
                        s_dal.Config.Clock = s_dal.Config.Clock.AddHours(1);
                        Console.WriteLine($"Clock updated to: {s_dal.Config.Clock}");
                        break;

                    case ConfigMenu.AddDay: /// add one day to the system clock
                        s_dal.Config.Clock = s_dal.Config.Clock.AddDays(1);
                        Console.WriteLine($"Clock updated to: {s_dal.Config.Clock}");
                        break;

                    case ConfigMenu.AddWeek: /// add one week to the system clock
                        s_dal.Config.Clock = s_dal.Config.Clock.AddDays(7);
                        Console.WriteLine($"Clock updated to: {s_dal.Config.Clock}");
                        break;

                    case ConfigMenu.AddMonth: /// add one month to the system clock
                        s_dal.Config.Clock = s_dal.Config.Clock.AddMonths(1);
                        Console.WriteLine($"Clock updated to: {s_dal.Config.Clock}");
                        break;

                    case ConfigMenu.AddYear: /// add one year to the system clock
                        s_dal.Config.Clock = s_dal.Config.Clock.AddYears(1);
                        Console.WriteLine($"Clock updated to: {s_dal.Config.Clock}");
                        break;

                    case ConfigMenu.ShowCurrentClock: /// show the current system clock
                        Console.WriteLine($"Current Clock: {s_dal.Config.Clock}");
                        break;

                    case ConfigMenu.UpdateVariable: /// update a configuration variable
                        updateVariable();
                        break;

                    case ConfigMenu.ShowVariable: /// show a configuration variable
                        showVariable();
                        Console.WriteLine(" ");
                        break;

                    case ConfigMenu.ResetAllConfig: /// reset all configuration to default values
                        s_dal.Config.Reset();
                        Console.WriteLine("All configuration reset to default values.");
                        break;

                    case ConfigMenu.Exit: /// exit Config menu
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                showConfigMenu(); /// display Config menu again
                Enum.TryParse(Console.ReadLine() ?? "0", out configChoice); /// get user choice for Config menu again
            }
        }

        /// <summary>
        /// method to display the main menu options.
        /// </summary>
        private static void showMainMenu()
        {
            ///print main menu options
            Console.WriteLine("Main Menu:");
            Console.WriteLine("1. Show Courier Menu");
            Console.WriteLine("2. Show Order Menu");
            Console.WriteLine("3. Show Delivery Menu");
            Console.WriteLine("4. Initialization All Data");
            Console.WriteLine("5. Show All Data");
            Console.WriteLine("6. Show Config Menu");
            Console.WriteLine("7. Reset Config And Data");
            Console.WriteLine("0. Exit");
        }

        /// <summary>
        /// method to display the entity menu options (Courier, Order, Delivery).
        /// </summary>
        /// <param name="entityName">string of the entity name</param>
        private static void showEntityMenu(string entityName)
        {
            ///print entity menu options
            Console.WriteLine($"{entityName} Menu:");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Read");
            Console.WriteLine("3. Read All");
            Console.WriteLine("4. Update");
            Console.WriteLine("5. Delete");
            Console.WriteLine("6. Delete All");
            Console.WriteLine("0. Exit");
        }

        /// <summary>
        /// method to initialize all data in the system.
        /// </summary>
        private static void initializationAllData()
        {
            ///call the Initialization class to populate data
            Initialization.Do();

        }

        /// <summary>
        /// method to reset configuration and delete all existing data.
        /// </summary>
        private static void resetConfigAndData()
        {
            ///reset configuration and delete all existing data
            s_dal.Courier.DeleteAll();
            s_dal.Order.DeleteAll();
            s_dal.Delivery.DeleteAll();
            s_dal.Config.Reset();
        }

        /// <summary>
        /// method to show all data: couriers, orders, and deliveries.
        /// </summary>
        private static void showAllData()
        {
            ///call methods to print all couriers
            Console.WriteLine("Couriers:");
            printAllCouriers();

            ///call methods to print all orders
            Console.WriteLine("\nOrders:");
            printAllOrders();

            ///call methods to print all deliveries
            Console.WriteLine("\nDeliveries:");
            printAllDeliveries();
        }

        /// <summary>
        /// method to display the configuration menu options.
        /// </summary>
        private static void showConfigMenu()
        {
            ///print configuration menu options
            Console.WriteLine("Config Menu:");
            Console.WriteLine("1. Add Minute");
            Console.WriteLine("2. Add Hour");
            Console.WriteLine("3. Add Day");
            Console.WriteLine("4. Add Week");
            Console.WriteLine("5. Add Month");
            Console.WriteLine("6. Add Year");
            Console.WriteLine("7. Show Current Clock");
            Console.WriteLine("8. Update Variable");
            Console.WriteLine("9. Show Variable");
            Console.WriteLine("10. Reset All Config");
            Console.WriteLine("0. Exit");
        }

        /// <summary>
        /// method to create a new order by gathering user input and validating it.
        /// </summary>
        private static void createCourier()
        {
            ///try-catch block to handle exceptions during courier creation
            try
            {
                Console.WriteLine("Enter Courier Details:\n");
                ///get and validate courier ID input
                Console.WriteLine("Enter Id: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    throw new InvalidInputException("Invalid Id input."); /// throw exception for invalid input
                }

                ///get and validate TimeStartWork input
                Console.WriteLine("Enter TimeStartWork (dd/MM/yyyy HH:mm): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime timeStartWork))
                {
                    throw new InvalidInputException("Invalid TimeStartWork input.");
                }

                ///get the name of the courier
                Console.WriteLine("Enter Name: ");
                string name = Console.ReadLine()!;

                ///get the phone number of the courier
                Console.WriteLine("Enter Phone: ");
                string phone = Console.ReadLine()!;

                ///get the email of the courier
                Console.WriteLine("Enter Email: ");
                string email = Console.ReadLine()!;

                ///get the password of the courier
                Console.WriteLine("Enter Password: ");
                string password = Console.ReadLine()!;

                ///get and validate IsActive input
                Console.WriteLine("IsActive: ");
                if (!bool.TryParse(Console.ReadLine(), out bool isActive))
                {
                    throw new InvalidInputException("Invalid IsActive input."); /// throw exception for invalid input
                }

                ///get and validate MaxDistance input
                Console.WriteLine("Enter MaxDistance (leave blank for null): ");
                string? input = Console.ReadLine();

                ///parse MaxDistance input or set to null if blank
                double? maxDistance = string.IsNullOrWhiteSpace(input)
                    ? null
                          : double.TryParse(input, out double parsedMax)
                                ? parsedMax
                                    : throw new InvalidInputException("Invalid number format.");

                ///get and validate ShippingType input
                Console.WriteLine("Select Delivery Type:");
                Console.WriteLine("0 - Motorcycle");
                Console.WriteLine("1 - Car");
                Console.WriteLine("2 - Bike");
                Console.WriteLine("3 - Foot");
                ///parse ShippingType input
                if (!int.TryParse(Console.ReadLine(), out int shippingTypeInput) || shippingTypeInput < 0 || shippingTypeInput > 3)
                {
                    throw new InvalidInputException("Invalid Shipping Type input."); /// throw exception for invalid input
                }
                Shipping shippingType = (Shipping)shippingTypeInput;

                ///create new Courier object with provided details
                var newCourier = new Courier(id, timeStartWork, name, phone, email, password, isActive, maxDistance, shippingType);

                ///call DAL to create the new courier
                s_dal.Courier!.Create(newCourier);
                Console.WriteLine("Courier created successfully.");
            }
            ///catch block to handle exceptions and display error messages
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }

        /// <summary>
        /// method to create a new order by gathering user input and validating it.
        /// </summary>
        private static void createOrder()
        {
            ///try-catch block to handle exceptions during order creation
            try
            {
                Console.WriteLine("Enter Order Details:\n");
                int id = 0; ///initialize order ID
                DateTime timeOpenOrder = s_dal.Config.Clock; ///set order open time to current system clock

                ///get and validate OrderType input
                Console.WriteLine("Enter type of order");
                Console.WriteLine("to Private enter 0 or Business enter 1 or Wholesale enter 2");
                if (!int.TryParse(Console.ReadLine(), out int orderTypeInput) || orderTypeInput < 0 || orderTypeInput > 2)
                {
                    throw new InvalidInputException("Invalid Order Type input."); /// throw exception for invalid input
                }
                OrderType orderType = (OrderType)orderTypeInput;

                ///get optional description input
                Console.WriteLine("Enter Description: ");
                string? description = Console.ReadLine();

                ///get and validate address input
                Console.WriteLine("Enter Address: ");
                string address = Console.ReadLine() ?? throw new DO.InvalidInputException("Invalid address value");

                ///get and validate longitude input
                Console.WriteLine("Enter Longitude: ");
                double? longitude = double.TryParse(Console.ReadLine(), out double lon)
                    ? lon
                    : throw new InvalidInputException("Invalid longitude value."); /// throw exception for invalid input

                ///get and validate latitude input
                Console.WriteLine("Enter Latitude: ");
                double? latitude = double.TryParse(Console.ReadLine(), out double lat)
                    ? lat
                    : throw new InvalidInputException("Invalid latitude value."); /// throw exception for invalid input

                ///get and validate customer name input
                Console.WriteLine("Enter CustomerName: ");
                string customerName = Console.ReadLine() ?? throw new DO.InvalidInputException("Invalid customer name value");

                ///get and validate customer phone input
                Console.WriteLine("Enter CustomerPhone: ");
                string customerPhone = Console.ReadLine() ?? throw new DO.InvalidInputException("Invalid customer phone value");

                ///get and validate volume input
                Console.WriteLine("Enter Volume: ");
                double? volume = (Console.ReadLine() is string volStr && volStr.Length > 0)
                    ? (double.TryParse(volStr, out double vol)
                        ? vol
                        : throw new InvalidInputException("Invalid volume value.")) /// throw exception for invalid input
                    : null;

                ///get and validate weight input
                Console.WriteLine("Enter WeightKg: ");
                double? weightKg = (Console.ReadLine() is string wStr && wStr.Length > 0)
                    ? (double.TryParse(wStr, out double w)
                        ? w
                        : throw new InvalidInputException("Invalid weight value.")) /// throw exception for invalid input
                    : null;

                ///get and validate fragile input
                Console.WriteLine("Fragile: ");
                if (!bool.TryParse(Console.ReadLine(), out bool fragile))
                {
                    throw new InvalidInputException("Invalid Fragile input."); /// throw exception for invalid input
                }

                ///get and validate requires cooling input
                Console.WriteLine("RequiresCooling: ");
                if (!bool.TryParse(Console.ReadLine(), out bool requiresCooling))
                {
                    throw new InvalidInputException("Invalid RequiresCooling input."); /// throw exception for invalid input
                }

                ///get and validate hazardous materials input
                Console.WriteLine("HazardousMaterials: ");
                if (!bool.TryParse(Console.ReadLine(), out bool hazardousMaterials))
                {
                    throw new InvalidInputException("Invalid HazardousMaterials input."); /// throw exception for invalid input
                }

                ///create new Order object with provided details
                var newOrder = new Order(id, timeOpenOrder)
                {
                    TypeOfTheOrder = orderType,
                    Description = description,
                    Address = address,
                    Longitude = longitude ?? 0,
                    Latitude = latitude ?? 0,
                    CustomerName = customerName,
                    CustomerPhone = customerPhone,
                    Volume = volume,
                    WeightKg = weightKg,
                    Fragile = fragile,
                    RequiresCooling = requiresCooling,
                    HazardousMaterials = hazardousMaterials
                };

                s_dal.Order!.Create(newOrder); ///call DAL to create the new order
                Console.WriteLine("Order created successfully."); ///display success message
            }
            ///catch block to handle exceptions and display error messages
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }

        /// <summary>
        /// method to create a new delivery by gathering user input and validating it.
        /// </summary>
        private static void createDelivery()
        {
            ///try-catch block to handle exceptions during delivery creation
            try
            {
                Console.WriteLine("Enter Delivery Details:\n");
                int id = 0; ///initialize delivery ID

                ///get and validate OrderId input
                Console.WriteLine("Enter OrderId: ");
                if (!int.TryParse(Console.ReadLine(), out int orderId))
                    throw new InvalidInputException("Invalid OrderId input."); /// throw exception for invalid input
                                                                               ///check if the order exists
                Order? order = s_dal.Order.Read(orderId);
                if (order is null)
                    throw new DalDoesNotExistException($"Order with Id {orderId} does not exist."); /// throw exception if order does not exist

                ///get and validate CourierId input
                Console.WriteLine("Enter CourierId: ");
                if (!int.TryParse(Console.ReadLine(), out int courierId))
                    throw new InvalidInputException("Invalid CourierId input."); /// throw exception for invalid input
                                                                                 ///check if the courier exists
                if (s_dal.Courier!.Read(courierId) is null)
                    throw new DalDoesNotExistException($"Courier with Id {courierId} does not exist.");

                ///get and validate ShippingType input
                Console.WriteLine("Select Shipping Type:");
                Console.WriteLine("0 - Motorcycle");
                Console.WriteLine("1 - Car");
                Console.WriteLine("2 - Bike");
                Console.WriteLine("3 - Foot");
                if (!int.TryParse(Console.ReadLine(), out int shippingInput) || shippingInput < 0 || shippingInput > 3)
                    throw new InvalidInputException("Invalid Shipping Type input."); /// throw exception for invalid input
                Shipping shippingType = (Shipping)shippingInput;

                ///set delivery start time to current system clock
                DateTime deliveryStartTime = s_dal.Config.Clock;

                ///calculate actual distance between company and customer
                double actualDistance = Initialization.CalculateDistance(order.Latitude, order.Longitude, s_dal?.Config?.Latitude ?? 0, s_dal?.Config?.Longitude ?? 0);

                ///initialize completion status and delivery end time to null
                DeliveryCompletion? completionStatus = null;
                DateTime? deliveryEndTime = null;
                ///create new Delivery object with provided details
                var newDelivery = new Delivery(
                    id,
                    orderId,
                    courierId,
                    shippingType,
                    deliveryStartTime,
                    actualDistance,
                    completionStatus,
                    deliveryEndTime
                );

                s_dal?.Delivery?.Create(newDelivery); ///call DAL to create the new delivery
                Console.WriteLine("Delivery created successfully."); ///display success message
            }
            ///catch block to handle exceptions and display error messages
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }

        /// <summary>
        /// method to read and print a courier by its ID.
        /// </summary>
        /// <exception cref="Exception">exceptions for invalid inputs or if the courier does not exist</exception>
        private static void printCourier()
        {
            ///get and validate courier ID input
            Console.WriteLine("Enter Courier Id to read: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                throw new InvalidInputException("Invalid Id input."); /// throw exception for invalid input
            }

            ///read the courier from DAL
            Courier? courier = s_dal.Courier!.Read(id);
            if (courier is null)
            {
                throw new DalDoesNotExistException($"Courier with Id {id} does not exist."); /// throw exception if courier does not exist
            }
            ///print the courier details
            Console.WriteLine(courier);
        }

        /// <summary>
        /// method to read and print an order by its ID.
        /// </summary>
        /// <exception cref="Exception">exceptions for invalid inputs or if the order does not exist</exception>
        private static void printOrder()
        {
            ///get and validate order ID input
            Console.WriteLine("Enter Order Id to read: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                throw new InvalidInputException("Invalid Id input."); /// throw exception for invalid input
            }
            ///read the order from DAL
            Order? order = s_dal.Order!.Read(id);
            if (order is null)
            {
                throw new DalDoesNotExistException($"Order with Id {id} does not exist."); /// throw exception if order does not exist
            }
            ///print the order details
            Console.WriteLine(order);
        }

        /// <summary>
        /// method to read and print a delivery by its ID.
        /// </summary>
        /// <exception cref="Exception">exceptions for invalid inputs or if the delivery does not exist</exception>
        private static void printDelivery()
        {
            ///get and validate delivery ID input
            Console.WriteLine("Enter Delivery Id to read: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                throw new InvalidInputException("Invalid Id input."); /// throw exception for invalid input
            }
            ///read the delivery from DAL
            Delivery? delivery = s_dal.Delivery!.Read(id);
            if (delivery is null)
            {
                throw new DalDoesNotExistException($"Delivery with Id {id} does not exist."); /// throw exception if delivery does not exist
            }
            ///print the delivery details
            Console.WriteLine(delivery);
        }

        /// <summary>
        /// method to read and print all couriers.
        /// </summary>
        private static void printAllCouriers()
        {
            ///read all couriers from DAL
            List<Courier> couriers = s_dal.Courier!.ReadAll().ToList();
            ///print each courier's details
            foreach (var courier in couriers)
            {
                Console.WriteLine(courier); ///print courier details
            }
        }

        /// <summary>
        /// method to read and print all orders.
        /// </summary>
        private static void printAllOrders()
        {
            ///read all orders from DAL
            List<Order> orders = s_dal.Order!.ReadAll().ToList();
            ///print each order's details
            foreach (var order in orders)
            {
                Console.WriteLine(order); ///print order details
            }
        }

        /// <summary>
        /// method to read and print all deliveries.
        /// </summary>
        private static void printAllDeliveries()

        {
            ///read all deliveries from DAL
            List<Delivery> deliveries = s_dal!.Delivery.ReadAll().ToList();
            ///print each delivery's details
            foreach (var delivery in deliveries)
            {
                Console.WriteLine(delivery); ///print delivery details
            }
        }

        /// <summary>
        /// method to update an existing courier by gathering user input and validating it.
        /// </summary>
        private static void updateCourier()
        {
            ///try-catch block to handle exceptions during courier update
            try
            {
                ///get and validate courier ID input
                Console.WriteLine("Enter Courier Id to update: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    throw new InvalidInputException("Invalid Id input."); /// throw exception for invalid input
                }

                ///fetch the existing courier from DAL
                Courier? courier = s_dal!.Courier.Read(id);
                if (courier is null)
                {
                    throw new DalDoesNotExistException($"Courier with Id {id} does not exist."); /// throw exception if courier does not exist
                }

                ///gather updated courier details from user
                Console.WriteLine("Enter Courier Details:\n");
                ///get and validate courier ID input
                Console.WriteLine("Enter Id: ");
                if (!int.TryParse(Console.ReadLine(), out int idCourier))
                {
                    throw new InvalidInputException("Invalid Id input."); /// throw exception for invalid input
                }

                ///get and validate TimeStartWork input
                Console.WriteLine("Enter TimeStartWork (dd/MM/yyyy HH:mm): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime timeStartWork))
                {
                    throw new InvalidInputException("Invalid TimeStartWork input."); /// throw exception for invalid input
                }

                /// get the name of the courier
                Console.WriteLine("Enter Name: ");
                string? name = Console.ReadLine();

                /// get the phone number of the courier
                Console.WriteLine("Enter Phone: ");
                string? phone = Console.ReadLine();

                /// get the email of the courier
                Console.WriteLine("Enter Email: ");
                string? email = Console.ReadLine();

                /// get the password of the courier
                Console.WriteLine("Enter Password: ");
                string? password = Console.ReadLine();

                /// get and validate IsActive input
                Console.WriteLine("IsActive: ");
                if (!bool.TryParse(Console.ReadLine(), out bool isActive))
                {
                    throw new InvalidInputException("Invalid IsActive input."); /// throw exception for invalid input
                }

                /// get and validate MaxDistance input
                Console.WriteLine("Enter MaxDistance (leave blank for null): ");
                string? input = Console.ReadLine();

                /// parse MaxDistance input or set to null if blank
                double? maxDistance = string.IsNullOrWhiteSpace(input)
                    ? null
                          : double.TryParse(input, out double parsedMax)
                                ? parsedMax
                                    : throw new InvalidInputException("Invalid number format."); /// throw exception for invalid input

                /// get and validate ShippingType input
                Console.WriteLine("Select Delivery Type:");
                Console.WriteLine("0 - Motorcycle");
                Console.WriteLine("1 - Car");
                Console.WriteLine("2 - Bike");
                Console.WriteLine("3 - Foot");
                if (!int.TryParse(Console.ReadLine(), out int shippingTypeInput) || shippingTypeInput < 0 || shippingTypeInput > 3)
                {
                    throw new InvalidInputException("Invalid Shipping Type input."); /// throw exception for invalid input
                }
                Shipping shippingType = (Shipping)shippingTypeInput;

                ///create updated Courier object with provided details
                var newCourier = new Courier
                (
                    id,
                    timeStartWork,
                    name ?? "",
                    phone ?? "",
                    email ?? "",
                    password ?? "",
                    isActive,
                    maxDistance,
                    shippingType
                );

                ///call DAL to update the courier
                s_dal.Courier.Update(newCourier);
                Console.WriteLine("Courier updated successfully.");
            }
            ///catch block to handle exceptions and display error messages
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }

        /// <summary>
        /// method to update an existing order by gathering user input and validating it.
        /// </summary>
        private static void updateOrder()
        {
            ///try-catch block to handle exceptions during order update
            try
            {
                /// get and validate order ID input
                Console.WriteLine("Enter Order Id to update: ");
                if (!int.TryParse(Console.ReadLine(), out int orderId))
                {
                    throw new InvalidInputException("Invalid Order Id input."); /// throw exception for invalid input
                }

                ///fetch the existing order from DAL
                Order? order = s_dal.Order!.Read(orderId);
                if (order is null)
                {
                    throw new DalDoesNotExistException($"Order with Id {orderId} does not exist."); /// throw exception if order does not exist
                }

                ///gather updated order details from user
                Console.WriteLine("Enter Order Details:\n");

                /// get and validate OrderType input
                DateTime timeOpenOrder = s_dal.Config.Clock;

                /// get and validate OrderType input
                Console.WriteLine("Enter type of order");
                Console.WriteLine("to Private enter 0 or Business enter 1 or Wholesale enter 2");
                if (!int.TryParse(Console.ReadLine(), out int orderTypeInput) || orderTypeInput < 0 || orderTypeInput > 2)
                {
                    throw new InvalidInputException("Invalid Order Type input."); /// throw exception for invalid input
                }
                OrderType orderType = (OrderType)orderTypeInput;

                /// get description input
                Console.WriteLine("Enter Description: ");
                string? description = Console.ReadLine();

                /// get and validate address input
                Console.WriteLine("Enter Address: ");
                string? address = Console.ReadLine() ?? throw new DO.InvalidInputException("address cannot be null");

                /// get and validate longitude input
                Console.WriteLine("Enter Longitude: ");
                double? longitude = double.TryParse(Console.ReadLine(), out double lon)
                    ? lon
                    : throw new InvalidInputException("Invalid longitude value."); /// throw exception for invalid input

                /// get and validate latitude input
                Console.WriteLine("Enter Latitude: ");
                double? latitude = double.TryParse(Console.ReadLine(), out double lat)
                    ? lat
                    : throw new InvalidInputException("Invalid latitude value."); /// throw exception for invalid input

                /// get and validate customer name input
                Console.WriteLine("Enter CustomerName: ");
                string? customerName = Console.ReadLine();

                /// get and validate customer phone input
                Console.WriteLine("Enter CustomerPhone: ");
                string? customerPhone = Console.ReadLine();

                /// get and validate volume input
                Console.WriteLine("Enter Volume: ");
                double? volume = (Console.ReadLine() is string volStr && volStr.Length > 0)
                    ? (double.TryParse(volStr, out double vol)
                        ? vol
                        : throw new InvalidInputException("Invalid volume value.")) /// throw exception for invalid input
                    : null;

                /// get and validate weight input
                Console.WriteLine("Enter WeightKg: ");
                double? weightKg = (Console.ReadLine() is string wStr && wStr.Length > 0)
                    ? (double.TryParse(wStr, out double w)
                        ? w
                        : throw new InvalidInputException("Invalid weight value.")) /// throw exception for invalid input
                    : null;

                /// get and validate fragile input
                Console.WriteLine("Fragile: ");
                if (!bool.TryParse(Console.ReadLine(), out bool fragile))
                {
                    throw new InvalidInputException("Invalid Fragile input."); ///  throw exception for invalid input
                }

                /// get and validate requires cooling input
                Console.WriteLine("RequiresCooling: ");
                if (!bool.TryParse(Console.ReadLine(), out bool requiresCooling))
                {
                    throw new InvalidInputException("Invalid RequiresCooling input."); /// throw exception for invalid input
                }

                /// get and validate hazardous materials input
                Console.WriteLine("HazardousMaterials: ");
                if (!bool.TryParse(Console.ReadLine(), out bool hazardousMaterials))
                {
                    throw new InvalidInputException("Invalid HazardousMaterials input."); /// throw exception for invalid input
                }

                /// create updated Order object with provided details
                var newOrder = new Order(orderId, timeOpenOrder)
                {
                    TypeOfTheOrder = orderType,
                    Description = description,
                    Address = address ?? throw new DO.InvalidInputException("address cannot be null"),
                    Longitude = longitude ?? 0,
                    Latitude = latitude ?? 0,
                    CustomerName = customerName ?? throw new DO.InvalidInputException("customer name cannot be null"),
                    CustomerPhone = customerPhone ?? throw new DO.InvalidInputException("customer phone cannot be null"),
                    Volume = volume,
                    WeightKg = weightKg,
                    Fragile = fragile,
                    RequiresCooling = requiresCooling,
                    HazardousMaterials = hazardousMaterials
                };
                /// call DAL to update the order
                s_dal.Order.Update(newOrder);
                Console.WriteLine("Order updated successfully.");
            }
            /// catch block to handle exceptions and display error messages
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }

        /// <summary>
        /// method to update an existing delivery by gathering user input and validating it.
        /// </summary>
        private static void updateDelivery()
        {
            ///try-catch block to handle exceptions during delivery update
            try
            {
                /// get and validate delivery ID input
                Console.WriteLine("Enter Delivery ID: ");
                if (!int.TryParse(Console.ReadLine(), out int deliveryId))
                {
                    throw new InvalidInputException("Invalid Delivery ID.");/// throw exception for invalid input
                }

                ///fetch the existing delivery from DAL
                if (s_dal.Delivery.Read(deliveryId) is null)
                {
                    throw new DalDoesNotExistException($"Delivery with Id {deliveryId} does not exist."); /// throw exception if delivery does not exist
                }

                ///gather updated delivery details from user
                Console.WriteLine("Enter Delivery Details:\n");

                /// get and validate OrderId input
                Console.WriteLine("Enter OrderId: ");
                if (!int.TryParse(Console.ReadLine(), out int orderId))
                    throw new InvalidInputException("Invalid OrderId input."); /// throw exception for invalid input
                                                                               ///check if the order exists
                Order? order = s_dal.Order.Read(orderId);
                if (order is null)
                    throw new DalDoesNotExistException($"Order with Id {orderId} does not exist."); /// throw exception if order does not exist

                /// get and validate CourierId input
                Console.WriteLine("Enter CourierId: ");
                if (!int.TryParse(Console.ReadLine(), out int courierId))
                    throw new InvalidInputException("Invalid CourierId input.");

                ///check if the courier exists
                if (s_dal.Courier!.Read(courierId) is null)
                    throw new DalDoesNotExistException($"Courier with Id {courierId} does not exist.");

                /// get and validate ShippingType input
                Console.WriteLine("Select Shipping Type:");
                Console.WriteLine("0 - Motorcycle");
                Console.WriteLine("1 - Car");
                Console.WriteLine("2 - Bike");
                Console.WriteLine("3 - Foot");
                if (!int.TryParse(Console.ReadLine(), out int shippingInput) || shippingInput < 0 || shippingInput > 3)
                    throw new InvalidInputException("Invalid Shipping Type input."); /// throw exception for invalid input
                Shipping shippingType = (Shipping)shippingInput;

                ///set delivery start time to current system clock
                DateTime deliveryStartTime = s_dal.Config.Clock;

                ///calculate actual distance between company and customer
                double actualDistance = Initialization.CalculateDistance(order.Latitude, order.Longitude, s_dal.Config.Latitude ?? 0, s_dal.Config.Longitude ?? 0);

                ///initialize completion status and delivery end time to null
                DeliveryCompletion? completionStatus = null;
                DateTime? deliveryEndTime = null;
                ///create updated Delivery object with provided details
                var newDelivery = new Delivery(
                    deliveryId,
                    orderId,
                    courierId,
                    shippingType,
                    deliveryStartTime,
                    actualDistance,
                    completionStatus,
                    deliveryEndTime
                );
                /// call DAL to update the delivery
                s_dal.Delivery.Update(newDelivery);
                Console.WriteLine("Delivery updated successfully.");
            }
            /// catch block to handle exceptions and display error messages
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }

        /// <summary>
        /// method to delete a courier by its ID.
        /// </summary>
        /// <exception cref="Exception">exceptions for invalid inputs</exception>
        private static void deleteCourier()
        {
            ///try catch block to handle exceptions during courier deletion
            try
            {
                /// get and validate courier ID input
                Console.WriteLine("Enter Courier Id to delete: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    throw new InvalidInputException("Invalid Id input."); /// throw exception for invalid input
                }
                /// call DAL to delete the courier
                s_dal.Courier!.Delete(id);
                Console.WriteLine("Courier deleted successfully.");
            }
            /// catch block to handle exceptions and display error messages
            catch (Exception ex)
            {
                throw new InvalidInputException($"Exception: {ex.Message}");
            }
        }

        /// <summary>
        /// method to delete an order by its ID.
        /// </summary>
        /// <exception cref="Exception">exceptions for invalid inputs</exception>
        private static void deleteOrder()
        {
            ///try catch block to handle exceptions during order deletion
            try
            {
                /// get and validate order ID input
                Console.WriteLine("Enter Order Id to delete: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    throw new InvalidInputException("Invalid Id input."); /// throw exception for invalid input
                }
                /// call DAL to delete the order
                s_dal.Order!.Delete(id);
                Console.WriteLine("Order deleted successfully.");
            }
            /// catch block to handle exceptions and display error messages
            catch (Exception ex)
            {
                throw new InvalidInputException($"Exception: {ex.Message}");
            }
        }

        /// <summary>
        /// method to delete a delivery by its ID.
        /// </summary>
        /// <exception cref="Exception">exceptions for invalid inputs</exception>
        private static void deleteDelivery()
        {
            ///try catch block to handle exceptions during delivery deletion
            try
            {
                /// get and validate delivery ID input
                Console.WriteLine("Enter Delivery Id to delete: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    throw new InvalidInputException("Invalid Id input."); /// throw exception for invalid input
                }
                /// call DAL to delete the delivery
                s_dal.Delivery!.Delete(id);
                Console.WriteLine("Delivery deleted successfully.");
            }
            /// catch block to handle exceptions and display error messages
            catch (Exception ex)
            {
                throw new InvalidInputException($"Exception: {ex.Message}");
            }
        }

        /// <summary>
        /// method to delete all couriers.
        /// </summary>
        private static void deleteAllCouriers()
        {
            /// call DAL to delete all couriers
            s_dal.Courier!.DeleteAll();
            Console.WriteLine("All couriers deleted successfully.");
        }

        /// <summary>
        /// method to delete all orders.
        /// </summary>
        private static void deleteAllOrders()
        {
            /// call DAL to delete all orders
            s_dal.Order.DeleteAll();
            Console.WriteLine("All orders deleted successfully.");
        }

        /// <summary>
        /// method to delete all deliveries.
        /// </summary>
        private static void deleteAllDeliveries()
        {
            /// call DAL to delete all deliveries
            s_dal!.Delivery.DeleteAll();
            Console.WriteLine("All deliveries deleted successfully.");
        }

        /// <summary>
        /// method to update a configuration variable by gathering user input and validating it.
        /// </summary>
        private static void updateVariable()
        {
            ///try-catch block to handle exceptions during configuration update
            try
            {
                ///display configuration variable options
                Console.WriteLine("Select configuration variable to update:");
                Console.WriteLine("1. Clock (dd/MM/yyyy HH:mm)");
                Console.WriteLine("2. ManagerId");
                Console.WriteLine("3. ManagerPassword");
                Console.WriteLine("4. CompanyAddress");
                Console.WriteLine("5. Latitude");
                Console.WriteLine("6. Longitude");
                Console.WriteLine("7. MaximumAirDistance");
                Console.WriteLine("8. AverageCarSpeed");
                Console.WriteLine("9. AverageMotorcycleSpeed");
                Console.WriteLine("10. AverageBikeSpeed");
                Console.WriteLine("11. AverageLegSpeed");
                Console.WriteLine("12. MaximumDeliveryTimeRange");
                Console.WriteLine("13. RiskRange");
                Console.WriteLine("14. InactivityTimeRange");

                /// get and validate user choice input
                if (!int.TryParse(Console.ReadLine(), out int choice))
                    throw new InvalidInputException("Invalid choice."); /// throw exception for invalid input

                ///update the selected configuration variable based on user choice
                switch (choice)
                {
                    ///update Clock variable
                    case 1:
                        /// get and validate new Clock value input
                        Console.Write("Enter new Clock value (dd/MM/yyyy HH:mm): ");
                        if (!DateTime.TryParse(Console.ReadLine(), out DateTime newClock))
                            throw new InvalidInputException("Invalid datetime format."); /// throw exception for invalid input
                        s_dal!.Config.Clock = newClock;
                        break;
                    ///update ManagerId variable
                    case 2:
                        /// get and validate new ManagerId value input
                        Console.Write("Enter ManagerId: ");
                        if (!int.TryParse(Console.ReadLine(), out int managerId))
                            throw new InvalidInputException("Invalid ManagerId."); /// throw exception for invalid input
                        s_dal.Config.ManagerId = managerId;
                        break;
                    ///update ManagerPassword variable
                    case 3:
                        /// get new ManagerPassword value input
                        Console.Write("Enter ManagerPassword: ");
                        s_dal!.Config.ManagerPassword = Console.ReadLine() ?? string.Empty; /// set to empty string if null
                        break;
                    ///update CompanyAddress variable
                    case 4:
                        Console.Write("Enter CompanyAddress (leave blank for null): ");
                        string? addr = Console.ReadLine();
                        s_dal.Config.CompanyAddress = string.IsNullOrWhiteSpace(addr) ? null : addr; /// set to null if blank
                        break;
                    case 5:
                        /// get and validate new Latitude value input
                        Console.Write("Enter Latitude (leave blank for null): ");
                        {
                            string? v = Console.ReadLine();
                            s_dal!.Config.Latitude = string.IsNullOrWhiteSpace(v) ? null /// set to null if blank
                                : (double.TryParse(v, out double d) ? d : throw new InvalidInputException("Invalid latitude.")); /// throw exception for invalid input
                        }
                        break;
                    ///update Longitude variable
                    case 6:
                        Console.Write("Enter Longitude (leave blank for null): ");
                        {
                            string? v = Console.ReadLine();
                            s_dal!.Config.Longitude = string.IsNullOrWhiteSpace(v) ? null /// set to null if blank
                                : (double.TryParse(v, out double d) ? d : throw new InvalidInputException("Invalid longitude.")); /// throw exception for invalid input
                        }
                        break;
                    ///update MaximumAirDistance variable
                    case 7:
                        /// get and validate new MaximumAirDistance value input
                        Console.Write("Enter MaximumAirDistance (leave blank for null): ");
                        {
                            string? v = Console.ReadLine();
                            s_dal!.Config.MaximumAirDistance = string.IsNullOrWhiteSpace(v) ? null /// set to null if blank
                                : (double.TryParse(v, out double d) ? d : throw new InvalidInputException("Invalid number.")); /// throw exception for invalid input
                        }
                        break;
                    ///update AverageCarSpeed variable
                    case 8:
                        Console.Write("Enter AverageCarSpeed: ");
                        if (!double.TryParse(Console.ReadLine(), out double carSpeed))
                            throw new InvalidInputException("Invalid number."); /// throw exception for invalid input
                        s_dal!.Config.AverageCarSpeed = carSpeed;
                        break;
                    ///update AverageMotorcycleSpeed variable
                    case 9:
                        Console.Write("Enter AverageMotorcycleSpeed: ");
                        if (!double.TryParse(Console.ReadLine(), out double motoSpeed))
                            throw new InvalidInputException("Invalid number."); /// throw exception for invalid input
                        s_dal!.Config.AverageMotorcycleSpeed = motoSpeed;
                        break;
                    ///update AverageBikeSpeed variable
                    case 10:
                        Console.Write("Enter AverageBikeSpeed: ");
                        if (!double.TryParse(Console.ReadLine(), out double bikeSpeed))
                            throw new InvalidInputException("Invalid number."); /// throw exception for invalid input
                        s_dal!.Config.AverageBikeSpeed = bikeSpeed;
                        break;
                    ///update AverageLegSpeed variable
                    case 11:
                        Console.Write("Enter AverageLegSpeed: ");
                        if (!double.TryParse(Console.ReadLine(), out double legSpeed))
                            throw new InvalidInputException("Invalid number."); /// throw exception for invalid input
                        s_dal!.Config.AverageLegSpeed = legSpeed;
                        break;
                    ///update MaximumDeliveryTimeRange variable
                    case 12:
                        Console.Write("Enter MaximumDeliveryTimeRange: ");
                        if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan maxRange))
                            throw new InvalidInputException("Invalid TimeSpan."); /// throw exception for invalid input
                        s_dal!.Config.MaximumDeliveryTimeRange = maxRange;
                        break;
                    ///update RiskRange variable
                    case 13:
                        Console.Write("Enter RiskRange: ");
                        if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan riskRange))
                            throw new InvalidInputException("Invalid TimeSpan."); /// throw exception for invalid input
                        s_dal!.Config.RiskRange = riskRange;
                        break;
                    ///update InactivityTimeRange variable
                    case 14:
                        Console.Write("Enter InactivityTimeRange: ");
                        if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan inactivity))
                            throw new InvalidInputException("Invalid TimeSpan."); /// throw exception for invalid input
                        s_dal!.Config.InactivityTimeRange = inactivity;
                        break;
                    ///handle unknown choice
                    default:
                        Console.WriteLine("Unknown choice.");
                        return;
                }
                Console.WriteLine("Configuration updated successfully.");
            }
            /// catch block to handle exceptions and display error messages
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }

        /// <summary>
        /// method to display the value of a configuration variable.
        /// </summary>
        /// <exception cref="Exception">exceptions for invalid inputs</exception>
        private static void showVariable()
        {
            ///display configuration variable options
            Console.WriteLine("Select configuration variable to watch:");
            Console.WriteLine("1. Clock");
            Console.WriteLine("2. ManagerId");
            Console.WriteLine("3. ManagerPassword");
            Console.WriteLine("4. CompanyAddress");
            Console.WriteLine("5. Latitude");
            Console.WriteLine("6. Longitude");
            Console.WriteLine("7. MaximumAirDistance");
            Console.WriteLine("8. AverageCarSpeed");
            Console.WriteLine("9. AverageMotorcycleSpeed");
            Console.WriteLine("10. AverageBikeSpeed");
            Console.WriteLine("11. AverageLegSpeed");
            Console.WriteLine("12. MaximumDeliveryTimeRange");
            Console.WriteLine("13. RiskRange");
            Console.WriteLine("14. InactivityTimeRange");

            /// get and validate user choice input
            if (!int.TryParse(Console.ReadLine(), out int choice))
                throw new InvalidInputException("Invalid choice."); /// throw exception for invalid input
                                                                    ///display the selected configuration variable based on user choice
            switch (choice)
            {
                case 1: ///display Clock variable
                    Console.WriteLine($"Clock: {s_dal!.Config.Clock}");
                    break;
                case 2: ///display ManagerId variable
                    Console.WriteLine($"ManagerId: {s_dal!.Config.ManagerId}");
                    break;
                case 3: ///display ManagerPassword variable
                    Console.WriteLine($"ManagerPassword: {s_dal!.Config.ManagerPassword}");
                    break;
                case 4: ///display CompanyAddress variable
                    Console.WriteLine($"CompanyAddress: {s_dal!.Config.CompanyAddress}");
                    break;
                case 5: ///display Latitude variable
                    Console.WriteLine($"Latitude: {s_dal!.Config.Latitude}");
                    break;
                case 6: ///display Longitude variable
                    Console.WriteLine($"Longitude: {s_dal!.Config.Longitude}");
                    break;
                case 7: ///display MaximumAirDistance variable
                    Console.WriteLine($"MaximumAirDistance: {s_dal!.Config.MaximumAirDistance}");
                    break;
                case 8: ///display AverageCarSpeed variable
                    Console.WriteLine($"AverageCarSpeed: {s_dal!.Config.AverageCarSpeed}");
                    break;
                case 9: ///display AverageMotorcycleSpeed variable
                    Console.WriteLine($"AverageMotorcycleSpeed: {s_dal!.Config.AverageMotorcycleSpeed}");
                    break;
                case 10: ///display AverageBikeSpeed variable
                    Console.WriteLine($"AverageBikeSpeed: {s_dal!.Config.AverageBikeSpeed}");
                    break;
                case 11: ///display AverageLegSpeed variable
                    Console.WriteLine($"AverageLegSpeed: {s_dal!.Config.AverageLegSpeed}");
                    break;
                case 12: ///display MaximumDeliveryTimeRange variable
                    Console.WriteLine($"MaximumDeliveryTimeRange: {s_dal!.Config.MaximumDeliveryTimeRange}");
                    break;
                case 13: ///display RiskRange variable
                    Console.WriteLine($"RiskRange: {s_dal!.Config.RiskRange}");
                    break;
                case 14: ///display InactivityTimeRange variable
                    Console.WriteLine($"InactivityTimeRange: {s_dal!.Config.InactivityTimeRange}");
                    break;
                default: ///handle unknown choice
                    Console.WriteLine("Unknown choice.");
                    break;
            }
        }
    }
}