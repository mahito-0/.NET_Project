using System.Linq;
using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace DAL.Repository
{
    public class PaymentRepo : IPaymentRepo
    {
        ShobkaajDbContext db;

        public PaymentRepo(ShobkaajDbContext db)
        {
            this.db = db;
        }

        public bool AddPayment(Payment payment)
        {
            db.Payments.Add(payment);
            return db.SaveChanges() > 0;
        }

        public List<Payment> Get()
        { 
            return db.Payments.ToList();
        }

        public Payment Get(int id)
        {
            return db.Payments.Find(id);
        }

        public Payment GetByJobId(int jobId)
        {
            return db.Payments.FirstOrDefault(p => p.JobId == jobId);
        }

        public IQueryable<Payment> GetQueryable()
        {
            return db.Payments.AsQueryable();
        }
    } 
}
