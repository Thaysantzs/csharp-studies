using System;
using System.Transactions;
using Microsoft.Data.SqlClient;

namespace ADO.NET;


public class TransactionApp
{
    public static void Main(string[] args)
    {
        while (true)
        {
            Console.Write("From Account ID: ");
            int accountId = int.Parse(Console.ReadLine()!);
            if(accountId == 0) break;

            Console.Write("To Account ID: ");
            int targetId = int.Parse(Console.ReadLine()!);

            Console.Write("           Amount: ");
            decimal amount = decimal.Parse(Console.ReadLine()!);

            bankAccountService.Transfer(accountId, targetId, amount);
        }
    }
}


public class bankAccountService
{
    public static void Transfer (int accountId, int targetId, decimal amount)
    {
        
        using( var connection = new SqlConnection(ConnectionString.GetConnnectionString()))
        {
            connection.Open();

            using (SqlTransaction  transaction = connection.BeginTransaction())
            {
                try
                {
                    // Check Balance
                    string balanceQuery = @"SELECT balance
                                                FROM Account
                                                WHERE account_number = @accountId";
                    
                    using (var balanceCommand = new SqlCommand(balanceQuery, connection, transaction))
                    {
                        balanceCommand.Parameters.AddWithValue("@accountId", accountId);
                        var result = balanceCommand.ExecuteScalar();
                        if(result == null || result == DBNull.Value)
                        {
                            throw new Exception($"Number account ID not found: {accountId}");
                        }

                        decimal balance = (decimal) result;
                        if(amount > balance)
                        {
                            throw new Exception($"Insufficient balance in source account: Id = {accountId} | Balance = {balance}| Amount = {amount}");
                        }
                    }

                    // Debit
                    string debitQuery = @"UPDATE Account
                                            SET balance = balance - @amount
                                            WHERE account_number = @accountId";
                    
                    using (var debitCommand = new SqlCommand(debitQuery, connection, transaction))
                    {
                        debitCommand.Parameters.AddWithValue("@amount", amount);
                        debitCommand.Parameters.AddWithValue("@accountId", accountId);

                        if(debitCommand.ExecuteNonQuery() == 0)
                        {
                            throw new Exception($"Source account ID not found: {accountId}");
                        }

                    }

                    // Credit
                    string creditQuery = @"UPDATE Account
                                                SET balance = balance + @amount
                                                WHERE account_number = @targetId";
                    
                    using (var creditcommad = new SqlCommand(creditQuery, connection, transaction))
                    {
                        creditcommad.Parameters.AddWithValue("@amount", amount);
                        creditcommad.Parameters.AddWithValue("@targetId", targetId);

                        if(creditcommad.ExecuteNonQuery() == 0)
                        {
                            throw new Exception($"Target account ID not found: {targetId}");
                        }
                    }

                    transaction.Commit();

                    // return transaction

                    string returnQuery = @"SELECT account_number, balance
                                                FROM Account
                                                WHERE account_number = @accountId OR account_number = @targetId";
                    
                    using (var returnCommand = new SqlCommand(returnQuery, connection, transaction))
                    {
                        returnCommand.Parameters.AddWithValue("@accountId", accountId);
                        returnCommand.Parameters.AddWithValue("@targetID", targetId);

                        using (SqlDataReader reader = returnCommand.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Console.Write($"{reader["account_number"]} ");
                                Console.WriteLine($"{reader["balance"]}");
                            }
                        }
                    }

                }catch(Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}