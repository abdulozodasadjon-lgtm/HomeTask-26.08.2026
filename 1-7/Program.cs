// List<int> Addrange(List<int> arr1, List<int> arr2)
// {
//     arr1.AddRange(arr2);
//     var arr3 = arr1.Distinct().ToList();

//     return arr3 ;
// }

// List<int> nums1 = [1, 2, 3, 4, 5, 6];
// List<int> nums2 = [6, 7, 8, 9, 0, 6];

// List<int> ansver = Addrange(nums1, nums2);

// foreach (var item in ansver)
// {
//     System.Console.WriteLine($"{item}");
// }

//                  Task 2 \\



// List<int> Removing(List<int> arr1)
// {
//     arr1.RemoveAll(p => p % 2 != 0);

//     return arr1;
// }
// List<int> ints = [1, 2, 3, 4, 5, 6];

// Removing(ints);
// foreach (var item in ints)
// {
//     System.Console.WriteLine($"{item}");
// }


//              Task 3 \\

// int temp = 0;
// void RandomIndex(List<int> ints)
// {
//     Random random = new Random();
//     for(int i = 0; i < ints.Count; i ++)
//     {
//         int j = random.Next(0, ints.Count);
//         temp = ints[i];
//         ints[i] = ints[j];
//         ints[j] = temp;

//     }
//     foreach (var item in ints)
//     {
//         System.Console.Write($"{item}  ");
//     }
// }

// List<int> ints = [1, 2, 3, 4, 5, 6, 7, 8, 9, 0];
// RandomIndex(ints);


//                  Task 5 \\

// void GetAll(List<int> ints, List<int> ints1, List<int> ints2)
// {
//     ints.AddRange(ints1);
//     ints.AddRange(ints2);

//     foreach (var item in ints)
//     {
//         System.Console.Write($"{item}, ");
//     }
// }

// List<int> ints = [1, 2, 3, 4, 5, 6];
// List<int> ints1 = [7, 8, 9, 10, 11, 12];
// List<int> ints2 = [13, 14, 15, 16];

// GetAll(ints, ints1, ints2);



//                      Task 6 \\



// List<int> Addrange(List<int> arr1, List<int> arr2)
// {
//     arr1.AddRange(arr2);
//     var arr3 = arr1.Distinct().ToList();

//     return arr3 ;
// }

// List<int> nums1 = [1, 2, 3, 4, 5, 6];
// List<int> nums2 = [6, 7, 8, 9, 0, 6];

// List<int> ansver = Addrange(nums1, nums2);

// foreach (var item in ansver)
// {
//     System.Console.WriteLine($"{item}");
// }



//                  Task 7 \\



// List<int> Addrange(List<int> arr1)
// {
//     var arr3 = arr1.Distinct().ToList();

//     return arr3 ;
// }

// List<int> nums1 = [1, 2, 2, 4, 5, 6];

// List<int> ansver = Addrange(nums1);

// foreach (var item in ansver)
// {
//     System.Console.WriteLine($"{item}");
// }