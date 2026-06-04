using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface IPaymentRepo
    {
        bool AddPayment(Payment payment);
        List<Payment> Get();
        Payment Get(int id);
        Payment GetByJobId(int jobId);
        IQueryable<Payment> GetQueryable();
    }
}
