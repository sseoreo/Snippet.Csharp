using System;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Csharp.Snippet.SharedMemory
{
    /// <summary>
    /// Shared Memory를 통한 IPC를 위한 헬퍼 클래스
    /// 프로세스 간 통신을 지원합니다.
    /// </summary>
    public class SharedMemoryHelper : IDisposable
    {
        private MemoryMappedFile _memoryMappedFile;
        private MemoryMappedViewAccessor _accessor;
        private readonly string _name;
        private readonly long _size;
        private readonly Mutex _mutex;
        private bool _disposed = false;

        /// <summary>
        /// SharedMemoryHelper 생성자
        /// </summary>
        /// <param name="name">공유 메모리 이름</param>
        /// <param name="size">메모리 크기 (바이트)</param>
        public SharedMemoryHelper(string name, long size = 1024)
        {
            _name = name;
            _size = size;
            _mutex = new Mutex(false, $"{name}_mutex");
            
            InitializeSharedMemory();
        }

        /// <summary>
        /// 공유 메모리를 초기화합니다.
        /// </summary>
        private void InitializeSharedMemory()
        {
            try
            {
                // 기존 공유 메모리가 있는지 확인
                try
                {
                    _memoryMappedFile = MemoryMappedFile.OpenExisting(_name);
                }
                catch (FileNotFoundException)
                {
                    // 새로 생성
                    _memoryMappedFile = MemoryMappedFile.CreateNew(_name, _size);
                }
                
                _accessor = _memoryMappedFile.CreateViewAccessor();
            }
            catch (Exception ex)
            {
                throw new Exception($"공유 메모리 초기화 오류: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 문자열을 공유 메모리에 씁니다.
        /// </summary>
        /// <param name="data">쓸 문자열</param>
        /// <param name="offset">오프셋 (기본값: 0)</param>
        /// <returns>성공 여부</returns>
        public bool WriteString(string data, long offset = 0)
        {
            try
            {
                _mutex.WaitOne();
                
                var bytes = Encoding.UTF8.GetBytes(data);
                var lengthBytes = BitConverter.GetBytes(bytes.Length);
                
                // 길이 정보 쓰기 (4바이트)
                _accessor.WriteArray(offset, lengthBytes, 0, lengthBytes.Length);
                
                // 데이터 쓰기
                _accessor.WriteArray(offset + 4, bytes, 0, bytes.Length);
                
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"문자열 쓰기 오류: {ex.Message}");
                return false;
            }
            finally
            {
                _mutex.ReleaseMutex();
            }
        }

        /// <summary>
        /// 공유 메모리에서 문자열을 읽습니다.
        /// </summary>
        /// <param name="offset">오프셋 (기본값: 0)</param>
        /// <returns>읽은 문자열</returns>
        public string ReadString(long offset = 0)
        {
            try
            {
                _mutex.WaitOne();
                
                // 길이 정보 읽기 (4바이트)
                var lengthBytes = new byte[4];
                _accessor.ReadArray(offset, lengthBytes, 0, lengthBytes.Length);
                var length = BitConverter.ToInt32(lengthBytes, 0);
                
                if (length <= 0 || length > _size - 4)
                {
                    return string.Empty;
                }
                
                // 데이터 읽기
                var dataBytes = new byte[length];
                _accessor.ReadArray(offset + 4, dataBytes, 0, length);
                
                return Encoding.UTF8.GetString(dataBytes);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"문자열 읽기 오류: {ex.Message}");
                return string.Empty;
            }
            finally
            {
                _mutex.ReleaseMutex();
            }
        }

        /// <summary>
        /// 바이트 배열을 공유 메모리에 씁니다.
        /// </summary>
        /// <param name="data">쓸 바이트 배열</param>
        /// <param name="offset">오프셋 (기본값: 0)</param>
        /// <returns>성공 여부</returns>
        public bool WriteBytes(byte[] data, long offset = 0)
        {
            try
            {
                _mutex.WaitOne();
                
                if (data.Length > _size - offset)
                {
                    throw new ArgumentException("데이터 크기가 공유 메모리 크기를 초과합니다.");
                }
                
                _accessor.WriteArray(offset, data, 0, data.Length);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"바이트 배열 쓰기 오류: {ex.Message}");
                return false;
            }
            finally
            {
                _mutex.ReleaseMutex();
            }
        }

        /// <summary>
        /// 공유 메모리에서 바이트 배열을 읽습니다.
        /// </summary>
        /// <param name="length">읽을 바이트 수</param>
        /// <param name="offset">오프셋 (기본값: 0)</param>
        /// <returns>읽은 바이트 배열</returns>
        public byte[] ReadBytes(int length, long offset = 0)
        {
            try
            {
                _mutex.WaitOne();
                
                if (length <= 0 || offset + length > _size)
                {
                    return new byte[0];
                }
                
                var data = new byte[length];
                _accessor.ReadArray(offset, data, 0, length);
                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"바이트 배열 읽기 오류: {ex.Message}");
                return new byte[0];
            }
            finally
            {
                _mutex.ReleaseMutex();
            }
        }

        /// <summary>
        /// 정수를 공유 메모리에 씁니다.
        /// </summary>
        /// <param name="value">쓸 정수</param>
        /// <param name="offset">오프셋 (기본값: 0)</param>
        /// <returns>성공 여부</returns>
        public bool WriteInt32(int value, long offset = 0)
        {
            try
            {
                _mutex.WaitOne();
                _accessor.Write(offset, value);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"정수 쓰기 오류: {ex.Message}");
                return false;
            }
            finally
            {
                _mutex.ReleaseMutex();
            }
        }

        /// <summary>
        /// 공유 메모리에서 정수를 읽습니다.
        /// </summary>
        /// <param name="offset">오프셋 (기본값: 0)</param>
        /// <returns>읽은 정수</returns>
        public int ReadInt32(long offset = 0)
        {
            try
            {
                _mutex.WaitOne();
                return _accessor.ReadInt32(offset);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"정수 읽기 오류: {ex.Message}");
                return 0;
            }
            finally
            {
                _mutex.ReleaseMutex();
            }
        }

        /// <summary>
        /// 구조체를 공유 메모리에 씁니다.
        /// </summary>
        /// <typeparam name="T">구조체 타입</typeparam>
        /// <param name="structure">쓸 구조체</param>
        /// <param name="offset">오프셋 (기본값: 0)</param>
        /// <returns>성공 여부</returns>
        public bool WriteStructure<T>(T structure, long offset = 0) where T : struct
        {
            try
            {
                _mutex.WaitOne();
                
                var size = Marshal.SizeOf<T>();
                if (offset + size > _size)
                {
                    throw new ArgumentException("구조체 크기가 공유 메모리 크기를 초과합니다.");
                }
                
                _accessor.Write(offset, ref structure);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"구조체 쓰기 오류: {ex.Message}");
                return false;
            }
            finally
            {
                _mutex.ReleaseMutex();
            }
        }

        /// <summary>
        /// 공유 메모리에서 구조체를 읽습니다.
        /// </summary>
        /// <typeparam name="T">구조체 타입</typeparam>
        /// <param name="offset">오프셋 (기본값: 0)</param>
        /// <returns>읽은 구조체</returns>
        public T ReadStructure<T>(long offset = 0) where T : struct
        {
            try
            {
                _mutex.WaitOne();
                _accessor.Read(offset, out T structure);
                return structure;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"구조체 읽기 오류: {ex.Message}");
                return default(T);
            }
            finally
            {
                _mutex.ReleaseMutex();
            }
        }

        /// <summary>
        /// 공유 메모리를 초기화합니다 (모든 데이터를 0으로 설정).
        /// </summary>
        /// <returns>성공 여부</returns>
        public bool Clear()
        {
            try
            {
                _mutex.WaitOne();
                
                for (long i = 0; i < _size; i++)
                {
                    _accessor.Write(i, (byte)0);
                }
                
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"공유 메모리 초기화 오류: {ex.Message}");
                return false;
            }
            finally
            {
                _mutex.ReleaseMutex();
            }
        }

        /// <summary>
        /// 공유 메모리 정보를 가져옵니다.
        /// </summary>
        /// <returns>공유 메모리 정보</returns>
        public SharedMemoryInfo GetInfo()
        {
            return new SharedMemoryInfo
            {
                Name = _name,
                Size = _size,
                IsCreated = _memoryMappedFile != null
            };
        }

        /// <summary>
        /// 공유 메모리 연결을 테스트합니다.
        /// </summary>
        /// <returns>연결 성공 여부</returns>
        public bool TestConnection()
        {
            try
            {
                _mutex.WaitOne();
                return _accessor != null && _memoryMappedFile != null;
            }
            catch
            {
                return false;
            }
            finally
            {
                _mutex.ReleaseMutex();
            }
        }

        /// <summary>
        /// 리소스를 해제합니다.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 리소스를 해제합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스 해제 여부</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _accessor?.Dispose();
                    _memoryMappedFile?.Dispose();
                    _mutex?.Dispose();
                }
                _disposed = true;
            }
        }
    }

    /// <summary>
    /// 공유 메모리 정보를 담는 구조체
    /// </summary>
    public struct SharedMemoryInfo
    {
        public string Name { get; set; }
        public long Size { get; set; }
        public bool IsCreated { get; set; }
    }

    /// <summary>
    /// 공유 메모리를 통한 메시지 전송을 위한 헬퍼 클래스
    /// </summary>
    public class MessageHelper
    {
        private readonly SharedMemoryHelper _sharedMemory;
        private readonly string _messageName;

        /// <summary>
        /// MessageHelper 생성자
        /// </summary>
        /// <param name="messageName">메시지 이름</param>
        /// <param name="bufferSize">버퍼 크기</param>
        public MessageHelper(string messageName, long bufferSize = 4096)
        {
            _messageName = messageName;
            _sharedMemory = new SharedMemoryHelper($"{messageName}_msg", bufferSize);
        }

        /// <summary>
        /// 메시지를 전송합니다.
        /// </summary>
        /// <param name="message">전송할 메시지</param>
        /// <returns>성공 여부</returns>
        public bool SendMessage(string message)
        {
            return _sharedMemory.WriteString(message);
        }

        /// <summary>
        /// 메시지를 수신합니다.
        /// </summary>
        /// <returns>수신한 메시지</returns>
        public string ReceiveMessage()
        {
            return _sharedMemory.ReadString();
        }

        /// <summary>
        /// 메시지 헬퍼를 해제합니다.
        /// </summary>
        public void Dispose()
        {
            _sharedMemory?.Dispose();
        }
    }
}
