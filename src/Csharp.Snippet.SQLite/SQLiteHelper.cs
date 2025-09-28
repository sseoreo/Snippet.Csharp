using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Threading.Tasks;

namespace Csharp.Snippet.SQLite
{
    /// <summary>
    /// SQLite를 통한 데이터 관리를 위한 헬퍼 클래스
    /// 기본적인 CRUD 작업을 제공합니다.
    /// </summary>
    public class SQLiteHelper : IDisposable
    {
        private SQLiteConnection _connection;
        private readonly string _connectionString;
        private bool _disposed = false;

        /// <summary>
        /// SQLiteHelper 생성자
        /// </summary>
        /// <param name="databasePath">데이터베이스 파일 경로</param>
        public SQLiteHelper(string databasePath = "database.db")
        {
            _connectionString = $"Data Source={databasePath};Version=3;";
            InitializeDatabase();
        }

        /// <summary>
        /// 데이터베이스를 초기화합니다.
        /// </summary>
        private void InitializeDatabase()
        {
            try
            {
                _connection = new SQLiteConnection(_connectionString);
                _connection.Open();
                
                // 기본 테이블 생성
                CreateDefaultTables();
            }
            catch (Exception ex)
            {
                throw new Exception($"데이터베이스 초기화 오류: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 기본 테이블들을 생성합니다.
        /// </summary>
        private void CreateDefaultTables()
        {
            var createTableQueries = new[]
            {
                @"CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Email TEXT UNIQUE NOT NULL,
                    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                )",
                @"CREATE TABLE IF NOT EXISTS Products (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Price DECIMAL(10,2) NOT NULL,
                    Description TEXT,
                    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                )",
                @"CREATE TABLE IF NOT EXISTS Orders (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    ProductId INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL,
                    TotalPrice DECIMAL(10,2) NOT NULL,
                    OrderDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                    FOREIGN KEY (UserId) REFERENCES Users(Id),
                    FOREIGN KEY (ProductId) REFERENCES Products(Id)
                )"
            };

            foreach (var query in createTableQueries)
            {
                ExecuteNonQuery(query);
            }
        }

        /// <summary>
        /// SQL 쿼리를 실행합니다 (INSERT, UPDATE, DELETE).
        /// </summary>
        /// <param name="query">SQL 쿼리</param>
        /// <param name="parameters">매개변수</param>
        /// <returns>영향받은 행 수</returns>
        public int ExecuteNonQuery(string query, Dictionary<string, object> parameters = null)
        {
            try
            {
                using (var command = new SQLiteCommand(query, _connection))
                {
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }
                    
                    return command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"쿼리 실행 오류: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// SQL 쿼리를 비동기적으로 실행합니다 (INSERT, UPDATE, DELETE).
        /// </summary>
        /// <param name="query">SQL 쿼리</param>
        /// <param name="parameters">매개변수</param>
        /// <returns>영향받은 행 수</returns>
        public async Task<int> ExecuteNonQueryAsync(string query, Dictionary<string, object> parameters = null)
        {
            try
            {
                using (var command = new SQLiteCommand(query, _connection))
                {
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }
                    
                    return await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"비동기 쿼리 실행 오류: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// SELECT 쿼리를 실행하고 DataTable을 반환합니다.
        /// </summary>
        /// <param name="query">SQL 쿼리</param>
        /// <param name="parameters">매개변수</param>
        /// <returns>DataTable</returns>
        public DataTable ExecuteQuery(string query, Dictionary<string, object> parameters = null)
        {
            try
            {
                using (var command = new SQLiteCommand(query, _connection))
                {
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }
                    
                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"쿼리 실행 오류: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// SELECT 쿼리를 비동기적으로 실행하고 DataTable을 반환합니다.
        /// </summary>
        /// <param name="query">SQL 쿼리</param>
        /// <param name="parameters">매개변수</param>
        /// <returns>DataTable</returns>
        public async Task<DataTable> ExecuteQueryAsync(string query, Dictionary<string, object> parameters = null)
        {
            try
            {
                using (var command = new SQLiteCommand(query, _connection))
                {
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }
                    
                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        var dataTable = new DataTable();
                        await Task.Run(() => adapter.Fill(dataTable));
                        return dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"비동기 쿼리 실행 오류: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 스칼라 값을 반환하는 쿼리를 실행합니다.
        /// </summary>
        /// <param name="query">SQL 쿼리</param>
        /// <param name="parameters">매개변수</param>
        /// <returns>스칼라 값</returns>
        public object ExecuteScalar(string query, Dictionary<string, object> parameters = null)
        {
            try
            {
                using (var command = new SQLiteCommand(query, _connection))
                {
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }
                    
                    return command.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"스칼라 쿼리 실행 오류: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 사용자를 추가합니다.
        /// </summary>
        /// <param name="name">이름</param>
        /// <param name="email">이메일</param>
        /// <returns>추가된 사용자 ID</returns>
        public long AddUser(string name, string email)
        {
            var query = "INSERT INTO Users (Name, Email) VALUES (@name, @email); SELECT last_insert_rowid();";
            var parameters = new Dictionary<string, object>
            {
                { "@name", name },
                { "@email", email }
            };
            
            var result = ExecuteScalar(query, parameters);
            return Convert.ToInt64(result);
        }

        /// <summary>
        /// 사용자를 비동기적으로 추가합니다.
        /// </summary>
        /// <param name="name">이름</param>
        /// <param name="email">이메일</param>
        /// <returns>추가된 사용자 ID</returns>
        public async Task<long> AddUserAsync(string name, string email)
        {
            var query = "INSERT INTO Users (Name, Email) VALUES (@name, @email); SELECT last_insert_rowid();";
            var parameters = new Dictionary<string, object>
            {
                { "@name", name },
                { "@email", email }
            };
            
            var result = await Task.Run(() => ExecuteScalar(query, parameters));
            return Convert.ToInt64(result);
        }

        /// <summary>
        /// 모든 사용자를 가져옵니다.
        /// </summary>
        /// <returns>사용자 DataTable</returns>
        public DataTable GetAllUsers()
        {
            return ExecuteQuery("SELECT * FROM Users ORDER BY CreatedAt DESC");
        }

        /// <summary>
        /// ID로 사용자를 가져옵니다.
        /// </summary>
        /// <param name="id">사용자 ID</param>
        /// <returns>사용자 DataTable</returns>
        public DataTable GetUserById(long id)
        {
            var query = "SELECT * FROM Users WHERE Id = @id";
            var parameters = new Dictionary<string, object> { { "@id", id } };
            return ExecuteQuery(query, parameters);
        }

        /// <summary>
        /// 사용자를 업데이트합니다.
        /// </summary>
        /// <param name="id">사용자 ID</param>
        /// <param name="name">새 이름</param>
        /// <param name="email">새 이메일</param>
        /// <returns>영향받은 행 수</returns>
        public int UpdateUser(long id, string name, string email)
        {
            var query = "UPDATE Users SET Name = @name, Email = @email WHERE Id = @id";
            var parameters = new Dictionary<string, object>
            {
                { "@id", id },
                { "@name", name },
                { "@email", email }
            };
            
            return ExecuteNonQuery(query, parameters);
        }

        /// <summary>
        /// 사용자를 삭제합니다.
        /// </summary>
        /// <param name="id">사용자 ID</param>
        /// <returns>영향받은 행 수</returns>
        public int DeleteUser(long id)
        {
            var query = "DELETE FROM Users WHERE Id = @id";
            var parameters = new Dictionary<string, object> { { "@id", id } };
            return ExecuteNonQuery(query, parameters);
        }

        /// <summary>
        /// 제품을 추가합니다.
        /// </summary>
        /// <param name="name">제품명</param>
        /// <param name="price">가격</param>
        /// <param name="description">설명</param>
        /// <returns>추가된 제품 ID</returns>
        public long AddProduct(string name, decimal price, string description = null)
        {
            var query = "INSERT INTO Products (Name, Price, Description) VALUES (@name, @price, @description); SELECT last_insert_rowid();";
            var parameters = new Dictionary<string, object>
            {
                { "@name", name },
                { "@price", price },
                { "@description", description }
            };
            
            var result = ExecuteScalar(query, parameters);
            return Convert.ToInt64(result);
        }

        /// <summary>
        /// 모든 제품을 가져옵니다.
        /// </summary>
        /// <returns>제품 DataTable</returns>
        public DataTable GetAllProducts()
        {
            return ExecuteQuery("SELECT * FROM Products ORDER BY CreatedAt DESC");
        }

        /// <summary>
        /// 주문을 추가합니다.
        /// </summary>
        /// <param name="userId">사용자 ID</param>
        /// <param name="productId">제품 ID</param>
        /// <param name="quantity">수량</param>
        /// <returns>추가된 주문 ID</returns>
        public long AddOrder(long userId, long productId, int quantity)
        {
            // 제품 가격 조회
            var priceQuery = "SELECT Price FROM Products WHERE Id = @productId";
            var priceParams = new Dictionary<string, object> { { "@productId", productId } };
            var price = Convert.ToDecimal(ExecuteScalar(priceQuery, priceParams));
            
            var totalPrice = price * quantity;
            
            var query = "INSERT INTO Orders (UserId, ProductId, Quantity, TotalPrice) VALUES (@userId, @productId, @quantity, @totalPrice); SELECT last_insert_rowid();";
            var parameters = new Dictionary<string, object>
            {
                { "@userId", userId },
                { "@productId", productId },
                { "@quantity", quantity },
                { "@totalPrice", totalPrice }
            };
            
            var result = ExecuteScalar(query, parameters);
            return Convert.ToInt64(result);
        }

        /// <summary>
        /// 주문 정보를 조인하여 가져옵니다.
        /// </summary>
        /// <returns>주문 정보 DataTable</returns>
        public DataTable GetOrdersWithDetails()
        {
            var query = @"
                SELECT 
                    o.Id as OrderId,
                    u.Name as UserName,
                    u.Email as UserEmail,
                    p.Name as ProductName,
                    p.Price as ProductPrice,
                    o.Quantity,
                    o.TotalPrice,
                    o.OrderDate
                FROM Orders o
                JOIN Users u ON o.UserId = u.Id
                JOIN Products p ON o.ProductId = p.Id
                ORDER BY o.OrderDate DESC";
            
            return ExecuteQuery(query);
        }

        /// <summary>
        /// 트랜잭션을 시작합니다.
        /// </summary>
        /// <returns>SQLiteTransaction</returns>
        public SQLiteTransaction BeginTransaction()
        {
            return _connection.BeginTransaction();
        }

        /// <summary>
        /// 데이터베이스 백업을 생성합니다.
        /// </summary>
        /// <param name="backupPath">백업 파일 경로</param>
        public void BackupDatabase(string backupPath)
        {
            try
            {
                _connection.BackupDatabase(new SQLiteConnection($"Data Source={backupPath};Version=3;"), "main", "main", -1, null, 0);
            }
            catch (Exception ex)
            {
                throw new Exception($"데이터베이스 백업 오류: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 데이터베이스 연결을 테스트합니다.
        /// </summary>
        /// <returns>연결 성공 여부</returns>
        public bool TestConnection()
        {
            try
            {
                var result = ExecuteScalar("SELECT 1");
                return result != null;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 리소스를 해제합니다.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 리소스를 해제합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스 해제 여부</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _connection?.Close();
                    _connection?.Dispose();
                }
                _disposed = true;
            }
        }
    }
}
