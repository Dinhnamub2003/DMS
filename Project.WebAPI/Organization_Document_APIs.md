# Organization Document Management APIs

## Tổng quan

Các API này cho phép xem và quản lý công văn đi/đến trong một Organization, bao gồm:
- Tổng quan số lượng công văn
- Danh sách công văn cần xử lý
- Lịch sử xử lý công văn
- Thông tin người xử lý

## Base URL
```
GET /api/Organization
```

## Các API Endpoints

### 1. Tổng quan công văn trong Organization

**Endpoint:** `GET /api/Organization/{organizationId}/documents/summary`

**Mô tả:** Lấy tổng quan công văn đi/đến, số lượng cần xử lý, người xử lý trong Organization

**Response:**
```json
{
  "success": true,
  "data": {
    "organizationId": 1,
    "organizationName": "Tên tổ chức",
    "totalIncomingDocuments": 150,
    "totalOutgoingDocuments": 89,
    "pendingDocuments": 25,
    "processingDocuments": 45,
    "finishedDocuments": 169,
    "pendingIncomingDocuments": 15,
    "pendingOutgoingDocuments": 10,
    "processingIncomingDocuments": 30,
    "processingOutgoingDocuments": 15,
    "finishedIncomingDocuments": 105,
    "finishedOutgoingDocuments": 64,
    "urgentDocuments": [
      {
        "documentId": 123,
        "summary": "Công văn cần xử lý gấp",
        "type": 1,
        "urgency": 2,
        "processingEndDate": "2024-01-15T00:00:00",
        "currentProcessor": "Nguyễn Văn A",
        "daysUntilDeadline": 2
      }
    ],
    "currentProcessors": [
      {
        "userId": 1,
        "fullName": "Nguyễn Văn A",
        "department": "Phòng Kế hoạch",
        "documentsInProgress": 5,
        "documentsPending": 3
      }
    ]
  },
  "message": "Lấy tổng quan công văn thành công."
}
```

### 2. Danh sách công văn đang chờ xử lý

**Endpoint:** `GET /api/Organization/{organizationId}/documents/pending`

**Mô tả:** Lấy danh sách công văn đang chờ xử lý (Pending) trong Organization

**Query Parameters:**
- `pageIndex` (optional): Chỉ số trang, mặc định = 1
- `pageSize` (optional): Kích thước trang, mặc định = 10

**Response:** Danh sách công văn với phân trang

### 3. Danh sách công văn đang xử lý

**Endpoint:** `GET /api/Organization/{organizationId}/documents/processing`

**Mô tả:** Lấy danh sách công văn đang xử lý (Processing) trong Organization

**Query Parameters:**
- `pageIndex` (optional): Chỉ số trang, mặc định = 1
- `pageSize` (optional): Kích thước trang, mặc định = 10

**Response:** Danh sách công văn với phân trang

### 4. Danh sách công văn đã hoàn thành

**Endpoint:** `GET /api/Organization/{organizationId}/documents/finished`

**Mô tả:** Lấy danh sách công văn đã hoàn thành (Finished) trong Organization

**Query Parameters:**
- `pageIndex` (optional): Chỉ số trang, mặc định = 1
- `pageSize` (optional): Kích thước trang, mặc định = 10

**Response:** Danh sách công văn với phân trang

### 5. Danh sách công văn theo loại

**Endpoint:** `GET /api/Organization/{organizationId}/documents/type/{documentType}`

**Mô tả:** Lấy danh sách công văn theo loại trong Organization

**Path Parameters:**
- `documentType`: Loại công văn
  - `1`: Công văn đến (IncomingDocument)
  - `2`: Công văn đi (OutgoingDocument)

**Query Parameters:**
- `pageIndex` (optional): Chỉ số trang, mặc định = 1
- `pageSize` (optional): Kích thước trang, mặc định = 10

**Response:** Danh sách công văn với phân trang

### 6. Lịch sử xử lý công văn

**Endpoint:** `GET /api/Organization/{organizationId}/documents/{documentId}/history`

**Mô tả:** Lấy lịch sử xử lý của một công văn cụ thể trong Organization

**Response:**
```json
{
  "success": true,
  "data": [
    {
      "status": 2,
      "date": "15-01-2024 10:30:00",
      "action": "Đã trình công văn lên Nguyễn Văn B",
      "request": "Yêu cầu phê duyệt",
      "userName": "Nguyễn Văn A",
      "targetName": "Nguyễn Văn B"
    },
    {
      "status": 1,
      "date": "14-01-2024 15:20:00",
      "action": "Đã tạo công văn",
      "request": null,
      "userName": "Nguyễn Văn A",
      "targetName": ""
    }
  ],
  "message": "Lấy lịch sử xử lý công văn thành công."
}
```

## Trạng thái công văn

### DocumentShareStatus
- `0`: All (Tất cả)
- `1`: Pending (Đang chờ xử lý)
- `2`: Processing (Đang xử lý)
- `3`: Finished (Đã hoàn thành)

### DocumentType
- `1`: IncommingDocument (Công văn đến)
- `2`: OutgoingDocument (Công văn đi)

### ProcessStatus
- `Accepted`: Đã trình công văn lên
- `Rejected`: Đã trả công văn về
- `Publish`: Đã ban hành công văn
- `Assign`: Đã ủy quyền cho

## Sử dụng

### Ví dụ lấy tổng quan công văn:
```bash
GET /api/Organization/1/documents/summary
Authorization: Bearer {token}
```

### Ví dụ lấy công văn đang chờ xử lý:
```bash
GET /api/Organization/1/documents/pending?pageIndex=1&pageSize=20
Authorization: Bearer {token}
```

### Ví dụ lấy công văn đến:
```bash
GET /api/Organization/1/documents/type/1?pageIndex=1&pageSize=15
Authorization: Bearer {token}
```

### Ví dụ lấy lịch sử xử lý:
```bash
GET /api/Organization/1/documents/123/history
Authorization: Bearer {token}
```

## Lưu ý

1. Tất cả API đều yêu cầu xác thực (Authorization header)
2. User phải thuộc về Organization được truy cập
3. Phân trang được áp dụng cho các danh sách dài
4. Công văn cần xử lý gấp được tính dựa trên ProcessingEndDate
5. Lịch sử xử lý được sắp xếp theo thời gian tạo mới nhất
