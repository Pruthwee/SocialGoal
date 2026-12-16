using System.Linq;
using AutoMapper;
using X.PagedList;

namespace SocialGoal.Web.Core.AutoMapperConverters
{
    public class PagedListConverter<T1, T2> : ITypeConverter<IPagedList<T1>, IPagedList<T2>>
    {
        public IPagedList<T2> Convert(IPagedList<T1> source, IPagedList<T2> destination, ResolutionContext context)
        {
            var viewModels = source.Select(item => context.Mapper.Map<T1, T2>(item)).ToList();
            return new StaticPagedList<T2>(viewModels, source.PageNumber, source.PageSize, source.TotalItemCount);
        }
    }
}
