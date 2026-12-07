namespace PR9.Dtos;

public class ProductV2Dto
{
    public ProductV2ProductDto Product { get; set; } = null!;
    public ProductV2PricingDto Pricing { get; set; } = null!;
    public ProductV2AvailabilityDto Availability { get; set; } = null!;
}

public class ProductV2ProductDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public ProductV2CategoryDto? Category { get; set; }
}

public class ProductV2CategoryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
}

public class ProductV2PricingDto
{
    public decimal Value { get; set; }
    public string Currency { get; set; } = "RUB";
}

public class ProductV2AvailabilityDto
{
    public bool InStock { get; set; }
    public int Quantity { get; set; }
}
