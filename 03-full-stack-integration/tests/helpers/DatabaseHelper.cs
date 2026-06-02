
using Npgsql;

namespace EcommerceTests.Helpers
{
    public class DatabaseHelper
    {
        private readonly string _connectionString =
            "Host=localhost;Port=5432;Database=testshop;Username=testuser;Password=testpass";

        public NpgsqlConnection Connect()
        {
            var connection = new NpgsqlConnection(_connectionString);

            connection.Open();

            return connection;
        }

        public async Task<Dictionary<string, object>> GetOrderById(string orderId)
        {
            using var connection = Connect();

            var query = @"
                SELECT order_id, original_amount,
                       discount_amount, final_amount
                FROM orders
                WHERE order_id = @orderId";

            using var command = new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue("orderId", orderId);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Dictionary<string, object>
                {
                    ["order_id"] = reader["order_id"],
                    ["original_amount"] = reader["original_amount"],
                    ["discount_amount"] = reader["discount_amount"],
                    ["final_amount"] = reader["final_amount"]
                };
            }

            return null!;
        }

        public async Task<string> GetAuditLogByOrderId(string orderId)
        {
            using var connection = Connect();

            var query = @"
                SELECT action
                FROM promotion_audit_log
                WHERE order_id = @orderId
                LIMIT 1";

            using var command = new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue("orderId", orderId);

            var result = await command.ExecuteScalarAsync();

            return result?.ToString()!;
        }

        public async Task DeleteOrder(string orderId)
        {
            using var connection = Connect();

            var query = "DELETE FROM orders WHERE order_id = @orderId";

            using var command = new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue("orderId", orderId);

            await command.ExecuteNonQueryAsync();
        }

        public bool VerifyOrderTotals(
            decimal originalAmount,
            decimal discountAmount,
            decimal finalAmount)
        {
            return originalAmount - discountAmount == finalAmount;
        }
    }
}
