using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Csharp.Snippet.Redis;

namespace Csharp.Snippet.Tests.Redis
{
    /// <summary>
    /// Redis Helper 테스트 콘솔 애플리케이션
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Redis Helper 테스트 프로그램 ===");
            Console.WriteLine("주의: 실제 Redis 서버가 실행 중이어야 합니다.");
            Console.WriteLine();

            var redisHelper = new RedisHelper("localhost:6379", 0);

            try
            {
                // 연결 테스트
                TestConnection(redisHelper);
                Console.WriteLine();

                // 문자열 작업 테스트
                TestStringOperations(redisHelper);
                Console.WriteLine();

                // 해시 작업 테스트
                TestHashOperations(redisHelper);
                Console.WriteLine();

                // 리스트 작업 테스트
                TestListOperations(redisHelper);
                Console.WriteLine();

                // 세트 작업 테스트
                TestSetOperations(redisHelper);
                Console.WriteLine();

                // 키 관리 테스트
                TestKeyManagement(redisHelper);
                Console.WriteLine();

                // 비동기 작업 테스트
                TestAsyncOperations(redisHelper).Wait();
                Console.WriteLine();

                Console.WriteLine("모든 Redis 테스트가 완료되었습니다!");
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
        /// 연결 테스트
        /// </summary>
        static void TestConnection(RedisHelper redisHelper)
        {
            Console.WriteLine("--- Redis 연결 테스트 ---");

            try
            {
                var success = redisHelper.TestConnection();
                if (success)
                {
                    Console.WriteLine("✓ Redis 연결 성공");
                }
                else
                {
                    Console.WriteLine("✗ Redis 연결 실패");
                }

                // 데이터베이스 정보 조회
                var info = redisHelper.GetInfo();
                Console.WriteLine("Redis 정보:");
                foreach (var item in info)
                {
                    Console.WriteLine($"  {item.Key}: {item.Value}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 연결 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 문자열 작업 테스트
        /// </summary>
        static void TestStringOperations(RedisHelper redisHelper)
        {
            Console.WriteLine("--- 문자열 작업 테스트 ---");

            try
            {
                var key = "test:string:key";
                var value = "Hello Redis!";

                // 값 설정
                Console.WriteLine($"1. 문자열 설정: {key} = {value}");
                var setResult = redisHelper.SetString(key, value);
                Console.WriteLine($"   결과: {(setResult ? "성공" : "실패")}");

                // 값 조회
                Console.WriteLine($"2. 문자열 조회: {key}");
                var getValue = redisHelper.GetString(key);
                Console.WriteLine($"   값: {getValue}");

                // 만료 시간 설정
                Console.WriteLine("3. 만료 시간 설정 (60초)");
                var expireResult = redisHelper.Expire(key, TimeSpan.FromSeconds(60));
                Console.WriteLine($"   결과: {(expireResult ? "성공" : "실패")}");

                // TTL 조회
                var ttl = redisHelper.GetTTL(key);
                Console.WriteLine($"   TTL: {ttl}초");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 문자열 작업 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 해시 작업 테스트
        /// </summary>
        static void TestHashOperations(RedisHelper redisHelper)
        {
            Console.WriteLine("--- 해시 작업 테스트 ---");

            try
            {
                var hashKey = "test:hash:user";
                var field1 = "name";
                var value1 = "John Doe";
                var field2 = "email";
                var value2 = "john@example.com";
                var field3 = "age";
                var value3 = "30";

                // 해시 필드 설정
                Console.WriteLine($"1. 해시 필드 설정: {hashKey}");
                redisHelper.SetHash(hashKey, field1, value1);
                redisHelper.SetHash(hashKey, field2, value2);
                redisHelper.SetHash(hashKey, field3, value3);
                Console.WriteLine($"   {field1}: {value1}");
                Console.WriteLine($"   {field2}: {value2}");
                Console.WriteLine($"   {field3}: {value3}");

                // 해시 필드 조회
                Console.WriteLine($"2. 해시 필드 조회: {hashKey}");
                var name = redisHelper.GetHash(hashKey, field1);
                var email = redisHelper.GetHash(hashKey, field2);
                var age = redisHelper.GetHash(hashKey, field3);
                Console.WriteLine($"   {field1}: {name}");
                Console.WriteLine($"   {field2}: {email}");
                Console.WriteLine($"   {field3}: {age}");

                // 모든 해시 필드 조회
                Console.WriteLine("3. 모든 해시 필드 조회");
                var allHash = redisHelper.GetAllHash(hashKey);
                foreach (var item in allHash)
                {
                    Console.WriteLine($"   {item.Key}: {item.Value}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 해시 작업 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 리스트 작업 테스트
        /// </summary>
        static void TestListOperations(RedisHelper redisHelper)
        {
            Console.WriteLine("--- 리스트 작업 테스트 ---");

            try
            {
                var listKey = "test:list:items";

                // 리스트에 값 추가
                Console.WriteLine($"1. 리스트에 값 추가: {listKey}");
                var items = new[] { "item1", "item2", "item3", "item4", "item5" };
                foreach (var item in items)
                {
                    var result = redisHelper.ListPush(listKey, item);
                    Console.WriteLine($"   추가: {item} (길이: {result})");
                }

                // 리스트 조회
                Console.WriteLine("2. 리스트 조회");
                var listItems = redisHelper.ListRange(listKey, 0, -1);
                Console.WriteLine($"   총 {listItems.Count}개 항목:");
                foreach (var item in listItems)
                {
                    Console.WriteLine($"     - {item}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 리스트 작업 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 세트 작업 테스트
        /// </summary>
        static void TestSetOperations(RedisHelper redisHelper)
        {
            Console.WriteLine("--- 세트 작업 테스트 ---");

            try
            {
                var setKey = "test:set:tags";

                // 세트에 값 추가
                Console.WriteLine($"1. 세트에 값 추가: {setKey}");
                var tags = new[] { "csharp", "redis", "database", "nosql", "cache" };
                foreach (var tag in tags)
                {
                    var result = redisHelper.SetAdd(setKey, tag);
                    Console.WriteLine($"   추가: {tag} (결과: {result})");
                }

                // 세트 조회
                Console.WriteLine("2. 세트 조회");
                var setMembers = redisHelper.SetMembers(setKey);
                Console.WriteLine($"   총 {setMembers.Count}개 멤버:");
                foreach (var member in setMembers)
                {
                    Console.WriteLine($"     - {member}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 세트 작업 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 키 관리 테스트
        /// </summary>
        static void TestKeyManagement(RedisHelper redisHelper)
        {
            Console.WriteLine("--- 키 관리 테스트 ---");

            try
            {
                var testKey = "test:key:management";
                var testValue = "test value";

                // 키 설정
                Console.WriteLine($"1. 키 설정: {testKey}");
                redisHelper.SetString(testKey, testValue);

                // 키 존재 확인
                Console.WriteLine("2. 키 존재 확인");
                var exists = redisHelper.Exists(testKey);
                Console.WriteLine($"   키 존재: {exists}");

                // 패턴으로 키 검색
                Console.WriteLine("3. 패턴으로 키 검색 (test:*)");
                var keys = redisHelper.GetKeys("test:*");
                Console.WriteLine($"   찾은 키 수: {keys.Count}");
                foreach (var key in keys)
                {
                    Console.WriteLine($"     - {key}");
                }

                // 키 삭제
                Console.WriteLine("4. 키 삭제");
                var deleteResult = redisHelper.Delete(testKey);
                Console.WriteLine($"   삭제된 키 수: {deleteResult}");

                // 삭제 후 존재 확인
                var existsAfterDelete = redisHelper.Exists(testKey);
                Console.WriteLine($"   삭제 후 키 존재: {existsAfterDelete}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 키 관리 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 비동기 작업 테스트
        /// </summary>
        static async Task TestAsyncOperations(RedisHelper redisHelper)
        {
            Console.WriteLine("--- 비동기 작업 테스트 ---");

            try
            {
                var asyncKey = "test:async:key";
                var asyncValue = "Async Redis Operation";

                // 비동기 값 설정
                Console.WriteLine($"1. 비동기 문자열 설정: {asyncKey}");
                var setResult = await redisHelper.SetStringAsync(asyncKey, asyncValue);
                Console.WriteLine($"   결과: {(setResult ? "성공" : "실패")}");

                // 비동기 값 조회
                Console.WriteLine("2. 비동기 문자열 조회");
                var getValue = await redisHelper.GetStringAsync(asyncKey);
                Console.WriteLine($"   값: {getValue}");

                // 비동기 만료 시간 설정
                Console.WriteLine("3. 비동기 만료 시간 설정 (30초)");
                var expireResult = redisHelper.Expire(asyncKey, TimeSpan.FromSeconds(30));
                Console.WriteLine($"   결과: {(expireResult ? "성공" : "실패")}");

                // TTL 조회
                var ttl = redisHelper.GetTTL(asyncKey);
                Console.WriteLine($"   TTL: {ttl}초");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 비동기 작업 테스트 실패: {ex.Message}");
            }
        }
    }
}
