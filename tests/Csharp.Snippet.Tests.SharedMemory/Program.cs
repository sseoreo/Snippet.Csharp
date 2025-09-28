using System;
using System.Runtime.InteropServices;
using Csharp.Snippet.SharedMemory;

namespace Csharp.Snippet.Tests.SharedMemory
{
    /// <summary>
    /// Shared Memory Helper 테스트 콘솔 애플리케이션
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Shared Memory Helper 테스트 프로그램 ===");
            Console.WriteLine();

            using (var sharedMemoryHelper = new SharedMemoryHelper("TestSharedMemory", 4096))
            using (var messageHelper = new MessageHelper("TestMessage", 1024))
            {
                try
                {
                    // 연결 테스트
                    TestConnection(sharedMemoryHelper);
                    Console.WriteLine();

                    // 문자열 작업 테스트
                    TestStringOperations(sharedMemoryHelper);
                    Console.WriteLine();

                    // 바이트 배열 작업 테스트
                    TestByteArrayOperations(sharedMemoryHelper);
                    Console.WriteLine();

                    // 정수 작업 테스트
                    TestIntegerOperations(sharedMemoryHelper);
                    Console.WriteLine();

                    // 구조체 작업 테스트
                    TestStructureOperations(sharedMemoryHelper);
                    Console.WriteLine();

                    // 메시지 전송/수신 테스트
                    TestMessageOperations(messageHelper);
                    Console.WriteLine();

                    // 공유 메모리 초기화 테스트
                    TestClearOperations(sharedMemoryHelper);
                    Console.WriteLine();

                    // 정보 조회 테스트
                    TestInfoOperations(sharedMemoryHelper);
                    Console.WriteLine();

                    Console.WriteLine("모든 Shared Memory 테스트가 완료되었습니다!");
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
        static void TestConnection(SharedMemoryHelper sharedMemoryHelper)
        {
            Console.WriteLine("--- Shared Memory 연결 테스트 ---");

            try
            {
                var success = sharedMemoryHelper.TestConnection();
                if (success)
                {
                    Console.WriteLine("✓ Shared Memory 연결 성공");
                }
                else
                {
                    Console.WriteLine("✗ Shared Memory 연결 실패");
                }

                var info = sharedMemoryHelper.GetInfo();
                Console.WriteLine($"공유 메모리 정보:");
                Console.WriteLine($"  이름: {info.Name}");
                Console.WriteLine($"  크기: {info.Size} bytes");
                Console.WriteLine($"  생성됨: {info.IsCreated}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 연결 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 문자열 작업 테스트
        /// </summary>
        static void TestStringOperations(SharedMemoryHelper sharedMemoryHelper)
        {
            Console.WriteLine("--- 문자열 작업 테스트 ---");

            try
            {
                var testString = "Hello, Shared Memory! This is a test string.";
                var offset = 0L;

                // 문자열 쓰기
                Console.WriteLine($"1. 문자열 쓰기: '{testString}'");
                var writeResult = sharedMemoryHelper.WriteString(testString, offset);
                Console.WriteLine($"   결과: {(writeResult ? "성공" : "실패")}");

                // 문자열 읽기
                Console.WriteLine("2. 문자열 읽기");
                var readString = sharedMemoryHelper.ReadString(offset);
                Console.WriteLine($"   읽은 문자열: '{readString}'");

                // 문자열 비교
                if (testString == readString)
                {
                    Console.WriteLine("   ✓ 문자열이 정확히 일치합니다.");
                }
                else
                {
                    Console.WriteLine("   ✗ 문자열이 일치하지 않습니다.");
                }

                // 긴 문자열 테스트
                Console.WriteLine("3. 긴 문자열 테스트");
                var longString = new string('A', 1000);
                var longWriteResult = sharedMemoryHelper.WriteString(longString, 100);
                var longReadString = sharedMemoryHelper.ReadString(100);
                Console.WriteLine($"   긴 문자열 쓰기: {(longWriteResult ? "성공" : "실패")}");
                Console.WriteLine($"   긴 문자열 읽기: {(longString == longReadString ? "성공" : "실패")}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 문자열 작업 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 바이트 배열 작업 테스트
        /// </summary>
        static void TestByteArrayOperations(SharedMemoryHelper sharedMemoryHelper)
        {
            Console.WriteLine("--- 바이트 배열 작업 테스트 ---");

            try
            {
                // 테스트 바이트 배열 생성
                var testBytes = new byte[] { 0x48, 0x65, 0x6C, 0x6C, 0x6F, 0x20, 0x57, 0x6F, 0x72, 0x6C, 0x64 }; // "Hello World"
                var offset = 200L;

                // 바이트 배열 쓰기
                Console.WriteLine($"1. 바이트 배열 쓰기: {testBytes.Length} bytes");
                var writeResult = sharedMemoryHelper.WriteBytes(testBytes, offset);
                Console.WriteLine($"   결과: {(writeResult ? "성공" : "실패")}");

                // 바이트 배열 읽기
                Console.WriteLine("2. 바이트 배열 읽기");
                var readBytes = sharedMemoryHelper.ReadBytes(testBytes.Length, offset);
                Console.WriteLine($"   읽은 바이트 수: {readBytes.Length}");

                // 바이트 배열 비교
                bool isEqual = testBytes.Length == readBytes.Length;
                if (isEqual)
                {
                    for (int i = 0; i < testBytes.Length; i++)
                    {
                        if (testBytes[i] != readBytes[i])
                        {
                            isEqual = false;
                            break;
                        }
                    }
                }

                if (isEqual)
                {
                    Console.WriteLine("   ✓ 바이트 배열이 정확히 일치합니다.");
                    Console.WriteLine($"   내용: {System.Text.Encoding.ASCII.GetString(readBytes)}");
                }
                else
                {
                    Console.WriteLine("   ✗ 바이트 배열이 일치하지 않습니다.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 바이트 배열 작업 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 정수 작업 테스트
        /// </summary>
        static void TestIntegerOperations(SharedMemoryHelper sharedMemoryHelper)
        {
            Console.WriteLine("--- 정수 작업 테스트 ---");

            try
            {
                var testInt = 12345;
                var offset = 300L;

                // 정수 쓰기
                Console.WriteLine($"1. 정수 쓰기: {testInt}");
                var writeResult = sharedMemoryHelper.WriteInt32(testInt, offset);
                Console.WriteLine($"   결과: {(writeResult ? "성공" : "실패")}");

                // 정수 읽기
                Console.WriteLine("2. 정수 읽기");
                var readInt = sharedMemoryHelper.ReadInt32(offset);
                Console.WriteLine($"   읽은 정수: {readInt}");

                // 정수 비교
                if (testInt == readInt)
                {
                    Console.WriteLine("   ✓ 정수가 정확히 일치합니다.");
                }
                else
                {
                    Console.WriteLine("   ✗ 정수가 일치하지 않습니다.");
                }

                // 여러 정수 테스트
                Console.WriteLine("3. 여러 정수 테스트");
                var testInts = new int[] { 100, -200, 300, -400, 500 };
                for (int i = 0; i < testInts.Length; i++)
                {
                    var intOffset = offset + (i * 4);
                    sharedMemoryHelper.WriteInt32(testInts[i], intOffset);
                    var readValue = sharedMemoryHelper.ReadInt32(intOffset);
                    Console.WriteLine($"   정수 {i + 1}: 쓰기={testInts[i]}, 읽기={readValue}, 일치={testInts[i] == readValue}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 정수 작업 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 구조체 작업 테스트
        /// </summary>
        static void TestStructureOperations(SharedMemoryHelper sharedMemoryHelper)
        {
            Console.WriteLine("--- 구조체 작업 테스트 ---");

            try
            {
                // 테스트 구조체 생성
                var testStruct = new TestStruct
                {
                    Id = 123,
                    Value = 45.67f,
                    Name = "Test"
                };
                var offset = 400L;

                // 구조체 쓰기
                Console.WriteLine($"1. 구조체 쓰기: ID={testStruct.Id}, Value={testStruct.Value}, Name='{testStruct.Name}'");
                var writeResult = sharedMemoryHelper.WriteStructure(testStruct, offset);
                Console.WriteLine($"   결과: {(writeResult ? "성공" : "실패")}");

                // 구조체 읽기
                Console.WriteLine("2. 구조체 읽기");
                var readStruct = sharedMemoryHelper.ReadStructure<TestStruct>(offset);
                Console.WriteLine($"   읽은 구조체: ID={readStruct.Id}, Value={readStruct.Value}, Name='{readStruct.Name}'");

                // 구조체 비교
                if (testStruct.Id == readStruct.Id && 
                    Math.Abs(testStruct.Value - readStruct.Value) < 0.001f && 
                    testStruct.Name == readStruct.Name)
                {
                    Console.WriteLine("   ✓ 구조체가 정확히 일치합니다.");
                }
                else
                {
                    Console.WriteLine("   ✗ 구조체가 일치하지 않습니다.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 구조체 작업 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 메시지 전송/수신 테스트
        /// </summary>
        static void TestMessageOperations(MessageHelper messageHelper)
        {
            Console.WriteLine("--- 메시지 전송/수신 테스트 ---");

            try
            {
                var testMessage = "Hello from Shared Memory Message!";

                // 메시지 전송
                Console.WriteLine($"1. 메시지 전송: '{testMessage}'");
                var sendResult = messageHelper.SendMessage(testMessage);
                Console.WriteLine($"   결과: {(sendResult ? "성공" : "실패")}");

                // 메시지 수신
                Console.WriteLine("2. 메시지 수신");
                var receivedMessage = messageHelper.ReceiveMessage();
                Console.WriteLine($"   수신된 메시지: '{receivedMessage}'");

                // 메시지 비교
                if (testMessage == receivedMessage)
                {
                    Console.WriteLine("   ✓ 메시지가 정확히 일치합니다.");
                }
                else
                {
                    Console.WriteLine("   ✗ 메시지가 일치하지 않습니다.");
                }

                // 여러 메시지 테스트
                Console.WriteLine("3. 여러 메시지 테스트");
                var messages = new string[] 
                { 
                    "Message 1", 
                    "This is a longer message with more content", 
                    "한글 메시지 테스트",
                    "Special characters: !@#$%^&*()"
                };

                foreach (var msg in messages)
                {
                    messageHelper.SendMessage(msg);
                    var received = messageHelper.ReceiveMessage();
                    Console.WriteLine($"   전송: '{msg}' -> 수신: '{received}' -> 일치: {msg == received}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 메시지 작업 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 공유 메모리 초기화 테스트
        /// </summary>
        static void TestClearOperations(SharedMemoryHelper sharedMemoryHelper)
        {
            Console.WriteLine("--- 공유 메모리 초기화 테스트 ---");

            try
            {
                // 데이터 쓰기
                Console.WriteLine("1. 테스트 데이터 쓰기");
                sharedMemoryHelper.WriteString("Test Data", 0);
                sharedMemoryHelper.WriteInt32(999, 100);
                Console.WriteLine("   테스트 데이터가 쓰여졌습니다.");

                // 데이터 확인
                Console.WriteLine("2. 데이터 확인");
                var stringData = sharedMemoryHelper.ReadString(0);
                var intData = sharedMemoryHelper.ReadInt32(100);
                Console.WriteLine($"   문자열: '{stringData}', 정수: {intData}");

                // 공유 메모리 초기화
                Console.WriteLine("3. 공유 메모리 초기화");
                var clearResult = sharedMemoryHelper.Clear();
                Console.WriteLine($"   결과: {(clearResult ? "성공" : "실패")}");

                // 초기화 후 데이터 확인
                Console.WriteLine("4. 초기화 후 데이터 확인");
                var clearedStringData = sharedMemoryHelper.ReadString(0);
                var clearedIntData = sharedMemoryHelper.ReadInt32(100);
                Console.WriteLine($"   문자열: '{clearedStringData}', 정수: {clearedIntData}");

                if (string.IsNullOrEmpty(clearedStringData) && clearedIntData == 0)
                {
                    Console.WriteLine("   ✓ 공유 메모리가 성공적으로 초기화되었습니다.");
                }
                else
                {
                    Console.WriteLine("   ✗ 공유 메모리 초기화가 완전하지 않습니다.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 공유 메모리 초기화 테스트 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 정보 조회 테스트
        /// </summary>
        static void TestInfoOperations(SharedMemoryHelper sharedMemoryHelper)
        {
            Console.WriteLine("--- 정보 조회 테스트 ---");

            try
            {
                var info = sharedMemoryHelper.GetInfo();
                Console.WriteLine("공유 메모리 상세 정보:");
                Console.WriteLine($"  이름: {info.Name}");
                Console.WriteLine($"  크기: {info.Size} bytes ({info.Size / 1024.0:F2} KB)");
                Console.WriteLine($"  생성됨: {info.IsCreated}");
                Console.WriteLine($"  연결 상태: {sharedMemoryHelper.TestConnection()}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ 정보 조회 테스트 실패: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// 테스트용 구조체
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TestStruct
    {
        public int Id;
        public float Value;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
        public string Name;
    }
}
