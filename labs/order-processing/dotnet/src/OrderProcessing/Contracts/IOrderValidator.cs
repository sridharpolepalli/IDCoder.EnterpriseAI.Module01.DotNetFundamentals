using OrderProcessing.Models;

namespace OrderProcessing.Contracts;

public interface IOrderValidator
{
    void Validate(Order order);
}
