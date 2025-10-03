 using System;

class meal planning
{
    static string[,,] meals = new string[3, 3, 3]
    {
        {   //low calorie diet
            { "اسموتی پروتیین اسفناج", "املت سبزیجات", "اسموتی توت و موز" },   
            { "سالاد مرغ و سبزیجات", "برنج قهوه ای با سبزیجات", "مرغ کبابی" },          
            { "سالاد کینوا", "سوپ کرفس", "خوراک لوبیا" },
           
        }   //full of protein
        {   
            { "پنیر کوتیج", "دسر ماست یونانی با توت فرنگی", "تست مرغ و پنیر" }, 
            { "سینه مررغ گریل شده با کینوا و سبزیجات", "ماهی سالمون با عدس و سبزیجات", "سالاد تن ماهی" },         
            { "پاستا سبوس دار", "خوراک بوقلمون", "سوپ مرغ" }            
        },
        {   // vegetarianism
            { "اسموتی میوه ای  با پروتیین گیاهی", "تست اواکادو", "صبحانه میوه‌ای" },             
            { "خوراک لوبیا سبز", "عدس پلو", "سالاد نخود" },          
            { "خوراک سبزیجات", "سالاد فصل", "سوپ عدس" }             
        }
    };

    static string[,] ingredients = new string[9, 4]
    {
        { "اسموتی پروتیین اسفناج", "1 فنجان اسفناج", "1 عدد اواکادو", "1 فنجان اناناس" },
        {"املت سبزیجات", "2 تخم مرغ", "سبزیجات دلخواه", "روغن زیتون" },
        {"اسموتی توت وموز", "1.2 فنجان تمشک", "1 موز", "1.4 فنجان زغال اخته" },
        { "پنیر کوتیج", "1 فنجان پنیر کوتیج کم چرب", "کمی دارچین یا عسل", "28 گرم بادامو" },
        { "دسر ماست یونانی با توت فرنگی", "2 عدد توت فرنگی", "1 قاشق عسل", "1.2 جو دوسرپرک" },
        { "تست مرغ و پنیر", "نان:2:2", "مرغ:1:20", "پنیر:1:8" },
        { "خوراک لوبیا سبز", "لوبیا سبز:1:12", "گوجه:2:4", "پیاز:1:3" },
        { "عدس پلو", "عدس:1:10", "برنج:1:20", "پیاز:1:3" },
        { "سالاد نخود", "نخود:1:15", "خیار:1:3", "گوجه:1:4" }
    };

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // diet selection
        Console.WriteLine("یک رژیم انتخاب کنید:");
        Console.WriteLine("1- کم کالری");
        Console.WriteLine("2- پر پروتئین");
        Console.WriteLine("3- گیاه خواری");
        int dietChoice = int.Parse(Console.ReadLine()) - 1;

        // choose the day
        string[] days = { "شنبه", "یکشنبه", "دوشنبه", "سه شنبه", "چهارشنبه", "پنجشنبه", "جمعه" };
        Console.WriteLine("\nروز مورد نظر را انتخاب کنید:");
        for (int i = 0; i < days.Length; i++)
            Console.WriteLine($"{i + 1}- {days[i]}");
        int dayChoice = int.Parse(Console.ReadLine());

        
        Console.WriteLine("\nکدام وعده را می‌خواهید انتخاب کنید؟");
        Console.WriteLine("1- صبحانه");
        Console.WriteLine("2- ناهار");
        Console.WriteLine("3- شام");
        int mealType = int.Parse(Console.ReadLine()) - 1;

        // show food offer
        Console.WriteLine($"\nبرای {days[dayChoice - 1]} ({GetMealName(mealType)}) پیشنهادها:");
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"{i + 1}- {meals[dietChoice, mealType, i]}");
        }

        Console.Write("\nغذا را انتخاب کنید: ");
        int foodChoice = int.Parse(Console.ReadLine()) - 1;

        string selectedMeal = meals[dietChoice, mealType, foodChoice];
        Console.WriteLine($"\n شما انتخاب کردید: {selectedMeal}");

        //display raw materials and cost
        ShowIngredients(selectedMeal);

        Console.WriteLine("\n--- پایان برنامه ---");
    }

    // get the name of the meal
    static string GetMealName(int mealType)
    {
        if (mealType == 0) return "صبحانه";
        if (mealType == 1) return "ناهار";
        return "شام";
    }

    // dispaying the ingredients of a dish
    static void ShowIngredients(string mealName)
    {
        double total = 0;
        for (int i = 0; i < ingredients.GetLength(0); i++)
        {
            if (ingredients[i, 0] == mealName)
            {
                Console.WriteLine("\nمواد اولیه لازم:");
                for (int j = 1; j < ingredients.GetLength(1); j++)
                {
                    if (ingredients[i, j] == null) continue;
                    string[] parts = ingredients[i, j].Split(':');
                    string name = parts[0];
                    int qty = int.Parse(parts[1]);
                    int price = int.Parse(parts[2]);
                    int cost = qty * price;
                    Console.WriteLine($"- {name} ×{qty} (قیمت واحد {price}) = {cost} تومان");
                    total += cost;
                }
                break;
            }
        }
        Console.WriteLine($" هزینه کل: {total} تومان");
    }
}
