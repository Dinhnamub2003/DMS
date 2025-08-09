using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Project.Model.Model.EmailModel;

namespace Project.Common.Helper
{
    public static class EmailTemplateParameterBuilder
    {
        /// <summary>
        /// Xây dựng dictionary các tham số cho template email một cách động.
        /// </summary>
        /// <typeparam name="TViewModel">Loại ViewModel chứa dữ liệu chính.</typeparam>
        /// <param name="viewModel">Đối tượng ViewModel chứa dữ liệu.</param>
        /// <param name="templatePlaceholders">Danh sách các PlaceholderInfo từ template email.</param>
        /// <param name="additionalParameters">Các tham số bổ sung không có trong ViewModel hoặc là giá trị tính toán.</param>
        /// <returns>Dictionary<string, object> chứa các tham số đã được ánh xạ.</returns>
        public static Dictionary<string, object> BuildParameters<TViewModel>(
            TViewModel viewModel,
            IEnumerable<PlaceholderInfo> templatePlaceholders,
            Dictionary<string, object> additionalParameters = null)
            where TViewModel : class
        {
            var parameters = new Dictionary<string, object>();
            var viewModelType = typeof(TViewModel);

            // Đảm bảo additionalParameters không null để tránh lỗi
            additionalParameters ??= new Dictionary<string, object>();

            foreach (var placeholder in templatePlaceholders)
            {
                object value = null;

                // 1. Ưu tiên các tham số bổ sung (thường là các giá trị tính toán hoặc không có trong ViewModel)
                if (additionalParameters.TryGetValue(placeholder.Key, out value))
                {
                    parameters[placeholder.Key] = value;
                    continue; // Đã tìm thấy giá trị, chuyển sang placeholder tiếp theo
                }

                // 2. Thử lấy giá trị từ thuộc tính của ViewModel bằng Reflection
                var prop = viewModelType.GetProperty(placeholder.Key, BindingFlags.Public | BindingFlags.Instance);
                if (prop != null && prop.CanRead)
                {
                    value = prop.GetValue(viewModel);

                    // Xử lý định dạng đặc biệt cho DateTimeOffset/DateTime nếu cần
                    if (value is DateTimeOffset dto)
                    {
                        parameters[placeholder.Key] = dto.ToString("dd/MM/yyyy HH:mm");
                    }
                    else if (value is DateTime dt)
                    {
                        parameters[placeholder.Key] = dt.ToString("dd/MM/yyyy HH:mm");
                    }
                    else
                    {
                        parameters[placeholder.Key] = value;
                    }
                }
                else
                {
                    // Nếu không tìm thấy giá trị và placeholder là bắt buộc, có thể log cảnh báo hoặc ném ngoại lệ
                    if (placeholder.IsRequired)
                    {
                        // Tùy thuộc vào yêu cầu, bạn có thể log lỗi hoặc ném ngoại lệ ở đây
                        // _logger.LogWarning($"Required email template placeholder '{placeholder.Key}' not found in ViewModel or additional parameters.");
                        parameters[placeholder.Key] = string.Empty; // Hoặc null, tùy thuộc vào cách bạn muốn xử lý
                    }
                    // Nếu không bắt buộc và không tìm thấy, không thêm vào parameters
                }
            }

            // Đảm bảo tất cả các additionalParameters được thêm vào,
            // ngay cả khi chúng không có trong danh sách placeholders của template.
            // Điều này hữu ích nếu bạn có các tham số "ẩn" không được liệt kê trong AvailablePlaceholders
            // nhưng vẫn cần được truyền vào.
            foreach (var kvp in additionalParameters)
            {
                if (!parameters.ContainsKey(kvp.Key))
                {
                    parameters[kvp.Key] = kvp.Value;
                }
            }

            return parameters;
        }
    }
}
