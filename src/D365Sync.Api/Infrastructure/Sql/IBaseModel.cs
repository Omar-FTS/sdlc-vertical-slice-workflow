namespace D365Sync.Api.Infrastructure.Sql;

public interface IBaseModel
{
    static abstract string GetTableName();
}
