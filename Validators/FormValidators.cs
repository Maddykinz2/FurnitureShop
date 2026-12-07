using FluentValidation;
namespace FurnitureShop.Validators;
public class CheckoutFormData
{
    public string FullName { get; set; } = "";
    public string ContactEmail { get; set; } = "";
    public string? Phone { get; set; }
    public string DeliveryAddress { get; set; } = "";
}
public class CustomerValidator : AbstractValidator<FurnitureShop.Models.Customer>
{
    /// <summary>Настраивает проверку имени и электронной почты покупателя.</summary>
    public CustomerValidator()
    {
        RuleFor(c => c.FullName).NotEmpty().MaximumLength(150);
        RuleFor(c => c.Email).NotEmpty().EmailAddress().MaximumLength(200);
    }
}
public class CheckoutFormValidator : AbstractValidator<CheckoutFormData>
{
    /// <summary>Настраивает правила проверки полей формы заказа.</summary>
    public CheckoutFormValidator()
    {
        RuleFor(f => f.FullName).NotEmpty().WithMessage("Укажите ФИО").MaximumLength(150);
        RuleFor(f => f.ContactEmail).NotEmpty().WithMessage("Укажите email").EmailAddress().WithMessage("Неверный формат email");
        RuleFor(f => f.DeliveryAddress).NotEmpty().WithMessage("Укажите адрес доставки").MaximumLength(500);
    }
}
