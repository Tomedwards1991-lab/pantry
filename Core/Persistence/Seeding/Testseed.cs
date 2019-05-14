using System.Threading.Tasks;
using Autofac;
using Core.Persistence.Configuration;
using Dapper;

namespace Core.Persistence.Seeding
{
    public class Testseed
    {
        public static async Task Execute(IContainer container)
        {
            var connection = container.Resolve<DatabaseConnection>();

            //Password is Password123
            await connection.Db.ExecuteAsync(@"
                INSERT INTO users(name, email, role, password_hash, activated)
                VALUES('Admin User', 'admin@example.com', 9001, '$2y$12$sx43vQhbkljyyofORuxz8.4GMc4kysuwroFl8.5pJQGfRhrun1Cwm', true);
            ");
        }
    }
}