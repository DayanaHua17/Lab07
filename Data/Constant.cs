using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public static class Constant
    {
        // LAB1502-015\SQLEXPRESS | DB: Lab07 | Usuario: Dayana | Password: 123456
        public static readonly string ConnectionString =
            @"Server=LAB1502-015\SQLEXPRESS;Database=Lab07;User ID=Dayana;Password=123456;Encrypt=False;TrustServerCertificate=True;MultipleActiveResultSets=True;Connect Timeout=15";

        // Alias para compatibilidad con código existente
        public static readonly string _connectionString = ConnectionString;
    }
}
