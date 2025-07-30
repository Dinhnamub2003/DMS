using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.OrganizationModel.OrganizationInvitationModel
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<string> Errors { get; set; }
        public int StatusCode { get; set; }

        public ResponseModel()
        {
            Errors = new List<string>();
        }

        public static ResponseModel Success(string message = "Thao tác thành công")
        {
            return new ResponseModel
            {
                IsSuccess = true,
                Message = message,
                StatusCode = 200
            };
        }

        public static ResponseModel Error(string message, int statusCode = 400)
        {
            return new ResponseModel
            {
                IsSuccess = false,
                Message = message,
                StatusCode = statusCode
            };
        }

        public static ResponseModel Error(List<string> errors, string message = "Có lỗi xảy ra", int statusCode = 400)
        {
            return new ResponseModel
            {
                IsSuccess = false,
                Message = message,
                Errors = errors,
                StatusCode = statusCode
            };
        }
    }

    public class ResponseModel<T> : ResponseModel
    {
        public T Data { get; set; }

        public static ResponseModel<T> Success(T data, string message = "Thao tác thành công")
        {
            return new ResponseModel<T>
            {
                IsSuccess = true,
                Message = message,
                Data = data,
                StatusCode = 200
            };
        }

        public new static ResponseModel<T> Error(string message, int statusCode = 400)
        {
            return new ResponseModel<T>
            {
                IsSuccess = false,
                Message = message,
                StatusCode = statusCode
            };
        }

        public new static ResponseModel<T> Error(List<string> errors, string message = "Có lỗi xảy ra", int statusCode = 400)
        {
            return new ResponseModel<T>
            {
                IsSuccess = false,
                Message = message,
                Errors = errors,
                StatusCode = statusCode
            };
        }
    }
}
