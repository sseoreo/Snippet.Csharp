using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Csharp.Snippet.CSV;

namespace Csharp.Snippet.Tests.CSV
{
    /// <summary>
    /// CSV Helper 테스트 콘솔 애플리케이션
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CSV Helper 테스트 프로그램 ===");
            Console.WriteLine();

            try
            {
                // 동기식 테스트
                TestSynchronousOperations();
                Console.WriteLine();

                // 비동기식 테스트
                TestAsynchronousOperations().Wait();
                Console.WriteLine();

                // DataTable 변환 테스트
                TestDataTableConversion();
                Console.WriteLine();

                Console.WriteLine("모든 테스트가 완료되었습니다!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"테스트 중 오류 발생: {ex.Message}");
            }

            Console.WriteLine();
            Console.WriteLine("아무 키나 누르면 종료됩니다...");
            Console.ReadKey();
        }

        /// <summary>
        /// 동기식 CSV 작업 테스트
        /// </summary>
        static void TestSynchronousOperations()
        {
            Console.WriteLine("--- 동기식 CSV 작업 테스트 ---");

            try
            {
                // 테스트 데이터 생성
                var testData = CreateTestData();
                var testFile = "test_sync.csv";

                // CSV 파일 쓰기
                Console.WriteLine("1. CSV 파일 쓰기 테스트...");
                CSVHelper.WriteCSV(testFile, testData, new[] { "Name", "Age", "City", "Salary" });
                Console.WriteLine($"   ✓ {testFile} 파일이 생성되었습니다.");

                // CSV 파일 읽기
                Console.WriteLine("2. CSV 파일 읽기 테스트...");
                var readData = CSVHelper.ReadCSV(testFile, true);
                Console.WriteLine($"   ✓ {readData.Count}개의 행이 읽혔습니다.");

                // 데이터 출력
                Console.WriteLine("3. 읽은 데이터 출력:");
                foreach (var row in readData)
                {
                    Console.WriteLine($"   {string.Join(", ", row)}");
                }

                // 파일 정리
                if (File.Exists(testFile))
                {
                    File.Delete(testFile);
                    Console.WriteLine("   ✓ 테스트 파일이 정리되었습니다.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 동기식 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 비동기식 CSV 작업 테스트
        /// </summary>
        static async Task TestAsynchronousOperations()
        {
            Console.WriteLine("--- 비동기식 CSV 작업 테스트 ---");

            try
            {
                // 테스트 데이터 생성
                var testData = CreateTestData();
                var testFile = "test_async.csv";

                // CSV 파일 비동기 쓰기
                Console.WriteLine("1. CSV 파일 비동기 쓰기 테스트...");
                await CSVHelper.WriteCSVAsync(testFile, testData, new[] { "Name", "Age", "City", "Salary" });
                Console.WriteLine($"   ✓ {testFile} 파일이 비동기적으로 생성되었습니다.");

                // CSV 파일 비동기 읽기
                Console.WriteLine("2. CSV 파일 비동기 읽기 테스트...");
                var readData = await CSVHelper.ReadCSVAsync(testFile, true);
                Console.WriteLine($"   ✓ {readData.Count}개의 행이 비동기적으로 읽혔습니다.");

                // 데이터 출력
                Console.WriteLine("3. 읽은 데이터 출력:");
                foreach (var row in readData)
                {
                    Console.WriteLine($"   {string.Join(", ", row)}");
                }

                // 파일 정리
                if (File.Exists(testFile))
                {
                    File.Delete(testFile);
                    Console.WriteLine("   ✓ 테스트 파일이 정리되었습니다.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 비동기식 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// DataTable 변환 테스트
        /// </summary>
        static void TestDataTableConversion()
        {
            Console.WriteLine("--- DataTable 변환 테스트 ---");

            try
            {
                // 테스트 데이터 생성
                var testData = CreateTestData();
                var headers = new[] { "Name", "Age", "City", "Salary" };

                // DataTable로 변환
                Console.WriteLine("1. DataTable 변환 테스트...");
                var dataTable = CSVHelper.ToDataTable(testData, headers);
                Console.WriteLine($"   ✓ DataTable이 생성되었습니다. 행 수: {dataTable.Rows.Count}, 열 수: {dataTable.Columns.Count}");

                // 컬럼 정보 출력
                Console.WriteLine("2. 컬럼 정보:");
                foreach (System.Data.DataColumn column in dataTable.Columns)
                {
                    Console.WriteLine($"   - {column.ColumnName} ({column.DataType.Name})");
                }

                // 데이터 출력
                Console.WriteLine("3. DataTable 데이터:");
                foreach (System.Data.DataRow row in dataTable.Rows)
                {
                    var values = new List<string>();
                    foreach (var item in row.ItemArray)
                    {
                        values.Add(item.ToString());
                    }
                    Console.WriteLine($"   {string.Join(", ", values)}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ DataTable 변환 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 테스트 데이터 생성
        /// </summary>
        /// <returns>테스트 데이터</returns>
        static List<string[]> CreateTestData()
        {
            return new List<string[]>
            {
                new[] { "John Doe", "30", "New York", "50000" },
                new[] { "Jane Smith", "25", "Los Angeles", "45000" },
                new[] { "Bob Johnson", "35", "Chicago", "60000" },
                new[] { "Alice Brown", "28", "Houston", "55000" },
                new[] { "Charlie Wilson", "32", "Phoenix", "52000" },
                new[] { "Diana Lee", "27", "Philadelphia", "48000" },
                new[] { "Eve Davis", "31", "San Antonio", "51000" },
                new[] { "Frank Miller", "29", "San Diego", "49000" }
            };
        }
    }
}
