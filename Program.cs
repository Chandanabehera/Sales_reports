

using System;
using System.Collections.Generic;
using System.Globalization;

namespace Ice_CreamSales_report
{
    class SaleRecord
    {
        public DateTime Date;
        public string SKU;
        public int UnitPrice;
        public int Quantity;
        public int TotalPrice;
    }

    class ItemStats
    {
        public int TotalQuantity = 0;
        public int Revenue = 0;
        public int MinOrder = int.MaxValue;
        public int MaxOrder = int.MinValue;
        public int OrderCount = 0;

        public void AddOrder(int qty, int total)
        {
            TotalQuantity += qty;
            Revenue += total;

            if (qty < MinOrder)
                MinOrder = qty;

            if (qty > MaxOrder)
                MaxOrder = qty;

            OrderCount++;
        }

        public double AverageOrder()
        {
            if (OrderCount == 0)
                return 0;

            return (double)TotalQuantity / OrderCount;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            string data = @"Date,SKU,Unit Price,Quantity,Total Price
                            2019-01-01,Death by Chocolate,180,5,900
                            2019-01-01,Cake Fudge,150,1,150
                            2019-01-01,Cake Fudge,150,1,150
                            2019-01-01,Cake Fudge,150,3,450
                            2019-01-01,Death by Chocolate,180,1,180
                            2019-01-01,Vanilla Double Scoop,80,3,240
                            2019-01-01,Butterscotch Single Scoop,60,5,300
                            2019-01-01,Vanilla Single Scoop,50,5,250
                            2019-01-01,Cake Fudge,150,5,750
                            2019-01-01,Hot Chocolate Fudge,120,3,360
                            2019-01-01,Butterscotch Single Scoop,60,5,300
                            2019-01-01,Chocolate Europa Double Scoop,100,1,100
                            2019-01-01,Hot Chocolate Fudge,120,2,240
                            2019-01-01,Caramel Crunch Single Scoop,70,4,280
                            2019-01-01,Hot Chocolate Fudge,120,2,240
                            2019-01-01,Hot Chocolate Fudge,120,4,480
                            2019-01-01,Hot Chocolate Fudge,120,2,240
                            2019-01-01,Cafe Caramel,160,5,800
                            2019-01-01,Vanilla Double Scoop,80,4,320
                            2019-01-01,Butterscotch Single Scoop,60,3,180
                            2019-02-01,Butterscotch Single Scoop,60,3,180
                            2019-02-01,Vanilla Single Scoop,50,2,100
                            2019-02-01,Butterscotch Single Scoop,60,3,180
                            2019-02-01,Vanilla Double Scoop,80,1,80
                            2019-02-01,Death by Chocolate,180,2,360
                            2019-02-01,Cafe Caramel,160,2,320
                            2019-02-01,Pista Single Scoop,60,3,180
                            2019-02-01,Hot Chocolate Fudge,120,2,240
                            2019-02-01,Vanilla Single Scoop,50,3,150
                            2019-02-01,Vanilla Single Scoop,50,5,250
                            2019-02-01,Cake Fudge,150,1,150
                            2019-02-01,Vanilla Single Scoop,50,4,200
                            2019-02-01,Vanilla Double Scoop,80,3,240
                            2019-02-01,Cake Fudge,150,1,150
                            2019-02-01,Vanilla Double Scoop,80,5,400
                            2019-02-01,Hot Chocolate Fudge,120,5,600
                            2019-02-01,Vanilla Double Scoop,80,2,160
                            2019-02-01,Vanilla Double Scoop,80,3,240
                            2019-02-01,Hot Chocolate Fudge,120,5,600
                            2019-02-01,Cake Fudge,150,5,750
                            2019-03-01,Vanilla Single Scoop,50,5,250
                            2019-03-01,Cake Fudge,150,5,750
                            2019-03-01,Pista Single Scoop,60,1,60
                            2019-03-01,Butterscotch Single Scoop,60,2,120
                            2019-03-01,Vanilla Double Scoop,80,1,80
                            2019-03-01,Cafe Caramel,160,1,160
                            2019-03-01,Cake Fudge,150,5,750
                            2019-03-01,Trilogy,160,5,800
                            2019-03-01,Butterscotch Single Scoop,60,3,180
                            2019-03-01,Death by Chocolate,180,2,360
                            2019-03-01,Butterscotch Single Scoop,60,1,60
                            2019-03-01,Hot Chocolate Fudge,120,3,360
                            2019-03-01,Cake Fudge,150,2,300
                            2019-03-01,Cake Fudge,150,2,300
                            2019-03-01,Vanilla Single Scoop,50,4,100
                            2019-03-01,Cafe Caramel,160,0,160
                            2019-03-01,Cake Fudge,150,5,750
                            2019-03-01,Cafe Caramel,160,5,800
                            2019-03-01,Almond Fudge,150,1,150
                            2019-03-01,Cake Fudge,150,1,150";

            List<SaleRecord> records = new List<SaleRecord>();
            List<string> validationErrors = new List<string>();

            string[] lines = data.Split('\n');




            // Read And Validations
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                if (line == "")
                    continue;

                string[] parts = line.Split(',');

                if (parts.Length != 5)
                {
                    validationErrors.Add("Invalid column count : " + line);
                    continue;
                }

                SaleRecord record = new SaleRecord();

                
                DateTime date;
                bool validDate = DateTime.TryParseExact(
                     parts[0],
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out date);

                if (!validDate)
                {
                    validationErrors.Add("Malformed date : " + line);
                    continue;
                }

                record.Date = date;
                record.SKU = parts[1];

                int unitPrice;
                int quantity;
                int totalPrice;

                if (!int.TryParse(parts[2], out unitPrice))
                {
                    validationErrors.Add("Invalid Unit Price : " + line);
                    continue;
                }

                if (!int.TryParse(parts[3], out quantity))
                {
                    validationErrors.Add("Invalid Quantity : " + line);
                    continue;
                }

                if (!int.TryParse(parts[4], out totalPrice))
                {
                    validationErrors.Add("Invalid Total Price : " + line);
                    continue;
                }

                // validation rules
                if (quantity < 1)
                    validationErrors.Add("Quantity < 1 : " + line);

                if (unitPrice < 0)
                    validationErrors.Add("Unit Price < 0 : " + line);

                if (totalPrice < 0)
                    validationErrors.Add("Total Price < 0 : " + line);

                if ((unitPrice * quantity) != totalPrice)
                    validationErrors.Add("Price mismatch : " + line);

                record.UnitPrice = unitPrice;
                record.Quantity = quantity;
                record.TotalPrice = totalPrice;

                records.Add(record);
            }

            // total sales
            int totalSales = 0;

            for (int i = 0; i < records.Count; i++)
            {
                totalSales += records[i].TotalPrice;
            }

            
            Console.WriteLine("1.Total sales");
            
            Console.WriteLine(totalSales);

            
            
            // Monthly Sales
            Dictionary<string, int> monthSales = new Dictionary<string, int>();

            for (int i = 0; i < records.Count; i++)
            {
                string month = records[i].Date.ToString("yyyy-MM");

                if (!monthSales.ContainsKey(month))
                    monthSales[month] = 0;

                monthSales[month] += records[i].TotalPrice;
            }

            Console.WriteLine("\n");
            Console.WriteLine("2.Monthly sales");
          

            foreach (var item in monthSales)
            {
                Console.WriteLine(item.Key + " : " + item.Value);
            }

            //month and item status

            Dictionary<string, Dictionary<string, ItemStats>> monthlyStatus =
                new Dictionary<string, Dictionary<string, ItemStats>>();

            for (int i = 0; i < records.Count; i++)
            {
                SaleRecord r = records[i];

                string month = r.Date.ToString("yyyy-MM");

                if (!monthlyStatus.ContainsKey(month))
                {
                    monthlyStatus[month] =
                        new Dictionary<string, ItemStats>();
                }

                if (!monthlyStatus[month].ContainsKey(r.SKU))
                {
                    monthlyStatus[month][r.SKU] = new ItemStats();
                }

                monthlyStatus[month][r.SKU].AddOrder(r.Quantity, r.TotalPrice);
               


            }

            //RegularItem for mostly used

            Console.WriteLine("\n");
            Console.WriteLine("3. RegularItem for mostly used");
            

            foreach (var monthData in monthlyStatus)
            {
                string month = monthData.Key;

                string popularItem = "";
                int maxQty = -1;

                foreach (var item in monthData.Value)
                {
                    if (item.Value.TotalQuantity > maxQty)
                    {
                        maxQty = item.Value.TotalQuantity;
                        popularItem = item.Key;
                    }
                }

                ItemStats stats = monthData.Value[popularItem];

                Console.WriteLine("\nMonth : " + month);
                Console.WriteLine("Popular Item : " + popularItem);
                Console.WriteLine("Total Quantity : " + stats.TotalQuantity);
                Console.WriteLine("Min Order : " + stats.MinOrder);
                Console.WriteLine("Max Order : " + stats.MaxOrder);
                Console.WriteLine("Average Order : " +
                    stats.AverageOrder().ToString("0.00"));
            }

            //Most Costly Item

            Console.WriteLine("\n");
            Console.WriteLine("4. Most Costly Item");

            foreach (var monthData in monthlyStatus)
            {
                string bestItem = "";
                int maximumRevenue = -1;

                foreach (var item in monthData.Value)
                {
                    if (item.Value.Revenue > maximumRevenue)
                    {
                        maximumRevenue = item.Value.Revenue;
                        bestItem = item.Key;
                    }
                }

                Console.WriteLine(
                    monthData.Key + " : " +
                    bestItem + " => " +
                    maximumRevenue
                );
            }

            //montly grow

            Console.WriteLine("\n");
            Console.WriteLine("5. montly grow");
            

            Dictionary<string, Dictionary<string, int>> itemMonthlyRevenue =
                new Dictionary<string, Dictionary<string, int>>();

            foreach (var monthData in monthlyStatus)
            {
                string month = monthData.Key;

                foreach (var item in monthData.Value)
                {
                    if (!itemMonthlyRevenue.ContainsKey(item.Key))
                    {
                        itemMonthlyRevenue[item.Key] =
                            new Dictionary<string, int>();
                    }

                    itemMonthlyRevenue[item.Key][month] =
                        item.Value.Revenue;
                }
            }

            foreach (var item in itemMonthlyRevenue)
            {
                Console.WriteLine("\nItem : " + item.Key);

                string previousMonth = "";
                int previousRevenue = 0;

                foreach (var month in item.Value)
                {
                    if (previousMonth != "")
                    {
                        double growth =
                            ((double)(month.Value - previousRevenue) / previousRevenue) * 100;


                        Console.WriteLine(
                            previousMonth + " -> " +
                            month.Key +
                            " : " +
                            growth.ToString("0.00") + "%"
                        );
                    }

                    previousMonth = month.Key;
                    previousRevenue = month.Value;
                }
            }

            // Errors

            Console.WriteLine("\n");
            Console.WriteLine("6. Errors");
            

            for (int i = 0; i < validationErrors.Count; i++)
            {
                Console.WriteLine(validationErrors[i]);
            }

            
        }
    }
}

/* 1.What was the most complex part of the assignment and why?
 
   The most complex part was calculating the month-to-month growth percentage for each item because
   Managing nested dictionaries without using LINQ required careful handling of keys and loops.
   data had to be grouped properly month-wise and item-wise before comparing the revenue values.
   
   
2. Describe a bug you expect to hit while implementing this  and how you would debug it ? 

   One possible bug is incorrect parsing because SKU names contain spaces. Another issue could be division by zero
   during growth percentage calculation.
   I would debug this by:-
                     Printing intermediate values
                     Verifying parsed columns
                     Using breakpoints in Visual Studio
                     Checking dictionary values before calculations



3. Does your solution handle larger datasets without any performance implications?

    Yes, The solution uses dictionaries for fast lookup andaggregation.Since the program processes records
    in a single pass for most operations, it performs efficiently even with larger datasets. Memory usage is also controlled
    because only required structures are stored. /*





