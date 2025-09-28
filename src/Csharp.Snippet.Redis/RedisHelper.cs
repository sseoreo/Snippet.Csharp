using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Csharp.Snippet.Redis
{
    /// <summary>
    /// Redis를 통한 데이터 관리를 위한 헬퍼 클래스
    /// 기본적인 Redis 작업을 제공합니다.
    /// </summary>
    public class RedisHelper
    {
        private readonly string _connectionString;
        private readonly int _database;
        
        /// <summary>
        /// RedisHelper 생성자
        /// </summary>
        /// <param name="connectionString">Redis 연결 문자열 (예: "localhost:6379")</param>
        /// <param name="database">데이터베이스 번호 (기본값: 0)</param>
        public RedisHelper(string connectionString = "localhost:6379", int database = 0)
        {
            _connectionString = connectionString;
            _database = database;
        }

        /// <summary>
        /// 문자열 값을 설정합니다.
        /// </summary>
        /// <param name="key">키</param>
        /// <param name="value">값</param>
        /// <param name="expiry">만료 시간 (선택사항)</param>
        /// <returns>성공 여부</returns>
        public bool SetString(string key, string value, TimeSpan? expiry = null)
        {
            try
            {
                // 실제 구현에서는 StackExchange.Redis 등을 사용
                // 여기서는 시뮬레이션
                Console.WriteLine($"Redis SET {key} = {value}");
                if (expiry.HasValue)
                {
                    Console.WriteLine($"Redis EXPIRE {key} {expiry.Value.TotalSeconds}");
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis SET 오류: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 문자열 값을 비동기적으로 설정합니다.
        /// </summary>
        /// <param name="key">키</param>
        /// <param name="value">값</param>
        /// <param name="expiry">만료 시간 (선택사항)</param>
        /// <returns>성공 여부</returns>
        public async Task<bool> SetStringAsync(string key, string value, TimeSpan? expiry = null)
        {
            try
            {
                // 실제 구현에서는 StackExchange.Redis 등을 사용
                await Task.Delay(1); // 비동기 시뮬레이션
                Console.WriteLine($"Redis SET {key} = {value} (Async)");
                if (expiry.HasValue)
                {
                    Console.WriteLine($"Redis EXPIRE {key} {expiry.Value.TotalSeconds} (Async)");
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis SET 오류: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 문자열 값을 가져옵니다.
        /// </summary>
        /// <param name="key">키</param>
        /// <returns>값 (없으면 null)</returns>
        public string GetString(string key)
        {
            try
            {
                // 실제 구현에서는 StackExchange.Redis 등을 사용
                Console.WriteLine($"Redis GET {key}");
                return $"value_for_{key}"; // 시뮬레이션
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis GET 오류: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 문자열 값을 비동기적으로 가져옵니다.
        /// </summary>
        /// <param name="key">키</param>
        /// <returns>값 (없으면 null)</returns>
        public async Task<string> GetStringAsync(string key)
        {
            try
            {
                // 실제 구현에서는 StackExchange.Redis 등을 사용
                await Task.Delay(1); // 비동기 시뮬레이션
                Console.WriteLine($"Redis GET {key} (Async)");
                return $"value_for_{key}"; // 시뮬레이션
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis GET 오류: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 해시 필드를 설정합니다.
        /// </summary>
        /// <param name="key">해시 키</param>
        /// <param name="field">필드</param>
        /// <param name="value">값</param>
        /// <returns>성공 여부</returns>
        public bool SetHash(string key, string field, string value)
        {
            try
            {
                Console.WriteLine($"Redis HSET {key} {field} {value}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis HSET 오류: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 해시 필드를 가져옵니다.
        /// </summary>
        /// <param name="key">해시 키</param>
        /// <param name="field">필드</param>
        /// <returns>값 (없으면 null)</returns>
        public string GetHash(string key, string field)
        {
            try
            {
                Console.WriteLine($"Redis HGET {key} {field}");
                return $"hash_value_for_{key}_{field}"; // 시뮬레이션
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis HGET 오류: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 해시의 모든 필드를 가져옵니다.
        /// </summary>
        /// <param name="key">해시 키</param>
        /// <returns>필드-값 딕셔너리</returns>
        public Dictionary<string, string> GetAllHash(string key)
        {
            try
            {
                Console.WriteLine($"Redis HGETALL {key}");
                return new Dictionary<string, string>
                {
                    { "field1", "value1" },
                    { "field2", "value2" },
                    { "field3", "value3" }
                }; // 시뮬레이션
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis HGETALL 오류: {ex.Message}");
                return new Dictionary<string, string>();
            }
        }

        /// <summary>
        /// 리스트에 값을 추가합니다.
        /// </summary>
        /// <param name="key">리스트 키</param>
        /// <param name="value">값</param>
        /// <returns>리스트 길이</returns>
        public long ListPush(string key, string value)
        {
            try
            {
                Console.WriteLine($"Redis LPUSH {key} {value}");
                return 1; // 시뮬레이션
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis LPUSH 오류: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// 리스트에서 값을 가져옵니다.
        /// </summary>
        /// <param name="key">리스트 키</param>
        /// <param name="start">시작 인덱스</param>
        /// <param name="stop">끝 인덱스</param>
        /// <returns>값 리스트</returns>
        public List<string> ListRange(string key, long start = 0, long stop = -1)
        {
            try
            {
                Console.WriteLine($"Redis LRANGE {key} {start} {stop}");
                return new List<string> { "item1", "item2", "item3" }; // 시뮬레이션
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis LRANGE 오류: {ex.Message}");
                return new List<string>();
            }
        }

        /// <summary>
        /// 세트에 값을 추가합니다.
        /// </summary>
        /// <param name="key">세트 키</param>
        /// <param name="value">값</param>
        /// <returns>성공 여부</returns>
        public bool SetAdd(string key, string value)
        {
            try
            {
                Console.WriteLine($"Redis SADD {key} {value}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis SADD 오류: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 세트의 모든 값을 가져옵니다.
        /// </summary>
        /// <param name="key">세트 키</param>
        /// <returns>값 리스트</returns>
        public List<string> SetMembers(string key)
        {
            try
            {
                Console.WriteLine($"Redis SMEMBERS {key}");
                return new List<string> { "member1", "member2", "member3" }; // 시뮬레이션
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis SMEMBERS 오류: {ex.Message}");
                return new List<string>();
            }
        }

        /// <summary>
        /// 키가 존재하는지 확인합니다.
        /// </summary>
        /// <param name="key">키</param>
        /// <returns>존재 여부</returns>
        public bool Exists(string key)
        {
            try
            {
                Console.WriteLine($"Redis EXISTS {key}");
                return true; // 시뮬레이션
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis EXISTS 오류: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 키를 삭제합니다.
        /// </summary>
        /// <param name="key">키</param>
        /// <returns>삭제된 키 수</returns>
        public long Delete(string key)
        {
            try
            {
                Console.WriteLine($"Redis DEL {key}");
                return 1; // 시뮬레이션
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis DEL 오류: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// 키의 만료 시간을 설정합니다.
        /// </summary>
        /// <param name="key">키</param>
        /// <param name="expiry">만료 시간</param>
        /// <returns>성공 여부</returns>
        public bool Expire(string key, TimeSpan expiry)
        {
            try
            {
                Console.WriteLine($"Redis EXPIRE {key} {expiry.TotalSeconds}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis EXPIRE 오류: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 키의 TTL을 가져옵니다.
        /// </summary>
        /// <param name="key">키</param>
        /// <returns>TTL (초) -1: 만료 시간 없음, -2: 키 없음</returns>
        public long GetTTL(string key)
        {
            try
            {
                Console.WriteLine($"Redis TTL {key}");
                return 3600; // 시뮬레이션 (1시간)
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis TTL 오류: {ex.Message}");
                return -2;
            }
        }

        /// <summary>
        /// 패턴에 맞는 키들을 찾습니다.
        /// </summary>
        /// <param name="pattern">패턴 (예: "user:*")</param>
        /// <returns>키 리스트</returns>
        public List<string> GetKeys(string pattern)
        {
            try
            {
                Console.WriteLine($"Redis KEYS {pattern}");
                return new List<string> { "user:1", "user:2", "user:3" }; // 시뮬레이션
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis KEYS 오류: {ex.Message}");
                return new List<string>();
            }
        }

        /// <summary>
        /// 데이터베이스 정보를 가져옵니다.
        /// </summary>
        /// <returns>데이터베이스 정보</returns>
        public Dictionary<string, string> GetInfo()
        {
            try
            {
                Console.WriteLine("Redis INFO");
                return new Dictionary<string, string>
                {
                    { "redis_version", "6.2.6" },
                    { "connected_clients", "1" },
                    { "used_memory", "1024000" },
                    { "used_memory_human", "1.00M" }
                }; // 시뮬레이션
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis INFO 오류: {ex.Message}");
                return new Dictionary<string, string>();
            }
        }

        /// <summary>
        /// 연결을 테스트합니다.
        /// </summary>
        /// <returns>연결 성공 여부</returns>
        public bool TestConnection()
        {
            try
            {
                Console.WriteLine("Redis PING");
                return true; // 시뮬레이션
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Redis 연결 테스트 오류: {ex.Message}");
                return false;
            }
        }
    }
}
