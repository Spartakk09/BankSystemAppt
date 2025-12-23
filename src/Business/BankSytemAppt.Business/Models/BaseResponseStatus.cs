using System.Text.Json.Serialization;

namespace BankSytemAppt.Business.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum BaseResponseStatus
{
    Success,
    CreationFailed,
    NotFound,
    UnknownError,
    ValidationError,
    InvalidCustomer,
    InvalidOperation,
    DataBaseError
}
