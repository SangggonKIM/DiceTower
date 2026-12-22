using System;

namespace Game.Network
{
    // 실패를 예외 대신 값으로 돌려줘서 호출부가 성공 여부 확인을 빼먹지 않게 한다.
    public sealed class ApiResult
    {
        private static readonly ApiResult OkInstance = new ApiResult(ApiErrorCode.None, string.Empty);

        private ApiResult(ApiErrorCode errorCode, string message)
        {
            ErrorCode = errorCode;
            Message = message;
        }

        public bool IsSuccess
        {
            get { return ErrorCode == ApiErrorCode.None; }
        }

        public ApiErrorCode ErrorCode { get; }

        public string Message { get; }

        public static ApiResult Ok()
        {
            return OkInstance;
        }

        public static ApiResult Fail(ApiErrorCode errorCode, string message)
        {
            if (errorCode == ApiErrorCode.None)
            {
                throw new ArgumentException("실패 결과에는 None이 아닌 에러 코드가 필요하다.", nameof(errorCode));
            }

            return new ApiResult(errorCode, message ?? string.Empty);
        }
    }

    public sealed class ApiResult<T>
    {
        private ApiResult(T value, ApiErrorCode errorCode, string message)
        {
            Value = value;
            ErrorCode = errorCode;
            Message = message;
        }

        public bool IsSuccess
        {
            get { return ErrorCode == ApiErrorCode.None; }
        }

        public T Value { get; }

        public ApiErrorCode ErrorCode { get; }

        public string Message { get; }

        public static ApiResult<T> Ok(T value)
        {
            return new ApiResult<T>(value, ApiErrorCode.None, string.Empty);
        }

        public static ApiResult<T> Fail(ApiErrorCode errorCode, string message)
        {
            if (errorCode == ApiErrorCode.None)
            {
                throw new ArgumentException("실패 결과에는 None이 아닌 에러 코드가 필요하다.", nameof(errorCode));
            }

            return new ApiResult<T>(default, errorCode, message ?? string.Empty);
        }

        public ApiResult<TOther> ToFailureOf<TOther>()
        {
            return ApiResult<TOther>.Fail(ErrorCode, Message);
        }

        public ApiResult WithoutValue()
        {
            return IsSuccess ? ApiResult.Ok() : ApiResult.Fail(ErrorCode, Message);
        }
    }
}
