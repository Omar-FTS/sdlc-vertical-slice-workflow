namespace D365Sync.Api.Contracts;

public interface IErrorMappingService
{
    string MapToClientMessage(string dvErrorCode);
}
