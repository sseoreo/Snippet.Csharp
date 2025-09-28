using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Csharp.Snippet.CSV
{
    /// <summary>
    /// CSV 파일 읽기/쓰기를 위한 헬퍼 클래스
    /// 동기식 및 비동기식 메서드를 제공합니다.
    /// </summary>
    public class CSVHelper
    {
        /// <summary>
        /// CSV 파일을 동기적으로 읽습니다.
        /// </summary>
        /// <param name="filePath">CSV 파일 경로</param>
        /// <param name="hasHeader">헤더가 있는지 여부</param>
        /// <param name="delimiter">구분자 (기본값: ',')</param>
        /// <returns>CSV 데이터 리스트</returns>
        public static List<string[]> ReadCSV(string filePath, bool hasHeader = true, char delimiter = ',')
        {
            var data = new List<string[]>();
            
            try
            {
                using (var reader = new StreamReader(filePath, Encoding.UTF8))
                {
                    string line;
                    bool isFirstLine = true;
                    
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (hasHeader && isFirstLine)
                        {
                            isFirstLine = false;
                            continue; // 헤더 스킵
                        }
                        
                        var values = ParseCSVLine(line, delimiter);
                        data.Add(values);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"CSV 파일 읽기 오류: {ex.Message}", ex);
            }
            
            return data;
        }

        /// <summary>
        /// CSV 파일을 비동기적으로 읽습니다.
        /// </summary>
        /// <param name="filePath">CSV 파일 경로</param>
        /// <param name="hasHeader">헤더가 있는지 여부</param>
        /// <param name="delimiter">구분자 (기본값: ',')</param>
        /// <returns>CSV 데이터 리스트</returns>
        public static async Task<List<string[]>> ReadCSVAsync(string filePath, bool hasHeader = true, char delimiter = ',')
        {
            var data = new List<string[]>();
            
            try
            {
                using (var reader = new StreamReader(filePath, Encoding.UTF8))
                {
                    string line;
                    bool isFirstLine = true;
                    
                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        if (hasHeader && isFirstLine)
                        {
                            isFirstLine = false;
                            continue; // 헤더 스킵
                        }
                        
                        var values = ParseCSVLine(line, delimiter);
                        data.Add(values);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"CSV 파일 읽기 오류: {ex.Message}", ex);
            }
            
            return data;
        }

        /// <summary>
        /// CSV 파일을 동기적으로 씁니다.
        /// </summary>
        /// <param name="filePath">CSV 파일 경로</param>
        /// <param name="data">쓸 데이터</param>
        /// <param name="headers">헤더 (선택사항)</param>
        /// <param name="delimiter">구분자 (기본값: ',')</param>
        public static void WriteCSV(string filePath, List<string[]> data, string[] headers = null, char delimiter = ',')
        {
            try
            {
                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    // 헤더 쓰기
                    if (headers != null)
                    {
                        writer.WriteLine(string.Join(delimiter.ToString(), headers));
                    }
                    
                    // 데이터 쓰기
                    foreach (var row in data)
                    {
                        writer.WriteLine(string.Join(delimiter.ToString(), row));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"CSV 파일 쓰기 오류: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// CSV 파일을 비동기적으로 씁니다.
        /// </summary>
        /// <param name="filePath">CSV 파일 경로</param>
        /// <param name="data">쓸 데이터</param>
        /// <param name="headers">헤더 (선택사항)</param>
        /// <param name="delimiter">구분자 (기본값: ',')</param>
        public static async Task WriteCSVAsync(string filePath, List<string[]> data, string[] headers = null, char delimiter = ',')
        {
            try
            {
                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    // 헤더 쓰기
                    if (headers != null)
                    {
                        await writer.WriteLineAsync(string.Join(delimiter.ToString(), headers));
                    }
                    
                    // 데이터 쓰기
                    foreach (var row in data)
                    {
                        await writer.WriteLineAsync(string.Join(delimiter.ToString(), row));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"CSV 파일 쓰기 오류: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// CSV 라인을 파싱합니다. (따옴표 처리 포함)
        /// </summary>
        /// <param name="line">파싱할 라인</param>
        /// <param name="delimiter">구분자</param>
        /// <returns>파싱된 값 배열</returns>
        private static string[] ParseCSVLine(string line, char delimiter)
        {
            var values = new List<string>();
            var currentValue = new StringBuilder();
            bool inQuotes = false;
            
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        // 이스케이프된 따옴표
                        currentValue.Append('"');
                        i++; // 다음 따옴표 스킵
                    }
                    else
                    {
                        // 따옴표 시작/끝
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == delimiter && !inQuotes)
                {
                    // 구분자 발견
                    values.Add(currentValue.ToString());
                    currentValue.Clear();
                }
                else
                {
                    currentValue.Append(c);
                }
            }
            
            // 마지막 값 추가
            values.Add(currentValue.ToString());
            
            return values.ToArray();
        }

        /// <summary>
        /// CSV 데이터를 DataTable로 변환합니다.
        /// </summary>
        /// <param name="data">CSV 데이터</param>
        /// <param name="headers">컬럼 헤더</param>
        /// <returns>DataTable</returns>
        public static System.Data.DataTable ToDataTable(List<string[]> data, string[] headers = null)
        {
            var table = new System.Data.DataTable();
            
            if (data.Count > 0)
            {
                // 컬럼 생성
                int columnCount = data[0].Length;
                for (int i = 0; i < columnCount; i++)
                {
                    string columnName = headers != null && i < headers.Length ? headers[i] : $"Column{i + 1}";
                    table.Columns.Add(columnName);
                }
                
                // 데이터 추가
                foreach (var row in data)
                {
                    table.Rows.Add(row);
                }
            }
            
            return table;
        }
    }
}
