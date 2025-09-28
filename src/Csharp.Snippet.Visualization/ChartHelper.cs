using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Csharp.Snippet.Visualization
{
    /// <summary>
    /// 데이터 시각화를 위한 차트 헬퍼 클래스
    /// Line, Scatter, Bar, Box Plot 차트를 지원합니다.
    /// </summary>
    public class ChartHelper
    {
        /// <summary>
        /// 라인 차트를 생성합니다.
        /// </summary>
        /// <param name="data">차트 데이터 (x, y 좌표)</param>
        /// <param name="title">차트 제목</param>
        /// <param name="xLabel">X축 라벨</param>
        /// <param name="yLabel">Y축 라벨</param>
        /// <returns>차트 이미지</returns>
        public static Bitmap CreateLineChart(List<PointF> data, string title = "Line Chart", 
            string xLabel = "X", string yLabel = "Y")
        {
            const int width = 800;
            const int height = 600;
            const int margin = 60;
            
            var bitmap = new Bitmap(width, height);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);
                
                // 제목 그리기
                using (var titleFont = new Font("Arial", 16, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.Black))
                {
                    var titleSize = g.MeasureString(title, titleFont);
                    g.DrawString(title, titleFont, brush, (width - titleSize.Width) / 2, 10);
                }
                
                if (data.Count == 0) return bitmap;
                
                // 데이터 범위 계산
                var xMin = data.Min(p => p.X);
                var xMax = data.Max(p => p.X);
                var yMin = data.Min(p => p.Y);
                var yMax = data.Max(p => p.Y);
                
                var xRange = xMax - xMin;
                var yRange = yMax - yMin;
                
                if (xRange == 0) xRange = 1;
                if (yRange == 0) yRange = 1;
                
                // 좌표 변환 함수
                Func<float, float, PointF> transform = (x, y) => new PointF(
                    margin + (x - xMin) / xRange * (width - 2 * margin),
                    height - margin - (y - yMin) / yRange * (height - 2 * margin)
                );
                
                // 축 그리기
                using (var pen = new Pen(Color.Black, 2))
                {
                    g.DrawLine(pen, margin, height - margin, width - margin, height - margin); // X축
                    g.DrawLine(pen, margin, margin, margin, height - margin); // Y축
                }
                
                // 라인 그리기
                using (var pen = new Pen(Color.Blue, 2))
                {
                    for (int i = 0; i < data.Count - 1; i++)
                    {
                        var p1 = transform(data[i].X, data[i].Y);
                        var p2 = transform(data[i + 1].X, data[i + 1].Y);
                        g.DrawLine(pen, p1, p2);
                    }
                }
                
                // 데이터 포인트 그리기
                using (var brush = new SolidBrush(Color.Red))
                {
                    foreach (var point in data)
                    {
                        var transformedPoint = transform(point.X, point.Y);
                        g.FillEllipse(brush, transformedPoint.X - 3, transformedPoint.Y - 3, 6, 6);
                    }
                }
                
                // 축 라벨 그리기
                using (var font = new Font("Arial", 12))
                using (var brush = new SolidBrush(Color.Black))
                {
                    var xLabelSize = g.MeasureString(xLabel, font);
                    g.DrawString(xLabel, font, brush, (width - xLabelSize.Width) / 2, height - 30);
                    
                    // Y축 라벨 (회전)
                    var yLabelSize = g.MeasureString(yLabel, font);
                    g.TranslateTransform(20, height / 2);
                    g.RotateTransform(-90);
                    g.DrawString(yLabel, font, brush, -yLabelSize.Width / 2, -yLabelSize.Height / 2);
                    g.ResetTransform();
                }
            }
            
            return bitmap;
        }

        /// <summary>
        /// 스캐터 차트를 생성합니다.
        /// </summary>
        /// <param name="data">차트 데이터 (x, y 좌표)</param>
        /// <param name="title">차트 제목</param>
        /// <param name="xLabel">X축 라벨</param>
        /// <param name="yLabel">Y축 라벨</param>
        /// <returns>차트 이미지</returns>
        public static Bitmap CreateScatterChart(List<PointF> data, string title = "Scatter Chart", 
            string xLabel = "X", string yLabel = "Y")
        {
            const int width = 800;
            const int height = 600;
            const int margin = 60;
            
            var bitmap = new Bitmap(width, height);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);
                
                // 제목 그리기
                using (var titleFont = new Font("Arial", 16, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.Black))
                {
                    var titleSize = g.MeasureString(title, titleFont);
                    g.DrawString(title, titleFont, brush, (width - titleSize.Width) / 2, 10);
                }
                
                if (data.Count == 0) return bitmap;
                
                // 데이터 범위 계산
                var xMin = data.Min(p => p.X);
                var xMax = data.Max(p => p.X);
                var yMin = data.Min(p => p.Y);
                var yMax = data.Max(p => p.Y);
                
                var xRange = xMax - xMin;
                var yRange = yMax - yMin;
                
                if (xRange == 0) xRange = 1;
                if (yRange == 0) yRange = 1;
                
                // 좌표 변환 함수
                Func<float, float, PointF> transform = (x, y) => new PointF(
                    margin + (x - xMin) / xRange * (width - 2 * margin),
                    height - margin - (y - yMin) / yRange * (height - 2 * margin)
                );
                
                // 축 그리기
                using (var pen = new Pen(Color.Black, 2))
                {
                    g.DrawLine(pen, margin, height - margin, width - margin, height - margin); // X축
                    g.DrawLine(pen, margin, margin, margin, height - margin); // Y축
                }
                
                // 데이터 포인트 그리기
                using (var brush = new SolidBrush(Color.Blue))
                {
                    foreach (var point in data)
                    {
                        var transformedPoint = transform(point.X, point.Y);
                        g.FillEllipse(brush, transformedPoint.X - 4, transformedPoint.Y - 4, 8, 8);
                    }
                }
                
                // 축 라벨 그리기
                using (var font = new Font("Arial", 12))
                using (var brush = new SolidBrush(Color.Black))
                {
                    var xLabelSize = g.MeasureString(xLabel, font);
                    g.DrawString(xLabel, font, brush, (width - xLabelSize.Width) / 2, height - 30);
                    
                    // Y축 라벨 (회전)
                    var yLabelSize = g.MeasureString(yLabel, font);
                    g.TranslateTransform(20, height / 2);
                    g.RotateTransform(-90);
                    g.DrawString(yLabel, font, brush, -yLabelSize.Width / 2, -yLabelSize.Height / 2);
                    g.ResetTransform();
                }
            }
            
            return bitmap;
        }

        /// <summary>
        /// 바 차트를 생성합니다.
        /// </summary>
        /// <param name="data">차트 데이터 (라벨, 값)</param>
        /// <param name="title">차트 제목</param>
        /// <param name="xLabel">X축 라벨</param>
        /// <param name="yLabel">Y축 라벨</param>
        /// <returns>차트 이미지</returns>
        public static Bitmap CreateBarChart(List<KeyValuePair<string, float>> data, string title = "Bar Chart", 
            string xLabel = "Category", string yLabel = "Value")
        {
            const int width = 800;
            const int height = 600;
            const int margin = 80;
            
            var bitmap = new Bitmap(width, height);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);
                
                // 제목 그리기
                using (var titleFont = new Font("Arial", 16, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.Black))
                {
                    var titleSize = g.MeasureString(title, titleFont);
                    g.DrawString(title, titleFont, brush, (width - titleSize.Width) / 2, 10);
                }
                
                if (data.Count == 0) return bitmap;
                
                var maxValue = data.Max(d => d.Value);
                if (maxValue == 0) maxValue = 1;
                
                var barWidth = (width - 2 * margin) / data.Count * 0.8f;
                var barSpacing = (width - 2 * margin) / data.Count;
                
                // 바 그리기
                using (var brush = new SolidBrush(Color.SteelBlue))
                {
                    for (int i = 0; i < data.Count; i++)
                    {
                        var barHeight = (data[i].Value / maxValue) * (height - 2 * margin);
                        var x = margin + i * barSpacing + (barSpacing - barWidth) / 2;
                        var y = height - margin - barHeight;
                        
                        g.FillRectangle(brush, x, y, barWidth, barHeight);
                    }
                }
                
                // 축 그리기
                using (var pen = new Pen(Color.Black, 2))
                {
                    g.DrawLine(pen, margin, height - margin, width - margin, height - margin); // X축
                    g.DrawLine(pen, margin, margin, margin, height - margin); // Y축
                }
                
                // 라벨 그리기
                using (var font = new Font("Arial", 10))
                using (var brush = new SolidBrush(Color.Black))
                {
                    for (int i = 0; i < data.Count; i++)
                    {
                        var x = margin + i * barSpacing + barSpacing / 2;
                        var labelSize = g.MeasureString(data[i].Key, font);
                        g.DrawString(data[i].Key, font, brush, x - labelSize.Width / 2, height - margin + 5);
                    }
                }
                
                // 축 라벨 그리기
                using (var font = new Font("Arial", 12))
                using (var brush = new SolidBrush(Color.Black))
                {
                    var xLabelSize = g.MeasureString(xLabel, font);
                    g.DrawString(xLabel, font, brush, (width - xLabelSize.Width) / 2, height - 30);
                    
                    // Y축 라벨 (회전)
                    var yLabelSize = g.MeasureString(yLabel, font);
                    g.TranslateTransform(20, height / 2);
                    g.RotateTransform(-90);
                    g.DrawString(yLabel, font, brush, -yLabelSize.Width / 2, -yLabelSize.Height / 2);
                    g.ResetTransform();
                }
            }
            
            return bitmap;
        }

        /// <summary>
        /// 박스 플롯을 생성합니다.
        /// </summary>
        /// <param name="data">차트 데이터 (각 그룹의 값들)</param>
        /// <param name="title">차트 제목</param>
        /// <param name="xLabel">X축 라벨</param>
        /// <param name="yLabel">Y축 라벨</param>
        /// <returns>차트 이미지</returns>
        public static Bitmap CreateBoxPlot(List<KeyValuePair<string, List<float>>> data, string title = "Box Plot", 
            string xLabel = "Group", string yLabel = "Value")
        {
            const int width = 800;
            const int height = 600;
            const int margin = 80;
            
            var bitmap = new Bitmap(width, height);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);
                
                // 제목 그리기
                using (var titleFont = new Font("Arial", 16, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.Black))
                {
                    var titleSize = g.MeasureString(title, titleFont);
                    g.DrawString(title, titleFont, brush, (width - titleSize.Width) / 2, 10);
                }
                
                if (data.Count == 0) return bitmap;
                
                // 전체 데이터 범위 계산
                var allValues = data.SelectMany(d => d.Value).ToList();
                if (allValues.Count == 0) return bitmap;
                
                var minValue = allValues.Min();
                var maxValue = allValues.Max();
                var valueRange = maxValue - minValue;
                if (valueRange == 0) valueRange = 1;
                
                var boxWidth = (width - 2 * margin) / data.Count * 0.6f;
                var boxSpacing = (width - 2 * margin) / data.Count;
                
                // 각 그룹에 대해 박스 플롯 그리기
                using (var pen = new Pen(Color.Black, 2))
                using (var brush = new SolidBrush(Color.LightBlue))
                {
                    for (int i = 0; i < data.Count; i++)
                    {
                        var values = data[i].Value.OrderBy(v => v).ToList();
                        if (values.Count == 0) continue;
                        
                        var q1 = CalculatePercentile(values, 25);
                        var median = CalculatePercentile(values, 50);
                        var q3 = CalculatePercentile(values, 75);
                        var iqr = q3 - q1;
                        var lowerWhisker = Math.Max(values.Min(), q1 - 1.5f * iqr);
                        var upperWhisker = Math.Min(values.Max(), q3 + 1.5f * iqr);
                        
                        var x = margin + i * boxSpacing + (boxSpacing - boxWidth) / 2;
                        
                        // Y 좌표 변환 함수
                        Func<float, float> transformY = (value) => 
                            height - margin - (value - minValue) / valueRange * (height - 2 * margin);
                        
                        // 박스 그리기
                        var boxTop = transformY(q3);
                        var boxBottom = transformY(q1);
                        var boxHeight = boxBottom - boxTop;
                        
                        g.FillRectangle(brush, x, boxTop, boxWidth, boxHeight);
                        g.DrawRectangle(pen, x, boxTop, boxWidth, boxHeight);
                        
                        // 중앙선 (median) 그리기
                        var medianY = transformY(median);
                        g.DrawLine(pen, x, medianY, x + boxWidth, medianY);
                        
                        // 수염 그리기
                        var whiskerX = x + boxWidth / 2;
                        var lowerWhiskerY = transformY(lowerWhisker);
                        var upperWhiskerY = transformY(upperWhisker);
                        
                        g.DrawLine(pen, whiskerX, boxTop, whiskerX, upperWhiskerY);
                        g.DrawLine(pen, whiskerX, boxBottom, whiskerX, lowerWhiskerY);
                        
                        // 수염 끝 그리기
                        g.DrawLine(pen, x, upperWhiskerY, x + boxWidth, upperWhiskerY);
                        g.DrawLine(pen, x, lowerWhiskerY, x + boxWidth, lowerWhiskerY);
                        
                        // 이상치 그리기
                        using (var outlierBrush = new SolidBrush(Color.Red))
                        {
                            foreach (var value in values)
                            {
                                if (value < lowerWhisker || value > upperWhisker)
                                {
                                    var outlierY = transformY(value);
                                    g.FillEllipse(outlierBrush, whiskerX - 2, outlierY - 2, 4, 4);
                                }
                            }
                        }
                    }
                }
                
                // 축 그리기
                using (var pen = new Pen(Color.Black, 2))
                {
                    g.DrawLine(pen, margin, height - margin, width - margin, height - margin); // X축
                    g.DrawLine(pen, margin, margin, margin, height - margin); // Y축
                }
                
                // 라벨 그리기
                using (var font = new Font("Arial", 10))
                using (var brush = new SolidBrush(Color.Black))
                {
                    for (int i = 0; i < data.Count; i++)
                    {
                        var x = margin + i * boxSpacing + boxSpacing / 2;
                        var labelSize = g.MeasureString(data[i].Key, font);
                        g.DrawString(data[i].Key, font, brush, x - labelSize.Width / 2, height - margin + 5);
                    }
                }
                
                // 축 라벨 그리기
                using (var font = new Font("Arial", 12))
                using (var brush = new SolidBrush(Color.Black))
                {
                    var xLabelSize = g.MeasureString(xLabel, font);
                    g.DrawString(xLabel, font, brush, (width - xLabelSize.Width) / 2, height - 30);
                    
                    // Y축 라벨 (회전)
                    var yLabelSize = g.MeasureString(yLabel, font);
                    g.TranslateTransform(20, height / 2);
                    g.RotateTransform(-90);
                    g.DrawString(yLabel, font, brush, -yLabelSize.Width / 2, -yLabelSize.Height / 2);
                    g.ResetTransform();
                }
            }
            
            return bitmap;
        }

        /// <summary>
        /// 백분위수를 계산합니다.
        /// </summary>
        /// <param name="values">정렬된 값들</param>
        /// <param name="percentile">백분위수 (0-100)</param>
        /// <returns>백분위수 값</returns>
        private static float CalculatePercentile(List<float> values, float percentile)
        {
            if (values.Count == 0) return 0;
            if (values.Count == 1) return values[0];
            
            var index = (percentile / 100.0f) * (values.Count - 1);
            var lower = (int)Math.Floor(index);
            var upper = (int)Math.Ceiling(index);
            
            if (lower == upper) return values[lower];
            
            var weight = index - lower;
            return values[lower] * (1 - weight) + values[upper] * weight;
        }

        /// <summary>
        /// 차트를 폼에 표시합니다.
        /// </summary>
        /// <param name="chart">차트 이미지</param>
        /// <param name="title">폼 제목</param>
        public static void ShowChart(Bitmap chart, string title = "Chart")
        {
            var form = new Form
            {
                Text = title,
                Size = new Size(chart.Width + 20, chart.Height + 50),
                StartPosition = FormStartPosition.CenterScreen
            };
            
            var pictureBox = new PictureBox
            {
                Image = chart,
                SizeMode = PictureBoxSizeMode.Zoom,
                Dock = DockStyle.Fill
            };
            
            form.Controls.Add(pictureBox);
            form.ShowDialog();
        }
    }
}
