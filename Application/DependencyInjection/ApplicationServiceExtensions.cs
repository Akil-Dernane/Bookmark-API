using Application.Features.Bookmarks;
using Application.Features.Bookmarks.CreateBookmark;
using Application.Features.Bookmarks.DeleteBookmark;
using Application.Features.Bookmarks.FavoriteBookmark;
using Application.Features.Bookmarks.GetBookmarkById;
using Application.Features.Bookmarks.ListBookmarks;
using Application.Features.Bookmarks.MoveBookmark;
using Application.Features.Bookmarks.UnfavoriteBookmark;
using Application.Features.Bookmarks.UpdateBookmark;
using Application.Features.Collections.CreateCollection;
using Application.Features.Collections.DeleteCollection;
using Application.Features.Collections.GetCollection;
using Application.Features.Collections.ListCollections;
using Application.Features.Collections.MergeCollections;
using Application.Features.Collections.UpdateCollection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
namespace Application.DependencyInjection
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services,
             IConfiguration configuration)
        {
            services.AddScoped<CreateCollectionHandler>();
            services.AddScoped<CreateCollectionValidator>();

            services.AddScoped<MergeCollectionsHandler>();

            services.AddScoped<GetCollectionHandler>();
            services.AddScoped<ListCollectionsHandler>();

            services.AddScoped<UpdateCollectionHandler>();
            services.AddScoped<DeleteCollectionHandler>();

            services.AddScoped<CreateBookmarkHandler>();
            services.AddScoped<GetBookmarkByIdHandler>();
            services.AddScoped<UpdateBookmarkHandler>();
            services.AddScoped<DeleteBookmarkHandler>();
            services.AddScoped<ListBookmarksHandler>();
            services.AddScoped<FavoriteBookmarkHandler>();
            services.AddScoped<UnfavoriteBookmarkHandler>();
            services.AddScoped<MoveBookmarkHandler>();

            services.AddOptions<BookmarkOptions>()
                .BindConfiguration(BookmarkOptions.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            return services;
        }
    }
}
