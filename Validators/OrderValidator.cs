using FluentValidation;
using versta_test.Models;
namespace versta_test.Validators
{
    public class OrderValidator : AbstractValidator<Order>
    {
        public OrderValidator()
        {
            RuleFor(x => x.RecipientAddress)
            .Length(5,100)
            .NotNull();
            RuleFor(x => x.RecipientCity)
            .Length(1,20)
            .NotNull();
            RuleFor(x => x.SenderAddress)
            .Length(5,100)
            .NotNull();
            RuleFor(x => x.SenderCity)
            .Length(1,20)
            .NotNull();
            RuleFor(x => x.DateOfReceiving)
            .Must(checkValidDate)
            .NotNull(); 
            RuleFor(x => x.CargoMass)
            .Must(checkValidFloat)
            .NotNull(); 

        }

        private bool checkValidFloat(float value)
        {
            return value > 0;
        }   
        private bool checkValidDate(DateTime value)
        {
            return value != default;
        }       
    }
}