//https://github.com/cuongpham87/baitap_manghaichieu_duongcheohinhvuong.git
//Mục tiêu: Luyện tập thao tác với mảng 2 chiều
//Nội dung: iết một ứng dụng cho phép người dùng nhập vào một ma trận vuông của các số thực, sau đó tính ra cho người dùng tổng của các số ở đường chéo chính.

//Ma trận vuông là một ma trận có chiều cao và chiều rộng bằng nhau.

//Đường chéo chính là tập hợp các phần tử được định vị bằng tọa độ [i][i].
using System;
using System.Globalization;

public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Chương trình tính tổng đường chéo chính của ma trận vuông (các phần tử kiểu thực).");

        int n;
        Console.Write("Nhập kích thước n của ma trận vuông (số nguyên dương): ");
        while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
        {
            Console.Write("Giá trị không hợp lệ. Vui lòng nhập một số nguyên dương cho n: ");
        }

        double[,] a = new double[n, n];
        Console.WriteLine("Nhập ma trận, mỗi hàng trên một dòng, các phần tử cách nhau bởi dấu cách hoặc tab.");
        Console.WriteLine("Ví dụ hàng 1 của ma trận 3x3: 1 2 3");

        for (int i = 0; i < n; i++)
        {
            while (true)
            {
                Console.Write($"Hàng {i + 1}: ");
                string line = Console.ReadLine() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(line))
                {
                    Console.WriteLine("Dòng rỗng, hãy nhập lại.");
                    continue;
                }

                string[] parts = line.Trim().Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != n)
                {
                    Console.WriteLine($"Cần {n} phần tử nhưng nhận được {parts.Length}. Nhập lại hàng {i + 1}.");
                    continue;
                }

                bool ok = true;
                for (int j = 0; j < n; j++)
                {
                    // Cho phép dấu chấm thập phân theo chuẩn invariant (.) và các biểu diễn khoa học
                    if (!double.TryParse(parts[j], NumberStyles.Any, CultureInfo.InvariantCulture, out a[i, j]))
                    {
                        // Thử theo culture hiện tại (ví dụ dùng dấu phẩy)
                        if (!double.TryParse(parts[j], NumberStyles.Any, CultureInfo.CurrentCulture, out a[i, j]))
                        {
                            Console.WriteLine($"Phần tử thứ {j + 1} ('{parts[j]}') không phải số thực hợp lệ. Nhập lại hàng.");
                            ok = false;
                            break;
                        }
                    }
                }

                if (ok) break;
            }
        }

        double sum = 0.0;
        for (int i = 0; i < n; i++)
        {
            sum += a[i, i];
        }

        Console.WriteLine();
        Console.WriteLine($"Tổng các phần tử trên đường chéo chính: {sum}");
    }
}