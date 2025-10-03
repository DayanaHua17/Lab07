using System.Collections.Generic;
using Data;
using Entity;

namespace Business
{
    public class BCustomer
    {
        private readonly DCustomer repo = new DCustomer();
        public int Create(Customer c) => repo.Create(c);
        public List<Customer> Read() => repo.Read();
        public int Update(Customer c) => repo.Update(c);
        public int Delete(int id) => repo.Delete(id);
    }
}
