using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.VisualBasic;
using KooliProjekt.Application.Authentication;

namespace KooliProjekt.Application.Data
{
    public class SeedData
    {
        public static void Generate(ApplicationDbContext context)
        {
            if (context.Users.Any())
            {
                return;
            }

            SeedUsers(context);
            SeedCarManufacturers(context);
            SeedCarModels(context);
            SeedCars(context);
            SeedReservations(context);
            SeedInvoices(context);
            SeedInvoiceLines(context);
        }

        public static void SeedUsers(ApplicationDbContext context)
        {
            var users = new List<User>
            {
                new User
                {
                    UserName = "Admin",
                    Email = "Admin@example.com",
                    IsAdmin = true,
                    Password = PasswordHelper.Hash("Admin!")
                },
                new User
                {
                    UserName = "Emma Johnson",
                    Email = "emma.johnson@example.com",
                    IsAdmin = true,
                    Password = PasswordHelper.Hash("EmmaJohnson2026!")
                },
                new User
                {
                    UserName = "NotAdmin",
                    Email = "Not.Admin@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("NotAdmin!")
                },
                new User
                {
                    UserName = "Olivia Brown",
                    Email = "olivia.brown@example.com",
                    IsAdmin = true,
                    Password = PasswordHelper.Hash("OliviaBrown2026!")
                },
                new User
                {
                    UserName = "Michael Davis",
                    Email = "michael.davis@example.com",
                    IsAdmin = true,
                    Password = PasswordHelper.Hash("MichaelDavis2026!")
                },
                new User
                {
                    UserName = "Sophia Martin",
                    Email = "sophia.martin@example.com",
                    IsAdmin = true,
                    Password = PasswordHelper.Hash("SophiaMartin2026!")
                },
                new User
                {
                    UserName = "James Anderson",
                    Email = "james.anderson@example.com",
                    IsAdmin = true,
                    Password = PasswordHelper.Hash("JamesAnderson2026!")
                },
                new User
                {
                    UserName = "Isabella Taylor",
                    Email = "isabella.taylor@example.com",
                    IsAdmin = true,
                    Password = PasswordHelper.Hash("IsabellaTaylor2026!")
                },
                new User
                {
                    UserName = "William Thomas",
                    Email = "william.thomas@example.com",
                    IsAdmin = true,
                    Password = PasswordHelper.Hash("WilliamThomas2026!")
                },
                new User
                {
                    UserName = "Ava Jackson",
                    Email = "ava.jackson@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("AvaJackson2026!")
                },
                new User
                {
                    UserName = "Benjamin White",
                    Email = "benjamin.white@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("BenjaminWhite2026!")
                },
                new User
                {
                    UserName = "Mia Harris",
                    Email = "mia.harris@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("MiaHarris2026!")
                },
                new User
                {
                    UserName = "Lucas Clark",
                    Email = "lucas.clark@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("LucasClark2026!")
                },
                new User
                {
                    UserName = "Charlotte Lewis",
                    Email = "charlotte.lewis@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("CharlotteLewis2026!")
                },
                new User
                {
                    UserName = "Henry Walker",
                    Email = "henry.walker@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("HenryWalker2026!")
                },
                new User
                {
                    UserName = "Amelia Hall",
                    Email = "amelia.hall@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("AmeliaHall2026!")
                },
                new User
                {
                    UserName = "Sebastian Allen",
                    Email = "sebastian.allen@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("SebastianAllen2026!")
                },
                new User
                {
                    UserName = "Harper Young",
                    Email = "harper.young@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("HarperYoung2026!")
                },
                new User
                {
                    UserName = "Jack Hernandez",
                    Email = "jack.hernandez@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("JackHernandez2026!")
                },
                new User
                {
                    UserName = "Evelyn King",
                    Email = "evelyn.king@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("EvelynKing2026!")
                },
                new User
                {
                    UserName = "Theodore Wright",
                    Email = "theodore.wright@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("TheodoreWright2026!")
                },
                new User
                {
                    UserName = "Abigail Lopez",
                    Email = "abigail.lopez@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("AbigailLopez2026!")
                },
                new User
                {
                    UserName = "Samuel Hill",
                    Email = "samuel.hill@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("SamuelHill2026!")
                },
                new User
                {
                    UserName = "Ella Scott",
                    Email = "ella.scott@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("EllaScott2026!")
                },
                new User
                {
                    UserName = "David Green",
                    Email = "david.green@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("DavidGreen2026!")
                },
                new User
                {
                    UserName = "Grace Adams",
                    Email = "grace.adams@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("GraceAdams2026!")
                },
                new User
                {
                    UserName = "Joseph Baker",
                    Email = "joseph.baker@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("JosephBaker2026!")
                },
                new User
                {
                    UserName = "Chloe Gonzalez",
                    Email = "chloe.gonzalez@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("ChloeGonzalez2026!")
                },
                new User
                {
                    UserName = "Matthew Nelson",
                    Email = "matthew.nelson@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("MatthewNelson2026!")
                },
                new User
                {
                    UserName = "Lily Carter",
                    Email = "lily.carter@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("LilyCarter2026!")
                },
                new User
                {
                    UserName = "Andrew Mitchell",
                    Email = "andrew.mitchell@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("AndrewMitchell2026!")
                },
                new User
                {
                    UserName = "Zoe Perez",
                    Email = "zoe.perez@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("ZoePerez2026!")
                },
                new User
                {
                    UserName = "Christopher Roberts",
                    Email = "christopher.roberts@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("ChristopherRoberts2026!")
                },
                new User
                {
                    UserName = "Natalie Turner",
                    Email = "natalie.turner@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("NatalieTurner2026!")
                },
                new User
                {
                    UserName = "Ryan Phillips",
                    Email = "ryan.phillips@example.com",
                    IsAdmin = false,
                    Password = PasswordHelper.Hash("RyanPhillips2026!")
                }
            };
            context.Users.AddRange(users);
            context.SaveChanges();
        }
        public static void SeedCars(ApplicationDbContext context)
        {
            var cars = new List<Car>
            {
                new Car { IsReserved = true, CarModelId = 1 },
                new Car { IsReserved = true, CarModelId = 2 },
                new Car { IsReserved = true, CarModelId = 3 },
                new Car { IsReserved = true, CarModelId = 4 },
                new Car { IsReserved = true, CarModelId = 5 },
                new Car { IsReserved = true, CarModelId = 6 },
                new Car { IsReserved = true, CarModelId = 7 },
                new Car { IsReserved = true, CarModelId = 8 },
                new Car { IsReserved = true, CarModelId = 9 },
                new Car { IsReserved = true, CarModelId = 10 },
                new Car { IsReserved = true, CarModelId = 11 },
                new Car { IsReserved = true, CarModelId = 12 },
                new Car { IsReserved = true, CarModelId = 13 },
                new Car { IsReserved = true, CarModelId = 14 },
                new Car { IsReserved = true, CarModelId = 15 },
                new Car { IsReserved = true, CarModelId = 16 },
                new Car { IsReserved = true, CarModelId = 17 },
                new Car { IsReserved = true, CarModelId = 18 },
                new Car { IsReserved = true, CarModelId = 19 },
                new Car { IsReserved = true, CarModelId = 20 },
                new Car { IsReserved = true, CarModelId = 21 },
                new Car { IsReserved = true, CarModelId = 22 },
                new Car { IsReserved = true, CarModelId = 23 },
                new Car { IsReserved = true, CarModelId = 24 },
                new Car { IsReserved = true, CarModelId = 25 },
                new Car { IsReserved = true, CarModelId = 26 },
                new Car { IsReserved = true, CarModelId = 27 },
                new Car { IsReserved = true, CarModelId = 28 },
                new Car { IsReserved = true, CarModelId = 29 },
                new Car { IsReserved = true, CarModelId = 30 },
                new Car { IsReserved = false, CarModelId = 31 },
                new Car { IsReserved = false, CarModelId = 32 },
                new Car { IsReserved = false, CarModelId = 33 },
                new Car { IsReserved = false, CarModelId = 34 },
                new Car { IsReserved = false, CarModelId = 35 }
            };
            context.Cars.AddRange(cars);
            context.SaveChanges();
        }
        public static void SeedCarModels(ApplicationDbContext context)
        {
            var carModels = new List<CarModel>
            {
                new CarModel
            {
                Name = "Toyota Yaris",
                CarManufacturerId = 1,
                TimePrice = 0.045m,
                KmPrice = 0.15m
            },
            new CarModel
            {
                Name = "Volkswagen Golf",
                CarManufacturerId = 5,
                TimePrice = 0.050m,
                KmPrice = 0.17m
            },
            new CarModel
            {
                Name = "Toyota RAV4",
                CarManufacturerId = 1,
                TimePrice = 0.075m,
                KmPrice = 0.20m
            },
            new CarModel
            {
                Name = "BMW 5 Series",
                CarManufacturerId = 2,
                TimePrice = 0.100m,
                KmPrice = 0.25m
            },
            new CarModel
            {
                Name = "Kia Rio",
                CarManufacturerId = 9,
                TimePrice = 0.040m,
                KmPrice = 0.14m
            },
            new CarModel
            {
                Name = "Skoda Octavia",
                CarManufacturerId = 13,
                TimePrice = 0.055m,
                KmPrice = 0.18m
            },
            new CarModel
            {
                Name = "Volvo XC60",
                CarManufacturerId = 12,
                TimePrice = 0.090m,
                KmPrice = 0.24m
            },
            new CarModel
            {
                Name = "Ford Focus",
                CarManufacturerId = 7,
                TimePrice = 0.050m,
                KmPrice = 0.16m
            },
            new CarModel
            {
                Name = "Tesla Model 3",
                CarManufacturerId = 18,
                TimePrice = 0.085m,
                KmPrice = 0.12m
            },
            new CarModel
            {
                Name = "Volkswagen Touran",
                CarManufacturerId = 5,
                TimePrice = 0.070m,
                KmPrice = 0.20m
            },
            new CarModel
            {
                Name = "Hyundai i20",
                CarManufacturerId = 8,
                TimePrice = 0.040m,
                KmPrice = 0.14m
            },
            new CarModel
            {
                Name = "Audi A4",
                CarManufacturerId = 3,
                TimePrice = 0.085m,
                KmPrice = 0.23m
            },
            new CarModel
            {
                Name = "Nissan Qashqai",
                CarManufacturerId = 10,
                TimePrice = 0.070m,
                KmPrice = 0.19m
            },
            new CarModel
            {
                Name = "Skoda Superb",
                CarManufacturerId = 13,
                TimePrice = 0.075m,
                KmPrice = 0.21m
            },
            new CarModel
            {
                Name = "Renault Clio",
                CarManufacturerId = 14,
                TimePrice = 0.040m,
                KmPrice = 0.14m
            },
            new CarModel
            {
                Name = "BMW X5",
                CarManufacturerId = 2,
                TimePrice = 0.130m,
                KmPrice = 0.30m
            },
            new CarModel
            {
                Name = "Toyota Corolla",
                CarManufacturerId = 1,
                TimePrice = 0.050m,
                KmPrice = 0.16m
            },
            new CarModel
            {
                Name = "Kia Sportage",
                CarManufacturerId = 9,
                TimePrice = 0.075m,
                KmPrice = 0.20m
            },
            new CarModel
            {
                Name = "Mercedes-Benz E-Class",
                CarManufacturerId = 4,
                TimePrice = 0.120m,
                KmPrice = 0.28m
            },
            new CarModel
            {
                Name = "Opel Astra",
                CarManufacturerId = 16,
                TimePrice = 0.045m,
                KmPrice = 0.15m
            },
            new CarModel
            {
                Name = "Nissan Leaf",
                CarManufacturerId = 10,
                TimePrice = 0.050m,
                KmPrice = 0.11m
            },
            new CarModel
            {
                Name = "BMW 4 Series",
                CarManufacturerId = 2,
                TimePrice = 0.110m,
                KmPrice = 0.26m
            },
            new CarModel
            {
                Name = "Toyota Aygo",
                CarManufacturerId = 1,
                TimePrice = 0.035m,
                KmPrice = 0.12m
            },
            new CarModel
            {
                Name = "Hyundai Santa Fe",
                CarManufacturerId = 8,
                TimePrice = 0.085m,
                KmPrice = 0.23m
            },
            new CarModel
            {
                Name = "Toyota C-HR",
                CarManufacturerId = 1,
                TimePrice = 0.060m,
                KmPrice = 0.18m
            },
            new CarModel
            {
                Name = "Tesla Model Y",
                CarManufacturerId = 18,
                TimePrice = 0.090m,
                KmPrice = 0.13m
            },
            new CarModel
            {
                Name = "Tesla Model S",
                CarManufacturerId = 18,
                TimePrice = 0.110m,
                KmPrice = 0.14m
            },
            new CarModel
            {
                Name = "Mercedes-Benz Vito",
                CarManufacturerId = 4,
                TimePrice = 0.090m,
                KmPrice = 0.25m
            },
            new CarModel
            {
                Name = "Audi Q5",
                CarManufacturerId = 3,
                TimePrice = 0.100m,
                KmPrice = 0.26m
            },
            new CarModel
            {
                Name = "Dacia Sandero",
                CarManufacturerId = 25,
                TimePrice = 0.035m,
                KmPrice = 0.12m
            },
            new CarModel
            {
                Name = "Volkswagen Passat Variant",
                CarManufacturerId = 5,
                TimePrice = 0.070m,
                KmPrice = 0.20m
            },
            new CarModel
            {
                Name = "Porsche 911",
                CarManufacturerId = 19,
                TimePrice = 0.200m,
                KmPrice = 0.40m
            },
            new CarModel
            {
                Name = "Toyota Camry",
                CarManufacturerId = 1,
                TimePrice = 0.075m,
                KmPrice = 0.20m
            },
            new CarModel
            {
                Name = "Mercedes-Benz GLE",
                CarManufacturerId = 4,
                TimePrice = 0.140m,
                KmPrice = 0.32m
            },
            new CarModel
            {
                Name = "Volkswagen ID.3",
                CarManufacturerId = 5,
                TimePrice = 0.060m,
                KmPrice = 0.12m
            }
            };
            context.CarModels.AddRange(carModels);
            context.SaveChanges();
        }
        public static void SeedCarManufacturers(ApplicationDbContext context)
        {
            var carManufacturers = new List<CarManufacturer>
            {
                new CarManufacturer { Name = "Toyota" },
                new CarManufacturer { Name = "BMW" },
                new CarManufacturer { Name = "Audi" },
                new CarManufacturer { Name = "Mercedes-Benz" },
                new CarManufacturer { Name = "Volkswagen" },
                new CarManufacturer { Name = "Honda" },
                new CarManufacturer { Name = "Ford" },
                new CarManufacturer { Name = "Hyundai" },
                new CarManufacturer { Name = "Kia" },
                new CarManufacturer { Name = "Nissan" },
                new CarManufacturer { Name = "Mazda" },
                new CarManufacturer { Name = "Volvo" },
                new CarManufacturer { Name = "Skoda" },
                new CarManufacturer { Name = "Renault" },
                new CarManufacturer { Name = "Peugeot" },
                new CarManufacturer { Name = "Opel" },
                new CarManufacturer { Name = "Subaru" },
                new CarManufacturer { Name = "Tesla" },
                new CarManufacturer { Name = "Porsche" },
                new CarManufacturer { Name = "Lexus" },
                new CarManufacturer { Name = "Fiat" },
                new CarManufacturer { Name = "Jeep" },
                new CarManufacturer { Name = "Land Rover" },
                new CarManufacturer { Name = "Mitsubishi" },
                new CarManufacturer { Name = "Dacia" },
                new CarManufacturer { Name = "Chevrolet" },
                new CarManufacturer { Name = "Jaguar" },
                new CarManufacturer { Name = "Alfa Romeo" },
                new CarManufacturer { Name = "Mini" },
                new CarManufacturer { Name = "Suzuki" },
                new CarManufacturer { Name = "Cupra" },
                new CarManufacturer { Name = "BYD" },
                new CarManufacturer { Name = "Polestar" },
                new CarManufacturer { Name = "Genesis" },
                new CarManufacturer { Name = "Lucid" }
            };
            context.CarManufacturers.AddRange(carManufacturers);
            context.SaveChanges();
        }
        public static void SeedReservations(ApplicationDbContext context)
        {
            var reservations = new List<Reservation>
            {
                new Reservation
            {
                StartTime = new DateTime(2026, 12, 18, 9, 0, 0),
                EndTime = new DateTime(2026, 12, 18, 10, 0, 0),
                StartKm = 12500,
                EndKm = 12620,
                TimePrice = 0.045m,
                KmPrice = 0.15m,
                IsCancelled = false,
                CarId = 1,
                UserId = 1
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 12, 19, 10, 30, 0),
                EndTime = new DateTime(2026, 12, 19, 11, 30, 0),
                StartKm = 28400,
                EndKm = 28610,
                TimePrice = 0.050m,
                KmPrice = 0.17m,
                IsCancelled = false,
                CarId = 2,
                UserId = 2
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 12, 20, 8, 0, 0),
                EndTime = new DateTime(2026, 12, 20, 9, 0, 0),
                StartKm = 45120,
                EndKm = 45680,
                TimePrice = 0.075m,
                KmPrice = 0.20m,
                IsCancelled = false,
                CarId = 3,
                UserId = 3
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 12, 21, 14, 0, 0),
                EndTime = new DateTime(2026, 12, 21, 15, 0, 0),
                StartKm = 18700,
                EndKm = 18890,
                TimePrice = 0.100m,
                KmPrice = 0.25m,
                IsCancelled = false,
                CarId = 4,
                UserId = 4
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 12, 22, 9, 15, 0),
                EndTime = new DateTime(2026, 12, 22, 10, 15, 0),
                StartKm = 63200,
                EndKm = 63850,
                TimePrice = 0.040m,
                KmPrice = 0.14m,
                IsCancelled = false,
                CarId = 5,
                UserId = 5
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 12, 23, 11, 0, 0),
                EndTime = new DateTime(2026, 12, 23, 12, 0, 0),
                StartKm = 31200,
                EndKm = 31340,
                TimePrice = 0.055m,
                KmPrice = 0.18m,
                IsCancelled = false,
                CarId = 6,
                UserId = 6
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 12, 24, 8, 30, 0),
                EndTime = new DateTime(2026, 12, 24, 9, 30, 0),
                StartKm = 74500,
                EndKm = 75220,
                TimePrice = 0.090m,
                KmPrice = 0.24m,
                IsCancelled = false,
                CarId = 7,
                UserId = 7
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 12, 25, 12, 0, 0),
                EndTime = new DateTime(2026, 12, 25, 13, 0, 0),
                StartKm = 21800,
                EndKm = 21930,
                TimePrice = 0.050m,
                KmPrice = 0.16m,
                IsCancelled = false,
                CarId = 8,
                UserId = 8
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 12, 26, 9, 0, 0),
                EndTime = new DateTime(2026, 12, 26, 10, 0, 0),
                StartKm = 39600,
                EndKm = 39980,
                TimePrice = 0.085m,
                KmPrice = 0.12m,
                IsCancelled = false,
                CarId = 9,
                UserId = 9
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 12, 27, 10, 0, 0),
                EndTime = new DateTime(2026, 12, 27, 11, 0, 0),
                StartKm = 85200,
                EndKm = 86100,
                TimePrice = 0.070m,
                KmPrice = 0.20m,
                IsCancelled = false,
                CarId = 10,
                UserId = 10
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 12, 28, 8, 0, 0),
                EndTime = new DateTime(2026, 12, 29, 8, 0, 0),
                StartKm = 15400,
                EndKm = 15510,
                TimePrice = 0.040m,
                KmPrice = 0.14m,
                IsCancelled = false,
                CarId = 11,
                UserId = 11
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 12, 29, 13, 30, 0),
                EndTime = new DateTime(2026, 12, 30, 13, 30, 0),
                StartKm = 52700,
                EndKm = 53280,
                TimePrice = 0.085m,
                KmPrice = 0.23m,
                IsCancelled = false,
                CarId = 12,
                UserId = 12
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 12, 30, 9, 0, 0),
                EndTime = new DateTime(2026, 12, 31, 9, 0, 0),
                StartKm = 26300,
                EndKm = 26620,
                TimePrice = 0.070m,
                KmPrice = 0.19m,
                IsCancelled = false,
                CarId = 13,
                UserId = 13
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 12, 31, 10, 0, 0),
                EndTime = new DateTime(2027, 1, 1, 10, 0, 0),
                StartKm = 91800,
                EndKm = 92750,
                TimePrice = 0.075m,
                KmPrice = 0.21m,
                IsCancelled = false,
                CarId = 14,
                UserId = 14
            },
            new Reservation
            {
                StartTime = new DateTime(2027, 1, 1, 8, 45, 0),
                EndTime = new DateTime(2027, 1, 2, 8, 45, 0),
                StartKm = 34100,
                EndKm = 34310,
                TimePrice = 0.040m,
                KmPrice = 0.14m,
                IsCancelled = false,
                CarId = 15,
                UserId = 15
            },
            new Reservation
            {
                StartTime = new DateTime(2027, 1, 2, 11, 0, 0),
                EndTime = new DateTime(2027, 1, 3, 11, 0, 0),
                StartKm = 67400,
                EndKm = 68020,
                TimePrice = 0.130m,
                KmPrice = 0.30m,
                IsCancelled = false,
                CarId = 16,
                UserId = 16
            },
            new Reservation
            {
                StartTime = new DateTime(2027, 1, 3, 9, 30, 0),
                EndTime = new DateTime(2027, 1, 4, 9, 30, 0),
                StartKm = 19800,
                EndKm = 20050,
                TimePrice = 0.050m,
                KmPrice = 0.16m,
                IsCancelled = false,
                CarId = 17,
                UserId = 17
            },
            new Reservation
            {
                StartTime = new DateTime(2027, 1, 4, 8, 0, 0),
                EndTime = new DateTime(2027, 1, 5, 8, 0, 0),
                StartKm = 103200,
                EndKm = 104450,
                TimePrice = 0.075m,
                KmPrice = 0.20m,
                IsCancelled = false,
                CarId = 18,
                UserId = 18
            },
            new Reservation
            {
                StartTime = new DateTime(2027, 1, 5, 12, 0, 0),
                EndTime = new DateTime(2027, 1, 6, 12, 0, 0),
                StartKm = 47200,
                EndKm = 47360,
                TimePrice = 0.120m,
                KmPrice = 0.28m,
                IsCancelled = false,
                CarId = 19,
                UserId = 19
            },
            new Reservation
            {
                StartTime = new DateTime(2027, 1, 6, 9, 0, 0),
                EndTime = new DateTime(2027, 1, 7, 9, 0, 0),
                StartKm = 58600,
                EndKm = 59180,
                TimePrice = 0.045m,
                KmPrice = 0.15m,
                IsCancelled = false,
                CarId = 20,
                UserId = 20
            },
            new Reservation
            {
                StartTime = new DateTime(2027, 1, 7, 10, 0, 0),
                EndTime = new DateTime(2027, 1, 14, 10, 0, 0),
                StartKm = 22600,
                EndKm = 22720,
                TimePrice = 0.050m,
                KmPrice = 0.11m,
                IsCancelled = false,
                CarId = 21,
                UserId = 21
            },
            new Reservation
            {
                StartTime = new DateTime(2027, 1, 8, 8, 30, 0),
                EndTime = new DateTime(2027, 1, 15, 8, 30, 0),
                StartKm = 79200,
                EndKm = 80150,
                TimePrice = 0.110m,
                KmPrice = 0.26m,
                IsCancelled = false,
                CarId = 22,
                UserId = 22
            },
            new Reservation
            {
                StartTime = new DateTime(2027, 1, 9, 9, 0, 0),
                EndTime = new DateTime(2027, 1, 16, 9, 0, 0),
                StartKm = 31500,
                EndKm = 31780,
                TimePrice = 0.035m,
                KmPrice = 0.12m,
                IsCancelled = false,
                CarId = 23,
                UserId = 23
            },
            new Reservation
            {
                StartTime = new DateTime(2027, 1, 10, 10, 0, 0),
                EndTime = new DateTime(2027, 1, 17, 10, 0, 0),
                StartKm = 118400,
                EndKm = 119720,
                TimePrice = 0.085m,
                KmPrice = 0.23m,
                IsCancelled = false,
                CarId = 24,
                UserId = 24
            },
            new Reservation
            {
                StartTime = new DateTime(2027, 1, 11, 13, 0, 0),
                EndTime = new DateTime(2027, 1, 18, 13, 0, 0),
                StartKm = 38200,
                EndKm = 38410,
                TimePrice = 0.060m,
                KmPrice = 0.18m,
                IsCancelled = false,
                CarId = 25,
                UserId = 25
            },
            new Reservation
            {
                StartTime = new DateTime(2027, 1, 12, 8, 0, 0),
                EndTime = new DateTime(2027, 1, 19, 8, 0, 0),
                StartKm = 64700,
                EndKm = 65580,
                TimePrice = 0.090m,
                KmPrice = 0.13m,
                IsCancelled = false,
                CarId = 26,
                UserId = 26
            },
            new Reservation
            {
                StartTime = new DateTime(2027, 1, 13, 9, 0, 0),
                EndTime = new DateTime(2027, 1, 20, 9, 0, 0),
                StartKm = 17400,
                EndKm = 17610,
                TimePrice = 0.110m,
                KmPrice = 0.14m,
                IsCancelled = false,
                CarId = 27,
                UserId = 27
            },
            new Reservation
            {
                StartTime = new DateTime(2027, 1, 14, 11, 0, 0),
                EndTime = new DateTime(2027, 1, 21, 11, 0, 0),
                StartKm = 93400,
                EndKm = 94280,
                TimePrice = 0.090m,
                KmPrice = 0.25m,
                IsCancelled = false,
                CarId = 28,
                UserId = 28
            },
            new Reservation
            {
                StartTime = new DateTime(2027, 1, 15, 8, 30, 0),
                EndTime = new DateTime(2027, 1, 22, 8, 30, 0),
                StartKm = 42800,
                EndKm = 42940,
                TimePrice = 0.100m,
                KmPrice = 0.26m,
                IsCancelled = false,
                CarId = 29,
                UserId = 29
            },
            new Reservation
            {
                StartTime = new DateTime(2027, 1, 16, 10, 0, 0),
                EndTime = new DateTime(2027, 1, 23, 10, 0, 0),
                StartKm = 108500,
                EndKm = 109820,
                TimePrice = 0.035m,
                KmPrice = 0.12m,
                IsCancelled = false,
                CarId = 30,
                UserId = 30
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 7, 8, 9, 0, 0),
                EndTime = new DateTime(2026, 7, 8, 18, 0, 0),
                StartKm = 29100,
                EndKm = 29370,
                TimePrice = 0.070m,
                KmPrice = 0.20m,
                IsCancelled = false,
                CarId = 31,
                UserId = 31
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 8, 12, 8, 0, 0),
                EndTime = new DateTime(2026, 8, 15, 8, 0, 0),
                StartKm = 71600,
                EndKm = 72550,
                TimePrice = 0.200m,
                KmPrice = 0.40m,
                IsCancelled = false,
                CarId = 32,
                UserId = 32
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 8, 18, 12, 0, 0),
                EndTime = new DateTime(2026, 8, 18, 17, 0, 0),
                StartKm = 23900,
                EndKm = 24060,
                TimePrice = 0.075m,
                KmPrice = 0.20m,
                IsCancelled = false,
                CarId = 33,
                UserId = 33
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 9, 18, 9, 0, 0),
                EndTime = new DateTime(2026, 9, 21, 9, 0, 0),
                StartKm = 86400,
                EndKm = 87280,
                TimePrice = 0.140m,
                KmPrice = 0.32m,
                IsCancelled = false,
                CarId = 34,
                UserId = 34
            },
            new Reservation
            {
                StartTime = new DateTime(2026, 10, 1, 9, 0, 0),
                EndTime = new DateTime(2026, 10, 1, 12, 0, 0),
                StartKm = 12500,
                EndKm = 12580,
                TimePrice = 0.060m,
                KmPrice = 0.12m,
                IsCancelled = false,
                CarId = 35,
                UserId = 35
            }
            };
            context.Reservations.AddRange(reservations);
            context.SaveChanges();
        }
        public static void SeedInvoices(ApplicationDbContext context)
        {
            var invoices = new List<Invoice>
            {
                new Invoice
            {
                InvoiceDate = new DateTime(2026, 12, 19, 10, 0, 0),
                DueTime = new DateTime(2027, 1, 2, 10, 0, 0),
                Paid = false,
                UserId = 1
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 12, 20, 11, 30, 0),
                DueTime = new DateTime(2027, 1, 3, 11, 30, 0),
                Paid = false,
                UserId = 2
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 12, 21, 9, 0, 0),
                DueTime = new DateTime(2027, 1, 4, 9, 0, 0),
                Paid = false,
                UserId = 3
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 12, 22, 15, 0, 0),
                DueTime = new DateTime(2027, 1, 5, 15, 0, 0),
                Paid = false,
                UserId = 4
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 12, 23, 10, 15, 0),
                DueTime = new DateTime(2027, 1, 6, 10, 15, 0),
                Paid = false,
                UserId = 5
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 12, 24, 12, 0, 0),
                DueTime = new DateTime(2027, 1, 7, 12, 0, 0),
                Paid = false,
                UserId = 6
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 12, 25, 9, 30, 0),
                DueTime = new DateTime(2027, 1, 8, 9, 30, 0),
                Paid = false,
                UserId = 7
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 12, 26, 13, 0, 0),
                DueTime = new DateTime(2027, 1, 9, 13, 0, 0),
                Paid = false,
                UserId = 8
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 12, 27, 10, 0, 0),
                DueTime = new DateTime(2027, 1, 10, 10, 0, 0),
                Paid = false,
                UserId = 9
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 12, 28, 11, 0, 0),
                DueTime = new DateTime(2027, 1, 11, 11, 0, 0),
                Paid = false,
                UserId = 10
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 12, 29, 8, 0, 0),
                DueTime = new DateTime(2027, 1, 12, 8, 0, 0),
                Paid = false,
                UserId = 11
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 12, 30, 13, 30, 0),
                DueTime = new DateTime(2027, 1, 13, 13, 30, 0),
                Paid = false,
                UserId = 12
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 12, 31, 9, 0, 0),
                DueTime = new DateTime(2027, 1, 14, 9, 0, 0),
                Paid = false,
                UserId = 13
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 1, 10, 0, 0),
                DueTime = new DateTime(2027, 1, 15, 10, 0, 0),
                Paid = false,
                UserId = 14
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 2, 8, 45, 0),
                DueTime = new DateTime(2027, 1, 16, 8, 45, 0),
                Paid = false,
                UserId = 15
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 3, 11, 0, 0),
                DueTime = new DateTime(2027, 1, 17, 11, 0, 0),
                Paid = false,
                UserId = 16
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 4, 9, 30, 0),
                DueTime = new DateTime(2027, 1, 18, 9, 30, 0),
                Paid = false,
                UserId = 17
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 5, 8, 0, 0),
                DueTime = new DateTime(2027, 1, 19, 8, 0, 0),
                Paid = false,
                UserId = 18
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 6, 12, 0, 0),
                DueTime = new DateTime(2027, 1, 20, 12, 0, 0),
                Paid = false,
                UserId = 19
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 7, 9, 0, 0),
                DueTime = new DateTime(2027, 1, 21, 9, 0, 0),
                Paid = false,
                UserId = 20
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 15, 10, 0, 0),
                DueTime = new DateTime(2027, 1, 29, 10, 0, 0),
                Paid = false,
                UserId = 21
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 16, 8, 30, 0),
                DueTime = new DateTime(2027, 1, 30, 8, 30, 0),
                Paid = false,
                UserId = 22
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 17, 9, 0, 0),
                DueTime = new DateTime(2027, 1, 31, 9, 0, 0),
                Paid = false,
                UserId = 23
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 18, 10, 0, 0),
                DueTime = new DateTime(2027, 2, 1, 10, 0, 0),
                Paid = false,
                UserId = 24
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 19, 13, 0, 0),
                DueTime = new DateTime(2027, 2, 2, 13, 0, 0),
                Paid = false,
                UserId = 25
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 20, 8, 0, 0),
                DueTime = new DateTime(2027, 2, 3, 8, 0, 0),
                Paid = false,
                UserId = 26
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 21, 9, 0, 0),
                DueTime = new DateTime(2027, 2, 4, 9, 0, 0),
                Paid = false,
                UserId = 27
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 22, 11, 0, 0),
                DueTime = new DateTime(2027, 2, 5, 11, 0, 0),
                Paid = false,
                UserId = 28
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 23, 8, 30, 0),
                DueTime = new DateTime(2027, 2, 6, 8, 30, 0),
                Paid = false,
                UserId = 29
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2027, 1, 24, 10, 0, 0),
                DueTime = new DateTime(2027, 2, 7, 10, 0, 0),
                Paid = false,
                UserId = 30
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 7, 9, 18, 0, 0),
                DueTime = new DateTime(2026, 7, 23, 18, 0, 0),
                Paid = true,
                UserId = 31
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 8, 16, 8, 0, 0),
                DueTime = new DateTime(2026, 8, 30, 8, 0, 0),
                Paid = true,
                UserId = 32
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 8, 19, 17, 0, 0),
                DueTime = new DateTime(2026, 9, 2, 17, 0, 0),
                Paid = true,
                UserId = 33
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 9, 22, 9, 0, 0),
                DueTime = new DateTime(2026, 10, 6, 9, 0, 0),
                Paid = true,
                UserId = 34
            },
            new Invoice
            {
                InvoiceDate = new DateTime(2026, 10, 2, 12, 0, 0),
                DueTime = new DateTime(2026, 10, 16, 12, 0, 0),
                Paid = true,
                UserId = 35
            }
            };
            context.Invoices.AddRange(invoices);
            context.SaveChanges();
        }
        public static void SeedInvoiceLines(ApplicationDbContext context)
        {
            var invoiceLines = new List<InvoiceLine>
            {
                new InvoiceLine
            {
                Description = "Economy car rental - Toyota Yaris, 1 hour",
                Total = 20.70m,
                ReservationId = 1
            },
            new InvoiceLine
            {
                Description = "Compact car rental - Volkswagen Golf, 1 hour",
                Total = 38.70m,
                ReservationId = 2
            },
            new InvoiceLine
            {
                Description = "SUV rental - Toyota RAV4, 1 hour",
                Total = 116.50m,
                ReservationId = 3
            },
            new InvoiceLine
            {
                Description = "Luxury sedan rental - BMW 5 Series, 1 hour",
                Total = 53.50m,
                ReservationId = 4
            },
            new InvoiceLine
            {
                Description = "Economy car rental - Kia Rio, 1 hour",
                Total = 93.40m,
                ReservationId = 5
            },
            new InvoiceLine
            {
                Description = "Family car rental - Skoda Octavia, 1 hour",
                Total = 28.50m,
                ReservationId = 6
            },
            new InvoiceLine
            {
                Description = "Premium SUV rental - Volvo XC60, 1 hour",
                Total = 178.20m,
                ReservationId = 7
            },
            new InvoiceLine
            {
                Description = "Compact car rental - Ford Focus, 1 hour",
                Total = 23.80m,
                ReservationId = 8
            },
            new InvoiceLine
            {
                Description = "Electric car rental - Tesla Model 3, 1 hour",
                Total = 50.70m,
                ReservationId = 9
            },
            new InvoiceLine
            {
                Description = "Minivan rental - Volkswagen Touran, 1 hour",
                Total = 184.20m,
                ReservationId = 10
            },
            new InvoiceLine
            {
                Description = "Economy car rental - Hyundai i20, 24 hours",
                Total = 73.00m,
                ReservationId = 11
            },
            new InvoiceLine
            {
                Description = "Business sedan rental - Audi A4, 24 hours",
                Total = 255.80m,
                ReservationId = 12
            },
            new InvoiceLine
            {
                Description = "Compact SUV rental - Nissan Qashqai, 24 hours",
                Total = 161.60m,
                ReservationId = 13
            },
            new InvoiceLine
            {
                Description = "Station wagon rental - Skoda Superb, 24 hours",
                Total = 307.50m,
                ReservationId = 14
            },
            new InvoiceLine
            {
                Description = "Economy car rental - Renault Clio, 24 hours",
                Total = 87.00m,
                ReservationId = 15
            },
            new InvoiceLine
            {
                Description = "Luxury SUV rental - BMW X5, 24 hours",
                Total = 373.20m,
                ReservationId = 16
            },
            new InvoiceLine
            {
                Description = "Hybrid car rental - Toyota Corolla, 24 hours",
                Total = 112.00m,
                ReservationId = 17
            },
            new InvoiceLine
            {
                Description = "Family SUV rental - Kia Sportage, 24 hours",
                Total = 358.00m,
                ReservationId = 18
            },
            new InvoiceLine
            {
                Description = "Premium sedan rental - Mercedes-Benz E-Class, 24 hours",
                Total = 217.60m,
                ReservationId = 19
            },
            new InvoiceLine
            {
                Description = "Compact car rental - Opel Astra, 24 hours",
                Total = 151.80m,
                ReservationId = 20
            },
            new InvoiceLine
            {
                Description = "Electric car rental - Nissan Leaf, 168 hours",
                Total = 517.20m,
                ReservationId = 21
            },
            new InvoiceLine
            {
                Description = "Convertible rental - BMW 4 Series, 168 hours",
                Total = 1355.80m,
                ReservationId = 22
            },
            new InvoiceLine
            {
                Description = "Economy car rental - Toyota Aygo, 168 hours",
                Total = 386.40m,
                ReservationId = 23
            },
            new InvoiceLine
            {
                Description = "Large SUV rental - Hyundai Santa Fe, 168 hours",
                Total = 1160.40m,
                ReservationId = 24
            },
            new InvoiceLine
            {
                Description = "Hybrid SUV rental - Toyota C-HR, 168 hours",
                Total = 642.60m,
                ReservationId = 25
            },
            new InvoiceLine
            {
                Description = "Premium electric car rental - Tesla Model Y, 168 hours",
                Total = 1021.60m,
                ReservationId = 26
            },
            new InvoiceLine
            {
                Description = "Premium electric car rental - Tesla Model S, 168 hours",
                Total = 1138.20m,
                ReservationId = 27
            },
            new InvoiceLine
            {
                Description = "Passenger van rental - Mercedes-Benz Vito, 168 hours",
                Total = 1127.20m,
                ReservationId = 28
            },
            new InvoiceLine
            {
                Description = "Business SUV rental - Audi Q5, 168 hours",
                Total = 1044.40m,
                ReservationId = 29
            },
            new InvoiceLine
            {
                Description = "Economy car rental - Dacia Sandero, 168 hours",
                Total = 511.20m,
                ReservationId = 30
            },
            new InvoiceLine
            {
                Description = "Family estate car rental - Volkswagen Passat Variant, 9 hours",
                Total = 91.80m,
                ReservationId = 31
            },
            new InvoiceLine
            {
                Description = "Premium sports car rental - Porsche 911, 72 hours",
                Total = 1244.00m,
                ReservationId = 32
            },
            new InvoiceLine
            {
                Description = "Hybrid sedan rental - Toyota Camry, 5 hours",
                Total = 54.50m,
                ReservationId = 33
            },
            new InvoiceLine
            {
                Description = "Luxury SUV rental - Mercedes-Benz GLE, 72 hours",
                Total = 886.40m,
                ReservationId = 34
            },
            new InvoiceLine
            {
                Description = "Compact electric car rental - Volkswagen ID.3, 3 hours",
                Total = 20.40m,
                ReservationId = 35
            }
            };
            context.InvoiceLines.AddRange(invoiceLines);
            context.SaveChanges();
        }
    }
}
