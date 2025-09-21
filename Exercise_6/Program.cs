internal class Program
{
    struct Member
    {
        public identifier Id;
        public string Name;
        public int Tasks_done;
        public Member(identifier id, string name, int tasks_done)
        {
            Id = id;
            Name = name;
            Tasks_done = tasks_done;
        }
    }
    struct identifier
    {
        public int Group;
        public int Number;
        public identifier(int group, int number)
        {
            Group = group;
            Number = number;
        }
    }
    private static void Main(string[] args)
    {
        VD1_Ex01();
        VD1_Ex02();
        VD2();
    }
    private static void VD1_Ex01()
    {
        Console.WriteLine("Vi du 1");
        Console.WriteLine("Bai 1");
        int[][] numbers = new int[4][];
        numbers[0] = new int[5] { 1, 1, 1, 1, 1 };
        numbers[1] = new int[2] { 2, 2 };
        numbers[2] = new int[4] { 3, 3, 3, 3 };
        numbers[3] = new int[2] { 4, 4 };
        output(numbers);
    }
    static void VD1_Ex02()
    {
        Console.WriteLine("Bai 2");
        Random rand = new Random();
        //int row_value= rand.Next(1, 10);
        int[][] jagged_arr = new int[rand.Next(3, 10)][];
        for (int i=0 ;i< jagged_arr.Length; i++)
        {
            //int col_value = rand.Next(1, 10);
            jagged_arr[i] = new int[rand.Next(1, 10)];
            for (int j = 0; j < jagged_arr[i].Length; j++)
            {
                jagged_arr[i][j] = rand.Next(1,100);
            }
        }
        output(jagged_arr);
        int maxx = int.MinValue;
        for (int i=0;i<jagged_arr.Length;i++)
        {
            int max_in_row = findmax(jagged_arr[i]);
            Console.WriteLine($"So lon nhat hang {i+1} la {max_in_row}");
            if(max_in_row > maxx)
            {
                maxx = max_in_row;
            }
        }
        Console.WriteLine($"So lon nhat trong mang la {maxx} \n");
        Console.WriteLine("Mang sau khi duoc sap xep tang dan:");
        for(int i=0;i<jagged_arr.Length;i++)
        {
            bubble_sort_asc(jagged_arr[i]);
        }    
        output(jagged_arr);
        Console.Write("So nguyen to trong mang la: ");
        List<int> primes = new List<int>();
        for (int i=0;i<jagged_arr.Length;i++)
        {
            //Console.WriteLine($"So nguyen to trong hang ");
            for(int j=0;j<jagged_arr[i].Length;j++)
            {
                if (check_prime(jagged_arr[i][j])&& !primes.Contains(jagged_arr[i][j]))
                {
                    primes.Add(jagged_arr[i][j]);
                }    
            }
        }
        if (primes.Count == 0)
        {
            Console.Write("Khong co so nguyen to nao trong mang");
        }
        else
        {
            for (int i = 0; i < primes.Count; i++)
            {
                Console.Write(primes[i] + " ");
            }
        }
        Console.Write("\n\nBan muon tim vi tri cua so: ");
        int x = 0;
        while(!int.TryParse(Console.ReadLine(),out x))
        {
            Console.Write("Ki tu khong hop le, nhap lai: ");
        }
        int count = 0;
        for (int i=0;i<jagged_arr.Length;i++)
        {
            for (int j=0;j<jagged_arr[i].Length;j++)
            {
                if(jagged_arr[i][j]==x)
                {
                    Console.WriteLine($"Tim thay so {x} thu {++count} tai hang {i+1}, cot {j+1}");
                }    
            }
        }
    }
    static void VD2()
    {
        int[] numofmembers = new int[3] { 5, 3, 6 };
        Member[][] group = new Member[3][];
        for (int i = 0; i < group.Length; i++)
        {
            group[i] = new Member[numofmembers[i]];
        }
        Console.WriteLine($""""
            ============================================
                          Quan ly nhan vien
            ============================================
            Menu chuc nang:
                1. Nhap du lieu thu cong
                2. Nhap du lieu tu dong
                0. Thoat chuong trinh

            """");
        Console.Write("Chon: ");
        char choice = Console.ReadKey().KeyChar;
        while (choice != '1' && choice != '2' && choice != '0')
        {
            Console.Write("\nLua chon khong hop le. Vui long chon lai: ");
            choice = Console.ReadKey().KeyChar;
        }
        Console.WriteLine();
        switch (choice)
        {
            case '1':
                hand_input(numofmembers, group);
                break;
            case '2':
                Auto_input(group);
                break;
            case '0':
                Console.WriteLine("Thoat chuong trinh");
                return;
        }
        Console.WriteLine("Du lieu da duoc nhap thanh cong\n");
        while (true)
        {
            Console.WriteLine($""""
            ============================================
                          Quan ly nhan vien
            ============================================
            Menu chuc nang:
                1. In danh sach nhan vien theo nhom
                2. Tim kiem nhan vien theo ID
                3. In thong tin nhan vien hoan thanh nhieu cong viec nhat
                0. Thoat chuong trinh

            """");
            Console.Write("Chon: ");
            choice = Console.ReadKey().KeyChar;
            while (choice != '1' && choice != '2' && choice != '3' && choice != '0')
            {
                Console.Write("\nLua chon khong hop le. Vui long chon lai: ");
                choice = Console.ReadKey().KeyChar;
            }
            Console.WriteLine();
            switch (choice)
            {
                case '1':
                    print_list(group);
                    break;
                case '2':
                    find_member(group);
                    break;
                case '3':
                    print_topmem(group);
                    break;
                case '0':
                    Console.WriteLine("Thoat chuong trinh\nCam on ban da su dung");
                    return;
            }
        }
    }
    static bool check_prime(int n)
    {
        if(n<2) return false;
        for(int i=2;i<=Math.Sqrt(n);i++)
        {
            if(n%i==0) return false;
        }    
        return true;
    }
    static void bubble_sort_asc(int[] arr)
    {
        for(int i=0;i<arr.Length-1;i++)
        {
            for(int j=0;j<arr.Length-i-1;j++)
            {
                if(arr[j]>arr[j+1])
                {
                    swap(ref arr[j+1],ref arr[j]);
                }
            }    
        }    
    }
    static void swap(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }
    static void output(int [][] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write($"Hang {i+1} chua: ");
            for (int j = 0; j < arr[i].Length; j++)
            {
                Console.Write(arr[i][j] + " ");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }
    static int findmax(params int[] arr)
    {
        int max = int.MinValue;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] > max)
            {   
                max = arr[i];
            }
        }
        return max;
    }
    private static void hand_input(int[] numofmembers, Member[][] group)
    {
        Console.WriteLine("Nhap du lieu thu cong");
        Console.WriteLine($"Ban se nhap 3 nhom\n\t nhom 1 {numofmembers[0]} thanh vien \n\tnhom 2 {numofmembers[1]} thanh vien\n\tnhom 3 {numofmembers[2]} thanh vien");
        for (int i = 0; i < group.Length; i++)
        {
            Console.WriteLine("Nhap x neu ban khong muon nhap thu cong nua");
            for (int j = 0; j < group[i].Length; j++)
            {
                Console.WriteLine($"Nhom {i + 1}, thanh vien thu {j + 1}:");
                Console.Write("Nhap ten: ");
                group[i][j].Name = Console.ReadLine();
                while (string.IsNullOrWhiteSpace(group[i][j].Name))
                {
                    Console.Write("Ten khong hop le. Vui long nhap lai: ");
                    group[i][j].Name = Console.ReadLine();
                }
                if (group[i][j].Name.ToLower() == "x")
                {
                    Console.WriteLine("Huy nhap du lieu thu cong");
                    Auto_input(group, i, j);
                    return;
                }
                group[i][j].Id = new identifier(i + 1, j + 1);
                Console.Write("Nhap so cong viec da hoan thanh: ");
                string input = Console.ReadLine();
                if (input.ToLower() == "x")
                {
                    Console.WriteLine("Huy nhap du lieu thu cong");
                    Auto_input(group, i, j);
                    return;
                }
                while (!int.TryParse(input, out group[i][j].Tasks_done) || group[i][j].Tasks_done < 0)
                {
                    Console.Write("So cong viec khong hop le. Vui long nhap lai: ");
                    input = Console.ReadLine();
                    if (input.ToLower() == "x")
                    {
                        Console.WriteLine("Huy nhap du lieu thu cong");
                        Auto_input(group, i, j);
                        return;
                    }
                }
            }
        }
    }
    private static void print_topmem(Member[][] group)
    {
        int max_tasks = group[0][0].Tasks_done;
        Member top_member = group[0][0];
        for (int i = 0; i < group.Length; i++)
        {
            for (int j = 0; j < group[i].Length; j++)
            {
                if (group[i][j].Tasks_done > max_tasks)
                {
                    max_tasks = group[i][j].Tasks_done;
                    top_member = group[i][j];
                }
            }
        }
        Console.WriteLine($"Nhan vien hoan thanh nhieu cong viec nhat la:\n\tTen: {top_member.Name}\n\tID: N{top_member.Id.Group}T{top_member.Id.Number}\n\tSo cong viec da hoan thanh la: {top_member.Tasks_done}");
    }
    private static void find_member(Member[][] group)
    {
        Console.WriteLine("Tim kiem nhan vien bang ID (x de huy)");
        Console.WriteLine("VD: David nhom 1, thu 4 se co ID: N1T4");
        Console.Write("Nhap ID: ");
        string input = Console.ReadLine();
        input = input.ToUpper().Trim();
        if (input == "X")
        {
            Console.WriteLine("Huy tim kiem");
            Console.WriteLine();
            return;
        }
        int g_find = 0;
        int num_member_find = 0;
        while (input.Length < 4 || input[0] != 'N' || !input.Contains("T") || !int.TryParse(input.Substring(1, input.IndexOf('T') - 1), out g_find) || !int.TryParse(input.Substring(input.IndexOf('T') + 1, input.Length - input.IndexOf('T') - 1), out num_member_find))
        {
            Console.Write("ID khong hop le. Vui long nhap lai: ");
            input = Console.ReadLine().ToUpper().Trim();
            if (input == "X")
            {
                Console.WriteLine("Huy tim kiem");
                return;
            }
        }
        int tIndex = input.IndexOf('T');
        bool found = false;
        for (int i = 0; i < group.Length; i++)
        {
            for (int j = 0; j < group[i].Length; j++)
            {
                if (group[i][j].Id.Group == g_find && group[i][j].Id.Number == num_member_find)
                {
                    Console.WriteLine($"\nThong tin nhan vien co ID {input}:");
                    Console.WriteLine($"\tTen: {group[i][j].Name}");
                    Console.WriteLine($"\tSo cong viec da hoan thanh: {group[i][j].Tasks_done}\n");
                    found = true;
                    return;
                }
            }
        }
        if (!found)
        {
            Console.WriteLine($"\nKhong tim thay nhan vien co ID {input}\n");
            Console.WriteLine("Ban co muon tim lai? ");
            Console.WriteLine("\t y de tim lai");
            Console.WriteLine("\t bat ky phim nao de thoat");
            Console.Write("Nhap: ");
            char choice = Console.ReadKey().KeyChar;
            if (choice == 'y' || choice == 'Y')
            {
                Console.WriteLine();
                find_member(group);
            }
            else
            {
                return;
            }
        }

    }
    private static void print_list(Member[][] group)
    {
        Console.WriteLine("Danh sach thanh vien:\n");
        for (int i = 0; i < group.Length; i++)
        {
            Console.WriteLine($"Nhom {i + 1} gom:");
            for (int j = 0; j < group[i].Length; j++)
            {
                Console.WriteLine($"\tID: N{group[i][j].Id.Group}T{group[i][j].Id.Number}");
                Console.WriteLine($"\tTen: {group[i][j].Name}");
                Console.WriteLine($"\tSo cong viec da hoan thanh: {group[i][j].Tasks_done}\n");
            }
            Console.WriteLine();
        }
    }
    private static void Auto_input(Member[][] group, int i_ndex = 0, int j_ndex = 0)
    {
        Console.WriteLine("Du lieu dang duoc nhap tu dong");
        string[] names = new string[] { "Alice", "Bob", "Charlie", "David", "Eve", "Frank", "Grace", "Heidi", "Ivan", "Judy", "Mallory", "Niaj", "Olivia", "Peggy" };
        bool jFirst = true;
        Random rand = new Random();
        for (int i = i_ndex; i < group.Length; i++)
        {
            for (int j = 0; j < group[i].Length; j++)
            {
                if (jFirst)
                {
                    jFirst = false;
                    j = j_ndex;
                }
                int nameIndex = (i * group[i].Length + j) % names.Length;
                group[i][j] = new Member(new identifier(i + 1, j + 1), names[nameIndex], rand.Next(0, 101));
            }
        }
    }
}