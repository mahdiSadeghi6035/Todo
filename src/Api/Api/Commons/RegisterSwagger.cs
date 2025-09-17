namespace Api.Commons;

public static class RegisterSwagger
{

    public static void AddSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen();
    }
    public static void UseSwaggerDocument(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(option => option.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None));
        }
    }
}
