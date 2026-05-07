using Bogus;
using System.Globalization;
using System.Text;


Console.OutputEncoding = Encoding.UTF8;
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var rng = new Random(42);

// --- Sabit Veriler ---
var regions = new List<(int Id, string Name, string Country, string Climate)>
{
    (1,  "Karadeniz",           "Türkiye",   "Ilıman"),
    (2,  "Ege",                 "Türkiye",   "Akdeniz"),
    (3,  "Akdeniz",             "Türkiye",   "Sıcak"),
    (4,  "İç Anadolu",          "Türkiye",   "Karasal"),
    (5,  "Doğu Anadolu",        "Türkiye",   "Sert"),
    (6,  "Güneydoğu Anadolu",   "Türkiye",   "Kurak"),
    (7,  "Marmara",             "Türkiye",   "Ilıman"),
    (8,  "Alpler",              "Avusturya", "Dağ"),
    (9,  "Patagonia",           "Arjantin",  "Rüzgarlı"),
    (10, "Yosemite",            "ABD",       "Akdeniz"),
};

string[] campsiteNames = {
    "Orman Kenarı Kamp", "Göl Manzarası Kamp", "Dağ Zirvesi Kamp",
    "Şelale Yanı Kamp",  "Çayır Kamp",          "Kayalık Vadi Kamp",
    "Sis Vadisi Kamp",   "Yıldız Gözlem Kamp",  "Nehir Kıyısı Kamp",
    "Çam Ormanı Kamp"
};

string[] facilitiesList = {
    "Tuvalet, Duş, WiFi, Elektrik",
    "Tuvalet, Ateş Yeri, Otopark",
    "Duş, WiFi, Restoran, Çamaşırhane",
    "Tuvalet, Duş, Elektrik, Market",
    "Temel Tuvalet, Ateş Yeri",
    "WiFi, Elektrik, Duş, Restoran, Havuz",
};

string[] trailNames = {
    "Zirve Tırmanışı", "Göl Çevresi",    "Şelale Rotası",
    "Orman Patikası",  "Kaya Geçidi",     "Vadi Turu",
    "Sisli Dağ Yolu",  "Gün Batımı Rotası", "Karlı Doruk"
};

string[] difficulties = { "Kolay", "Orta", "Zor", "Uzman" };
string[] statuses = { "Onaylandı", "Beklemede", "İptal", "Tamamlandı" };
string[] cities = {
    "İstanbul", "Ankara", "İzmir",     "Bursa",   "Antalya",
    "Adana",    "Konya",  "Gaziantep", "Mersin",  "Kayseri",
    "Trabzon",  "Samsun"
};

var faker = new Faker("tr");

string[] firstNames = {
    "Ahmet", "Mehmet", "Mustafa", "Ali", "Hüseyin", "İbrahim", "Hasan", "İsmail",
    "Ömer", "Yusuf", "Murat", "Emre", "Burak", "Serkan", "Kemal", "Tarık",
    "Ayşe", "Fatma", "Zeynep", "Emine", "Hatice", "Elif", "Meryem", "Hacer",
    "Selin", "Büşra", "Merve", "Özge", "Tuğba", "Neslihan", "Gamze", "Derya",
    "Can", "Cem", "Deniz", "Ege", "Fırat", "Güneş", "Hira", "İrem",
    "Kaan", "Leyla", "Mina", "Naz", "Onur", "Pelin", "Rıza", "Seda",
    "Tuba", "Uğur", "Vildan", "Yağmur", "Zafer", "Aslı", "Baran", "Caner",
    "Dilan", "Eren", "Fulya", "Gökhan", "Hande", "İlker", "Jale", "Koray"
};

string[] lastNames = {
    "Yılmaz", "Kaya", "Demir", "Çelik", "Şahin", "Yıldız", "Arslan", "Doğan",
    "Aydın", "Özkan", "Koç", "Kurt", "Özdemir", "Erdoğan", "Kılıç", "Aslan",
    "Çetin", "Polat", "Aktaş", "Bulut", "Güneş", "Korkmaz", "Yavuz", "Keskin",
    "Kaplan", "Karahan", "Bozkurt", "Demirci", "Kara", "Sarı", "Beyaz", "Güler",
    "Akar", "Balcı", "Çakır", "Duman", "Ercan", "Fidan", "Gündüz", "Hatipoğlu",
    "Işık", "Jandarma", "Koca", "Lale", "Mutlu", "Nas", "Ocak", "Pala",
    "Reis", "Soylu", "Tan", "Uysal", "Vural", "Yener", "Zorlu", "Avcı",
    "Bayrak", "Ceylan", "Dalkılıç", "Erdem", "Gökçe", "Hacıoğlu", "İnan", "Karaağaç"
};

// ── CampSites ──────────────────────────────────────────────
Console.WriteLine("CampSites üretiliyor...");
var campsites = new List<(int Id, int RegionId, string Name, int Capacity, decimal Price, string Facilities)>();
for (int i = 1; i <= 200; i++)
{
    campsites.Add((
        i,
        rng.Next(1, 11),
       $"{campsiteNames[rng.Next(campsiteNames.Length)]}",
        rng.Next(10, 201),
        Math.Round((decimal)(rng.NextDouble() * 1050 + 150), 2),
        facilitiesList[rng.Next(facilitiesList.Length)]
    ));
}

// ── Trails ────────────────────────────────────────────────
Console.WriteLine("Trails üretiliyor...");
var trails = new List<(int Id, int CampSiteId, string Name, decimal Length, string Difficulty, int Elevation)>();
int trailId = 1;
foreach (var cs in campsites)
{
    int count = rng.Next(2, 7);
    for (int j = 0; j < count; j++)
    {
        trails.Add((
            trailId++,
            cs.Id,
            $"{trailNames[rng.Next(trailNames.Length)]} {trailId}",
            Math.Round((decimal)(rng.NextDouble() * 33.5 + 1.5), 2),
            difficulties[rng.Next(difficulties.Length)],
            rng.Next(50, 2801)
        ));
    }
}

// ── Guides ────────────────────────────────────────────────
Console.WriteLine("Guides üretiliyor...");
var guides = new List<(int Id, int RegionId, string FullName, int Exp, string Cert, string Phone)>();
var usedGuideNames = new HashSet<string>();

for (int i = 1; i <= 500; i++)
{
    string fullName;
    do
    {
        var fn2 = firstNames[rng.Next(firstNames.Length)];
        var ln1 = lastNames[rng.Next(lastNames.Length)];

        if (rng.Next(100) < 30)
        {
            var ln2 = lastNames[rng.Next(lastNames.Length)];
            while (ln2 == ln1)
                ln2 = lastNames[rng.Next(lastNames.Length)];
            fullName = $"{fn2} {ln1} {ln2}";
        }
        else
        {
            fullName = $"{fn2} {ln1}";
        }
    } while (usedGuideNames.Contains(fullName));

    usedGuideNames.Add(fullName);

    guides.Add((
        i,
        rng.Next(1, 11),
        fullName,
        rng.Next(1, 26),
        $"WLD-{rng.Next(10000, 100000)}",
        faker.Phone.PhoneNumber("+90 5## ### ## ##")
    ));
}

// ── Equipment ─────────────────────────────────────────────
Console.WriteLine("Equipment yazılıyor...");
var equipmentList = new List<(int Id, string Name, string Category, decimal Fee, int Stock)>
{
    (1,  "Ultralight Çadır",          "Çadır",       85.0m,  200),
    (2,  "4 Mevsim Çadır",            "Çadır",      120.0m,  150),
    (3,  "Aile Çadırı",               "Çadır",       95.0m,  100),
    (4,  "-10 Derece Uyku Tulumu",    "Uyku",        65.0m,  300),
    (5,  "3 Mevsim Uyku Tulumu",      "Uyku",        45.0m,  400),
    (6,  "Trekking Sirt Cantasi 65L", "Çanta",       55.0m,  180),
    (7,  "Gunluk Canta 30L",          "Çanta",       35.0m,  250),
    (8,  "Kamp Ocagi ve Tup",         "Mutfak",      40.0m,  200),
    (9,  "Kamp Tencere Seti",         "Mutfak",      25.0m,  300),
    (10, "Su Aritma Filtresi",        "Su",          30.0m,  150),
    (11, "Termal Matras",             "Uyku",        20.0m,  500),
    (12, "Kafa Feneri",               "Aydınlatma",  15.0m,  400),
    (13, "Trekking Botu",             "Giyim",       70.0m,   80),
    (14, "Yagmurluk",                 "Giyim",       50.0m,  200),
    (15, "Pusula ve Harita Seti",     "Navigasyon",  25.0m,  300),
};

// ── Customers ─────────────────────────────────────────────
Console.WriteLine("Customers üretiliyor (50.000)...");
var customers = new List<(int Id, string FullName, string Email, string Phone, string City, string BirthDate)>();
var usedNames = new HashSet<string>();

for (int i = 1; i <= 50000; i++)
{
    string fullName;
    do
    {
        var fn = firstNames[rng.Next(firstNames.Length)];
        var ln1 = lastNames[rng.Next(lastNames.Length)];

        if (rng.Next(100) < 30)
        {
            var ln2 = lastNames[rng.Next(lastNames.Length)];
            while (ln2 == ln1)
                ln2 = lastNames[rng.Next(lastNames.Length)];
            fullName = $"{fn} {ln1} {ln2}";
        }
        else
        {
            fullName = $"{fn} {ln1}";
        }
    } while (usedNames.Contains(fullName));

    usedNames.Add(fullName);

    var emailName = fullName
        .ToLower()
        .Replace(" ", ".")
        .Replace("ı", "i").Replace("ğ", "g").Replace("ü", "u")
        .Replace("ş", "s").Replace("ö", "o").Replace("ç", "c")
        .Replace("İ", "i");

    customers.Add((
        i,
        fullName,
        $"{emailName}{i}@mail.com",
        faker.Phone.PhoneNumber("+90 5## ### ## ##"),
        cities[rng.Next(cities.Length)],
        faker.Date.Between(new DateTime(1970, 1, 1), new DateTime(2000, 12, 31))
              .ToString("yyyy-MM-dd")
    ));
}

// ── Reservations ──────────────────────────────────────────
Console.WriteLine("Reservations üretiliyor (1.000.000)...");
var reservations = new List<(int Id, int CustId, int CsId, int GuideId,
                              string Start, string End, decimal Total, string Status)>();
for (int i = 1; i <= 1_000_000; i++)
{
    var csId = rng.Next(1, 201);
    var start = faker.Date.Between(new DateTime(2020, 1, 1), new DateTime(2025, 12, 31));
    var nights = rng.Next(1, 15);
    var end = start.AddDays(nights);
    var price = campsites[csId - 1].Price;
    var total = Math.Round(nights * price, 2);
    var status = statuses[rng.Next(statuses.Length)];
    reservations.Add((
        i,
        rng.Next(1, 50001),
        csId,
        rng.Next(1, 501),
        start.ToString("yyyy-MM-dd"),
        end.ToString("yyyy-MM-dd"),
        total,
        status
    ));
}

// ── ReservationEquipment ──────────────────────────────────
Console.WriteLine("ReservationEquipment üretiliyor...");
var resEquipment = new List<(int Id, int ResId, int EqId, int Qty)>();
int reId = 1;
foreach (var res in reservations)
{
    int count = rng.Next(0, 5);
    var picked = Enumerable.Range(1, 15).OrderBy(_ => rng.Next()).Take(count);
    foreach (var eqId in picked)
        resEquipment.Add((reId++, res.Id, eqId, rng.Next(1, 5)));
}

// ── TrailLogs ─────────────────────────────────────────────
Console.WriteLine("TrailLogs üretiliyor...");
var trailLogs = new List<(int Id, int ResId, int TrailId, int Duration, string Completed, int Rating)>();
int tlId = 1;
int trailCount = trails.Count;
foreach (var res in reservations)
{
    if (res.Status == "Tamamlandı")
    {
        int count = rng.Next(1, 4);
        var startD = DateTime.Parse(res.Start);
        var endD = DateTime.Parse(res.End);
        int span = Math.Max(1, (endD - startD).Days);
        for (int k = 0; k < count; k++)
        {
            trailLogs.Add((
                tlId++,
                res.Id,
                trails[rng.Next(trailCount)].Id,
                rng.Next(30, 481),
                startD.AddDays(rng.Next(0, span)).ToString("yyyy-MM-dd"),
                rng.Next(1, 6)
            ));
        }
    }
}

// ── CSV Yazma ─────────────────────────────────────────────
static void WriteCsv(string path, string header, IEnumerable<string> rows)
{
    using var sw = new StreamWriter(path, false, Encoding.GetEncoding(1254));
    sw.WriteLine(header);
    foreach (var row in rows) sw.WriteLine(row);
    Console.WriteLine($"  ✔ {Path.GetFileName(path)}");
}

string outDir = Directory.GetCurrentDirectory();
Console.WriteLine("\nCSV'ler yazılıyor...");

WriteCsv(Path.Combine(outDir, "regions.csv"),
    "Id,Name,Country,Climate",
    regions.Select(r => $"{r.Id},{Esc(r.Name)},{Esc(r.Country)},{Esc(r.Climate)}"));

WriteCsv(Path.Combine(outDir, "campsites.csv"),
    "Id,RegionId,Name,Capacity,PricePerNight,Facilities",
    campsites.Select(c =>
        $"{c.Id},{c.RegionId},{Esc(c.Name)},{c.Capacity}," +
        $"{c.Price.ToString(CultureInfo.InvariantCulture)},{Esc(c.Facilities)}"));

WriteCsv(Path.Combine(outDir, "trails.csv"),
    "Id,CampSiteId,Name,LengthKm,Difficulty,ElevationGain",
    trails.Select(t =>
        $"{t.Id},{t.CampSiteId},{Esc(t.Name)}," +
        $"{t.Length.ToString(CultureInfo.InvariantCulture)},{Esc(t.Difficulty)},{t.Elevation}"));

WriteCsv(Path.Combine(outDir, "guides.csv"),
    "Id,RegionId,FullName,ExperienceYears,CertificateNo,Phone",
    guides.Select(g =>
        $"{g.Id},{g.RegionId},{Esc(g.FullName)},{g.Exp},{g.Cert},{Esc(g.Phone)}"));

WriteCsv(Path.Combine(outDir, "equipment.csv"),
    "Id,Name,Category,DailyRentFee,StockQuantity",
    equipmentList.Select(e =>
        $"{e.Id},{Esc(e.Name)},{Esc(e.Category)}," +
        $"{e.Fee.ToString(CultureInfo.InvariantCulture)},{e.Stock}"));

WriteCsv(Path.Combine(outDir, "customers.csv"),
    "Id,FullName,Email,Phone,City,BirthDate",
    customers.Select(c =>
        $"{c.Id},{Esc(c.FullName)},{c.Email},{Esc(c.Phone)},{Esc(c.City)},{c.BirthDate}"));

WriteCsv(Path.Combine(outDir, "reservations.csv"),
    "Id,CustomerId,CampSiteId,GuideId,StartDate,EndDate,TotalPrice,Status",
    reservations.Select(r =>
        $"{r.Id},{r.CustId},{r.CsId},{r.GuideId}," +
        $"{r.Start},{r.End},{r.Total.ToString(CultureInfo.InvariantCulture)},{Esc(r.Status)}"));

WriteCsv(Path.Combine(outDir, "reservation_equipment.csv"),
    "Id,ReservationId,EquipmentId,Quantity",
    resEquipment.Select(r => $"{r.Id},{r.ResId},{r.EqId},{r.Qty}"));

WriteCsv(Path.Combine(outDir, "trail_logs.csv"),
    "Id,ReservationId,TrailId,DurationMinutes,CompletedAt,Rating",
    trailLogs.Select(t => $"{t.Id},{t.ResId},{t.TrailId},{t.Duration},{t.Completed},{t.Rating}"));

// ── Özet ──────────────────────────────────────────────────
Console.WriteLine($"\n{'─',50}");
Console.WriteLine($"  Rezervasyon   : {reservations.Count:N0}");
Console.WriteLine($"  Ekipman Kaydı : {resEquipment.Count:N0}");
Console.WriteLine($"  Parkur Logu   : {trailLogs.Count:N0}");
Console.WriteLine($"  Toplam Satır  : {(reservations.Count + resEquipment.Count + trailLogs.Count):N0}+");
Console.WriteLine($"{'─',50}");
Console.WriteLine("  Tüm CSV'ler hazır! ✅");

// ── Yardımcı ──────────────────────────────────────────────
static string Esc(string s) => $"\"{s.Replace("\"", "'")}\"";