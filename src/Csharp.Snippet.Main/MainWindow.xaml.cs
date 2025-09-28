using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using Csharp.Snippet.CSV;
using Csharp.Snippet.Visualization;
using Csharp.Snippet.Redis;
using Csharp.Snippet.SQLite;
using Csharp.Snippet.SharedMemory;

namespace Csharp.Snippet.Main
{
    /// <summary>
    /// MainWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly RedisHelper _redisHelper;
        private readonly SQLiteHelper _sqliteHelper;
        private readonly SharedMemoryHelper _sharedMemoryHelper;
        private readonly MessageHelper _messageHelper;

        public MainWindow()
        {
            InitializeComponent();
            
            // 헬퍼 클래스 초기화
            _redisHelper = new RedisHelper();
            _sqliteHelper = new SQLiteHelper();
            _sharedMemoryHelper = new SharedMemoryHelper("CSharpSnippetSharedMemory", 4096);
            _messageHelper = new MessageHelper("CSharpSnippetMessage", 1024);
        }

        #region CSV Operations

        private void ReadCsvSync_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var filePath = CsvFilePath.Text;
                if (string.IsNullOrEmpty(filePath))
                {
                    MessageBox.Show("CSV 파일 경로를 입력하세요.", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var data = CSVHelper.ReadCSV(filePath, true);
                DisplayCsvData(data);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"CSV 읽기 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ReadCsvAsync_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var filePath = CsvFilePath.Text;
                if (string.IsNullOrEmpty(filePath))
                {
                    MessageBox.Show("CSV 파일 경로를 입력하세요.", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var data = await CSVHelper.ReadCSVAsync(filePath, true);
                DisplayCsvData(data);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"CSV 비동기 읽기 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void WriteCsvSync_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var filePath = CsvFilePath.Text;
                if (string.IsNullOrEmpty(filePath))
                {
                    MessageBox.Show("CSV 파일 경로를 입력하세요.", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // 샘플 데이터 생성
                var headers = new[] { "Name", "Age", "City", "Salary" };
                var data = new List<string[]>
                {
                    new[] { "John Doe", "30", "New York", "50000" },
                    new[] { "Jane Smith", "25", "Los Angeles", "45000" },
                    new[] { "Bob Johnson", "35", "Chicago", "60000" },
                    new[] { "Alice Brown", "28", "Houston", "55000" }
                };

                CSVHelper.WriteCSV(filePath, data, headers);
                MessageBox.Show("CSV 파일이 성공적으로 생성되었습니다.", "성공", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"CSV 쓰기 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void WriteCsvAsync_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var filePath = CsvFilePath.Text;
                if (string.IsNullOrEmpty(filePath))
                {
                    MessageBox.Show("CSV 파일 경로를 입력하세요.", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // 샘플 데이터 생성
                var headers = new[] { "Name", "Age", "City", "Salary" };
                var data = new List<string[]>
                {
                    new[] { "John Doe", "30", "New York", "50000" },
                    new[] { "Jane Smith", "25", "Los Angeles", "45000" },
                    new[] { "Bob Johnson", "35", "Chicago", "60000" },
                    new[] { "Alice Brown", "28", "Houston", "55000" }
                };

                await CSVHelper.WriteCSVAsync(filePath, data, headers);
                MessageBox.Show("CSV 파일이 비동기적으로 성공적으로 생성되었습니다.", "성공", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"CSV 비동기 쓰기 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DisplayCsvData(List<string[]> data)
        {
            var result = new System.Text.StringBuilder();
            result.AppendLine($"총 {data.Count}개의 행이 읽혔습니다:");
            result.AppendLine();

            foreach (var row in data.Take(10)) // 처음 10개 행만 표시
            {
                result.AppendLine(string.Join(", ", row));
            }

            if (data.Count > 10)
            {
                result.AppendLine($"... 및 {data.Count - 10}개 행 더");
            }

            CsvPreview.Text = result.ToString();
        }

        #endregion

        #region Data Visualization

        private void CreateLineChart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 샘플 데이터 생성
                var data = new List<System.Drawing.PointF>
                {
                    new System.Drawing.PointF(1, 2),
                    new System.Drawing.PointF(2, 4),
                    new System.Drawing.PointF(3, 1),
                    new System.Drawing.PointF(4, 5),
                    new System.Drawing.PointF(5, 3),
                    new System.Drawing.PointF(6, 6),
                    new System.Drawing.PointF(7, 4),
                    new System.Drawing.PointF(8, 7),
                    new System.Drawing.PointF(9, 5),
                    new System.Drawing.PointF(10, 8)
                };

                var chart = ChartHelper.CreateLineChart(data, "Sample Line Chart", "X Axis", "Y Axis");
                ChartHelper.ShowChart(chart, "Line Chart");
                
                ChartInfo.Text = "라인 차트가 생성되었습니다.\n데이터 포인트: " + data.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"라인 차트 생성 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateScatterChart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 샘플 데이터 생성
                var random = new Random();
                var data = new List<System.Drawing.PointF>();
                
                for (int i = 0; i < 50; i++)
                {
                    data.Add(new System.Drawing.PointF(
                        (float)(random.NextDouble() * 10),
                        (float)(random.NextDouble() * 10)
                    ));
                }

                var chart = ChartHelper.CreateScatterChart(data, "Sample Scatter Chart", "X Axis", "Y Axis");
                ChartHelper.ShowChart(chart, "Scatter Chart");
                
                ChartInfo.Text = "스캐터 차트가 생성되었습니다.\n데이터 포인트: " + data.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"스캐터 차트 생성 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateBarChart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 샘플 데이터 생성
                var data = new List<KeyValuePair<string, float>>
                {
                    new KeyValuePair<string, float>("January", 100),
                    new KeyValuePair<string, float>("February", 150),
                    new KeyValuePair<string, float>("March", 200),
                    new KeyValuePair<string, float>("April", 180),
                    new KeyValuePair<string, float>("May", 250),
                    new KeyValuePair<string, float>("June", 300)
                };

                var chart = ChartHelper.CreateBarChart(data, "Monthly Sales", "Month", "Sales");
                ChartHelper.ShowChart(chart, "Bar Chart");
                
                ChartInfo.Text = "바 차트가 생성되었습니다.\n데이터 항목: " + data.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"바 차트 생성 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateBoxPlot_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 샘플 데이터 생성
                var random = new Random();
                var data = new List<KeyValuePair<string, List<float>>>
                {
                    new KeyValuePair<string, List<float>>("Group A", 
                        Enumerable.Range(0, 20).Select(i => (float)(random.NextDouble() * 10 + 5)).ToList()),
                    new KeyValuePair<string, List<float>>("Group B", 
                        Enumerable.Range(0, 20).Select(i => (float)(random.NextDouble() * 8 + 3)).ToList()),
                    new KeyValuePair<string, List<float>>("Group C", 
                        Enumerable.Range(0, 20).Select(i => (float)(random.NextDouble() * 12 + 2)).ToList())
                };

                var chart = ChartHelper.CreateBoxPlot(data, "Sample Box Plot", "Group", "Value");
                ChartHelper.ShowChart(chart, "Box Plot");
                
                ChartInfo.Text = "박스 플롯이 생성되었습니다.\n그룹 수: " + data.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"박스 플롯 생성 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Redis Operations

        private void RedisSet_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var key = RedisKey.Text;
                var value = RedisValue.Text;
                
                if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(value))
                {
                    MessageBox.Show("키와 값을 입력하세요.", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var success = _redisHelper.SetString(key, value);
                RedisResult.Text = success ? $"값 설정 성공: {key} = {value}" : "값 설정 실패";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Redis 설정 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RedisGet_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var key = RedisKey.Text;
                
                if (string.IsNullOrEmpty(key))
                {
                    MessageBox.Show("키를 입력하세요.", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var value = _redisHelper.GetString(key);
                RedisResult.Text = value != null ? $"값: {value}" : "키를 찾을 수 없습니다.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Redis 조회 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RedisTest_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var success = _redisHelper.TestConnection();
                RedisResult.Text = success ? "Redis 연결 성공" : "Redis 연결 실패";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Redis 연결 테스트 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region SQLite Operations

        private void SqliteAddUser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var userId = _sqliteHelper.AddUser("Test User", "test@example.com");
                SqliteResult.Text = $"사용자 추가 성공. ID: {userId}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"사용자 추가 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SqliteGetUsers_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var users = _sqliteHelper.GetAllUsers();
                var result = new System.Text.StringBuilder();
                result.AppendLine($"총 {users.Rows.Count}명의 사용자:");
                result.AppendLine();

                foreach (System.Data.DataRow row in users.Rows)
                {
                    result.AppendLine($"ID: {row["Id"]}, 이름: {row["Name"]}, 이메일: {row["Email"]}");
                }

                SqliteResult.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"사용자 조회 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SqliteAddProduct_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var productId = _sqliteHelper.AddProduct("Test Product", 99.99m, "Test Description");
                SqliteResult.Text = $"제품 추가 성공. ID: {productId}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"제품 추가 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SqliteGetProducts_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var products = _sqliteHelper.GetAllProducts();
                var result = new System.Text.StringBuilder();
                result.AppendLine($"총 {products.Rows.Count}개의 제품:");
                result.AppendLine();

                foreach (System.Data.DataRow row in products.Rows)
                {
                    result.AppendLine($"ID: {row["Id"]}, 이름: {row["Name"]}, 가격: {row["Price"]}");
                }

                SqliteResult.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"제품 조회 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SqliteGetOrders_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var orders = _sqliteHelper.GetOrdersWithDetails();
                var result = new System.Text.StringBuilder();
                result.AppendLine($"총 {orders.Rows.Count}개의 주문:");
                result.AppendLine();

                foreach (System.Data.DataRow row in orders.Rows)
                {
                    result.AppendLine($"주문ID: {row["OrderId"]}, 사용자: {row["UserName"]}, 제품: {row["ProductName"]}, 수량: {row["Quantity"]}");
                }

                SqliteResult.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"주문 조회 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SqliteTest_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var success = _sqliteHelper.TestConnection();
                SqliteResult.Text = success ? "SQLite 연결 성공" : "SQLite 연결 실패";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"SQLite 연결 테스트 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Shared Memory Operations

        private void SharedMemorySend_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var message = SharedMemoryMessage.Text;
                if (string.IsNullOrEmpty(message))
                {
                    MessageBox.Show("메시지를 입력하세요.", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var success = _messageHelper.SendMessage(message);
                SharedMemoryResult.Text = success ? $"메시지 전송 성공: {message}" : "메시지 전송 실패";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"메시지 전송 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SharedMemoryReceive_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var message = _messageHelper.ReceiveMessage();
                SharedMemoryResult.Text = string.IsNullOrEmpty(message) ? "메시지가 없습니다." : $"수신된 메시지: {message}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"메시지 수신 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SharedMemoryWriteInt_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var success = _sharedMemoryHelper.WriteInt32(12345, 100);
                SharedMemoryResult.Text = success ? "정수 쓰기 성공: 12345" : "정수 쓰기 실패";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"정수 쓰기 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SharedMemoryReadInt_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var value = _sharedMemoryHelper.ReadInt32(100);
                SharedMemoryResult.Text = $"정수 읽기 성공: {value}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"정수 읽기 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SharedMemoryTest_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var success = _sharedMemoryHelper.TestConnection();
                SharedMemoryResult.Text = success ? "Shared Memory 연결 성공" : "Shared Memory 연결 실패";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Shared Memory 연결 테스트 오류: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        protected override void OnClosed(EventArgs e)
        {
            // 리소스 정리
            _sqliteHelper?.Dispose();
            _sharedMemoryHelper?.Dispose();
            _messageHelper?.Dispose();
            
            base.OnClosed(e);
        }
    }
}
