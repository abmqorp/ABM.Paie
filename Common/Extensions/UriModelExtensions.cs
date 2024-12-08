using Common.Enumerations.Svg;
using Common.Models;

namespace Common.Extensions;

public static class UriModelExtensions
{
    extension(UriModel model)
    {
        public OperationModel ToDefaultOperation(string? anchor = default, string? content = default, string? activatorClass = default)
            => new(model.ToBase(anchor, content ?? "en savoir plus"), new(EndIcon: SvgIcon.ArrowCircleRight, Class: activatorClass));
    }
}
