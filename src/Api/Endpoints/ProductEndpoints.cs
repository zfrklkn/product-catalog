using ProductCatalog.Application.Products;

namespace ProductCatalog.Api.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");

        group.MapGet("/", (IProductService s, CancellationToken ct) => s.ListAsync(ct));

        group.MapGet("/{id:guid}", (Guid id, IProductService s, CancellationToken ct) => s.GetAsync(id, ct));

        group.MapPost("/", async (CreateProductRequest req, IProductService s, CancellationToken ct) =>
        {
            var created = await s.CreateAsync(req, ct);
            return Results.Created($"/api/products/{created.Id}", created);
        });

        group.MapPut("/{id:guid}", (Guid id, UpdateProductRequest req, IProductService s, CancellationToken ct) =>
            s.UpdateAsync(id, req, ct));

        group.MapDelete("/{id:guid}", async (Guid id, IProductService s, CancellationToken ct) =>
        {
            await s.DeleteAsync(id, ct);
            return Results.NoContent();
        });

        return app;
    }
}
