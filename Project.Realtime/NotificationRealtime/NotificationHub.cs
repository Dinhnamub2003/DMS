using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using System;
using System.Security.Claims;

namespace Project.Realtime.NotificationRealtime
{
    [Authorize] // Bật lại Authorization
    public class NotificationHub : Hub
    {
        // Thêm method RequestTestNotification mà frontend đang cố gọi
        public async Task RequestTestNotification()
        {
            try
            {
                // Lấy userId từ Claims thay vì Identity.Name
                var userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                               ?? Context.User?.FindFirst("sub")?.Value
                               ?? Context.User?.FindFirst("nameid")?.Value;

                if (string.IsNullOrEmpty(userIdClaim))
                {
                    Console.WriteLine("❌ Không thể lấy userId từ JWT token");
                    await Clients.Caller.SendAsync("Error", "Không thể xác định user ID");
                    return;
                }

                Console.WriteLine($"🔍 RequestTestNotification được gọi bởi user: {userIdClaim}");

                // Tạo test notification
                var testNotification = new
                {
                    Id = new Random().Next(10000, 99999),
                    UserId = int.Parse(userIdClaim),
                    Type = "TestNotification",
                    Message = $"🎉 Test notification từ SignalR Hub! Thời gian: {DateTime.Now:HH:mm:ss}",
                    IsRead = false,
                    CreatedAt = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                    RelatedEntityId = (int?)null,
                    RelatedEntityType = "Test",
                    Link = "/notifications"
                };

                // Gửi test notification đến chính user đó
                await Clients.User(userIdClaim).SendAsync("ReceiveNotification", testNotification);

                Console.WriteLine($"✅ Đã gửi test notification đến user {userIdClaim}");

                // Gửi confirmation về caller
                await Clients.Caller.SendAsync("TestNotificationSent", "Test notification đã được gửi!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi trong RequestTestNotification: {ex.Message}");
                await Clients.Caller.SendAsync("Error", $"Lỗi: {ex.Message}");
            }
        }

        // Phương thức để join group
        public async Task JoinGroup(string groupName)
        {
            try
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
                Console.WriteLine($"✅ User joined group: {groupName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error joining group {groupName}: {ex.Message}");
            }
        }

        public async Task LeaveGroup(string groupName)
        {
            try
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
                Console.WriteLine($"✅ User left group: {groupName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error leaving group {groupName}: {ex.Message}");
            }
        }

        // Khi client kết nối
        public override async Task OnConnectedAsync()
        {
            try
            {
                // Lấy userId từ Claims
                var userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                               ?? Context.User?.FindFirst("sub")?.Value
                               ?? Context.User?.FindFirst("nameid")?.Value;

                var userEmail = Context.User?.FindFirst(ClaimTypes.Email)?.Value
                             ?? Context.User?.FindFirst("email")?.Value;

                var userRole = Context.User?.FindFirst(ClaimTypes.Role)?.Value
                            ?? Context.User?.FindFirst("role")?.Value;

                Console.WriteLine($"🔗 SignalR Client Connected:");
                Console.WriteLine($"   - Connection ID: {Context.ConnectionId}");
                Console.WriteLine($"   - User ID: {userIdClaim ?? "NULL"}");
                Console.WriteLine($"   - Email: {userEmail ?? "NULL"}");
                Console.WriteLine($"   - Role: {userRole ?? "NULL"}");
                Console.WriteLine($"   - User Identity Name: {Context.User?.Identity?.Name ?? "NULL"}");
                Console.WriteLine($"   - Is Authenticated: {Context.User?.Identity?.IsAuthenticated}");

                if (!string.IsNullOrEmpty(userIdClaim))
                {
                    // Join user to their personal group
                    await Groups.AddToGroupAsync(Context.ConnectionId, $"User_{userIdClaim}");
                    Console.WriteLine($"✅ User {userIdClaim} joined personal group");
                }

                await base.OnConnectedAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in OnConnectedAsync: {ex.Message}");
                await base.OnConnectedAsync();
            }
        }

        // Khi client ngắt kết nối
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            try
            {
                var userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                               ?? Context.User?.FindFirst("sub")?.Value
                               ?? Context.User?.FindFirst("nameid")?.Value;

                Console.WriteLine($"🔌 SignalR Client Disconnected:");
                Console.WriteLine($"   - Connection ID: {Context.ConnectionId}");
                Console.WriteLine($"   - User ID: {userIdClaim ?? "NULL"}");
                if (exception != null)
                {
                    Console.WriteLine($"   - Exception: {exception.Message}");
                }

                await base.OnDisconnectedAsync(exception);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in OnDisconnectedAsync: {ex.Message}");
                await base.OnDisconnectedAsync(exception);
            }
        }

        public async Task SendOcrDataToWeb(OcrDataFromMobile ocrData)
        {
            try
            {
                // Lấy userId từ Claims thay vì Identity.Name
                var userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                               ?? Context.User?.FindFirst("sub")?.Value
                               ?? Context.User?.FindFirst("nameid")?.Value;

                if (string.IsNullOrEmpty(userIdClaim))
                {
                    Console.WriteLine("❌ Lỗi: Không tìm thấy userId từ JWT Claims.");
                    return;
                }

                Console.WriteLine($"📱 Nhận dữ liệu OCR từ mobile user {userIdClaim}:");
                Console.WriteLine($"   - Summary: {ocrData.Summary}");
                Console.WriteLine($"   - Symbol: {ocrData.SymbolNumber}");
                Console.WriteLine($"   - Date: {ocrData.ProcessingEndDate}");
                Console.WriteLine($"   - Organization: {ocrData.Organization}");
                Console.WriteLine($"   - FullText: {ocrData.FullText?.Substring(0, Math.Min(ocrData.FullText.Length, 100))}...");
                Console.WriteLine($"   - Source: {ocrData.Source}");

                // Gửi dữ liệu đến chính user đó trên web client
                await Clients.User(userIdClaim).SendAsync("ReceiveOcrDataFromMobile", ocrData);

                Console.WriteLine($"✅ Đã gửi dữ liệu OCR đến web client của user {userIdClaim}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi khi xử lý dữ liệu OCR: {ex.Message}");
            }
        }
    }

    public class OcrDataFromMobile
    {
        public string Summary { get; set; }
        public string SymbolNumber { get; set; }
        public string ProcessingEndDate { get; set; }
        public string Organization { get; set; }
        public string FullText { get; set; }
        public string Source { get; set; }
    }
}