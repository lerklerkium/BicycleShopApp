using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BicycleShopApp.Models
{
    /// <summary>
    /// Модель товара (велосипеда).
    /// </summary>
    [Table("Product")]
    public class Product
    {
        [Key]
        [StringLength(100)]
        public string ProductArticleNumber { get; set; } = null!;

        public string ProductName { get; set; } = null!;

        public string ProductUnit { get; set; } = "шт.";

        [Column(TypeName = "decimal(18, 2)")]
        public decimal ProductCost { get; set; }

        public int ProductSupplierId { get; set; }

        public int ProductManufacturerId { get; set; }

        public int ProductCategoryId { get; set; }

        public byte? ProductDiscountAmount { get; set; }

        public int ProductQuantityInStock { get; set; }

        public string? ProductDescription { get; set; }

        public string? ProductPhoto { get; set; }

        [ForeignKey(nameof(ProductSupplierId))]
        public virtual Supplier Supplier { get; set; } = null!;

        [ForeignKey(nameof(ProductManufacturerId))]
        public virtual Manufacturer Manufacturer { get; set; } = null!;

        [ForeignKey(nameof(ProductCategoryId))]
        public virtual Category Category { get; set; } = null!;

        /// <summary>
        /// Вычисляет стоимость с учетом скидки.
        /// </summary>
        [NotMapped]
        public decimal FinalCost => ProductDiscountAmount.HasValue && ProductDiscountAmount.Value > 0
            ? ProductCost * (1 - (decimal)ProductDiscountAmount.Value / 100)
            : ProductCost;

        [NotMapped]
        public string CategoryAndName => $"{Category?.CategoryName} | {ProductName}";

        [NotMapped]
        public string ManufacturerAndSupplier => $"Производитель: {Manufacturer?.ManufacturerName} | Поставщик: {Supplier?.SupplierName}";
    }
}