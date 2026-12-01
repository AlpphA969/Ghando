using Ghando.Service.Contracts;

namespace Ghando.Service.Categories.Contracts.Exceptions;

public static class CategoryExceptions
{
    public static Error CategoryAlreadyExists => new Error(
        "Category already exists", ErrorType.InvalidInput,
        "دسته بندی در حال حاضر موجود میباشد");
}