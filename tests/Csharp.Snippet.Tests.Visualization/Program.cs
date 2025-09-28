using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Csharp.Snippet.Visualization;

namespace Csharp.Snippet.Tests.Visualization
{
    /// <summary>
    /// Chart Helper 테스트 콘솔 애플리케이션
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Chart Helper 테스트 프로그램 ===");
            Console.WriteLine();

            try
            {
                // 라인 차트 테스트
                TestLineChart();
                Console.WriteLine();

                // 스캐터 차트 테스트
                TestScatterChart();
                Console.WriteLine();

                // 바 차트 테스트
                TestBarChart();
                Console.WriteLine();

                // 박스 플롯 테스트
                TestBoxPlot();
                Console.WriteLine();

                Console.WriteLine("모든 차트 테스트가 완료되었습니다!");
                Console.WriteLine("생성된 차트들은 별도 창에서 표시됩니다.");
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
        /// 라인 차트 테스트
        /// </summary>
        static void TestLineChart()
        {
            Console.WriteLine("--- 라인 차트 테스트 ---");

            try
            {
                // 샘플 데이터 생성 (사인파)
                var data = new List<PointF>();
                for (int i = 0; i < 50; i++)
                {
                    var x = (float)i * 0.2f;
                    var y = (float)Math.Sin(x) * 5 + 5; // 0-10 범위로 조정
                    data.Add(new PointF(x, y));
                }

                Console.WriteLine($"1. 라인 차트 데이터 생성: {data.Count}개 포인트");
                
                var chart = ChartHelper.CreateLineChart(data, "Sine Wave Chart", "X (radians)", "Y (amplitude)");
                Console.WriteLine("2. 라인 차트 생성 완료");

                // 차트를 파일로 저장
                var fileName = "line_chart.png";
                chart.Save(fileName, System.Drawing.Imaging.ImageFormat.Png);
                Console.WriteLine($"3. 차트가 {fileName}로 저장되었습니다.");

                // 차트 표시
                Console.WriteLine("4. 차트 창을 표시합니다...");
                ChartHelper.ShowChart(chart, "Line Chart - Sine Wave");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 라인 차트 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 스캐터 차트 테스트
        /// </summary>
        static void TestScatterChart()
        {
            Console.WriteLine("--- 스캐터 차트 테스트 ---");

            try
            {
                // 랜덤 데이터 생성
                var random = new Random(42); // 시드 고정으로 재현 가능한 결과
                var data = new List<PointF>();
                
                for (int i = 0; i < 100; i++)
                {
                    var x = (float)(random.NextDouble() * 20);
                    var y = (float)(random.NextDouble() * 20);
                    data.Add(new PointF(x, y));
                }

                Console.WriteLine($"1. 스캐터 차트 데이터 생성: {data.Count}개 포인트");
                
                var chart = ChartHelper.CreateScatterChart(data, "Random Scatter Plot", "X Value", "Y Value");
                Console.WriteLine("2. 스캐터 차트 생성 완료");

                // 차트를 파일로 저장
                var fileName = "scatter_chart.png";
                chart.Save(fileName, System.Drawing.Imaging.ImageFormat.Png);
                Console.WriteLine($"3. 차트가 {fileName}로 저장되었습니다.");

                // 차트 표시
                Console.WriteLine("4. 차트 창을 표시합니다...");
                ChartHelper.ShowChart(chart, "Scatter Chart - Random Data");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 스캐터 차트 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 바 차트 테스트
        /// </summary>
        static void TestBarChart()
        {
            Console.WriteLine("--- 바 차트 테스트 ---");

            try
            {
                // 월별 판매 데이터
                var data = new List<KeyValuePair<string, float>>
                {
                    new KeyValuePair<string, float>("Jan", 120),
                    new KeyValuePair<string, float>("Feb", 135),
                    new KeyValuePair<string, float>("Mar", 150),
                    new KeyValuePair<string, float>("Apr", 140),
                    new KeyValuePair<string, float>("May", 165),
                    new KeyValuePair<string, float>("Jun", 180),
                    new KeyValuePair<string, float>("Jul", 175),
                    new KeyValuePair<string, float>("Aug", 190),
                    new KeyValuePair<string, float>("Sep", 185),
                    new KeyValuePair<string, float>("Oct", 200),
                    new KeyValuePair<string, float>("Nov", 195),
                    new KeyValuePair<string, float>("Dec", 220)
                };

                Console.WriteLine($"1. 바 차트 데이터 생성: {data.Count}개 항목");
                
                var chart = ChartHelper.CreateBarChart(data, "Monthly Sales Report", "Month", "Sales (K$)");
                Console.WriteLine("2. 바 차트 생성 완료");

                // 차트를 파일로 저장
                var fileName = "bar_chart.png";
                chart.Save(fileName, System.Drawing.Imaging.ImageFormat.Png);
                Console.WriteLine($"3. 차트가 {fileName}로 저장되었습니다.");

                // 차트 표시
                Console.WriteLine("4. 차트 창을 표시합니다...");
                ChartHelper.ShowChart(chart, "Bar Chart - Monthly Sales");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 바 차트 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 박스 플롯 테스트
        /// </summary>
        static void TestBoxPlot()
        {
            Console.WriteLine("--- 박스 플롯 테스트 ---");

            try
            {
                // 여러 그룹의 데이터 생성
                var random = new Random(123); // 시드 고정
                var data = new List<KeyValuePair<string, List<float>>>
                {
                    new KeyValuePair<string, List<float>>("Group A", 
                        GenerateNormalDistribution(random, 50, 10, 30)),
                    new KeyValuePair<string, List<float>>("Group B", 
                        GenerateNormalDistribution(random, 60, 15, 30)),
                    new KeyValuePair<string, List<float>>("Group C", 
                        GenerateNormalDistribution(random, 45, 8, 30)),
                    new KeyValuePair<string, List<float>>("Group D", 
                        GenerateNormalDistribution(random, 70, 12, 30))
                };

                Console.WriteLine($"1. 박스 플롯 데이터 생성: {data.Count}개 그룹");
                foreach (var group in data)
                {
                    Console.WriteLine($"   - {group.Key}: {group.Value.Count}개 데이터 포인트");
                }
                
                var chart = ChartHelper.CreateBoxPlot(data, "Statistical Comparison", "Group", "Value");
                Console.WriteLine("2. 박스 플롯 생성 완료");

                // 차트를 파일로 저장
                var fileName = "box_plot.png";
                chart.Save(fileName, System.Drawing.Imaging.ImageFormat.Png);
                Console.WriteLine($"3. 차트가 {fileName}로 저장되었습니다.");

                // 차트 표시
                Console.WriteLine("4. 차트 창을 표시합니다...");
                ChartHelper.ShowChart(chart, "Box Plot - Statistical Comparison");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 박스 플롯 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 정규 분포 데이터 생성 (Box-Muller 변환 사용)
        /// </summary>
        /// <param name="random">랜덤 생성기</param>
        /// <param name="mean">평균</param>
        /// <param name="stdDev">표준편차</param>
        /// <param name="count">데이터 개수</param>
        /// <returns>정규 분포 데이터</returns>
        static List<float> GenerateNormalDistribution(Random random, float mean, float stdDev, int count)
        {
            var data = new List<float>();
            
            for (int i = 0; i < count; i += 2)
            {
                // Box-Muller 변환
                var u1 = random.NextDouble();
                var u2 = random.NextDouble();
                
                var z0 = Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2);
                var z1 = Math.Sqrt(-2 * Math.Log(u1)) * Math.Sin(2 * Math.PI * u2);
                
                data.Add((float)(z0 * stdDev + mean));
                
                if (i + 1 < count)
                {
                    data.Add((float)(z1 * stdDev + mean));
                }
            }
            
            return data;
        }
    }
}
