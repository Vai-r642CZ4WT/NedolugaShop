using KnafeShop.Models;

namespace KnafeShop.Models
{
    public class ProductRepozitor
    {
        
            private List<Product> _products = new List<Product>()
            {
                new Product(){Id=1,Brand="Ontario",Model="UI30381",Category="нож",Price=5670,Description="Складной нож Ontario Ischua Creek blackwash сталь Stainless Steel, рукоять Brown G10",Image="OntarioIschua.webp"},
                new Product(){Id=2,Brand="Boker",Model="T3030B1",Category="нож",Price=5900,Description="Складной нож Boker Camp Knife сталь 4034, рукоять Smoked Oak",Image="T3030B1.webp"},
                new Product(){Id=3,Brand="Cold Steel",Model="CS-49LTC",Category="нож",Price=7200,Description="Складной нож Cold Steel Tuff Lite сталь AUS-8, рукоять Zytel",Image="ColdSteelTuffLite.webp"},
                new Product(){Id=4,Brand="Spyderco",Model="C101PBK",Category="нож",Price=15500,Description="Складной нож Spyderco Delica 4 сталь VG-10, рукоять FRN",Image="SpydercoDelica4.webp"},
                new Product(){Id=5,Brand="Benchmade",Model="535BK-4",Category="нож",Price=28900,Description="Складной нож Benchmade Bugout сталь CPM-S30V, рукоять Grivory",Image="BenchmadeBugout.webp"},
                new Product(){Id=6,Brand="Kershaw",Model="K1770TBLKST",Category="нож",Price=5600,Description="Складной нож Kershaw Leek сталь Sandvik 14C28N, рукоять алюминий",Image="KershawLeek.webp"},
                new Product(){Id=7,Brand="CRKT",Model="CRKT-7320",Category="нож",Price=4200,Description="Складной нож CRKT Pilar сталь 8Cr13MoV, рукоять нержавеющая сталь",Image="CRKTPilar.webp"},
                new Product(){Id=8,Brand="Zero Tolerance",Model="ZT0450",Category="нож",Price=61500,Description="Складной нож Zero Tolerance 0450 сталь S35VN, рукоять титан",Image="ZT0450.webp"},
                new Product(){Id=9,Brand="Bear Archery",Model="Cruzer G2",Category="лук",Price=15200,Description="Универсальный блочный лук с регулируемым усилием натяжения 5-70 фунтов",Image="BearCruzerG2.webp"},
                new Product(){Id=10,Brand="Hoyt",Model="Carbon RX-5",Category="лук",Price=28700,Description="Профессиональный блочный лук с карбоновыми пленчами",Image="HoytCarbonRX5.webp"},
                new Product(){Id=11,Brand="Mathews",Model="V3X 29",Category="лук",Price=32400,Description="Охотничий блочный лук с технологией Crosscentric",Image="MathewsV3X29.webp"},
                new Product(){Id=12,Brand="Огненные Сказки",Model="Голубь",Category="бусина",Price=1200,Description="Темлячная бусина Огненные Сказки Голубь, стекло",Image="DziBea12.webp"},
                new Product(){Id=13,Brand="Wild Heart",Model="Матрешка Череп Кальян",Category="бусина",Price=4170,Description="Бусина темлячная Wild Heart Матрешка Череп 25 Кальян Стразы",Image="DziBead.webp"},
                new Product(){Id=14,Brand="Крымская Бронза",Model="Магистр Йода",Category="бусина",Price=1500,Description="Бусина темлячная Крымская Бронза Магистр Йода",Image="JadeBead.webp"},
                new Product(){Id=15,Brand="Темлячная мастерская Гагарина",Model="Вархаммер пьютер",Category="бусина",Price=1650,Description="Бусина темлячная мастерская Гагарина Вархаммер пьютер",Image="BodhiBead.webp"}

            };
            public List<Product> GetAll()
            {
                return _products;
            }
            public Product GetById(int id)
            {
                return _products.First(Item => Item.Id == id);
            }
    }
    
}

