using System;
using System.ComponentModel.DataAnnotations;
using System.Transactions;
using Microsoft.Data.SqlClient;

namespace ADO.NET.DataAccess;

public class TransactionScopeApp
{
    public static void Main(string[] args)
    {
        
    }
}


public class BanckAccountServiceWithScope
{
    public void Transfer(int sourceId, int targetId, decimal amount)
    {
        using (var transaction = new TransactionScope())
        {
            using (var connection = new SqlConnection(ConnectionString.GetConnnectionString()))
            {
                connection.Open();
                Debit(sourceId, amount, connection);
                Credit(targetId, amount, connection);
                transaction.Complete();
                Console.WriteLine("Transfer completed");
            }
        }
    }

    private void Debit(int sourceId, decimal amount, SqlConnection connection)
    {
        bool shouldClose = CheckConnection(ref connection);

        try
        {
            string sql = @"UPDATE Account
                                SET balance = balance - @amount 
                                WHERE account_number = @sourceId";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@amount", amount);
                command.Parameters.AddWithValue("@sourceId", sourceId);

                if(command.ExecuteNonQuery() == 0)
                {
                    throw new Exception($"Account ID not found: {sourceId}");
                }
            }


        }
        finally
        {
            if (shouldClose)
            {
                connection.Close();
            }
        }
    }

    private void Credit(int targetId, decimal amount, SqlConnection connection)
    {
        bool shouldClose = CheckConnection(ref connection);

        try
        {
            string sql = @"UPDATE Account
                                SET balance = balance + @amount
                                WHERE Id = @AccountId";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@amount", amount);
                command.Parameters.AddWithValue("@targetId", targetId);
                if(command.ExecuteNonQuery() == 0)
                {
                    throw new Exception($"Account ID not found: {targetId}");
                }
            }
        }
        finally
        {
            if (shouldClose)
            {
                connection.Close();
            }
        }
    }

    private bool CheckConnection(ref SqlConnection connection)
    {
        if(connection == null)
        {
            connection = new SqlConnection(ConnectionString.GetConnnectionString());
        }

        if(connection.State == System.Data.ConnectionState.Closed)
        {
            connection.Open();
            return true;
        }

        return false;
    }
}
