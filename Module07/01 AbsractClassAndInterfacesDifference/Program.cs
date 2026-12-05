class SuperBasePayment
{
    
}
class BasePament: SuperBasePayment
{
    
}

class Auditable
{
    
}




class CashPayment: BasePament
{
    
}

// ❌ Not allowed: multiple base classes
// class CreditCard: BasePament, Auditable
// {
    
// }


interface IPayment
{
    void ProcessPayment();
}

interface ILogger
{
    void LogError();
}

class PaypalPayment : IPayment, ILogger
{
    public void LogError()
    {
        throw new NotImplementedException();
    }

    public void ProcessPayment()
    {
        throw new NotImplementedException();
    }
}