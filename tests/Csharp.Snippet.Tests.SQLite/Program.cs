using System;
using System.Data;
using System.Threading.Tasks;
using Csharp.Snippet.SQLite;

namespace Csharp.Snippet.Tests.SQLite
{
    /// <summary>
    /// SQLite Helper 테스트 콘솔 애플리케이션
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SQLite Helper 테스트 프로그램 ===");
            Console.WriteLine();

            using (var sqliteHelper = new SQLiteHelper("test_database.db"))
            {
                try
                {
                    // 연결 테스트
                    TestConnection(sqliteHelper);
                    Console.WriteLine();

                    // 사용자 관리 테스트
                    TestUserManagement(sqliteHelper);
                    Console.WriteLine();

                    // 제품 관리 테스트
                    TestProductManagement(sqliteHelper);
                    Console.WriteLine();

                    // 주문 관리 테스트
                    TestOrderManagement(sqliteHelper);
                    Console.WriteLine();

                    // 비동기 작업 테스트
                    TestAsyncOperations(sqliteHelper).Wait();
                    Console.WriteLine();

                    // 트랜잭션 테스트
                    TestTransaction(sqliteHelper);
                    Console.WriteLine();

                    // 데이터베이스 백업 테스트
                    TestBackup(sqliteHelper);
                    Console.WriteLine();

                    Console.WriteLine("모든 SQLite 테스트가 완료되었습니다!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"테스트 중 오류 발생: {ex.Message}");
                }
            }

            Console.WriteLine();
            Console.WriteLine("아무 키나 누르면 종료됩니다...");
            Console.ReadKey();
        }

        /// <summary>
        /// 연결 테스트
        /// </summary>
        static void TestConnection(SQLiteHelper sqliteHelper)
        {
            Console.WriteLine("--- SQLite 연결 테스트 ---");

            try
            {
                var success = sqliteHelper.TestConnection();
                if (success)
                {
                    Console.WriteLine("✓ SQLite 연결 성공");
                }
                else
                {
                    Console.WriteLine("✗ SQLite 연결 실패");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 연결 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 사용자 관리 테스트
        /// </summary>
        static void TestUserManagement(SQLiteHelper sqliteHelper)
        {
            Console.WriteLine("--- 사용자 관리 테스트 ---");

            try
            {
                // 사용자 추가
                Console.WriteLine("1. 사용자 추가 테스트");
                var userId1 = sqliteHelper.AddUser("Alice Johnson", "alice@example.com");
                var userId2 = sqliteHelper.AddUser("Bob Smith", "bob@example.com");
                var userId3 = sqliteHelper.AddUser("Charlie Brown", "charlie@example.com");
                Console.WriteLine($"   추가된 사용자 ID: {userId1}, {userId2}, {userId3}");

                // 모든 사용자 조회
                Console.WriteLine("2. 모든 사용자 조회");
                var users = sqliteHelper.GetAllUsers();
                Console.WriteLine($"   총 {users.Rows.Count}명의 사용자:");
                foreach (DataRow row in users.Rows)
                {
                    Console.WriteLine($"     ID: {row["Id"]}, 이름: {row["Name"]}, 이메일: {row["Email"]}, 생성일: {row["CreatedAt"]}");
                }

                // 특정 사용자 조회
                Console.WriteLine("3. 특정 사용자 조회");
                var user = sqliteHelper.GetUserById(userId1);
                if (user.Rows.Count > 0)
                {
                    var userRow = user.Rows[0];
                    Console.WriteLine($"   사용자 정보: ID: {userRow["Id"]}, 이름: {userRow["Name"]}, 이메일: {userRow["Email"]}");
                }

                // 사용자 정보 업데이트
                Console.WriteLine("4. 사용자 정보 업데이트");
                var updateResult = sqliteHelper.UpdateUser(userId1, "Alice Johnson Updated", "alice.updated@example.com");
                Console.WriteLine($"   업데이트 결과: {updateResult}개 행이 수정됨");

                // 업데이트된 사용자 정보 확인
                var updatedUser = sqliteHelper.GetUserById(userId1);
                if (updatedUser.Rows.Count > 0)
                {
                    var userRow = updatedUser.Rows[0];
                    Console.WriteLine($"   업데이트된 정보: 이름: {userRow["Name"]}, 이메일: {userRow["Email"]}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 사용자 관리 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 제품 관리 테스트
        /// </summary>
        static void TestProductManagement(SQLiteHelper sqliteHelper)
        {
            Console.WriteLine("--- 제품 관리 테스트 ---");

            try
            {
                // 제품 추가
                Console.WriteLine("1. 제품 추가 테스트");
                var productId1 = sqliteHelper.AddProduct("Laptop", 999.99m, "High-performance laptop");
                var productId2 = sqliteHelper.AddProduct("Mouse", 29.99m, "Wireless optical mouse");
                var productId3 = sqliteHelper.AddProduct("Keyboard", 79.99m, "Mechanical keyboard");
                var productId4 = sqliteHelper.AddProduct("Monitor", 299.99m, "24-inch LED monitor");
                Console.WriteLine($"   추가된 제품 ID: {productId1}, {productId2}, {productId3}, {productId4}");

                // 모든 제품 조회
                Console.WriteLine("2. 모든 제품 조회");
                var products = sqliteHelper.GetAllProducts();
                Console.WriteLine($"   총 {products.Rows.Count}개의 제품:");
                foreach (DataRow row in products.Rows)
                {
                    Console.WriteLine($"     ID: {row["Id"]}, 이름: {row["Name"]}, 가격: ${row["Price"]}, 설명: {row["Description"]}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 제품 관리 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 주문 관리 테스트
        /// </summary>
        static void TestOrderManagement(SQLiteHelper sqliteHelper)
        {
            Console.WriteLine("--- 주문 관리 테스트 ---");

            try
            {
                // 주문 추가
                Console.WriteLine("1. 주문 추가 테스트");
                var orderId1 = sqliteHelper.AddOrder(1, 1, 2); // 사용자 1이 제품 1을 2개 주문
                var orderId2 = sqliteHelper.AddOrder(2, 2, 1); // 사용자 2가 제품 2를 1개 주문
                var orderId3 = sqliteHelper.AddOrder(1, 3, 1); // 사용자 1이 제품 3을 1개 주문
                var orderId4 = sqliteHelper.AddOrder(3, 4, 1); // 사용자 3이 제품 4를 1개 주문
                Console.WriteLine($"   추가된 주문 ID: {orderId1}, {orderId2}, {orderId3}, {orderId4}");

                // 주문 상세 정보 조회
                Console.WriteLine("2. 주문 상세 정보 조회");
                var orders = sqliteHelper.GetOrdersWithDetails();
                Console.WriteLine($"   총 {orders.Rows.Count}개의 주문:");
                foreach (DataRow row in orders.Rows)
                {
                    Console.WriteLine($"     주문ID: {row["OrderId"]}, 사용자: {row["UserName"]} ({row["UserEmail"]})");
                    Console.WriteLine($"       제품: {row["ProductName"]}, 가격: ${row["ProductPrice"]}, 수량: {row["Quantity"]}, 총액: ${row["TotalPrice"]}");
                    Console.WriteLine($"       주문일: {row["OrderDate"]}");
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 주문 관리 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 비동기 작업 테스트
        /// </summary>
        static async Task TestAsyncOperations(SQLiteHelper sqliteHelper)
        {
            Console.WriteLine("--- 비동기 작업 테스트 ---");

            try
            {
                // 비동기 사용자 추가
                Console.WriteLine("1. 비동기 사용자 추가");
                var userId = await sqliteHelper.AddUserAsync("Async User", "async@example.com");
                Console.WriteLine($"   추가된 사용자 ID: {userId}");

                // 비동기 쿼리 실행
                Console.WriteLine("2. 비동기 쿼리 실행");
                var query = "SELECT COUNT(*) as UserCount FROM Users";
                var result = await sqliteHelper.ExecuteQueryAsync(query);
                if (result.Rows.Count > 0)
                {
                    var userCount = result.Rows[0]["UserCount"];
                    Console.WriteLine($"   총 사용자 수: {userCount}");
                }

                // 비동기 비쿼리 실행
                Console.WriteLine("3. 비동기 비쿼리 실행");
                var updateQuery = "UPDATE Users SET Name = @name WHERE Id = @id";
                var parameters = new System.Collections.Generic.Dictionary<string, object>
                {
                    { "@name", "Async User Updated" },
                    { "@id", userId }
                };
                var updateResult = await sqliteHelper.ExecuteNonQueryAsync(updateQuery, parameters);
                Console.WriteLine($"   업데이트된 행 수: {updateResult}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 비동기 작업 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 트랜잭션 테스트
        /// </summary>
        static void TestTransaction(SQLiteHelper sqliteHelper)
        {
            Console.WriteLine("--- 트랜잭션 테스트 ---");

            try
            {
                using (var transaction = sqliteHelper.BeginTransaction())
                {
                    try
                    {
                        Console.WriteLine("1. 트랜잭션 시작");

                        // 트랜잭션 내에서 여러 작업 수행
                        var userId = sqliteHelper.AddUser("Transaction User", "transaction@example.com");
                        Console.WriteLine($"   사용자 추가: ID {userId}");

                        var productId = sqliteHelper.AddProduct("Transaction Product", 199.99m, "Product in transaction");
                        Console.WriteLine($"   제품 추가: ID {productId}");

                        var orderId = sqliteHelper.AddOrder(userId, productId, 1);
                        Console.WriteLine($"   주문 추가: ID {orderId}");

                        // 트랜잭션 커밋
                        transaction.Commit();
                        Console.WriteLine("2. 트랜잭션 커밋 완료");
                    }
                    catch (Exception ex)
                    {
                        // 트랜잭션 롤백
                        transaction.Rollback();
                        Console.WriteLine($"   트랜잭션 롤백: {ex.Message}");
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 트랜잭션 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 데이터베이스 백업 테스트
        /// </summary>
        static void TestBackup(SQLiteHelper sqliteHelper)
        {
            Console.WriteLine("--- 데이터베이스 백업 테스트 ---");

            try
            {
                var backupPath = "test_database_backup.db";
                Console.WriteLine($"1. 데이터베이스 백업: {backupPath}");
                sqliteHelper.BackupDatabase(backupPath);
                Console.WriteLine("   백업 완료");

                // 백업 파일 확인
                if (System.IO.File.Exists(backupPath))
                {
                    var fileInfo = new System.IO.FileInfo(backupPath);
                    Console.WriteLine($"   백업 파일 크기: {fileInfo.Length} bytes");
                    Console.WriteLine($"   백업 파일 생성일: {fileInfo.CreationTime}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 백업 테스트 실패: {ex.Message}");
            }
        }
    }
}
