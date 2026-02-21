
// using Domain.Entities;

// var orders = new List<Order>()
// {
//     new Order
//     {
//         Id = 1,
//         CustomerName = "Alijon",
//         TotalAmount = 1200,
//         ItemsCount = 3,
//         IsDelivered = false,
//         CreatedAt = DateTime.Now.AddDays(-2)
//     },
//     new Order
//     {
//         Id = 2,
//         CustomerName = "Zarina",
//         TotalAmount = 4500,
//         ItemsCount = 8,
//         IsDelivered = true,
//         CreatedAt = DateTime.Now.AddDays(-10)
//     },
//     new Order
//     {
//         Id = 3,
//         CustomerName = "Farrukh",
//         TotalAmount = 900,
//         ItemsCount = 1,
//         IsDelivered = false,
//         CreatedAt = DateTime.Now.AddDays(-1)
//     }
// };

// var deliveredOrders=orders.Where(o=> o.IsDelivered==true).ToList();
// var  pendingOrders=orders.Where(o=> o.IsDelivered==false).ToList();
// var expensiveOrders = orders.Where(o => o.ItemsCount > 5).ToList();
// foreach (var o in expensiveOrders)
// {
//     o.TotalAmount *= 1.10m;
// }


// var list = new List<int> { 7, 2, 9, 1, 5, 8, 3, 6, 4 };
// list.Sort();
// foreach (var item in list)
// {
//     System.Console.WriteLine(item);
// }




// var list = new List<int> { 7, 2, 9, 1, 5, 8, 3, 6, 4 };
// list.Clear();
// System.Console.WriteLine(list.Count);



// var list = new List<int> { 7, 2, 9, 1, 5, 8, 3, 6, 4 };
// System.Console.WriteLine(list.Max());
// System.Console.WriteLine(list.Min());




// var list = new List<int> { 7, 2, 9, 1, 5, 8, 3, 6, 4 };
// list.RemoveAll(x => x < 7);
// foreach (var item in list)
// {
//     System.Console.WriteLine(item);
// }




// var nums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
// var rnd = new Random();
// for (int i = nums.Count - 1; i > 0; i--)
// {
//     int j = rnd.Next(i + 1);
//     (nums[i], nums[j]) = (nums[j], nums[i]);
// }
// Console.WriteLine("Task 10 shuffled: " + string.Join(", ", nums));
