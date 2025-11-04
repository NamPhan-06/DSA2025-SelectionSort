using System;
using System.Collections.Generic;
using System.Diagnostics; 
using System.Linq;
public class SortableItem // Gắn tag cho các phần tử
{
    public int Value { get; set; }
    public char? Tag { get; set; } //Dùng char? thay vì char để Tag có thể nhận giá trị null (đối với phần tử thường)
    public override string ToString() //Format lại nhìn cho đẹp, có Tag thì in cả Value cả Tag, không thì chỉ in Value
    {
        if (Tag.HasValue)
        {
            return $"({Value}, '{Tag.Value}')";
        }
        return Value.ToString();
    }
}

public static class Sorter // Thuật toán Selection Sort
{
    public static void SelectionSort(List<SortableItem> list)
    {
        int n = list.Count;

        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;

            for (int j = i + 1; j < n; j++)
            {
                if (list[j].Value < list[minIndex].Value) // So sánh Value chứ không so Tag
                {
                    minIndex = j; // Hoán đổi giá trị
                }
            }

            // Hoán đổi vị trí 
            SortableItem temp = list[minIndex];
            list[minIndex] = list[i];
            list[i] = temp;
        }
    }
}

public class Program
{
    private static void PrintSpecialItems(List<SortableItem> list, int specialValue)     // Hàm phụ trợ để tìm và in 3 phần tử đặc biệt
    {
        // Dùng LINQ để lọc ra các phần tử có Tag
        var specialItems = list.Where(item => item.Tag.HasValue && item.Value == specialValue);

        Console.WriteLine($"Thu tu tim thay: [{string.Join(", ", specialItems)}]");
    }
    public static void Main(string[] args)
    {


        const int TOTAL_ELEMENTS = 10000;
        const int SPECIAL_VALUE = 500; // Giá trị dùng chung cho 3 phần tử đặc biệt

        Console.WriteLine($"Dang tao danh sach {TOTAL_ELEMENTS:N0} phan tu...");

        Random rand = new Random();
        var items = new List<SortableItem>(TOTAL_ELEMENTS);

        for (int i = 0; i < TOTAL_ELEMENTS - 3; i++) // Thêm 9997 phần tử ngẫu nhiên
        {
            items.Add(new SortableItem { Value = rand.Next(0, 1000), Tag = null });
        }

        // Thêm 3 phần tử đặc biệt có cùng Value vào các vị trí ngẫu nhiên, thứ tự Tag ban đầu là '1', '2', '3'
        // Dùng Insert thay vì Add để chèn 3 phần tử đặc biệt vào vị trí ngẫu nhiên để dữ liệu mô phỏng thật hơn
        items.Insert(rand.Next(0, items.Count), new SortableItem { Value = SPECIAL_VALUE, Tag = '1' });
        items.Insert(rand.Next(0, items.Count), new SortableItem { Value = SPECIAL_VALUE, Tag = '2' });
        items.Insert(rand.Next(0, items.Count), new SortableItem { Value = SPECIAL_VALUE, Tag = '3' });

        Console.WriteLine("Da tao xong danh sach.");
        Console.WriteLine();

        Console.WriteLine($"Trang thai ban dau cua 3 phan tu dac biet Value = {SPECIAL_VALUE}");
        PrintSpecialItems(items, SPECIAL_VALUE);
        Console.WriteLine();

        Stopwatch stopwatch = new Stopwatch();

        Console.WriteLine("Bat dau chay Selection Sort...");

        stopwatch.Start(); // Bắt đầu đếm giờ
        Sorter.SelectionSort(items);
        stopwatch.Stop(); // Dừng đếm giờ

        Console.WriteLine("Sap xep hoan tat!");
        Console.WriteLine();

        Console.WriteLine("Ket qua:");
        Console.WriteLine($"Tong thoi gian chay: {stopwatch.Elapsed.TotalMilliseconds:F2} ms"); 
        Console.WriteLine();

        Console.WriteLine($"Trang thai cua 3 phan tu dac biet sau sap xep: "); 
        PrintSpecialItems(items, SPECIAL_VALUE); // Thứ tự tag bị thay đổi => Selection Sort không ổn định đối với các giá trị bằng nhau
    }
}
