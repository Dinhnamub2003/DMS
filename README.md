# Project DMS - Document Management System

## Overview
Hệ thống quản lý văn bản (Document Management System) với các tính năng quản lý công văn, phân quyền người dùng, và xuất báo cáo Excel.

## API Endpoints

### User Management

#### Get User Permissions Paged
**Endpoint:** `POST /api/UserManagement/get-user-permissions-paged`

**Description:** Lấy danh sách quyền của user theo userId có phân trang

**Request Body:**
```json
{
  "userId": 123,
  "pageIndex": 1,
  "pageSize": 10,
  "searchTerm": "optional search term",
  "sortBy": "permissionname",
  "isAscending": true,
  "isActive": true,
  "isExpired": false,
  "isForever": false
}
```

**Parameters:**
- `userId` (required): ID của user cần lấy quyền
- `pageIndex` (optional): Số trang, mặc định = 1
- `pageSize` (optional): Số item mỗi trang, mặc định = 10, tối đa = 100
- `searchTerm` (optional): Từ khóa tìm kiếm trong tên quyền, mã quyền, mô tả
- `sortBy` (optional): Sắp xếp theo: "permissionname", "granteddate", "expirydate", "grantedby"
- `isAscending` (optional): Thứ tự sắp xếp, mặc định = true
- `isActive` (optional): Lọc theo trạng thái hoạt động
- `isExpired` (optional): Lọc theo trạng thái hết hạn
- `isForever` (optional): Lọc theo quyền vĩnh viễn

**Response:**
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "id": 1,
        "userId": 123,
        "userName": "user123",
        "userFullName": "Nguyễn Văn A",
        "userEmail": "user@example.com",
        "permissionId": 1,
        "permissionName": "READ_DOCUMENT",
        "permissionDescription": "Quyền đọc văn bản",
        "grantedBy": 456,
        "grantedByName": "Admin User",
        "grantedDate": "2024-01-01T00:00:00",
        "expiryDate": "2024-12-31T23:59:59",
        "isForever": false,
        "isActive": true
      }
    ],
    "pageIndex": 1,
    "pageSize": 10,
    "totalCount": 25,
    "totalPages": 3,
    "hasPreviousPage": false,
    "hasNextPage": true
  },
  "message": "Lấy danh sách quyền của user thành công"
}
```

**Features:**
- ✅ Phân trang với `pageIndex` và `pageSize`
- ✅ Tìm kiếm theo từ khóa
- ✅ Sắp xếp theo nhiều tiêu chí
- ✅ Lọc theo trạng thái quyền
- ✅ Không cần nhập date filter - mặc định lấy tất cả quyền

**Usage Notes:**
- Chỉ cần nhập `userId` để lấy tất cả quyền của user đó
- Các filter khác là tùy chọn để lọc kết quả
- API tự động tính toán `isActive` dựa trên `isExpired` và thời gian hiện tại
