using WebApi.DTOs;

namespace AvrangNova.Frontend.Services.Ui;

public class DemoContentService
{
    private readonly List<CategoryGetDto> _categories =
    [
        new() { Id = 1, Name = "Atmospheric", Slug = "atmospheric", Description = "Air quality and oxygen control modules." },
        new() { Id = 2, Name = "Climate", Slug = "climate", Description = "Thermostatic and temperature balancing systems." },
        new() { Id = 3, Name = "Hydrology", Slug = "hydrology", Description = "Water filtration and pressure intelligence." },
        new() { Id = 4, Name = "Lighting", Slug = "lighting", Description = "Circadian smart light infrastructure." }
    ];

    private readonly Dictionary<int, List<int>> _brandProductMap =
        new()
        {
            [1] = [101, 104, 107],
            [2] = [102, 105, 108],
            [3] = [103, 106],
            [4] = [109]
        };

    public List<CategoryGetDto> DemoCategories() => _categories;

    public List<ProductGetDto> DemoProducts() =>
    [
        new() { Id = 101, Name = "Thermal Core V4", Description = "Predictive heating and cooling via liquid-metal induction.", Price = 1240, StockQuantity = 22, Category = _categories[1] },
        new() { Id = 102, Name = "Oxy-Flow Scrubber", Description = "Medical-grade atmospheric sterilization system.", Price = 850, StockQuantity = 30, Category = _categories[0] },
        new() { Id = 103, Name = "Hydro-Cell 300", Description = "Reverse osmosis module with 24/7 quality monitoring.", Price = 2100, StockQuantity = 12, Category = _categories[2] },
        new() { Id = 104, Name = "Luminal Strip", Description = "Full-spectrum architectural lighting for circadian rhythm.", Price = 120, StockQuantity = 64, Category = _categories[3] },
        new() { Id = 105, Name = "Ion Flux Hub", Description = "Negative ion generator for dust precipitation.", Price = 490, StockQuantity = 44, Category = _categories[0] },
        new() { Id = 106, Name = "Garden Module", Description = "Automated aeroponic growth system.", Price = 1590, StockQuantity = 7, Category = _categories[2] },
        new() { Id = 107, Name = "Nimbus Canopy", Description = "Adaptive moisture and UV canopy for greenhouse simulation.", Price = 980, StockQuantity = 14, Category = _categories[3] },
        new() { Id = 108, Name = "AeroFog Node", Description = "Micro-fog atmospheric balancer for dry indoor environments.", Price = 690, StockQuantity = 19, Category = _categories[0] },
        new() { Id = 109, Name = "CryoVault Mini", Description = "Precision cold-storage micro unit for biologic compounds.", Price = 1780, StockQuantity = 9, Category = _categories[1] }
    ];

    public List<BrandGetDto> DemoBrands()
    {
        var products = DemoProducts().ToDictionary(p => p.Id);

        return
        [
            new() { Id = 1, Name = "Nova Labs", Slug = "nova-labs", LogoUrl = "https://picsum.photos/seed/nova-brand/300/180", Products = BuildProducts(_brandProductMap[1], products) },
            new() { Id = 2, Name = "Helix Dynamics", Slug = "helix-dynamics", LogoUrl = "https://picsum.photos/seed/helix-brand/300/180", Products = BuildProducts(_brandProductMap[2], products) },
            new() { Id = 3, Name = "Nova Habitat", Slug = "nova-habitat", LogoUrl = "https://picsum.photos/seed/nova-brand/300/180", Products = BuildProducts(_brandProductMap[3], products) },
            new() { Id = 4, Name = "Vanta Systems", Slug = "vanta-systems", LogoUrl = "https://picsum.photos/seed/vanta-brand/300/180", Products = BuildProducts(_brandProductMap[4], products) }
        ];
    }

    public IReadOnlyCollection<int> GetProductIdsForBrand(int brandId)
    {
        if (_brandProductMap.TryGetValue(brandId, out var productIds))
        {
            return productIds;
        }

        return [];
    }

    public List<ReviewGetDto> DemoReviews() =>
    [
        new() { Id = 1, ProductId = 101, Rating = 5, Comment = "Fast thermal adaptation and very silent operation.", IsApproved = true },
        new() { Id = 2, ProductId = 101, Rating = 4, Comment = "Great smart-grid sync. Solid build quality.", IsApproved = true },
        new() { Id = 3, ProductId = 102, Rating = 5, Comment = "Air quality improved in just one day.", IsApproved = true },
        new() { Id = 4, ProductId = 103, Rating = 4, Comment = "Water taste and pressure are consistently stable.", IsApproved = true },
        new() { Id = 5, ProductId = 104, Rating = 5, Comment = "Best lighting profile for evening productivity.", IsApproved = true },
        new() { Id = 6, ProductId = 107, Rating = 4, Comment = "Canopy automation is smooth and reliable.", IsApproved = true },
        new() { Id = 7, ProductId = 108, Rating = 5, Comment = "Humidity balancing finally feels autonomous.", IsApproved = true },
        new() { Id = 8, ProductId = 109, Rating = 4, Comment = "Stable thermal curves and low noise profile.", IsApproved = true }
    ];

    public List<CityGetDto> DemoCities() =>
    [
        new() { Id = 1, Name = "Tashkent" },
        new() { Id = 2, Name = "Samarkand" },
        new() { Id = 3, Name = "Bukhara" },
        new() { Id = 4, Name = "Andijan" }
    ];

    public List<StoreLocationGetDto> DemoStoreLocations()
    {
        var cities = DemoCities();
        return
        [
            new() { Id = 1, CityId = 1, Address = "Yunusabad 12, Tashkent", WorkingHours = "09:00 - 21:00", MapCoordinates = "41.326, 69.287", City = new City { Id = cities[0].Id, Name = cities[0].Name } },
            new() { Id = 2, CityId = 2, Address = "Registan Avenue 5, Samarkand", WorkingHours = "10:00 - 20:00", MapCoordinates = "39.654, 66.975", City = new City { Id = cities[1].Id, Name = cities[1].Name } },
            new() { Id = 3, CityId = 3, Address = "Old City Ring 8, Bukhara", WorkingHours = "09:30 - 20:30", MapCoordinates = "39.768, 64.423", City = new City { Id = cities[2].Id, Name = cities[2].Name } },
            new() { Id = 4, CityId = 4, Address = "Mustaqillik 41, Andijan", WorkingHours = "10:00 - 21:00", MapCoordinates = "40.782, 72.344", City = new City { Id = cities[3].Id, Name = cities[3].Name } }
        ];
    }

    public List<InstallmentGetDto> DemoInstallments() =>
    [
        new() { Id = 1, MonthCount = 3, InterestRate = 2.5m },
        new() { Id = 2, MonthCount = 6, InterestRate = 5.5m },
        new() { Id = 3, MonthCount = 12, InterestRate = 10.5m }
    ];

    public List<ProductAttributeGetDto> DemoAttributes(int productId)
    {
        var specs = new Dictionary<int, Dictionary<string, string>>
        {
            [101] = new() { ["Endurance"] = "12h", ["Precision"] = "+/-2mm", ["Acoustics"] = "14dB", ["Core"] = "A1 Neural" },
            [102] = new() { ["HEPA"] = "13", ["Coverage"] = "120m3/h", ["Mode"] = "Silent", ["Sensors"] = "VOC + PM2.5" },
            [103] = new() { ["Pressure"] = "6 bar", ["Filtration"] = "RO + mineralization", ["Monitoring"] = "24/7", ["Power"] = "180W" },
            [104] = new() { ["Spectrum"] = "Full", ["Protocol"] = "Circadian", ["Sync"] = "Weather API", ["Length"] = "2m" },
            [105] = new() { ["Ionization"] = "Active", ["Coverage"] = "70m2", ["Noise"] = "11dB", ["Power"] = "90W" },
            [106] = new() { ["Growth mode"] = "Aeroponic", ["Capacity"] = "18 pods", ["Cycle"] = "Auto", ["Light"] = "Adaptive LED" },
            [107] = new() { ["Moisture Matrix"] = "6-Zone", ["UV Guard"] = "Smart", ["Material"] = "Graphene mesh", ["Response"] = "150ms" },
            [108] = new() { ["Nozzle Grid"] = "NanoMist", ["Humidity Span"] = "30-70%", ["Noise"] = "13dB", ["Reservoir"] = "2.8L" },
            [109] = new() { ["Storage Temp"] = "-2C to +6C", ["Volume"] = "160L", ["Compressor"] = "Inverter", ["Backup"] = "8h" }
        };

        if (!specs.TryGetValue(productId, out var map))
        {
            map = new() { ["Status"] = "Demo", ["Mode"] = "Default", ["Version"] = "v1" };
        }

        var product = new Product { Id = productId, Name = DemoProducts().FirstOrDefault(x => x.Id == productId)?.Name ?? $"Product {productId}" };
        var result = new List<ProductAttributeGetDto>();
        var index = 1;
        foreach (var kvp in map)
        {
            result.Add(new ProductAttributeGetDto
            {
                Id = index,
                ProductId = productId,
                Product = product,
                AttributeId = index,
                Attribute = new Attribute { Id = index, Name = kvp.Key },
                Value = kvp.Value
            });
            index++;
        }

        return result;
    }

    public List<CartItemGetDto> DemoCartItems()
    {
        var products = DemoProducts();
        return
        [
            new() { Id = 1, Quantity = 1, Product = products[0] },
            new() { Id = 2, Quantity = 1, Product = products[1] }
        ];
    }

    public List<WishlistGetDto> DemoWishlistItems()
    {
        var products = DemoProducts();
        return
        [
            new() { Id = 1, ProductId = products[2].Id, Product = new Product { Id = products[2].Id, Name = products[2].Name, Price = products[2].Price } },
            new() { Id = 2, ProductId = products[4].Id, Product = new Product { Id = products[4].Id, Name = products[4].Name, Price = products[4].Price } },
            new() { Id = 3, ProductId = products[8].Id, Product = new Product { Id = products[8].Id, Name = products[8].Name, Price = products[8].Price } }
        ];
    }

    public string ProductImage(int productId) => $"https://picsum.photos/seed/nexora-{productId}/900/700";

    public string ProductShortDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return "Curated product for daily digital lifestyle.";
        }

        return description.Length > 80 ? description[..80] + "..." : description;
    }

    public string ProductLongDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return "This product is part of the Nexora demo catalog and is connected to your backend entities and DTO contracts.";
        }

        return description + " Built for reliability, elegant interaction, and role-based operations.";
    }

    public string BrandDescription(string brandName)
    {
        if (brandName.Contains("tech", StringComparison.OrdinalIgnoreCase))
            return "Tech-forward product line focused on premium components and clean design.";

        if (brandName.Contains("eco", StringComparison.OrdinalIgnoreCase))
            return "Eco-oriented brand with practical and sustainable product ideas.";

        return "Reliable catalog brand integrated with backend CRUD, filtering, and pagination.";
    }

    private static List<Product> BuildProducts(IEnumerable<int> ids, IReadOnlyDictionary<int, ProductGetDto> source)
    {
        return ids
            .Where(source.ContainsKey)
            .Select(id => new Product
            {
                Id = id,
                Name = source[id].Name,
                Description = source[id].Description,
                Price = source[id].Price
            })
            .ToList();
    }
}
