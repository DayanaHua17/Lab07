using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;
using Data;



namespace Business
{
    public class BProduct
    {
        private readonly DProduct repo = new DProduct();

        public int Create(Product p) => repo.Create(p);
        public List<Product> Read() => repo.Read();
        public int Update(Product p) => repo.Update(p);
        public int Delete(int id) => repo.Delete(id);
    }
}
