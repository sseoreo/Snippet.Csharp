# C# Snippet Tests

각 프로젝트의 기능을 테스트할 수 있는 콘솔 애플리케이션들입니다.

## 테스트 프로젝트 목록

### 1. Csharp.Snippet.Tests.CSV
**CSV 파일 처리 테스트**
- 동기식/비동기식 CSV 파일 읽기/쓰기
- DataTable 변환 기능
- 샘플 데이터 생성 및 검증

**실행 방법:**
```bash
cd tests/Csharp.Snippet.Tests.CSV
dotnet run
# 또는
msbuild Csharp.Snippet.Tests.CSV.csproj
```

### 2. Csharp.Snippet.Tests.Visualization
**데이터 시각화 테스트**
- Line Chart (사인파 데이터)
- Scatter Chart (랜덤 데이터)
- Bar Chart (월별 판매 데이터)
- Box Plot (정규 분포 데이터)
- 차트 이미지 저장 및 표시

**실행 방법:**
```bash
cd tests/Csharp.Snippet.Tests.Visualization
dotnet run
# 또는
msbuild Csharp.Snippet.Tests.Visualization.csproj
```

**주의사항:** 차트는 별도 창에서 표시되며, PNG 파일로도 저장됩니다.

### 3. Csharp.Snippet.Tests.Redis
**Redis 데이터 관리 테스트**
- 연결 테스트
- 문자열 작업 (SET/GET)
- 해시 작업 (HSET/HGET/HGETALL)
- 리스트 작업 (LPUSH/LRANGE)
- 세트 작업 (SADD/SMEMBERS)
- 키 관리 (EXISTS/DEL/EXPIRE/TTL)
- 비동기 작업

**실행 방법:**
```bash
cd tests/Csharp.Snippet.Tests.Redis
dotnet run
# 또는
msbuild Csharp.Snippet.Tests.Redis.csproj
```

**주의사항:** Redis 서버가 실행 중이어야 합니다. (localhost:6379)

### 4. Csharp.Snippet.Tests.SQLite
**SQLite 데이터베이스 테스트**
- 연결 테스트
- 사용자 관리 (CRUD)
- 제품 관리 (CRUD)
- 주문 관리 (CRUD)
- 비동기 작업
- 트랜잭션 처리
- 데이터베이스 백업

**실행 방법:**
```bash
cd tests/Csharp.Snippet.Tests.SQLite
dotnet run
# 또는
msbuild Csharp.Snippet.Tests.SQLite.csproj
```

**생성 파일:** `test_database.db`, `test_database_backup.db`

### 5. Csharp.Snippet.Tests.SharedMemory
**Shared Memory IPC 테스트**
- 연결 테스트
- 문자열 작업
- 바이트 배열 작업
- 정수 작업
- 구조체 작업
- 메시지 전송/수신
- 공유 메모리 초기화

**실행 방법:**
```bash
cd tests/Csharp.Snippet.Tests.SharedMemory
dotnet run
# 또는
msbuild Csharp.Snippet.Tests.SharedMemory.csproj
```

## 전체 테스트 실행

모든 테스트를 순차적으로 실행하려면:

```bash
# 솔루션 빌드
msbuild Csharp.Snippet.sln

# 각 테스트 실행
cd tests/Csharp.Snippet.Tests.CSV && dotnet run
cd ../Csharp.Snippet.Tests.Visualization && dotnet run
cd ../Csharp.Snippet.Tests.Redis && dotnet run
cd ../Csharp.Snippet.Tests.SQLite && dotnet run
cd ../Csharp.Snippet.Tests.SharedMemory && dotnet run
```

## 테스트 결과

각 테스트는 다음과 같은 정보를 제공합니다:

1. **진행 상황**: 각 단계별 진행 상황 표시
2. **성공/실패**: ✓ (성공) 또는 ✗ (실패) 표시
3. **데이터 검증**: 입력과 출력 데이터 비교
4. **에러 처리**: 예외 발생 시 상세한 오류 메시지
5. **리소스 정리**: 테스트 후 생성된 파일들 정리

## 주의사항

1. **Redis 테스트**: Redis 서버가 실행 중이어야 합니다.
2. **Visualization 테스트**: 차트 창이 표시되므로 GUI 환경에서 실행하세요.
3. **SQLite 테스트**: 데이터베이스 파일이 생성됩니다.
4. **Shared Memory 테스트**: Windows에서만 완전히 작동합니다.

## 문제 해결

### 빌드 오류
- .NET Framework 4.8이 설치되어 있는지 확인
- Visual Studio 2019 이상 사용 권장

### 실행 오류
- 각 테스트의 요구사항 확인 (Redis 서버 등)
- 관리자 권한으로 실행 (Shared Memory 테스트 시)

### 성능 문제
- 대용량 데이터 테스트 시 메모리 사용량 모니터링
- 차트 생성 시 CPU 사용량 증가 가능
