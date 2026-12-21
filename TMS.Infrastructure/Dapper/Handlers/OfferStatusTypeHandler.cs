using Dapper;
using System.Data;
using TMS.Domain.Commercial.Offer;

namespace TMS.Infrastructure.Dapper.Handlers;

public sealed class OfferStatusTypeHandler : SqlMapper.TypeHandler<OfferStatus>
{
    public override void SetValue(IDbDataParameter parameter, OfferStatus value)
    {
        parameter.Value = value.ToString();
        parameter.DbType = DbType.String;
    }

    public override OfferStatus Parse(object value)
    {
        if (value is OfferStatus status)
            return status;

        var text = value?.ToString()
            ?? throw new DataException("OfferStatus Cannot be null.");

        return OfferStatus.FromName(text)!;
    }
}
