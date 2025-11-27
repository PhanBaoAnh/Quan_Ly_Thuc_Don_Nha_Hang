using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace RestaurantMenu_Final_UpdateFull
{
    // ==========================================
    // PHẦN 1: MÔ HÌNH DỮ LIỆU
    // ==========================================
    public class MenuItem
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Group { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }
    }

    public class Combo
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<string> ItemIds { get; set; } = new List<string>();
        public int DiscountPercent { get; set; }
    }

    // ==========================================
    // PHẦN 2: QUẢN LÝ NGHIỆP VỤ (MANAGER)
    // ==========================================
    public class RestaurantManager
    {
        private Dictionary<string, MenuItem> menu = new Dictionary<string, MenuItem>();
        private List<Combo> combos = new List<Combo>();

        private const string FileMenu = "menu_data.txt";
        private const string FileCombo = "combos_data.txt";

        public void InitData()
        {
            if (File.Exists(FileMenu)) LoadMenuFromFile();
            else
            {
                AddDishInternal("Bò Bít Tết", "Món Chính", 120000, 50);
                AddDishInternal("Rượu Vang", "Đồ Uống", 85000, 100);
                AddDishInternal("Salad Nga", "Khai Vị", 45000, 30);
                SaveMenuToFile();
            }
            if (File.Exists(FileCombo)) LoadCombosFromFile();
        }

        // --- XỬ LÝ FILE ---
        private void SaveMenuToFile()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(FileMenu, false, Encoding.UTF8))
                {
                    foreach (var item in menu.Values)
                        sw.WriteLine($"{item.Id}|{item.Name}|{item.Group}|{item.Price}|{item.Stock}");
                }
            }
            catch { }
        }

        private void LoadMenuFromFile()
        {
            try
            {
                menu.Clear();
                foreach (string line in File.ReadAllLines(FileMenu, Encoding.UTF8))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] p = line.Split('|');
                    if (p.Length == 5)
                    {
                        var item = new MenuItem { Id = p[0], Name = p[1], Group = p[2], Price = double.Parse(p[3]), Stock = int.Parse(p[4]) };
                        if (!menu.ContainsKey(item.Id)) menu.Add(item.Id, item);
                    }
                }
            }
            catch { }
        }

        private void SaveCombosToFile()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(FileCombo, false, Encoding.UTF8))
                {
                    foreach (var c in combos)
                    {
                        string itemsJoined = string.Join(",", c.ItemIds);
                        sw.WriteLine($"{c.Id}|{c.Name}|{c.DiscountPercent}|{itemsJoined}");
                    }
                }
            }
            catch { }
        }

        private void LoadCombosFromFile()
        {
            try
            {
                combos.Clear();
                foreach (string line in File.ReadAllLines(FileCombo, Encoding.UTF8))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] p = line.Split('|');
                    if (p.Length >= 4)
                    {
                        var combo = new Combo { Id = p[0], Name = p[1], DiscountPercent = int.Parse(p[2]) };
                        if (!string.IsNullOrWhiteSpace(p[3])) combo.ItemIds.AddRange(p[3].Split(','));
                        combos.Add(combo);
                    }
                }
            }
            catch { }
        }

        // --- NGHIỆP VỤ MÓN ĂN ---
        private void AddDishInternal(string name, string group, double price, int stock)
        {
            MenuItem item = new MenuItem { Id = GenerateNextId(), Name = name, Group = group, Price = price, Stock = stock };
            menu.Add(item.Id, item);
        }

        public string GenerateNextId()
        {
            if (menu.Count == 0) return "M01";
            int maxId = 0;
            foreach (var key in menu.Keys)
            {
                if (key.StartsWith("M") && int.TryParse(key.Substring(1), out int currentNum))
                    if (currentNum > maxId) maxId = currentNum;
            }
            return "M" + (maxId + 1).ToString("D2");
        }

        public bool AddDish(MenuItem item)
        {
            if (menu.ContainsKey(item.Id)) return false;
            menu.Add(item.Id, item); SaveMenuToFile(); return true;
        }

        public bool DeleteDish(string id)
        {
            bool r = menu.Remove(id); if (r) SaveMenuToFile(); return r;
        }

        // [CẬP NHẬT MỚI] Hàm sửa toàn bộ thông tin
        public bool UpdateDishFull(string id, string newName, string newGroup, double newPrice, int newStock)
        {
            if (!menu.ContainsKey(id)) return false;

            // Cập nhật các trường
            var item = menu[id];
            item.Name = newName;
            item.Group = newGroup;
            item.Price = newPrice;
            item.Stock = newStock;

            SaveMenuToFile();
            return true;
        }

        public List<MenuItem> GetAll() => menu.Values.OrderBy(x => x.Group).ThenBy(x => x.Name).ToList();

        public List<MenuItem> Search(string kw)
        {
            if (string.IsNullOrWhiteSpace(kw)) return GetAll();
            return menu.Values.Where(m => m.Id.ToLower().Contains(kw.ToLower()) || m.Name.ToLower().Contains(kw.ToLower())).ToList();
        }

        // --- NGHIỆP VỤ COMBO ---
        public void AddCombo(string name, int discount, List<string> itemIds)
        {
            string newId = "CB" + (combos.Count + 1).ToString("D2");
            Combo c = new Combo { Id = newId, Name = name, DiscountPercent = discount, ItemIds = itemIds };
            combos.Add(c);
            SaveCombosToFile();
        }

        public List<Combo> GetCombos() => combos;
        public bool DeleteCombo(string id)
        {
            var c = combos.FirstOrDefault(x => x.Id == id);
            if (c != null) { combos.Remove(c); SaveCombosToFile(); return true; }
            return false;
        }
        public double CalculateComboOriginalPrice(Combo c)
        {
            double total = 0;
            foreach (var itemId in c.ItemIds) if (menu.ContainsKey(itemId)) total += menu[itemId].Price;
            return total;
        }
    }

    // ==========================================
    // PHẦN 3: UI HELPERS
    // ==========================================
    public static class UI
    {
        public static MenuItem SelectDishInteractive(string title, List<MenuItem> items)
        {
            if (items == null || items.Count == 0) return null;
            int selected = 0;
            while (true)
            {
                Console.Clear(); PrintHeader(title);
                Console.WriteLine("\n--- HƯỚNG DẪN: Dùng phím ⬆ ⬇ để chọn, ENTER xác nhận, ESC thoát ---\n");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"┌───────┬──────────────────────────┬──────────────┬──────────────┐");
                Console.WriteLine($"│ MÃ    │ TÊN MÓN                  │ NHÓM         │ GIÁ          │");
                Console.WriteLine($"├───────┼──────────────────────────┼──────────────┼──────────────┤");
                Console.ResetColor();

                for (int i = 0; i < items.Count; i++)
                {
                    string l = $"│ {items[i].Id,-5} │ {Truncate(items[i].Name, 24),-24} │ {Truncate(items[i].Group, 12),-12} │ {items[i].Price,12:N0} │";
                    if (i == selected)
                    {
                        Console.BackgroundColor = ConsoleColor.White; Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine(l); Console.ResetColor();
                    }
                    else Console.WriteLine(l);
                }
                Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine($"└───────┴──────────────────────────┴──────────────┴──────────────┘"); Console.ResetColor();

                ConsoleKeyInfo k = Console.ReadKey();
                if (k.Key == ConsoleKey.UpArrow) { selected--; if (selected < 0) selected = items.Count - 1; }
                else if (k.Key == ConsoleKey.DownArrow) { selected++; if (selected >= items.Count) selected = 0; }
                else if (k.Key == ConsoleKey.Enter) return items[selected];
                else if (k.Key == ConsoleKey.Escape) return null;
            }
        }

        public static int ShowMainMenu(string title, string[] options)
        {
            int selected = 0;
            while (true)
            {
                PrintHeader(title);
                Console.WriteLine("\n--- MENU ĐIỀU KHIỂN ---");
                for (int i = 0; i < options.Length; i++)
                {
                    if (i == selected)
                    {
                        Console.BackgroundColor = ConsoleColor.Gray; Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($" >> {options[i].PadRight(45)} "); Console.ResetColor();
                    }
                    else Console.WriteLine($"    {options[i]}");
                }
                Console.WriteLine("\n[HD]: Dùng phím Mũi Tên để chọn chức năng.");
                ConsoleKeyInfo k = Console.ReadKey();
                if (k.Key == ConsoleKey.UpArrow) { selected--; if (selected < 0) selected = options.Length - 1; }
                else if (k.Key == ConsoleKey.DownArrow) { selected++; if (selected >= options.Length) selected = 0; }
                else if (k.Key == ConsoleKey.Enter) return selected;
            }
        }

        public static void PrintHeader(string title)
        {
            Console.Clear(); Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════╗");
            int p = (52 - title.Length) / 2; string s = new string(' ', Math.Max(0, p));
            Console.WriteLine($"║ {s}{title}{s} ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════╝");
            Console.ResetColor();
        }

        public static void PrintTableFull(List<MenuItem> items)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("┌──────┬──────────────────────────┬─────────────┬──────────────┬───────┐");
            Console.WriteLine("│ MÃ   │ TÊN MÓN ĂN               │ NHÓM        │ GIÁ (VNĐ)    │ TỒN   │");
            Console.WriteLine("├──────┼──────────────────────────┼─────────────┼──────────────┼───────┤");
            Console.ResetColor();
            foreach (var i in items) Console.WriteLine($"│ {i.Id,-4} │ {Truncate(i.Name, 24),-24} │ {Truncate(i.Group, 11),-11} │ {i.Price,12:N0} │ {i.Stock,5} │");
            Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("└──────┴──────────────────────────┴─────────────┴──────────────┴───────┘"); Console.ResetColor();
        }

        private static string Truncate(string v, int l) => (string.IsNullOrEmpty(v) || v.Length <= l) ? v : v.Substring(0, l - 3) + "...";
        public static void PrintSuccess(string m) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine($"\n[THÀNH CÔNG] {m}"); Console.ResetColor(); Console.ReadKey(); }
        public static void PrintError(string m) { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine($"\n[LỖI] {m}"); Console.ResetColor(); Console.ReadKey(); }
    }

    // ==========================================
    // PHẦN 4: CHƯƠNG TRÌNH CHÍNH
    // ==========================================
    class Program
    {
        static RestaurantManager manager = new RestaurantManager();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8; Console.InputEncoding = Encoding.UTF8;
            manager.InitData();

            string[] options = {
                "0. Thoát chương trình",
                "1. Xem danh sách thực đơn",
                "2. Thêm món ăn mới",
                "3. Tìm kiếm món ăn",
                "4. Sửa thông tin món (Tên, Nhóm, Giá...)", // Đổi tên chức năng
                "5. Xóa món ăn",
                "6. QUẢN LÝ COMBO"
            };

            while (true)
            {
                int choice = UI.ShowMainMenu("QUẢN LÝ NHÀ HÀNG - FINAL PRO", options);
                switch (choice)
                {
                    case 0: return;

                    case 1:
                        UI.PrintHeader("DANH SÁCH THỰC ĐƠN");
                        UI.PrintTableFull(manager.GetAll());
                        Console.WriteLine("\nNhấn phím bất kỳ để quay lại..."); Console.ReadKey();
                        break;

                    case 2:
                        UI.PrintHeader("THÊM MÓN MỚI");
                        MenuItem ni = new MenuItem { Id = manager.GenerateNextId() };
                        Console.WriteLine($"[Auto ID]: {ni.Id}");
                        Console.Write("Tên món: "); ni.Name = Console.ReadLine();
                        Console.Write("Nhóm món: "); ni.Group = Console.ReadLine();
                        Console.Write("Giá bán: "); double.TryParse(Console.ReadLine(), out double pp); ni.Price = pp;
                        Console.Write("Tồn kho: "); int.TryParse(Console.ReadLine(), out int ss); ni.Stock = ss;
                        manager.AddDish(ni); UI.PrintSuccess("Đã lưu!");
                        break;

                    case 3:
                        UI.PrintHeader("TÌM KIẾM"); Console.Write("Từ khóa: ");
                        UI.PrintTableFull(manager.Search(Console.ReadLine())); Console.ReadKey();
                        break;

                    // --- CẬP NHẬT MỚI: SỬA TOÀN DIỆN ---
                    case 4:
                        MenuItem uItem = FindAndSelect("SỬA THÔNG TIN MÓN ĂN");
                        if (uItem != null)
                        {
                            Console.Clear();
                            UI.PrintHeader($"ĐANG SỬA: [{uItem.Id}] {uItem.Name.ToUpper()}");
                            Console.WriteLine("Hướng dẫn: Nhập thông tin mới rồi Enter. Để GIỮ NGUYÊN cũ thì bấm Enter luôn.\n");

                            // 1. Sửa Tên
                            Console.Write($"1. Tên món ({uItem.Name}): ");
                            string newName = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(newName)) newName = uItem.Name; // Giữ nguyên

                            // 2. Sửa Nhóm
                            Console.Write($"2. Nhóm ({uItem.Group}): ");
                            string newGroup = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(newGroup)) newGroup = uItem.Group; // Giữ nguyên

                            // 3. Sửa Giá
                            Console.Write($"3. Giá bán ({uItem.Price:N0}): ");
                            string strPrice = Console.ReadLine();
                            double newPrice = uItem.Price; // Mặc định giữ nguyên
                            if (!string.IsNullOrWhiteSpace(strPrice)) double.TryParse(strPrice, out newPrice);

                            // 4. Sửa Tồn kho
                            Console.Write($"4. Tồn kho ({uItem.Stock}): ");
                            string strStock = Console.ReadLine();
                            int newStock = uItem.Stock; // Mặc định giữ nguyên
                            if (!string.IsNullOrWhiteSpace(strStock)) int.TryParse(strStock, out newStock);

                            // Thực hiện Update
                            manager.UpdateDishFull(uItem.Id, newName, newGroup, newPrice, newStock);
                            UI.PrintSuccess("Đã cập nhật thông tin thành công!");
                        }
                        break;

                    case 5:
                        MenuItem dItem = FindAndSelect("XÓA MÓN ĂN");
                        if (dItem != null)
                        {
                            Console.Write($"\nXác nhận xóa '{dItem.Name}'? (y/n): ");
                            if (Console.ReadLine().ToLower() == "y") { manager.DeleteDish(dItem.Id); UI.PrintSuccess("Đã xóa!"); }
                        }
                        break;

                    case 6: ManageCombos(); break;
                }
            }
        }

        static void ManageCombos()
        {
            while (true)
            {
                string[] subOptions = { "0. Quay lại", "1. Danh sách Combo", "2. Tạo Combo mới", "3. Xóa Combo" };
                int subChoice = UI.ShowMainMenu("QUẢN LÝ COMBO", subOptions);

                if (subChoice == 0) return;
                if (subChoice == 1) { ListCombos(); Console.WriteLine("\nBấm phím bất kỳ..."); Console.ReadKey(); }
                else if (subChoice == 2)
                {
                    UI.PrintHeader("TẠO COMBO MỚI");
                    Console.Write("Nhập tên Combo: "); string name = Console.ReadLine();
                    List<string> selectedIds = new List<string>();
                    double tempTotal = 0;
                    while (true)
                    {
                        Console.Clear();
                        Console.WriteLine($"Đang tạo: {name} | Đã chọn: {selectedIds.Count} món | Tổng gốc: {tempTotal:N0}đ");
                        Console.WriteLine("(ENTER: Chọn thêm món | ESC: Hoàn tất chọn)");
                        Console.ReadKey();
                        MenuItem item = UI.SelectDishInteractive("CHỌN MÓN", manager.GetAll());
                        if (item == null) break;
                        selectedIds.Add(item.Id); tempTotal += item.Price;
                        Console.WriteLine($"-> Đã thêm {item.Name}"); System.Threading.Thread.Sleep(500);
                    }
                    if (selectedIds.Count > 0)
                    {
                        Console.Clear();
                        Console.WriteLine($"Tổng giá gốc: {tempTotal:N0}đ");
                        Console.Write("Nhập % giảm giá (VD: 10): "); int.TryParse(Console.ReadLine(), out int discount);
                        manager.AddCombo(name, discount, selectedIds); UI.PrintSuccess("Đã tạo Combo!");
                    }
                }
                else if (subChoice == 3)
                {
                    ListCombos(); Console.Write("\nNhập Mã Combo xóa: ");
                    if (manager.DeleteCombo(Console.ReadLine())) UI.PrintSuccess("Đã xóa!"); else UI.PrintError("Không tìm thấy!");
                }
            }
        }

        static void ListCombos()
        {
            UI.PrintHeader("DANH SÁCH COMBO");
            var combos = manager.GetCombos();
            if (combos.Count == 0) Console.WriteLine("Trống.");
            else foreach (var c in combos)
                {
                    double org = manager.CalculateComboOriginalPrice(c);
                    Console.WriteLine($"[{c.Id}] {c.Name} (-{c.DiscountPercent}%)");
                    Console.WriteLine($"Gồm {c.ItemIds.Count} món. Giá: {org:N0}đ -> {(org * (100 - c.DiscountPercent) / 100):N0}đ");
                    Console.WriteLine(new string('-', 40));
                }
        }

        static MenuItem FindAndSelect(string t)
        {
            UI.PrintHeader(t);
            Console.WriteLine("(Lọc tìm kiếm)"); Console.Write("Nhập tên món (Enter xem tất cả): ");
            var r = manager.Search(Console.ReadLine());
            if (r.Count == 0) { UI.PrintError("Không thấy!"); return null; }
            return UI.SelectDishInteractive(t, r);
        }
    }
}