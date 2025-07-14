// Project.Web.Hubs/NotificationHub.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Project.Realtime.NotificationRealtime


{
    // Yêu cầu xác thực để kết nối đến Hub
    //[Authorize]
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
    }
}
