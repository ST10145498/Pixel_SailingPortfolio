
using Microsoft.AspNetCore.StaticFiles;


var builder = WebApplication.CreateBuilder(args);


// Serve wwwroot (default) with index.html
builder.Services.AddRouting();


var app = builder.Build();


app.UseDefaultFiles(); // picks index.html
app.UseStaticFiles(new StaticFileOptions
{
ContentTypeProvider = new FileExtensionContentTypeProvider()
});


app.MapGet("/health", () => Results.Ok("OK")); // for Render health checks


app.Run();
