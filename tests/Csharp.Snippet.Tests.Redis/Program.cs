using Csharp.Snippet.Redis;

namespace Csharp.Snippet.Tests.Redis;

/// <summary>
/// Redis Helper Test Program
/// </summary>
class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Redis Helper Test Program ===");
        Console.WriteLine("Start: Testing Redis Helper functionality.");
        Console.WriteLine();

        using var redisHelper = new RedisHelper("localhost:6379", 0);

        try
        {
            // Connection Test
            TestConnection(redisHelper);
            Console.WriteLine();

            // String Operations Test
            TestStringOperations(redisHelper);
            Console.WriteLine();

            // Hash Operations Test
            TestHashOperations(redisHelper);
            Console.WriteLine();

            // List Operations Test
            TestListOperations(redisHelper);
            Console.WriteLine();

            // Set Operations Test
            TestSetOperations(redisHelper);
            Console.WriteLine();

            // Key Management Test
            TestKeyManagement(redisHelper);
            Console.WriteLine();

            // Async Operations Test
            await TestAsyncOperations(redisHelper);
            Console.WriteLine();

            Console.WriteLine("All Redis tests completed successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred during testing: {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    /// <summary>
    /// Connection Test
    /// </summary>
    static void TestConnection(RedisHelper redisHelper)
    {
        Console.WriteLine("--- Redis Connection Test ---");

        try
        {
            var success = redisHelper.TestConnection();
            if (success)
            {
                Console.WriteLine("Redis connection successful");
            }
            else
            {
                Console.WriteLine("Redis connection failed");
            }

            // Get server information
            var info = redisHelper.GetInfo();
            Console.WriteLine("Redis Info:");
            foreach (var item in info.Take(5)) // Show first 5 items
            {
                Console.WriteLine($"  {item.Key}: {item.Value}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Connection test error: {ex.Message}");
        }
    }

    /// <summary>
    /// String Operations Test
    /// </summary>
    static void TestStringOperations(RedisHelper redisHelper)
    {
        Console.WriteLine("--- String Operations Test ---");

        try
        {
            var key = "test:string:key";
            var value = "Hello Redis!";

            // Set string
            Console.WriteLine($"1. Setting string: {key} = {value}");
            var setResult = redisHelper.SetString(key, value);
            Console.WriteLine($"   Result: {(setResult ? "Success" : "Failed")}");

            // Get string
            Console.WriteLine($"2. Getting string: {key}");
            var getValue = redisHelper.GetString(key);
            Console.WriteLine($"   Value: {getValue}");

            // Set expiration
            Console.WriteLine("3. Setting expiration (60 seconds)");
            var expireResult = redisHelper.Expire(key, TimeSpan.FromSeconds(60));
            Console.WriteLine($"   Result: {(expireResult ? "Success" : "Failed")}");

            // Get TTL
            var ttl = redisHelper.GetTTL(key);
            Console.WriteLine($"   TTL: {ttl} seconds");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   String operations test error: {ex.Message}");
        }
    }

    /// <summary>
    /// Hash Operations Test
    /// </summary>
    static void TestHashOperations(RedisHelper redisHelper)
    {
        Console.WriteLine("--- Hash Operations Test ---");

        try
        {
            var hashKey = "test:hash:user";
            var field1 = "name";
            var value1 = "John Doe";
            var field2 = "email";
            var value2 = "john@example.com";
            var field3 = "age";
            var value3 = "30";

            // Set hash fields
            Console.WriteLine($"1. Setting hash fields: {hashKey}");
            redisHelper.SetHash(hashKey, field1, value1);
            redisHelper.SetHash(hashKey, field2, value2);
            redisHelper.SetHash(hashKey, field3, value3);
            Console.WriteLine($"   {field1}: {value1}");
            Console.WriteLine($"   {field2}: {value2}");
            Console.WriteLine($"   {field3}: {value3}");

            // Get hash fields
            Console.WriteLine($"2. Getting hash fields: {hashKey}");
            var name = redisHelper.GetHash(hashKey, field1);
            var email = redisHelper.GetHash(hashKey, field2);
            var age = redisHelper.GetHash(hashKey, field3);
            Console.WriteLine($"   {field1}: {name}");
            Console.WriteLine($"   {field2}: {email}");
            Console.WriteLine($"   {field3}: {age}");

            // Get all hash fields
            Console.WriteLine("3. Getting all hash fields");
            var allHash = redisHelper.GetAllHash(hashKey);
            foreach (var item in allHash)
            {
                Console.WriteLine($"   {item.Key}: {item.Value}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Hash operations test error: {ex.Message}");
        }
    }

    /// <summary>
    /// List Operations Test
    /// </summary>
    static void TestListOperations(RedisHelper redisHelper)
    {
        Console.WriteLine("--- List Operations Test ---");

        try
        {
            var listKey = "test:list:items";

            // Push items to list
            Console.WriteLine($"1. Pushing items to list: {listKey}");
            var items = new[] { "item1", "item2", "item3", "item4", "item5" };
            foreach (var item in items)
            {
                var result = redisHelper.ListPush(listKey, item);
                Console.WriteLine($"   Added: {item} (Length: {result})");
            }

            // Get list range
            Console.WriteLine("2. Getting list range");
            var listItems = redisHelper.ListRange(listKey, 0, -1);
            Console.WriteLine($"   Total {listItems.Count} items:");
            foreach (var item in listItems)
            {
                Console.WriteLine($"     - {item}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   List operations test error: {ex.Message}");
        }
    }

    /// <summary>
    /// Set Operations Test
    /// </summary>
    static void TestSetOperations(RedisHelper redisHelper)
    {
        Console.WriteLine("--- Set Operations Test ---");

        try
        {
            var setKey = "test:set:tags";

            // Add to set
            Console.WriteLine($"1. Adding to set: {setKey}");
            var tags = new[] { "csharp", "redis", "database", "nosql", "cache" };
            foreach (var tag in tags)
            {
                var result = redisHelper.SetAdd(setKey, tag);
                Console.WriteLine($"   Added: {tag} (Result: {result})");
            }

            // Get set members
            Console.WriteLine("2. Getting set members");
            var setMembers = redisHelper.SetMembers(setKey);
            Console.WriteLine($"   Total {setMembers.Count} members:");
            foreach (var member in setMembers)
            {
                Console.WriteLine($"     - {member}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Set operations test error: {ex.Message}");
        }
    }

    /// <summary>
    /// Key Management Test
    /// </summary>
    static void TestKeyManagement(RedisHelper redisHelper)
    {
        Console.WriteLine("--- Key Management Test ---");

        try
        {
            var testKey = "test:key:management";
            var testValue = "test value";

            // Set key
            Console.WriteLine($"1. Setting key: {testKey}");
            redisHelper.SetString(testKey, testValue);

            // Check key exists
            Console.WriteLine("2. Checking key exists");
            var exists = redisHelper.Exists(testKey);
            Console.WriteLine($"   Key exists: {exists}");

            // Get matching keys
            Console.WriteLine("3. Getting matching keys (test:*)");
            var keys = redisHelper.GetKeys("test:*");
            Console.WriteLine($"   Total keys found: {keys.Count}");
            foreach (var key in keys.Take(5)) // Show first 5 keys
            {
                Console.WriteLine($"     - {key}");
            }

            // Delete key
            Console.WriteLine("4. Deleting key");
            var deleteResult = redisHelper.Delete(testKey);
            Console.WriteLine($"   Delete result: {deleteResult}");

            // Check key exists after delete
            var existsAfterDelete = redisHelper.Exists(testKey);
            Console.WriteLine($"   Key exists after delete: {existsAfterDelete}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Key management test error: {ex.Message}");
        }
    }

    /// <summary>
    /// Async Operations Test
    /// </summary>
    static async Task TestAsyncOperations(RedisHelper redisHelper)
    {
        Console.WriteLine("--- Async Operations Test ---");

        try
        {
            var asyncKey = "test:async:key";
            var asyncValue = "Async Redis Operation";

            // Async string set
            Console.WriteLine($"1. Async setting string: {asyncKey}");
            var setResult = await redisHelper.SetStringAsync(asyncKey, asyncValue);
            Console.WriteLine($"   Result: {(setResult ? "Success" : "Failed")}");

            // Async string get
            Console.WriteLine("2. Async getting string");
            var getValue = await redisHelper.GetStringAsync(asyncKey);
            Console.WriteLine($"   Value: {getValue}");

            // Set expiration async
            Console.WriteLine("3. Setting expiration async (30 seconds)");
            var expireResult = redisHelper.Expire(asyncKey, TimeSpan.FromSeconds(30));
            Console.WriteLine($"   Result: {(expireResult ? "Success" : "Failed")}");

            // Get TTL
            var ttl = redisHelper.GetTTL(asyncKey);
            Console.WriteLine($"   TTL: {ttl} seconds");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Async operations test error: {ex.Message}");
        }
    }
}
