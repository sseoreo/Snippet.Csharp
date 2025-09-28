# C# Snippet Collection

.NET Framework 4.8과 WPF를 사용한 C# 스니펫 컬렉션입니다.

## 프로젝트 구조

```
Csharp.Snippet/
├── Csharp.Snippet.sln                    # 솔루션 파일
├── src/
│   ├── Csharp.Snippet.Main/              # 메인 WPF 애플리케이션
│   │   ├── MainWindow.xaml               # 메인 윈도우 UI
│   │   ├── MainWindow.xaml.cs            # 메인 윈도우 코드비하인드
│   │   ├── App.xaml                      # 애플리케이션 정의
│   │   ├── App.xaml.cs                   # 애플리케이션 코드비하인드
│   │   ├── App.config                    # 애플리케이션 설정
│   │   └── Properties/
│   │       └── AssemblyInfo.cs           # 어셈블리 정보
│   ├── Csharp.Snippet.CSV/               # CSV 파일 처리
│   │   ├── CSVHelper.cs                  # CSV 읽기/쓰기 헬퍼
│   │   └── Properties/
│   │       └── AssemblyInfo.cs
│   ├── Csharp.Snippet.Visualization/     # 데이터 시각화
│   │   ├── ChartHelper.cs                # 차트 생성 헬퍼
│   │   └── Properties/
│   │       └── AssemblyInfo.cs
│   ├── Csharp.Snippet.Redis/             # Redis 데이터 관리
│   │   ├── RedisHelper.cs                # Redis 작업 헬퍼
│   │   └── Properties/
│   │       └── AssemblyInfo.cs
│   ├── Csharp.Snippet.SQLite/            # SQLite 데이터베이스
│   │   ├── SQLiteHelper.cs               # SQLite 작업 헬퍼
│   │   └── Properties/
│   │       └── AssemblyInfo.cs
│   └── Csharp.Snippet.SharedMemory/      # Shared Memory IPC
│       ├── SharedMemoryHelper.cs         # 공유 메모리 헬퍼
│       └── Properties/
│           └── AssemblyInfo.cs
├── docs/                                  # 문서
└── tests/                                 # 테스트
```

## 주요 기능

### 1. CSV 파일 처리 (Csharp.Snippet.CSV)
- **동기식/비동기식** CSV 파일 읽기/쓰기
- 따옴표 처리 및 구분자 지원
- DataTable 변환 기능
- 헤더 처리 지원

**주요 메서드:**
- `ReadCSV()` / `ReadCSVAsync()` - CSV 파일 읽기
- `WriteCSV()` / `WriteCSVAsync()` - CSV 파일 쓰기
- `ToDataTable()` - DataTable 변환

### 2. 데이터 시각화 (Csharp.Snippet.Visualization)
- **Line Chart** - 라인 차트
- **Scatter Chart** - 스캐터 차트
- **Bar Chart** - 바 차트
- **Box Plot** - 박스 플롯
- 차트 이미지 생성 및 표시

**주요 메서드:**
- `CreateLineChart()` - 라인 차트 생성
- `CreateScatterChart()` - 스캐터 차트 생성
- `CreateBarChart()` - 바 차트 생성
- `CreateBoxPlot()` - 박스 플롯 생성
- `ShowChart()` - 차트 표시

### 3. Redis 데이터 관리 (Csharp.Snippet.Redis)
- 문자열, 해시, 리스트, 세트 작업
- 키 관리 및 만료 시간 설정
- 연결 테스트 및 정보 조회

**주요 메서드:**
- `SetString()` / `GetString()` - 문자열 작업
- `SetHash()` / `GetHash()` - 해시 작업
- `ListPush()` / `ListRange()` - 리스트 작업
- `SetAdd()` / `SetMembers()` - 세트 작업
- `Exists()`, `Delete()`, `Expire()` - 키 관리

### 4. SQLite 데이터베이스 (Csharp.Snippet.SQLite)
- CRUD 작업 (Create, Read, Update, Delete)
- 트랜잭션 지원
- 데이터베이스 백업
- 동기식/비동기식 작업

**주요 메서드:**
- `ExecuteNonQuery()` / `ExecuteNonQueryAsync()` - 쿼리 실행
- `ExecuteQuery()` / `ExecuteQueryAsync()` - 조회 쿼리
- `AddUser()`, `GetAllUsers()` - 사용자 관리
- `AddProduct()`, `GetAllProducts()` - 제품 관리
- `AddOrder()`, `GetOrdersWithDetails()` - 주문 관리

### 5. Shared Memory IPC (Csharp.Snippet.SharedMemory)
- 프로세스 간 통신
- 문자열, 바이트 배열, 구조체 지원
- 뮤텍스를 통한 동기화
- 메시지 전송/수신

**주요 메서드:**
- `WriteString()` / `ReadString()` - 문자열 작업
- `WriteBytes()` / `ReadBytes()` - 바이트 배열 작업
- `WriteInt32()` / `ReadInt32()` - 정수 작업
- `WriteStructure()` / `ReadStructure()` - 구조체 작업
- `SendMessage()` / `ReceiveMessage()` - 메시지 작업

## 사용 방법

### 1. 프로젝트 빌드
```bash
# Visual Studio에서 솔루션 열기
# 또는 MSBuild 사용
msbuild Csharp.Snippet.sln
```

### 2. 실행
- `Csharp.Snippet.Main` 프로젝트를 시작 프로젝트로 설정
- F5 키를 눌러 디버그 실행 또는 Ctrl+F5로 릴리스 실행

### 3. 기능 테스트
1. **CSV 탭**: CSV 파일 읽기/쓰기 테스트
2. **Data Visualization 탭**: 다양한 차트 생성 테스트
3. **Redis 탭**: Redis 작업 테스트 (Redis 서버 필요)
4. **SQLite 탭**: 데이터베이스 작업 테스트
5. **Shared Memory 탭**: IPC 통신 테스트

## 요구사항

- .NET Framework 4.8
- Visual Studio 2019 이상 (권장)
- Windows 운영체제
- Redis 서버 (Redis 기능 사용 시)

## 라이선스

이 프로젝트는 교육 및 학습 목적으로 제작되었습니다.

## 기여

버그 리포트나 기능 개선 제안은 언제든 환영합니다.
