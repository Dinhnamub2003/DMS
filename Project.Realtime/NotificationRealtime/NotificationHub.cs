// Project.Web.Hubs/NotificationHub.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using System; // Thêm using System; để sử dụng Console.WriteLine

namespace Project.Realtime.NotificationRealtime
{
    // Yêu cầu xác thực để kết nối đến Hub
    [Authorize]
    public class NotificationHub : Hub
    {
        // Phương thức này có thể được gọi từ client để tham gia nhóm (nếu bạn muốn nhóm theo Org/Dept)
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            // Log hoặc xử lý thêm nếu cần
        }

        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            // Log hoặc xử lý thêm nếu cần
        }

        // Các phương thức khác nếu client cần tương tác với Hub (ví dụ: đánh dấu đã đọc từ client)
        // Tuy nhiên, thường thì logic đánh dấu đã đọc sẽ qua API Controller để đảm bảo giao dịch
        // và sau đó có thể gửi SignalR ngược lại để cập nhật trạng thái trên các thiết bị khác của user.

        // Khi client kết nối
        public override async Task OnConnectedAsync()
        {
            // Lấy userId từ Context.User.Identity.Name hoặc Context.User.FindFirst(ClaimTypes.NameIdentifier)
            // Đảm bảo userId được convert thành string để dùng với Clients.User()
            var userId = Context.User.Identity.Name; // Hoặc cách bạn lấy userId từ token/claims

            if (!string.IsNullOrEmpty(userId))
            {
                // Thêm người dùng vào một nhóm dựa trên userId để dễ dàng gửi thông báo riêng tư
                // SignalR tự động hỗ trợ Clients.User(userId) nhưng việc này có thể hữu ích cho các trường hợp phức tạp hơn
                // hoặc để đảm bảo rằng userId được xử lý đúng cách.
                // Tuy nhiên, với Clients.User(userId.ToString()), bạn không cần JoinGroup cho mỗi user.
                // Tôi sẽ bỏ qua JoinGroup ở đây để giữ cho ví dụ đơn giản và tận dụng tính năng có sẵn của SignalR.
            }

            await base.OnConnectedAsync();
        }

        // Khi client ngắt kết nối
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            // Xử lý khi client ngắt kết nối
            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendOcrDataToWeb(OcrDataFromMobile ocrData)
        {
            try
            {
                // Lấy userId từ token/claims
                var userId = Context.User.Identity.Name;

                if (string.IsNullOrEmpty(userId))
                {
                    // Log lỗi không tìm thấy userId
                    Console.WriteLine("❌ Lỗi: Không tìm thấy userId từ Context.User.Identity.Name.");
                    return;
                }

                // Log thông tin nhận được
                Console.WriteLine($"📱 Nhận dữ liệu OCR từ mobile user {userId}:");
                Console.WriteLine($"   - Summary: {ocrData.Summary}");
                Console.WriteLine($"   - Symbol: {ocrData.SymbolNumber}");
                Console.WriteLine($"   - Date: {ocrData.ProcessingEndDate}");
                Console.WriteLine($"   - Organization: {ocrData.Organization}");
                Console.WriteLine($"   - FullText: {ocrData.FullText?.Substring(0, Math.Min(ocrData.FullText.Length, 100))}..."); // Chỉ log 100 ký tự đầu tiên của FullText để tránh quá dài
                Console.WriteLine($"   - Source: {ocrData.Source}");

                // Gửi dữ liệu đến chính user đó trên web client
                // Chỉ có user này mới nhận được dữ liệu
                await Clients.User(userId).SendAsync("ReceiveOcrDataFromMobile", ocrData);

                Console.WriteLine($"✅ Đã gửi dữ liệu OCR đến web client của user {userId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi khi xử lý dữ liệu OCR: {ex.Message}");
                // Có thể gửi thông báo lỗi về mobile client nếu cần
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
