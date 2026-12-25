using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.FlashSales
{
    public sealed class CreateFlashSaleCommandValidator:AbstractValidator<CreateFlashSaleCommand>
    {
        public CreateFlashSaleCommandValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("Geçerli bir ürün giriniz");
            
            RuleFor(x => x.SalePrice)
                .GreaterThan(0).WithMessage("Kampanya fiyatı sıfırdan büyük olmalıdır")
                .PrecisionScale(18, 2, ignoreTrailingZeros: true)
                .WithMessage("Kampanya fiyatı en fazla 2 ondalık sayı içerebilir");

            RuleFor(x => x.Quantity)
                .InclusiveBetween(1, 10_000).WithMessage("Adet 1 ile 10.000 arasında olmalıdır");

            RuleFor(x => x.EndsAt)
                .GreaterThan(x => x.StartsAt).WithMessage("Bitiş zamanı başlangıç zamanından sonra olmalıdır");

        }
    }
}
