namespace Entities;

public class ProductCategory : BaseEntity
{
    public int ProductId { get; set; } // FK
    public int CategoryId { get; set; } // FK
    public Product Product { get; set; } = null!;
    public Category Category { get; set; } = null!;
}

/*

1-5
1-3
1-8
2-9
2-3
3-7
3-8

*/